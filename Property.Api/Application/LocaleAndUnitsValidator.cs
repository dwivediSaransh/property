using System.Globalization;
using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values shaped like a decoded JSON/query request. Every value is
// nullable so malformed input is observed and rejected rather than silently
// coerced. KeyPresent distinguishes an absent key from a present null; the HTTP
// slice supplies that signal. UnknownFields carries keys outside the closed
// request envelope and is classified before any value analysis.
public sealed record LocaleCatalogQueryRequest(
    string? Lang, bool LangKeyPresent, IReadOnlyList<string>? UnknownFields = null);

public sealed record FormatUnitsRequest(
    string? Locale,
    decimal? Value,
    string? ValueText,
    bool ValueKeyPresent,
    string? FromUnit,
    string? ToUnit,
    string? NumeralSystem,
    IReadOnlyList<string>? UnknownFields = null);

// Pure validator: no I/O, clock, randomness, identity, HTTP, persistence,
// provider or network call. It uses only the closed codes and bounded
// client-safe copy of the accepted NET056 contract. No rejected value is
// echoed, and a missing numeric value is never treated as zero.
public static class LocaleAndUnitsValidator
{
    // Shared normalizeLocale shape from packages/platform-core/src/
    // platform-context-normalizer.ts, reproduced in .NET because no reviewed
    // shared .NET normalizer is available to this app-owned slice.
    private static readonly Regex LocaleTag = new(
        "^[A-Za-z]{2,3}(?:[-_][A-Za-z0-9]{2,8}){0,2}$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex LatinNumber = new(
        "^[0-9]+(?:\\.[0-9]+)?$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    // Defensive deny-list at the .NET boundary, not a sanitizer. Classification
    // always rejects; no marker or rejected input is carried into an envelope.
    private static readonly string[] HostileMarkers =
    [
        "<", ">", "javascript:", "onerror", "onload", "onclick", "eval(", "document.cookie",
        "${", "#{", "{{", "}}", "%3c", "%3e", "%27", "../", "..\\",
        "drop table", "or 1=1", "union select", "xp_cmdshell", "truncate table",
        "delete from", "insert into", "';", "--", "/*", "*/", "@@version", "waitfor delay",
    ];

    public static LocaleAndUnitsValidationResult ValidateCatalog(LocaleCatalogQueryRequest? request)
    {
        if (request is null) return Denied(LocaleAndUnitsErrorCodes.MalformedRequest, LocaleAndUnitsLimits.FieldRequest);

        var oversized = CheckOversized(request.UnknownFields, request.Lang);
        if (oversized is not null) return Denied(oversized, LocaleAndUnitsLimits.FieldRequest);

        var unknown = CheckUnknown(request.UnknownFields);
        if (unknown is not null) return Denied(unknown, LocaleAndUnitsLimits.FieldRequest);

        if (ContainsHostileContent(request.Lang))
            return Denied(LocaleAndUnitsErrorCodes.MalformedRequest, LocaleAndUnitsLimits.FieldLang);

        // Absent lang defaults to English (GET only). A present but empty or
        // unsupported value is strictly rejected, unlike the web resolver.
        string locale;
        if (!request.LangKeyPresent)
        {
            locale = LocaleAndUnitsLimits.LocaleEn;
        }
        else if (!TryNormalizeLocale(request.Lang, out var resolved))
        {
            return Denied(LocaleAndUnitsErrorCodes.InvalidLocale, LocaleAndUnitsLimits.FieldLang);
        }
        else
        {
            locale = resolved!;
        }

        return LocaleAndUnitsValidationResult.CatalogAccepted(LocaleCatalogQueries.For(locale));
    }

    public static LocaleAndUnitsValidationResult ValidateFormat(FormatUnitsRequest? request)
    {
        if (request is null) return Denied(LocaleAndUnitsErrorCodes.MalformedRequest, LocaleAndUnitsLimits.FieldRequest);

        var oversized = CheckOversized(request.UnknownFields, request.Locale, request.FromUnit,
            request.ToUnit, request.NumeralSystem, request.ValueText);
        if (oversized is not null) return Denied(oversized, LocaleAndUnitsLimits.FieldRequest);

        var unknown = CheckUnknown(request.UnknownFields);
        if (unknown is not null) return Denied(unknown, LocaleAndUnitsLimits.FieldRequest);

        if (ContainsHostileContent(request.Locale))
            return Denied(LocaleAndUnitsErrorCodes.MalformedRequest, LocaleAndUnitsLimits.FieldLocale);
        if (ContainsHostileContent(request.FromUnit))
            return Denied(LocaleAndUnitsErrorCodes.MalformedRequest, LocaleAndUnitsLimits.FieldFromUnit);
        if (ContainsHostileContent(request.ToUnit))
            return Denied(LocaleAndUnitsErrorCodes.MalformedRequest, LocaleAndUnitsLimits.FieldToUnit);
        if (ContainsHostileContent(request.NumeralSystem))
            return Denied(LocaleAndUnitsErrorCodes.MalformedRequest, LocaleAndUnitsLimits.FieldNumeralSystem);
        if (ContainsHostileContent(request.ValueText))
            return Denied(LocaleAndUnitsErrorCodes.MalformedRequest, LocaleAndUnitsLimits.FieldValue);

        if (!TryNormalizeLocale(request.Locale, out var locale))
            return Denied(LocaleAndUnitsErrorCodes.InvalidLocale, LocaleAndUnitsLimits.FieldLocale);

        if (!TryReadValue(request, out var value, out var valueCode))
            return Denied(valueCode!, LocaleAndUnitsLimits.FieldValue);

        if (TrimToNull(request.FromUnit) is null || TrimToNull(request.ToUnit) is null)
            return Denied(LocaleAndUnitsErrorCodes.InvalidUnitPair, LocaleAndUnitsLimits.FieldRequest);
        if (!MaharashtraLandUnits.TryParse(request.FromUnit, out var fromUnit))
            return Denied(LocaleAndUnitsErrorCodes.InvalidUnit, LocaleAndUnitsLimits.FieldFromUnit);
        if (!MaharashtraLandUnits.TryParse(request.ToUnit, out var toUnit))
            return Denied(LocaleAndUnitsErrorCodes.InvalidUnit, LocaleAndUnitsLimits.FieldToUnit);

        var numeralSystem = TrimToNull(request.NumeralSystem);
        if (numeralSystem is null)
        {
            numeralSystem = LocaleAndUnitsLimits.NumeralLatin;
        }
        else if (!LocaleAndUnitsLimits.NumeralSystems.Contains(numeralSystem, StringComparer.Ordinal))
        {
            return Denied(LocaleAndUnitsErrorCodes.MalformedRequest, LocaleAndUnitsLimits.FieldNumeralSystem);
        }

        return LocaleAndUnitsValidationResult.FormatAccepted(new FormatUnitsQuery(
            locale!, value, fromUnit, toUnit, numeralSystem, LocaleAndUnitsPreviewProvenance.Synthetic()));
    }

    // Shared BCP-47-shaped validation, then lowercase primary subtag only.
    // Unsupported primaries are rejected; no arbitrary fallback is invented.
    private static bool TryNormalizeLocale(string? raw, out string? locale)
    {
        locale = null;
        var text = TrimToNull(raw);
        if (text is null || text.Length > LocaleAndUnitsLimits.MaxTextLength || !LocaleTag.IsMatch(text))
            return false;
        var primary = text.Split('-', '_')[0].ToLowerInvariant();
        if (!LocaleAndUnitsLimits.SupportedLocales.Contains(primary, StringComparer.Ordinal))
            return false;
        locale = primary;
        return true;
    }

    private static bool TryReadValue(FormatUnitsRequest request, out decimal value, out string? code)
    {
        value = 0m;
        code = null;

        // A missing key is never coerced to zero. A present key carrying no
        // numeric content is rejected with the same bounded code.
        if (!request.ValueKeyPresent || (request.Value is null && request.ValueText is null))
        {
            code = LocaleAndUnitsErrorCodes.InvalidNumericValue;
            return false;
        }

        if (request.Value is decimal numeric)
        {
            value = numeric;
        }
        else
        {
            var text = request.ValueText!;
            var hasDevanagari = false;
            foreach (var character in text)
            {
                if (character is >= '\u0966' and <= '\u096F') hasDevanagari = true;
            }

            var parsed = 0m;
            var ok = hasDevanagari
                ? DevanagariNumerals.TryToLatin(text, out parsed)
                : LatinNumber.IsMatch(text)
                  && decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out parsed);
            if (!ok)
            {
                code = LocaleAndUnitsErrorCodes.InvalidNumericValue;
                return false;
            }
            value = parsed;
        }

        if (value < 0m)
        {
            code = LocaleAndUnitsErrorCodes.InvalidNegativeValue;
            return false;
        }
        if (value > LocaleAndUnitsLimits.MaxNumericValue)
        {
            code = LocaleAndUnitsErrorCodes.InvalidNumericValue;
            return false;
        }
        return true;
    }

