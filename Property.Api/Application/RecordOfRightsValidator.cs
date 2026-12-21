using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values shaped like a decoded query request. Every value is
// nullable so malformed input is observed and rejected rather than silently
// coerced. KeyPresent distinguishes an absent key from a present null; the
// HTTP slice supplies that signal. IncludeHistoryIsStringLiteral lets the
// pure validator reject a JSON string where only a boolean literal is legal.
// UnknownFields carries keys outside the closed request envelope and is
// classified before any value analysis.
public sealed record RecordOfRightsQueryRequest(
    string? ListingId,
    bool ListingIdKeyPresent,
    string? Lang,
    bool LangKeyPresent,
    string? IncludeHistory = null,
    bool IncludeHistoryKeyPresent = false,
    bool IncludeHistoryIsStringLiteral = false,
    string? Operation = null,
    IReadOnlyList<string>? UnknownFields = null);

// Pure validator: no I/O, clock, randomness, identity, HTTP, persistence,
// provider or network call. It uses only the closed codes and bounded
// client-safe copy of the accepted NET066 contract. No rejected value is
// echoed, and a hostile identifier is never normalised into a fixture.
public static class RecordOfRightsValidator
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
        "${", "#{", "{{", "}}", "%3c", "%3e", "%27", "%2f", "%5c", "../", "..\\",
        "..%2f", "..%5c", "drop table", "or 1=1", "union select", "xp_cmdshell",
        "truncate table", "delete from", "insert into", "';", "\"", "--", "/*", "*/",
        "@@version", "waitfor delay"
    ];

    public static RecordOfRightsValidationResult Validate(RecordOfRightsQueryRequest? request)
    {
        if (request is null)
            return Denied(RecordOfRightsErrorCodes.InvalidQuery, RecordOfRightsLimits.FieldRequest);

        var oversized = CheckOversized(request, out var oversizedField);
        if (oversized is not null)
            return Denied(oversized, oversizedField!);

        var classified = ClassifyUnknown(request.UnknownFields);
        if (classified is not null)
            return Denied(classified, RecordOfRightsLimits.FieldRequest);

        if (!TryReadListingId(request, out var listingId, out var listingCode))
            return Denied(listingCode!, RecordOfRightsLimits.FieldListingId);

        if (!TryReadLocale(request, out var locale, out var localeCode))
            return Denied(localeCode!, RecordOfRightsLimits.FieldLang);

        if (!TryReadIncludeHistory(request, out var includeHistory, out var historyCode))
            return Denied(historyCode!, RecordOfRightsLimits.FieldIncludeHistory);

        if (!TryReadOperation(request, out var operation, out var operationCode))
            return Denied(operationCode!, RecordOfRightsLimits.FieldOperation);

        var query = new RorQuery(
            listingId!, locale!, operation!, includeHistory, RecordOfRightsProvenance.Synthetic());
        return RecordOfRightsValidationResult.Accepted(query);
    }

    private static bool TryReadListingId(
        RecordOfRightsQueryRequest request, out string? listingId, out string? code)
    {
        listingId = null;
        code = null;

        var raw = request.ListingId;
        if (!request.ListingIdKeyPresent || string.IsNullOrWhiteSpace(raw)
            || raw.Length > RecordOfRightsLimits.MaxListingIdLength
            || ContainsHostileContent(raw)
            || !ListingIdPattern.IsMatch(raw))
        {
            code = RecordOfRightsErrorCodes.InvalidListingId;
            return false;
        }

        // Well-formed but absent from the closed fixture allow-list: safe 404
        // class, without echoing the supplied value.
        if (!RecordOfRightsLimits.AllowedFixtureIds.Contains(raw, StringComparer.Ordinal))
        {
            code = RecordOfRightsErrorCodes.UnknownListingId;
            return false;
        }

        listingId = raw;
        return true;
    }

    private static bool TryReadLocale(
        RecordOfRightsQueryRequest request, out string? locale, out string? code)
    {
        locale = null;
        code = null;

        // Absent lang defaults to English on GET. A present but empty,
        // malformed or unsupported value is strictly rejected. hi-IN is
        // deliberately not accepted by this API, unlike the mobile preview.
        if (!request.LangKeyPresent)
        {
            locale = RecordOfRightsLimits.LocaleEnglish;
            return true;
        }

        var raw = request.Lang;
        if (string.IsNullOrWhiteSpace(raw)
            || raw.Length > RecordOfRightsLimits.MaxTextLength
            || ContainsHostileContent(raw)
            || !LocaleTag.IsMatch(raw))
        {
            code = RecordOfRightsErrorCodes.InvalidLocale;
            return false;
        }

        var primary = raw!.Split('-', '_')[0].ToLowerInvariant();
        if (!RecordOfRightsLimits.SupportedLocales.Contains(primary, StringComparer.Ordinal))
        {
            code = RecordOfRightsErrorCodes.InvalidLocale;
            return false;
        }

        locale = primary;
        return true;
    }

    private static bool TryReadIncludeHistory(
        RecordOfRightsQueryRequest request, out bool includeHistory, out string? code)
    {
        includeHistory = false;
        code = null;

        if (!request.IncludeHistoryKeyPresent)
            return true;

        // A JSON boolean literal is represented by the exact lowercase text.
        // A string literal is rejected rather than coerced, per NET066.
        if (request.IncludeHistoryIsStringLiteral)
        {
            code = RecordOfRightsErrorCodes.InvalidQuery;
            return false;
        }

        var raw = request.IncludeHistory;
        if (string.Equals(raw, "true", StringComparison.Ordinal))
        {
            includeHistory = true;
            return true;
        }
        if (string.Equals(raw, "false", StringComparison.Ordinal))
            return true;

        code = RecordOfRightsErrorCodes.InvalidQuery;
        return false;
    }

    private static bool TryReadOperation(
        RecordOfRightsQueryRequest request, out string? operation, out string? code)
    {
        code = null;
        if (string.IsNullOrWhiteSpace(request.Operation))
        {
            operation = RecordOfRightsLimits.OperationExtract;
            return true;
        }

        var raw = request.Operation!;
        if (RecordOfRightsLimits.Operations.Contains(raw, StringComparer.Ordinal))
        {
            operation = raw;
            return true;
        }

        operation = null;
        code = RecordOfRightsErrorCodes.InvalidQuery;
        return false;
    }

    private static string? CheckOversized(
        RecordOfRightsQueryRequest request, out string? field)
    {
        field = null;
        if (request.ListingId is not null && request.ListingId.Length > RecordOfRightsLimits.MaxListingIdLength)
        {
            field = RecordOfRightsLimits.FieldListingId;
            return RecordOfRightsErrorCodes.InvalidListingId;
        }
        if (request.Lang is not null && request.Lang.Length > RecordOfRightsLimits.MaxTextLength)
        {
            field = RecordOfRightsLimits.FieldLang;
            return RecordOfRightsErrorCodes.InvalidPayloadSize;
        }
        if (request.IncludeHistory is not null && request.IncludeHistory.Length > RecordOfRightsLimits.MaxTextLength)
        {
            field = RecordOfRightsLimits.FieldIncludeHistory;
            return RecordOfRightsErrorCodes.InvalidPayloadSize;
        }
        var unknown = request.UnknownFields;
        if (unknown is not null && unknown.Count > RecordOfRightsLimits.MaxUnknownFields)
        {
            field = RecordOfRightsLimits.FieldRequest;
            return RecordOfRightsErrorCodes.InvalidPayloadSize;
        }
        if (unknown is not null && unknown.Any(key => key is not null && key.Length > RecordOfRightsLimits.MaxTextLength))
        {
            field = RecordOfRightsLimits.FieldRequest;
            return RecordOfRightsErrorCodes.InvalidPayloadSize;
        }
        return null;
    }

    private static string? ClassifyUnknown(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return null;
        foreach (var key in unknown)
        {
            if (string.IsNullOrEmpty(key)) continue;
            if (RecordOfRightsLimits.PrivateFields.Contains(key, StringComparer.Ordinal))
                return RecordOfRightsErrorCodes.PrivateFieldsPresent;
            if (RecordOfRightsLimits.MutationFields.Contains(key, StringComparer.Ordinal))
                return RecordOfRightsErrorCodes.MutationFieldsPresent;
            // NET066 explicitly lists UNKNOWN_FIELDS_PRESENT, so a key outside
            // the closed envelope is rejected rather than silently ignored.
            return RecordOfRightsErrorCodes.UnknownFieldsPresent;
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

    private static RecordOfRightsValidationResult Denied(string code, string field) =>
        RecordOfRightsValidationResult.Denied(
            [new RecordOfRightsError(code, field, RecordOfRightsErrorCodes.ClientMessages[code])]);
}
