using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values shaped like a decoded query request. Every value is
// nullable so malformed input is observed and rejected rather than silently
// coerced. KeyPresent distinguishes an absent key from a present null; a
// non-string query value is represented as null with KeyPresent=true. Duplicate
// flags carry repeated query keys. UnknownFields carries keys outside the
// closed request envelope and is classified before any value analysis.
public sealed record CersaiQueryRequest(
    string? AssetId,
    bool AssetIdKeyPresent,
    string? SurveyNumber,
    bool SurveyNumberKeyPresent,
    string? Lang,
    bool LangKeyPresent,
    string? Operation = null,
    IReadOnlyList<string>? UnknownFields = null,
    bool AssetIdDuplicate = false,
    bool SurveyNumberDuplicate = false,
    bool LangDuplicate = false);

// Pure validator: no I/O, clock, randomness, identity, HTTP, persistence,
// provider or network call. It uses only the closed codes and bounded
// client-safe copy of the accepted NET086 contract. No rejected value is
// echoed, and a hostile identifier is never normalised into a fixture.
public static class CersaiValidator
{
    private static readonly Regex AssetIdPattern = new(
        CersaiLimits.AssetIdPattern, RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex SurveyPattern = new(
        CersaiLimits.SurveyPattern, RegexOptions.CultureInvariant | RegexOptions.Compiled);

    // Exact accepted BCP-47 normalizations. Uppercase "EN" is deliberately NOT
    // broadened: the accepted contract rejects it as INVALID_LOCALE.
    private static readonly IReadOnlyDictionary<string, string> LocaleNormalization =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["en-IN"] = CersaiLimits.LocaleEnglish,
            ["en_IN"] = CersaiLimits.LocaleEnglish,
            ["mr-IN"] = CersaiLimits.LocaleMarathi,
            ["mr_IN"] = CersaiLimits.LocaleMarathi,
            ["en"] = CersaiLimits.LocaleEnglish,
            ["mr"] = CersaiLimits.LocaleMarathi,
        };

    // Defensive deny-list at the .NET boundary, not a sanitizer. Classification
    // always rejects; no marker or rejected input is carried into an envelope.
    private static readonly string[] HostileMarkers =
    [
        "<", ">", "javascript:", "onerror", "onload", "onclick", "eval(", "document.cookie",
        "${", "#{", "{{", "}}", "%3c", "%3e", "%27", "%2f", "%5c", "../", "..\\", "..%2f",
        "drop table", "or 1=1", "union select", "xp_cmdshell", "truncate table",
        "delete from", "insert into", "';", "--", "/*", "*/", "@@version", "waitfor delay",
        "cersai.gov.in", "mahaonline.gov.in", "%00", "0x00",
    ];

    public static CersaiValidationResult Validate(CersaiQueryRequest? request)
    {
        if (request is null)
            return Denied(CersaiErrorCodes.InvalidQuery, CersaiLimits.FieldRequest);

        var operation = ResolveOperation(request.Operation);
        if (operation is null)
            return Denied(CersaiErrorCodes.InvalidQuery, CersaiLimits.FieldRequest);

        // A repeated query key is never silently last-wins: reject before any
        // value classification, with no echo of the supplied values.
        if (request.AssetIdDuplicate || request.SurveyNumberDuplicate || request.LangDuplicate)
            return Denied(CersaiErrorCodes.InvalidQuery, CersaiLimits.FieldRequest);

        var oversized = CheckOversized(request);
        if (oversized is not null)
            return Denied(oversized.Value.Code, oversized.Value.Field);

        // A caller asserting a live CERSAI feed, certified charge register or
        // bank source right is denied outright: no data, no echo, before any
        // other field classification.
        if (AssertsSourceRights(request.UnknownFields))
            return Denied(CersaiErrorCodes.SourceRightsDenied, CersaiLimits.FieldRequest);

        var classified = ClassifyUnknown(request.UnknownFields);
        if (classified is not null)
            return Denied(classified, CersaiLimits.FieldRequest);

        if (!TryReadAssetId(request, out var assetId, out var assetCode))
            return Denied(assetCode!, CersaiLimits.FieldAssetId);

        if (!TryReadSurvey(request, operation!, out var surveyNumber, out var surveyCode))
            return Denied(surveyCode!, CersaiLimits.FieldSurveyNumber);

        if (!TryReadLocale(request, out var locale, out var localeCode))
            return Denied(localeCode!, CersaiLimits.FieldLang);

        var query = new CersaiQuery(
            assetId!, surveyNumber, locale!, operation!, CersaiProvenance.Synthetic());
        return CersaiValidationResult.Accepted(query);
    }

    private static string? ResolveOperation(string? operation) =>
        string.IsNullOrWhiteSpace(operation)
            ? CersaiLimits.OperationSecurityInterest
            : operation is CersaiLimits.OperationSecurityInterest or CersaiLimits.OperationCharges
                ? operation
                : null;

