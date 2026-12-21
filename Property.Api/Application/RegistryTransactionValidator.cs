using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values shaped like a decoded query request. Every value is
// nullable so malformed input is observed and rejected rather than silently
// coerced. KeyPresent distinguishes an absent key from a present null; the
// HTTP slice supplies that signal. UnknownFields carries keys outside the
// closed request envelope and is classified before any value analysis.
public sealed record RegistryTransactionQueryRequest(
    string? ListingId,
    bool ListingIdKeyPresent,
    string? Lang,
    bool LangKeyPresent,
    string? Operation = null,
    IReadOnlyList<string>? UnknownFields = null);

// Pure validator: no I/O, clock, randomness, identity, HTTP, persistence,
// provider or network call. It uses only the closed codes and bounded
// client-safe copy of the accepted NET061 contract. No rejected value is
// echoed, and a hostile identifier is never normalised into a fixture.
public static class RegistryTransactionValidator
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
    ];

    public static RegistryTransactionValidationResult Validate(RegistryTransactionQueryRequest? request)
    {
        if (request is null)
            return Denied(RegistryTransactionErrorCodes.InvalidQuery, RegistryTransactionLimits.FieldRequest);

        var oversized = CheckOversized(request);
        if (oversized is not null)
            return Denied(oversized, oversized == RegistryTransactionErrorCodes.InvalidListingId
                ? RegistryTransactionLimits.FieldListingId
                : RegistryTransactionLimits.FieldRequest);

        // Private and mutation keys are never accepted. Truly unknown query
        // keys are ignored without echo, matching the accepted contract's
        // GET rule; they never reach the projection or an error message.
        var classified = ClassifyUnknown(request.UnknownFields);
        if (classified is not null)
            return Denied(classified, RegistryTransactionLimits.FieldRequest);

        if (!TryReadListingId(request, out var listingId, out var listingCode))
            return Denied(listingCode!, RegistryTransactionLimits.FieldListingId);

        if (!TryReadLocale(request, out var locale, out var localeCode))
            return Denied(localeCode!, RegistryTransactionLimits.FieldLang);

        var operation = string.IsNullOrWhiteSpace(request.Operation)
            ? RegistryTransactionLimits.OperationTransactions
            : request.Operation!;
        var query = new RegistryTransactionQuery(
            listingId!, locale!, operation, RegistryTransactionProvenance.Synthetic());
        return RegistryTransactionValidationResult.Accepted(query);
    }

    private static bool TryReadListingId(
        RegistryTransactionQueryRequest request, out string? listingId, out string? code)
    {
        listingId = null;
        code = null;

        var raw = request.ListingId;
        if (!request.ListingIdKeyPresent || string.IsNullOrWhiteSpace(raw)
            || raw.Length > RegistryTransactionLimits.MaxListingIdLength
            || ContainsHostileContent(raw)
            || !ListingIdPattern.IsMatch(raw))
        {
            code = RegistryTransactionErrorCodes.InvalidListingId;
            return false;
        }

        // Well-formed but absent from the closed fixture allow-list: safe 404
        // class, without echoing the supplied value.
        if (!RegistryTransactionLimits.AllowedFixtureIds.Contains(raw, StringComparer.Ordinal))
        {
            code = RegistryTransactionErrorCodes.UnknownListingId;
            return false;
        }

        listingId = raw;
        return true;
    }

    private static bool TryReadLocale(
        RegistryTransactionQueryRequest request, out string? locale, out string? code)
    {
        locale = null;
        code = null;

        // Absent lang defaults to English on GET. A present but empty,
        // malformed or unsupported value is strictly rejected, unlike the web
        // resolver, which defaults. hi-IN is deliberately not accepted.
        if (!request.LangKeyPresent)
        {
            locale = RegistryTransactionLimits.LocaleEnglish;
            return true;
        }

        var raw = request.Lang;
        if (string.IsNullOrWhiteSpace(raw)
            || ContainsHostileContent(raw)
            || !LocaleTag.IsMatch(raw))
        {
            code = RegistryTransactionErrorCodes.InvalidLocale;
            return false;
        }

        var primary = raw!.Split('-', '_')[0].ToLowerInvariant();
        if (!RegistryTransactionLimits.SupportedLocales.Contains(primary, StringComparer.Ordinal))
        {
            code = RegistryTransactionErrorCodes.InvalidLocale;
            return false;
        }

        locale = primary;
        return true;
    }

    private static string? CheckOversized(RegistryTransactionQueryRequest request)
    {
        if (request.ListingId is not null && request.ListingId.Length > RegistryTransactionLimits.MaxListingIdLength)
            return RegistryTransactionErrorCodes.InvalidListingId;
        if (request.Lang is not null && request.Lang.Length > RegistryTransactionLimits.MaxTextLength)
            return RegistryTransactionErrorCodes.InvalidPayloadSize;
        var unknown = request.UnknownFields;
        if (unknown is not null && unknown.Count > RegistryTransactionLimits.MaxUnknownFields)
            return RegistryTransactionErrorCodes.InvalidPayloadSize;
        if (unknown is not null && unknown.Any(key => key is not null && key.Length > RegistryTransactionLimits.MaxTextLength))
            return RegistryTransactionErrorCodes.InvalidPayloadSize;
        return null;
    }

    private static string? ClassifyUnknown(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return null;
        foreach (var key in unknown)
        {
            if (string.IsNullOrEmpty(key)) continue;
            if (RegistryTransactionLimits.PrivateFields.Contains(key, StringComparer.Ordinal))
                return RegistryTransactionErrorCodes.PrivateFieldsPresent;
            if (RegistryTransactionLimits.MutationFields.Contains(key, StringComparer.Ordinal))
                return RegistryTransactionErrorCodes.MutationFieldsPresent;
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

    private static RegistryTransactionValidationResult Denied(string code, string field) =>
        RegistryTransactionValidationResult.Denied(
            [new RegistryTransactionError(code, field, RegistryTransactionErrorCodes.ClientMessages[code])]);
}
