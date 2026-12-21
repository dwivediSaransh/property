using System.Globalization;
using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate through the accepted NET057 pure
// validator, resolve the locale through the app-owned read port, compose the
// bounded catalog/format projection with exact rational arithmetic and re-anchor
// provenance to the fixture actually consulted. No I/O beyond the port, no
// identity, HTTP, provider, persistence or client cutover lives here.
public sealed class LocaleAndUnitsPreviewService
{
    public const string OutcomeCatalog = "CATALOG";
    public const string OutcomeFormatted = "FORMATTED";
    public const string OutcomeRejected = "REJECTED";

    private readonly ILocaleAndUnitsPreviewRead reader;

    public LocaleAndUnitsPreviewService(ILocaleAndUnitsPreviewRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public async ValueTask<LocaleCatalogResult> GetCatalogAsync(
        LocaleCatalogQueryRequest? request, CancellationToken cancellationToken = default)
    {
        var validation = LocaleAndUnitsValidator.ValidateCatalog(request);
        if (!validation.Valid)
            return LocaleCatalogResult.Failure(validation.Errors);

        var query = validation.CatalogQuery!;
        cancellationToken.ThrowIfCancellationRequested();

        // The validator admits only 'en'/'mr'; the port is the authoritative
        // existence check. A reader gap is a bounded invalid-locale outcome with
        // no catalog, no fallback and no echo of the requested value.
        var fixture = await reader.GetAsync(query.Locale, cancellationToken);
        if (fixture is null)
            return LocaleCatalogResult.Failure(
                [UnsupportedLocaleError(LocaleAndUnitsLimits.FieldLang)]);

        // Closed key set: project exactly the English canonical keys. A missing
        // draft-Marathi key resolves to English with an explicit fallback flag;
        // an unknown fixture key is ignored, never rendered or echoed.
        var english = LocaleCatalogDictionaries.EnglishCanonical;
        var messages = new Dictionary<string, string>(StringComparer.Ordinal);
        var usedEnglishFallback = false;
        foreach (var pair in english)
        {
            if (fixture.Messages.TryGetValue(pair.Key, out var translated)
                && !string.IsNullOrEmpty(translated))
            {
                messages[pair.Key] = translated;
            }
            else
            {
                messages[pair.Key] = pair.Value;
                usedEnglishFallback = true;
            }
        }

        return LocaleCatalogResult.Success(
            query.Locale,
            query.ResolvedLocale,
            usedEnglishFallback,
            fixture.ReviewStatus,
            messages,
            fixture.PendingHumanGates,
            fixture.SourceFixtureId,
            fixture.Provenance);
    }

    public async ValueTask<LocaleFormatResult> FormatAsync(
        FormatUnitsRequest? request, CancellationToken cancellationToken = default)
    {
        var validation = LocaleAndUnitsValidator.ValidateFormat(request);
        if (!validation.Valid)
            return LocaleFormatResult.Failure(validation.Errors);

        var query = validation.FormatQuery!;
        cancellationToken.ThrowIfCancellationRequested();

        var fixture = await reader.GetAsync(query.Locale, cancellationToken);
        if (fixture is null)
            return LocaleFormatResult.Failure(
                [UnsupportedLocaleError(LocaleAndUnitsLimits.FieldLocale)]);

        // Exact rational conversion: Guntha/SqFt/Acre stay integral, Hectare is
        // the SI-derived rational. No IEEE-754 double, truncation or false zero.
        var quantity = MaharashtraLandUnits.Convert(query.Value, query.FromUnit, query.ToUnit);
        var result = quantity.ToDecimal(6);
        var digits = quantity.IsInteger
            ? (quantity.Numerator / quantity.Denominator).ToString(CultureInfo.InvariantCulture)
            : result.ToString("0.######", CultureInfo.InvariantCulture);

        var rendered = query.NumeralSystem == LocaleAndUnitsLimits.NumeralDevanagari
            ? DevanagariNumerals.ToDevanagari(digits)
            : digits;
        var toUnit = UnitName(query.ToUnit);
        var label = fixture.UnitLabels.TryGetValue(toUnit, out var fixtureLabel)
            ? fixtureLabel
            : MaharashtraLandUnits.Label(query.ToUnit, query.Locale);

        return LocaleFormatResult.Success(
            query.Locale,
            query.Value,
            UnitName(query.FromUnit),
            toUnit,
            result,
            quantity.IsInteger,
            quantity.Numerator.ToString(CultureInfo.InvariantCulture),
            quantity.Denominator.ToString(CultureInfo.InvariantCulture),
            rendered + " " + label,
            fixture.SourceFixtureId,
            fixture.Provenance);
    }

    private static string UnitName(LandUnit unit) => unit switch
    {
        LandUnit.Guntha => LocaleAndUnitsLimits.Guntha,
        LandUnit.SqFt => LocaleAndUnitsLimits.SqFt,
        LandUnit.Acre => LocaleAndUnitsLimits.Acre,
        LandUnit.Hectare => LocaleAndUnitsLimits.Hectare,
        _ => throw new ArgumentOutOfRangeException(nameof(unit)),
    };

    private static LocaleAndUnitsError UnsupportedLocaleError(string field) =>
        new(LocaleAndUnitsErrorCodes.InvalidLocale, field,
            LocaleAndUnitsErrorCodes.ClientMessages[LocaleAndUnitsErrorCodes.InvalidLocale]);
}

// Stateless, loopback-only boundary disclosure. NET-059 owns the HTTP route;
// this slice owns only the application projection and its synthetic adapter.
public sealed record LocaleAndUnitsBoundary(
    bool Stateless, bool Persisted, bool RuntimeEndpointInThisSlice,
    bool ProviderCall, bool PiiLogged, bool ExternalNetworkCall)
{
    public static LocaleAndUnitsBoundary Synthetic() => new(true, false, false, false, false, false);
}

// Either a bounded projection with full synthetic provenance or client-safe
// errors only. A failure carries no catalog, no display and no fixture id.
public sealed record LocaleCatalogResult(
    string? Locale,
    string? ResolvedLocale,
    bool UsedEnglishFallback,
    string? ReviewStatus,
    IReadOnlyDictionary<string, string> Messages,
    IReadOnlyList<string> PendingHumanGates,
    string? SourceFixtureId,
    LocaleAndUnitsPreviewProvenance? Provenance,
    string Outcome,
    IReadOnlyList<LocaleAndUnitsError> Errors,
    LocaleAndUnitsBoundary Boundary)
{
    public bool Valid => Errors.Count == 0;
    public LocaleAndUnitsError? Error => Errors.Count == 0 ? null : Errors[0];

    public static LocaleCatalogResult Success(
        string locale, string resolvedLocale, bool usedEnglishFallback, string reviewStatus,
        IReadOnlyDictionary<string, string> messages, IReadOnlyList<string> pendingHumanGates,
        string sourceFixtureId, LocaleAndUnitsPreviewProvenance provenance) =>
        new(locale, resolvedLocale, usedEnglishFallback, reviewStatus, messages, pendingHumanGates,
            sourceFixtureId, provenance, LocaleAndUnitsPreviewService.OutcomeCatalog,
            Array.Empty<LocaleAndUnitsError>(), LocaleAndUnitsBoundary.Synthetic());

    public static LocaleCatalogResult Failure(IReadOnlyList<LocaleAndUnitsError> errors) =>
        new(null, null, false, null, NoMessagesForCatalog(),
            Array.Empty<string>(), null, null, LocaleAndUnitsPreviewService.OutcomeRejected,
            errors, LocaleAndUnitsBoundary.Synthetic());

    private static IReadOnlyDictionary<string, string> NoMessagesForCatalog() =>
        new Dictionary<string, string>(StringComparer.Ordinal);
}

public sealed record LocaleFormatResult(
    string? Locale,
    decimal NormalizedValue,
    string? FromUnit,
    string? ToUnit,
    decimal Result,
    bool IsExactInteger,
    string Numerator,
    string Denominator,
    string? Display,
    string? SourceFixtureId,
    LocaleAndUnitsPreviewProvenance? Provenance,
    string Outcome,
    IReadOnlyList<LocaleAndUnitsError> Errors,
    LocaleAndUnitsBoundary Boundary)
{
    public bool Valid => Errors.Count == 0;
    public LocaleAndUnitsError? Error => Errors.Count == 0 ? null : Errors[0];

    public static LocaleFormatResult Success(
        string locale, decimal normalizedValue, string fromUnit, string toUnit, decimal result,
        bool isExactInteger, string numerator, string denominator, string display,
        string sourceFixtureId, LocaleAndUnitsPreviewProvenance provenance) =>
        new(locale, normalizedValue, fromUnit, toUnit, result, isExactInteger, numerator, denominator,
            display, sourceFixtureId, provenance, LocaleAndUnitsPreviewService.OutcomeFormatted,
            Array.Empty<LocaleAndUnitsError>(), LocaleAndUnitsBoundary.Synthetic());

    public static LocaleFormatResult Failure(IReadOnlyList<LocaleAndUnitsError> errors) =>
        new(null, 0m, null, null, 0m, false, "0", "1", null, null, null,
            LocaleAndUnitsPreviewService.OutcomeRejected, errors, LocaleAndUnitsBoundary.Synthetic());
}