    private static bool TryReadAssetId(
        CersaiQueryRequest request, out string? assetId, out string? code)
    {
        assetId = null;
        code = null;

        var raw = request.AssetId;
        if (!request.AssetIdKeyPresent
            || string.IsNullOrWhiteSpace(raw)
            || raw.Length != CersaiLimits.AssetIdLength
            || ContainsHostileContent(raw)
            || !AssetIdPattern.IsMatch(raw))
        {
            code = CersaiErrorCodes.InvalidAssetId;
            return false;
        }

        // Well-formed but absent from the closed fixture allow-list: safe 404
        // class, without echoing the supplied value.
        if (!CersaiLimits.AllowedFixtureIds.Contains(raw, StringComparer.Ordinal))
        {
            code = CersaiErrorCodes.UnknownAssetId;
            return false;
        }

        assetId = raw;
        return true;
    }

    private static bool TryReadSurvey(
        CersaiQueryRequest request, string operation, out string? surveyNumber, out string? code)
    {
        surveyNumber = null;
        code = null;

        // The security-interest operation has no survey-number parameter; a
        // present one is a field outside that operation's closed envelope.
        if (operation == CersaiLimits.OperationSecurityInterest)
        {
            if (request.SurveyNumberKeyPresent)
            {
                code = CersaiErrorCodes.UnknownFieldsPresent;
                return false;
            }
            return true;
        }

        // Survey number is optional on the charge-register operation.
        if (!request.SurveyNumberKeyPresent)
            return true;

        var raw = request.SurveyNumber;
        if (string.IsNullOrWhiteSpace(raw)
            || raw.Length > CersaiLimits.SurveyMaxLength
            || ContainsHostileContent(raw)
            || !SurveyPattern.IsMatch(raw))
        {
            code = CersaiErrorCodes.InvalidSurveyNumber;
            return false;
        }

        if (!CersaiLimits.AllowedSurveyValues.Contains(raw, StringComparer.Ordinal))
        {
            code = CersaiErrorCodes.UnknownSurveyNumber;
            return false;
        }

        surveyNumber = raw;
        return true;
    }

    private static bool TryReadLocale(
        CersaiQueryRequest request, out string? locale, out string? code)
    {
        locale = null;
        code = null;

        if (!request.LangKeyPresent)
        {
            locale = CersaiLimits.LocaleEnglish;
            return true;
        }

        var raw = request.Lang;
        if (string.IsNullOrWhiteSpace(raw)
            || raw.Length > CersaiLimits.MaxTextLength
            || ContainsHostileContent(raw)
            || !LocaleNormalization.TryGetValue(raw, out var normalized))
        {
            code = CersaiErrorCodes.InvalidLocale;
            return false;
        }

        locale = normalized;
        return true;
    }

    private static (string Code, string Field)? CheckOversized(CersaiQueryRequest request)
    {
        if (request.AssetId is not null && request.AssetId.Length > CersaiLimits.MaxTextLength)
            return (CersaiErrorCodes.InvalidPayloadSize, CersaiLimits.FieldRequest);
        if (request.SurveyNumber is not null && request.SurveyNumber.Length > CersaiLimits.MaxTextLength)
            return (CersaiErrorCodes.InvalidPayloadSize, CersaiLimits.FieldRequest);
        if (request.Lang is not null && request.Lang.Length > CersaiLimits.MaxTextLength)
            return (CersaiErrorCodes.InvalidPayloadSize, CersaiLimits.FieldRequest);
        var unknown = request.UnknownFields;
        if (unknown is not null && unknown.Count > CersaiLimits.MaxUnknownFields)
            return (CersaiErrorCodes.InvalidPayloadSize, CersaiLimits.FieldRequest);
        if (unknown is not null
            && unknown.Any(key => key is not null && key.Length > CersaiLimits.MaxTextLength))
            return (CersaiErrorCodes.InvalidPayloadSize, CersaiLimits.FieldRequest);
        return null;
    }

    private static bool AssertsSourceRights(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return false;
        return unknown.Any(key => key is not null
            && CersaiLimits.SourceRightsAssertionFields.Contains(key, StringComparer.OrdinalIgnoreCase));
    }

    private static string? ClassifyUnknown(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return null;
        foreach (var key in unknown)
        {
            if (string.IsNullOrEmpty(key)) continue;
            if (CersaiLimits.PrivateFields.Contains(key, StringComparer.Ordinal))
                return CersaiErrorCodes.PrivateFieldsPresent;
            if (CersaiLimits.MutationFields.Contains(key, StringComparer.Ordinal))
                return CersaiErrorCodes.MutationFieldsPresent;
            return CersaiErrorCodes.UnknownFieldsPresent;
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

    private static CersaiValidationResult Denied(string code, string field) =>
        CersaiValidationResult.Denied(
            [new CersaiError(code, field, CersaiErrorCodes.ClientMessages[code])]);
}
