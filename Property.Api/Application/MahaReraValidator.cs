using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values shaped like a decoded query request. Every value is
// nullable so malformed input is observed and rejected rather than silently
// coerced. KeyPresent distinguishes an absent key from a present null; a
// non-string registrationNumber is represented as null with KeyPresent=true.
// UnknownFields carries keys outside the closed request envelope (including
// private, mutation and source-rights assertions) and is classified before any
// value analysis.
public sealed record MahaReraQueryRequest(
    string? RegistrationNumber,
    bool RegistrationNumberKeyPresent,
    string? Lang,
    bool LangKeyPresent,
    string? Operation = null,
    IReadOnlyList<string>? UnknownFields = null);

// Pure validator: no I/O, clock, randomness, identity, HTTP, persistence,
// provider or network call. It uses only the closed codes and bounded
// client-safe copy of the accepted NET076 contract. No rejected value is
// echoed, and a hostile identifier is never normalised into a fixture.
public static class MahaReraValidator
{
    // Exact accepted shape: P521 prefix plus eight digits, twelve chars total.
    private static readonly Regex RegistrationPattern = new(
        MahaReraLimits.RegistrationPattern,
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
        "maharera.gov.in", "mahaonline.gov.in", "%00", "0x00",
    ];

    public static MahaReraValidationResult Validate(MahaReraQueryRequest? request)
    {
        if (request is null)
            return Denied(MahaReraErrorCodes.InvalidQuery, MahaReraLimits.FieldRequest);

        var oversized = CheckOversized(request);
        if (oversized is not null)
            return Denied(oversized, oversized == MahaReraErrorCodes.InvalidRegistrationNumber
                ? MahaReraLimits.FieldRegistrationNumber
                : MahaReraLimits.FieldRequest);

        // A caller asserting a licensed/certified MahaRERA feed or certified
        // project document is denied outright: no data, no echo, before any
        // other field classification.
        if (AssertsSourceRights(request.UnknownFields))
            return Denied(MahaReraErrorCodes.SourceRightsDenied, MahaReraLimits.FieldRequest);

        // Private and mutation keys are never accepted. Truly unknown query
        // keys are ignored without echo, matching the accepted contract's GET
        // rule; they never reach the projection or an error message.
        var classified = ClassifyUnknown(request.UnknownFields);
        if (classified is not null)
            return Denied(classified, MahaReraLimits.FieldRequest);

        if (!TryReadRegistrationNumber(request, out var registrationNumber, out var registrationCode))
            return Denied(registrationCode!, MahaReraLimits.FieldRegistrationNumber);

        if (!TryReadLocale(request, out var locale, out var localeCode))
            return Denied(localeCode!, MahaReraLimits.FieldLang);

        if (!TryReadOperation(request.Operation, out var operation))
            return Denied(MahaReraErrorCodes.InvalidQuery, MahaReraLimits.FieldRequest);

        var query = new MahaReraQuery(
            registrationNumber!, locale!, operation!, MahaReraProvenance.Synthetic());
        return MahaReraValidationResult.Accepted(query);
    }

    private static bool TryReadRegistrationNumber(
        MahaReraQueryRequest request, out string? registrationNumber, out string? code)
    {
        registrationNumber = null;
        code = null;

        var raw = request.RegistrationNumber;
        if (!request.RegistrationNumberKeyPresent || string.IsNullOrWhiteSpace(raw)
            || raw.Length != MahaReraLimits.RegistrationNumberLength
            || ContainsHostileContent(raw)
            || !RegistrationPattern.IsMatch(raw))
        {
            code = MahaReraErrorCodes.InvalidRegistrationNumber;
            return false;
        }

        // Well-formed but absent from the closed fixture allow-list: safe 404
        // class, without echoing the supplied value.
        if (!MahaReraLimits.AllowedFixtureIds.Contains(raw, StringComparer.Ordinal))
        {
            code = MahaReraErrorCodes.UnknownRegistrationNumber;
            return false;
        }

        registrationNumber = raw;
        return true;
    }

    private static bool TryReadLocale(
        MahaReraQueryRequest request, out string? locale, out string? code)
    {
        locale = null;
        code = null;

        // Absent lang defaults to English on GET. A present but empty,
        // malformed or unsupported value is strictly rejected. Mobile preview
        // also supports hi-IN, but this API deliberately does not.
        if (!request.LangKeyPresent)
        {
            locale = MahaReraLimits.LocaleEnglish;
            return true;
        }

        var raw = request.Lang;
        if (string.IsNullOrWhiteSpace(raw)
            || raw.Length > MahaReraLimits.MaxTextLength
            || ContainsHostileContent(raw)
            || !LocaleTag.IsMatch(raw))
        {
            code = MahaReraErrorCodes.InvalidLocale;
            return false;
        }

        var primary = raw!.Split('-', '_')[0].ToLowerInvariant();
        if (!MahaReraLimits.SupportedLocales.Contains(primary, StringComparer.Ordinal))
        {
            code = MahaReraErrorCodes.InvalidLocale;
            return false;
        }

        locale = primary;
        return true;
    }

    private static bool TryReadOperation(string? operation, out string? resolved)
    {
        if (string.IsNullOrWhiteSpace(operation))
        {
            resolved = MahaReraLimits.OperationProjects;
            return true;
        }

        if (operation is MahaReraLimits.OperationProjects or MahaReraLimits.OperationPromoters)
        {
            resolved = operation;
            return true;
        }

        resolved = null;
        return false;
    }

    private static string? CheckOversized(MahaReraQueryRequest request)
    {
        if (request.RegistrationNumber is not null
            && request.RegistrationNumber.Length != MahaReraLimits.RegistrationNumberLength)
            return MahaReraErrorCodes.InvalidRegistrationNumber;
        if (request.Lang is not null && request.Lang.Length > MahaReraLimits.MaxTextLength)
            return MahaReraErrorCodes.InvalidPayloadSize;
        var unknown = request.UnknownFields;
        if (unknown is not null && unknown.Count > MahaReraLimits.MaxUnknownFields)
            return MahaReraErrorCodes.InvalidPayloadSize;
        if (unknown is not null
            && unknown.Any(key => key is not null && key.Length > MahaReraLimits.MaxTextLength))
            return MahaReraErrorCodes.InvalidPayloadSize;
        return null;
    }

    private static bool AssertsSourceRights(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return false;
        return unknown.Any(key => key is not null
            && MahaReraLimits.SourceRightsAssertionFields.Contains(key, StringComparer.OrdinalIgnoreCase));
    }

    private static string? ClassifyUnknown(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return null;
        foreach (var key in unknown)
        {
            if (string.IsNullOrEmpty(key)) continue;
            if (MahaReraLimits.PrivateFields.Contains(key, StringComparer.Ordinal))
                return MahaReraErrorCodes.PrivateFieldsPresent;
            if (MahaReraLimits.MutationFields.Contains(key, StringComparer.Ordinal))
                return MahaReraErrorCodes.MutationFieldsPresent;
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

    private static MahaReraValidationResult Denied(string code, string field) =>
        MahaReraValidationResult.Denied(
            [new MahaReraError(code, field, MahaReraErrorCodes.ClientMessages[code])]);
}