    private static string? CheckOversized(IReadOnlyList<string>? unknown, params string?[] fields)
    {
        if (unknown is not null && unknown.Count > LocaleAndUnitsLimits.MaxUnknownFields)
            return LocaleAndUnitsErrorCodes.OversizedRequest;
        if (unknown is not null && unknown.Any(key => key is not null && key.Length > LocaleAndUnitsLimits.MaxTextLength))
            return LocaleAndUnitsErrorCodes.OversizedRequest;
        return fields.Any(field => field is not null && field.Length > LocaleAndUnitsLimits.MaxTextLength)
            ? LocaleAndUnitsErrorCodes.OversizedRequest
            : null;
    }

    // All unknown keys are rejected before value analysis. Private and mutation
    // keys cannot influence a projection, but share the same bounded code so no
    // rejected key is ever echoed through a distinct channel.
    private static string? CheckUnknown(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return null;
        return unknown.Any(key => !string.IsNullOrEmpty(key))
            ? LocaleAndUnitsErrorCodes.MalformedRequest
            : null;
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

    private static string? TrimToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static LocaleAndUnitsValidationResult Denied(string code, string field) =>
        LocaleAndUnitsValidationResult.Denied(
            [new LocaleAndUnitsError(code, field, LocaleAndUnitsErrorCodes.ClientMessages[code])]);
}
