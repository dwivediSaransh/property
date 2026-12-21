using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted GET query shaped like a decoded request. Every value is
// nullable so malformed input is observed and rejected rather than silently
// coerced. KeyPresent distinguishes an absent key from a present null; a
// non-string listingId or lang is represented as null with KeyPresent=true.
// UnknownFields carries keys outside the closed envelope (including private,
// mutation, source-rights assertions and any zone/area/rate input) and is
// classified before any value analysis.
public sealed record AsrValuationQueryRequest(
    string? ListingId,
    bool ListingIdKeyPresent,
    string? Lang,
    bool LangKeyPresent,
    string? Method,
    string? Path,
    string? Operation,
    IReadOnlyList<string>? UnknownFields);

// Pure validator: no I/O, clock, randomness, identity, HTTP, persistence,
// provider or network call. It uses only the closed codes and bounded
// client-safe copy of the accepted NET091 contract. No rejected value is
// echoed, and a hostile identifier is never normalised into a fixture.
public static class AsrValuationValidator
{
    private static readonly Regex ListingIdPattern = new(
        AsrValuationLimits.ListingIdPattern,
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public static AsrValuationValidationResult Validate(AsrValuationQueryRequest? request)
    {
        if (request is null)
            return Denied(AsrValuationErrorCodes.InvalidQuery, AsrValuationLimits.FieldRequest);

        // Envelope: GET only, one of the two exact paths, and an optional
        // operation discriminator that must agree with the path.
        if (!TryReadEnvelope(request, out var operation))
            return Denied(AsrValuationErrorCodes.InvalidQuery, AsrValuationLimits.FieldRequest);

        // A caller asserting licensed/certified official IGR e-ASR data is
        // denied outright: no data, no echo, before any other classification.
        if (AssertsSourceRights(request.UnknownFields))
            return Denied(AsrValuationErrorCodes.SourceRightsDenied, AsrValuationLimits.FieldRequest);

        // Private, mutation, unknown and envelope-duplicate keys never reach a
        // projection. The accepted envelope has exactly listingId and lang, so
        // zoneCode/area/rate inputs are rejected here rather than interpreted.
        if (TryClassifyUnknown(request.UnknownFields, out var unknownCode))
            return Denied(unknownCode, AsrValuationLimits.FieldRequest);

        if (!TryReadListingId(request, out var listingId, out var listingCode))
            return Denied(listingCode!, AsrValuationLimits.FieldListingId);

        if (!TryReadLocale(request, out var locale, out var localeCode))
            return Denied(localeCode!, AsrValuationLimits.FieldLang);

        var query = new AsrValuationQuery(
            listingId!,
            locale!,
            operation!,
            AsrValuationProvenance.Synthetic());
        return AsrValuationValidationResult.Accepted(query);
    }

    private static bool TryReadEnvelope(AsrValuationQueryRequest request, out string? operation)
    {
        operation = null;
        if (!string.Equals(request.Method, "GET", StringComparison.Ordinal))
            return false;
        if (string.IsNullOrEmpty(request.Path))
            return false;

        var pathOperation = request.Path switch
        {
            AsrValuationLimits.PathAsrValuation => AsrValuationLimits.OperationGetAsrValuation,
            AsrValuationLimits.PathStampDutyGuidance => AsrValuationLimits.OperationGetStampDutyGuidance,
            _ => null,
        };
        if (pathOperation is null)
            return false;

        if (!string.IsNullOrEmpty(request.Operation) && request.Operation != pathOperation)
            return false;

        operation = pathOperation;
        return true;
    }

    private static bool TryReadListingId(
        AsrValuationQueryRequest request, out string? listingId, out string? code)
    {
        listingId = null;
        code = null;

        // A missing key is never coerced to an empty identifier. A present null
        // (non-string) is the same rejection class.
        if (!request.ListingIdKeyPresent || string.IsNullOrWhiteSpace(request.ListingId))
        {
            code = AsrValuationErrorCodes.InvalidQuery;
            return false;
        }

        var raw = request.ListingId!;
        if (raw.Length > AsrValuationLimits.ListingIdMaxLength
            || ContainsHostileContent(raw)
            || !ListingIdPattern.IsMatch(raw))
        {
            code = AsrValuationErrorCodes.InvalidListingId;
            return false;
        }

        // Well-formed but absent from the closed fixture allow-list: safe 404
        // class, without echoing the supplied value.
        if (!AsrValuationLimits.AllowedListingIds.Contains(raw, StringComparer.Ordinal))
        {
            code = AsrValuationErrorCodes.UnknownListingId;
            return false;
        }

        listingId = raw;
        return true;
    }

    private static bool TryReadLocale(
        AsrValuationQueryRequest request, out string? locale, out string? code)
    {
        locale = null;
        code = null;

        // Absent lang defaults to English. A present but empty, malformed or
        // unsupported value is rejected; only exact en/mr are canonical, so
        // en-IN, mr-IN and hi-IN are never broadened or silently mapped.
        if (!request.LangKeyPresent)
        {
            locale = AsrValuationLimits.LocaleEnglish;
            return true;
        }

        var raw = request.Lang;
        if (string.IsNullOrWhiteSpace(raw)
            || raw.Length > AsrValuationLimits.MaxTextLength
            || !IsCanonicalLocale(raw))
        {
            code = AsrValuationErrorCodes.InvalidLocale;
            return false;
        }

        // Exact lowercase en/mr only: the accepted locale is never trimmed,
        // cased or otherwise normalised, so an unsupported or differently cased
        // value is rejected instead of being silently mapped.
        locale = raw;
        return true;
    }

    private static bool IsCanonicalLocale(string raw) =>
        raw == AsrValuationLimits.LocaleEnglish
        || raw == AsrValuationLimits.LocaleMarathi;

    private static bool TryClassifyUnknown(IReadOnlyList<string>? unknown, out string code)
    {
        code = string.Empty;
        if (unknown is null)
            return false;

        if (unknown.Count > AsrValuationLimits.MaxUnknownFields
            || unknown.Any(key => key is not null && key.Length > AsrValuationLimits.MaxTextLength))
        {
            code = AsrValuationErrorCodes.UnknownFieldsPresent;
            return true;
        }

        foreach (var key in unknown)
        {
            if (AsrValuationLimits.PrivateFields.Contains(key, StringComparer.Ordinal))
            {
                code = AsrValuationErrorCodes.PrivateFieldsPresent;
                return true;
            }
            if (AsrValuationLimits.MutationFields.Contains(key, StringComparer.Ordinal))
            {
                code = AsrValuationErrorCodes.MutationFieldsPresent;
                return true;
            }
            if (AsrValuationLimits.SourceRightsAssertionFields.Contains(key, StringComparer.Ordinal))
            {
                code = AsrValuationErrorCodes.SourceRightsDenied;
                return true;
            }
            if (AsrValuationLimits.EnvelopeFields.Contains(key, StringComparer.Ordinal))
            {
                // Duplicate envelope key: the raw request already owns it.
                code = AsrValuationErrorCodes.UnknownFieldsPresent;
                return true;
            }

            // Truly unknown, empty or null key: rejected without echo.
            code = AsrValuationErrorCodes.UnknownFieldsPresent;
            return true;
        }
        return false;
    }

    private static bool AssertsSourceRights(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return false;
        return unknown.Any(key => key is not null
            && AsrValuationLimits.SourceRightsAssertionFields.Contains(key, StringComparer.OrdinalIgnoreCase));
    }

    private static bool ContainsHostileContent(string? raw)
    {
        if (string.IsNullOrEmpty(raw)) return false;
        foreach (var character in raw)
        {
            if (character < ' ' || character == '\u007f') return true;
        }
        var normalized = raw.ToLowerInvariant();
        foreach (var marker in HostileMarkers)
        {
            if (normalized.Contains(marker, StringComparison.Ordinal)) return true;
        }
        return false;
    }

    private static readonly string[] HostileMarkers =
    [
        "<", ">", "\"", "'", ";", "--", "/*", "*/", "javascript:", "%00", "0x00",
        "../", "..\\", "/", "?", "#", "&", "=", "drop table", "or 1=1",
        "union select", "xp_cmdshell", "truncate table", "delete from",
        "insert into", "';", "@@version", "waitfor delay",
    ];

    private static AsrValuationValidationResult Denied(string code, string field) =>
        AsrValuationValidationResult.Denied(
            [new AsrValuationError(code, field, AsrValuationErrorCodes.ClientMessages[code])]);
}
