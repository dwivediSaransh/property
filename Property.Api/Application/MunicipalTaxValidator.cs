using System.Globalization;
using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values shaped like a decoded query request. Every value is
// nullable so malformed input is observed and rejected rather than silently
// coerced. KeyPresent distinguishes an absent key from a present null; a
// non-string PTIN is represented as null with KeyPresent=true. UnknownFields
// carries keys outside the closed request envelope (including private,
// mutation and source-rights assertions) and is classified before any value
// analysis.
public sealed record MunicipalTaxQueryRequest(
    string? Ptin,
    bool PtinKeyPresent,
    string? Authority,
    bool AuthorityKeyPresent,
    string? AssessmentYear,
    bool AssessmentYearKeyPresent,
    string? Lang,
    bool LangKeyPresent,
    string? Operation = null,
    IReadOnlyList<string>? UnknownFields = null);

// Pure validator: no I/O, clock, randomness, identity, HTTP, persistence,
// provider or network call. It uses only the closed codes and bounded
// client-safe copy of the accepted NET081 contract. No rejected value is
// echoed, and a hostile identifier is never normalised into a fixture.
public static class MunicipalTaxValidator
{
    private static readonly Regex PtinPattern = new(
        MunicipalTaxLimits.PtinPattern,
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex AssessmentYearPattern = new(
        MunicipalTaxLimits.AssessmentYearPattern,
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex LocaleTag = new(
        "^[A-Za-z]{2,3}(?:[-_][A-Za-z0-9]{2,8}){0,2}$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    // Defensive deny-list at the .NET boundary, not a sanitiser. Classification
    // always rejects; no marker or rejected input is carried into an envelope.
    private static readonly string[] HostileMarkers =
    [
        "<", ">", "javascript:", "onerror", "onload", "onclick", "eval(", "document.cookie",
        "${", "#{", "{{", "}}", "%3c", "%3e", "%27", "%2f", "%5c", "../", "..\\", "..%2f",
        "drop table", "or 1=1", "union select", "xp_cmdshell", "truncate table",
        "delete from", "insert into", "';", "--", "/*", "*/", "@@version", "waitfor delay",
        "pmc.gov.in", "pcmc.gov.in", "%00", "0x00",
    ];

    // Exact locale normalization from locales.normalization in the contract.
    // hi-IN / hi / ta-IN are deliberately absent and are rejected.
    private static readonly IReadOnlyDictionary<string, string> LocaleNormalization =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["en"] = MunicipalTaxLimits.LocaleEnglish,
            ["en-IN"] = MunicipalTaxLimits.LocaleEnglish,
            ["en_IN"] = MunicipalTaxLimits.LocaleEnglish,
            ["mr"] = MunicipalTaxLimits.LocaleMarathi,
            ["mr-IN"] = MunicipalTaxLimits.LocaleMarathi,
            ["mr_IN"] = MunicipalTaxLimits.LocaleMarathi,
        };

    public static MunicipalTaxValidationResult Validate(MunicipalTaxQueryRequest? request)
    {
        if (request is null)
            return Denied(MunicipalTaxErrorCodes.InvalidQuery, MunicipalTaxLimits.FieldRequest);

        var oversized = CheckOversized(request);
        if (oversized is { } sizeFailure)
            return Denied(sizeFailure.Code, sizeFailure.Field);

        // A caller asserting a certified municipal record or source-approved
        // feed is denied outright: no data, no echo, before other classification.
        if (AssertsSourceRights(request.UnknownFields))
            return Denied(MunicipalTaxErrorCodes.SourceRightsDenied, MunicipalTaxLimits.FieldRequest);

        // Private keys are never accepted. Mutation assertions are rejected as
        // outside the envelope. Truly unknown keys are ignored without echo,
        // matching the accepted contract's GET rule.
        var classified = ClassifyUnknown(request.UnknownFields);
        if (classified is not null)
            return Denied(classified, MunicipalTaxLimits.FieldRequest);

        if (!TryReadPtin(request, out var ptin, out var ptinCode))
            return Denied(ptinCode!, MunicipalTaxLimits.FieldPtin);

        if (!TryReadAuthority(request, out var authority, out var authorityCode))
            return Denied(authorityCode!, MunicipalTaxLimits.FieldAuthority);

        if (!TryReadAssessmentYear(request, out var year, out var yearCode))
            return Denied(yearCode!, MunicipalTaxLimits.FieldAssessmentYear);

        if (!TryReadLocale(request, out var locale, out var localeCode))
            return Denied(localeCode!, MunicipalTaxLimits.FieldLang);

        if (!TryReadOperation(request.Operation, out var operation))
            return Denied(MunicipalTaxErrorCodes.InvalidQuery, MunicipalTaxLimits.FieldRequest);

        var query = new MunicipalTaxQuery(
            ptin!, authority!.Value, year!, locale!, operation!, MunicipalTaxProvenance.Synthetic());
        return MunicipalTaxValidationResult.Accepted(query);
    }

    private static bool TryReadPtin(
        MunicipalTaxQueryRequest request, out string? ptin, out string? code)
    {
        ptin = null;
        code = null;

        var raw = request.Ptin;
        if (!request.PtinKeyPresent || string.IsNullOrWhiteSpace(raw)
            || raw.Length != MunicipalTaxLimits.PtinLength
            || ContainsHostileContent(raw)
            || !PtinPattern.IsMatch(raw))
        {
            code = MunicipalTaxErrorCodes.InvalidPtin;
            return false;
        }

        // Well-formed but absent from the closed fixture allow-list: safe 404
        // class, without echoing the supplied value.
        if (!MunicipalTaxLimits.AllowedFixtureIds.Contains(raw, StringComparer.Ordinal))
        {
            code = MunicipalTaxErrorCodes.UnknownPtin;
            return false;
        }

        ptin = raw;
        return true;
    }

    private static bool TryReadAuthority(
        MunicipalTaxQueryRequest request, out MunicipalAuthority? authority, out string? code)
    {
        authority = null;
        code = null;

        // Closed case-sensitive enum; no normalisation and no hostile content.
        var raw = request.Authority;
        if (!request.AuthorityKeyPresent || string.IsNullOrWhiteSpace(raw)
            || raw.Length > MunicipalTaxLimits.MaxTextLength || ContainsHostileContent(raw))
        {
            code = MunicipalTaxErrorCodes.UnsupportedAuthority;
            return false;
        }

        authority = raw switch
        {
            MunicipalTaxLimits.AuthorityPmc => MunicipalAuthority.Pmc,
            MunicipalTaxLimits.AuthorityPcmc => MunicipalAuthority.Pcmc,
            _ => null,
        };
        if (authority is null)
        {
            code = MunicipalTaxErrorCodes.UnsupportedAuthority;
            return false;
        }

        return true;
    }

    private static bool TryReadAssessmentYear(
        MunicipalTaxQueryRequest request, out string? year, out string? code)
    {
        year = null;
        code = null;

        var raw = request.AssessmentYear;
        if (!request.AssessmentYearKeyPresent || string.IsNullOrWhiteSpace(raw)
            || raw.Length > MunicipalTaxLimits.MaxTextLength
            || ContainsHostileContent(raw)
            || !IsValidAssessmentYear(raw))
        {
            code = MunicipalTaxErrorCodes.InvalidAssessmentYear;
            return false;
        }

        year = raw;
        return true;
    }

    // The accepted contract's allowedRange [2020-21, 2026-27] is a closed set
    // of consecutive fiscal years, not a free ordinal string interval: the
    // suffix must be the start year + 1 and the start must be within range.
    private static bool IsValidAssessmentYear(string raw)
    {
        if (!AssessmentYearPattern.IsMatch(raw) || raw.Length != 7) return false;
        var minStart = int.Parse(MunicipalTaxLimits.AssessmentYearMin.AsSpan(0, 4),
            NumberStyles.None, CultureInfo.InvariantCulture);
        var maxStart = int.Parse(MunicipalTaxLimits.AssessmentYearMax.AsSpan(0, 4),
            NumberStyles.None, CultureInfo.InvariantCulture);
        return int.TryParse(raw.AsSpan(0, 4), NumberStyles.None, CultureInfo.InvariantCulture, out var start)
            && int.TryParse(raw.AsSpan(5, 2), NumberStyles.None, CultureInfo.InvariantCulture, out var suffix)
            && start >= minStart && start <= maxStart && suffix == (start + 1) % 100;
    }

    private static bool TryReadLocale(
        MunicipalTaxQueryRequest request, out string? locale, out string? code)
    {
        locale = null;
        code = null;

        // Absent lang defaults to English on GET. A present but empty,
        // malformed or unsupported value is strictly rejected. Mobile preview
        // may also support hi-IN, but this API deliberately does not.
        if (!request.LangKeyPresent)
        {
            locale = MunicipalTaxLimits.LocaleEnglish;
            return true;
        }

        var raw = request.Lang;
        if (string.IsNullOrWhiteSpace(raw)
            || raw.Length > MunicipalTaxLimits.MaxTextLength
            || ContainsHostileContent(raw)
            || !LocaleTag.IsMatch(raw)
            || !LocaleNormalization.TryGetValue(raw, out locale))
        {
            locale = null;
            code = MunicipalTaxErrorCodes.InvalidLocale;
            return false;
        }

        return true;
    }

    private static bool TryReadOperation(string? operation, out string? resolved)
    {
        if (string.IsNullOrWhiteSpace(operation))
        {
            resolved = MunicipalTaxLimits.OperationAssessment;
            return true;
        }

        if (operation is MunicipalTaxLimits.OperationAssessment or MunicipalTaxLimits.OperationDues)
        {
            resolved = operation;
            return true;
        }

        resolved = null;
        return false;
    }

    private static (string Code, string Field)? CheckOversized(MunicipalTaxQueryRequest request)
    {
        if (request.Ptin is not null && request.Ptin.Length != MunicipalTaxLimits.PtinLength)
            return (MunicipalTaxErrorCodes.InvalidPtin, MunicipalTaxLimits.FieldPtin);
        if (request.Authority is not null && request.Authority.Length > MunicipalTaxLimits.MaxTextLength)
            return (MunicipalTaxErrorCodes.InvalidPayloadSize, MunicipalTaxLimits.FieldAuthority);
        if (request.AssessmentYear is not null && request.AssessmentYear.Length > MunicipalTaxLimits.MaxTextLength)
            return (MunicipalTaxErrorCodes.InvalidPayloadSize, MunicipalTaxLimits.FieldAssessmentYear);
        if (request.Lang is not null && request.Lang.Length > MunicipalTaxLimits.MaxTextLength)
            return (MunicipalTaxErrorCodes.InvalidPayloadSize, MunicipalTaxLimits.FieldLang);
        var unknown = request.UnknownFields;
        if (unknown is not null && unknown.Count > MunicipalTaxLimits.MaxUnknownFields)
            return (MunicipalTaxErrorCodes.InvalidPayloadSize, MunicipalTaxLimits.FieldRequest);
        if (unknown is not null
            && unknown.Any(key => key is not null && key.Length > MunicipalTaxLimits.MaxTextLength))
            return (MunicipalTaxErrorCodes.InvalidPayloadSize, MunicipalTaxLimits.FieldRequest);
        return null;
    }

    private static bool AssertsSourceRights(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return false;
        return unknown.Any(key => key is not null
            && MunicipalTaxLimits.SourceRightsAssertionFields.Contains(key, StringComparer.OrdinalIgnoreCase));
    }

    private static string? ClassifyUnknown(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return null;
        foreach (var key in unknown)
        {
            if (string.IsNullOrEmpty(key)) continue;
            if (MunicipalTaxLimits.PrivateFields.Contains(key, StringComparer.Ordinal))
                return MunicipalTaxErrorCodes.PrivateFieldsPresent;
            if (MunicipalTaxLimits.MutationAssertionFields.Contains(key, StringComparer.Ordinal))
                return MunicipalTaxErrorCodes.InvalidQuery;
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

    private static MunicipalTaxValidationResult Denied(string code, string field) =>
        MunicipalTaxValidationResult.Denied(
            [new MunicipalTaxError(code, field, MunicipalTaxErrorCodes.ClientMessages[code])]);
}
