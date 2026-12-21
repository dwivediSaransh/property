using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values shaped like a decoded query request. Every value is
// nullable so malformed input is observed and rejected rather than silently
// coerced. KeyPresent distinguishes an absent key from a present null; a
// non-string listingId is represented as null with KeyPresent=true. UnknownFields
// carries keys outside the closed request envelope (including private, mutation
// and source-rights assertions) and is classified before any value analysis.
public sealed record CourtRecordQueryRequest(
    string? ListingId,
    bool ListingIdKeyPresent,
    string? Lang,
    bool LangKeyPresent,
    string? Operation = null,
    IReadOnlyList<string>? UnknownFields = null);

// Pure validator: no I/O, clock, randomness, identity, HTTP, persistence,
// provider or network call. It uses only the closed codes and bounded
// client-safe copy of the accepted NET071 contract. No rejected value is
// echoed, and a hostile identifier is never normalised into a fixture.
public static class CourtRecordValidator
{
    private static readonly Regex ListingIdPattern = new(
        "^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex LocaleTag = new(
        "^[A-Za-z]{2,3}(?:[-_][A-Za-z0-9]{2,8}){0,2}$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    // Defensive deny-list at the .NET boundary, not a sanitizer. Classification
    // always rejects; no marker or rejected input is carried into an envelope.
    private static readonly string[] HostileMarkers =
    [
        "<", ">", "javascript:", "onerror", "onload", "onclick", "eval(", "document.cookie",
        "${", "#{", "{{", "}}", "%3c", "%3e", "%27", "%2f", "%5c", "../", "..\\", "..%2f",
        "drop table", "or 1=1", "union select", "xp_cmdshell", "truncate table",
        "delete from", "insert into", "';", "--", "/*", "*/", "@@version", "waitfor delay",
        "ecourts.gov.in", "case-status.cis", "%00", "0x00",
    ];

    public static CourtRecordValidationResult Validate(CourtRecordQueryRequest? request)
    {
        if (request is null)
            return Denied(CourtRecordErrorCodes.InvalidQuery, CourtRecordLimits.FieldRequest);

        var oversized = CheckOversized(request);
        if (oversized is not null)
            return Denied(oversized, oversized == CourtRecordErrorCodes.InvalidListingId
                ? CourtRecordLimits.FieldListingId
                : CourtRecordLimits.FieldRequest);

        // A caller asserting licensed/certified government court data is denied
        // outright: no data, no echo, before any other field classification.
        if (AssertsSourceRights(request.UnknownFields))
            return Denied(CourtRecordErrorCodes.SourceRightsDenied, CourtRecordLimits.FieldRequest);

        // Private and mutation keys are never accepted. Truly unknown query
        // keys are ignored without echo, matching the accepted contract's GET
        // rule; they never reach the projection or an error message.
        var classified = ClassifyUnknown(request.UnknownFields);
        if (classified is not null)
            return Denied(classified, CourtRecordLimits.FieldRequest);

        if (!TryReadListingId(request, out var listingId, out var listingCode))
            return Denied(listingCode!, CourtRecordLimits.FieldListingId);

        if (!TryReadLocale(request, out var locale, out var localeCode))
            return Denied(localeCode!, CourtRecordLimits.FieldLang);

        if (!TryReadOperation(request.Operation, out var operation))
            return Denied(CourtRecordErrorCodes.InvalidQuery, CourtRecordLimits.FieldRequest);

        var query = new CourtRecordQuery(
            listingId!, locale!, operation!, CourtRecordProvenance.Synthetic());
        return CourtRecordValidationResult.Accepted(query);
    }

    private static bool TryReadListingId(
        CourtRecordQueryRequest request, out string? listingId, out string? code)
    {
        listingId = null;
        code = null;

        var raw = request.ListingId;
        if (!request.ListingIdKeyPresent || string.IsNullOrWhiteSpace(raw)
            || raw.Length > CourtRecordLimits.MaxListingIdLength
            || ContainsHostileContent(raw)
            || !ListingIdPattern.IsMatch(raw))
        {
            code = CourtRecordErrorCodes.InvalidListingId;
            return false;
        }

        // Well-formed but absent from the closed fixture allow-list: safe 404
        // class, without echoing the supplied value.
        if (!CourtRecordLimits.AllowedFixtureIds.Contains(raw, StringComparer.Ordinal))
        {
            code = CourtRecordErrorCodes.UnknownListingId;
            return false;
        }

        listingId = raw;
        return true;
    }

    private static bool TryReadLocale(
        CourtRecordQueryRequest request, out string? locale, out string? code)
    {
        locale = null;
        code = null;

        // Absent lang defaults to English on GET. A present but empty,
        // malformed or unsupported value is strictly rejected. Mobile preview
        // also supports hi-IN, but this API deliberately does not.
        if (!request.LangKeyPresent)
        {
            locale = CourtRecordLimits.LocaleEnglish;
            return true;
        }

        var raw = request.Lang;
        if (string.IsNullOrWhiteSpace(raw)
            || raw.Length > CourtRecordLimits.MaxTextLength
            || ContainsHostileContent(raw)
            || !LocaleTag.IsMatch(raw))
        {
            code = CourtRecordErrorCodes.InvalidLocale;
            return false;
        }

        var primary = raw!.Split('-', '_')[0].ToLowerInvariant();
        if (!CourtRecordLimits.SupportedLocales.Contains(primary, StringComparer.Ordinal))
        {
            code = CourtRecordErrorCodes.InvalidLocale;
            return false;
        }

        locale = primary;
        return true;
    }

    private static bool TryReadOperation(string? operation, out string? resolved)
    {
        if (string.IsNullOrWhiteSpace(operation))
        {
            resolved = CourtRecordLimits.OperationRecords;
            return true;
        }

        if (operation is CourtRecordLimits.OperationRecords or CourtRecordLimits.OperationTribunals)
        {
            resolved = operation;
            return true;
        }

        resolved = null;
        return false;
    }

    private static string? CheckOversized(CourtRecordQueryRequest request)
    {
        if (request.ListingId is not null && request.ListingId.Length > CourtRecordLimits.MaxListingIdLength)
            return CourtRecordErrorCodes.InvalidListingId;
        if (request.Lang is not null && request.Lang.Length > CourtRecordLimits.MaxTextLength)
            return CourtRecordErrorCodes.InvalidPayloadSize;
        var unknown = request.UnknownFields;
        if (unknown is not null && unknown.Count > CourtRecordLimits.MaxUnknownFields)
            return CourtRecordErrorCodes.InvalidPayloadSize;
        if (unknown is not null && unknown.Any(key => key is not null && key.Length > CourtRecordLimits.MaxTextLength))
            return CourtRecordErrorCodes.InvalidPayloadSize;
        return null;
    }

    private static bool AssertsSourceRights(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return false;
        return unknown.Any(key => key is not null
            && CourtRecordLimits.SourceRightsAssertionFields.Contains(key, StringComparer.OrdinalIgnoreCase));
    }

    private static string? ClassifyUnknown(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return null;
        foreach (var key in unknown)
        {
            if (string.IsNullOrEmpty(key)) continue;
            if (CourtRecordLimits.PrivateFields.Contains(key, StringComparer.Ordinal))
                return CourtRecordErrorCodes.PrivateFieldsPresent;
            if (CourtRecordLimits.MutationFields.Contains(key, StringComparer.Ordinal))
                return CourtRecordErrorCodes.MutationFieldsPresent;
        }
        return null;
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

    private static CourtRecordValidationResult Denied(string code, string field) =>
        CourtRecordValidationResult.Denied(
            [new CourtRecordError(code, field, CourtRecordErrorCodes.ClientMessages[code])]);
}
