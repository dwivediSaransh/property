using System.Text.Json.Serialization;
using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: resolve the locale with the accepted NET-032
// validator, validate the path id with the same pure validator, read through the
// app-owned port and compose the accepted wire shape. No I/O, identity, provider,
// persistence or transport concern lives here.
public sealed class LocalityGuidanceService
{
    public const string MoneyUnit = "INTEGER_RUPEES";
    public const string VocabularyWeb = "web";

    private static readonly string[] EvidenceLimitations =
    [
        "Synthetic fixture data; not a verified title, registry or ownership record.",
        "Missing or unavailable money is null, never zero.",
    ];

    private readonly ILocalityGuidanceRead reader;

    public LocalityGuidanceService(ILocalityGuidanceRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public async ValueTask<LocalityListResponse> ListAsync(string? lang, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var locale = IntentAndGuidanceValidator.ResolveLocale(lang);
        var rows = await reader.ListAsync(cancellationToken);
        return new LocalityListResponse(
            IntentPreviewProvenance.Synthetic(rows.Select(row => row.Id).ToArray()),
            IntentAndGuidanceLimits.Currency,
            LocalityGuidanceUnits.Synthetic(),
            locale,
            VocabularyWeb,
            rows.Select(ToSummary).ToArray());
    }

    public async ValueTask<LocalityDetailResult> GetAsync(
        string? id, string? lang, CancellationToken cancellationToken = default)
    {
        // Well-formed but unapproved ids are UNKNOWN_LOCALITY_ID; malformed or
        // hostile ids are INVALID_LOCALITY_ID. Both are bounded client-safe codes.
        var validation = IntentAndGuidanceValidator.ValidateLocalityId(id);
        if (!validation.IsValid)
            return LocalityDetailResult.Failure(validation.Error!);

        cancellationToken.ThrowIfCancellationRequested();
        var row = await reader.GetAsync(validation.Value!, cancellationToken);

        // Defensive only: the validator admits exactly the two approved ids. A
        // missing projection is a bounded unknown-id outcome, never a fallback.
        if (row is null)
            return LocalityDetailResult.Failure(new IntentAndGuidanceError(
                IntentAndGuidanceErrorCodes.UnknownLocalityId,
                "Locality identifier is not available in this preview."));

        return LocalityDetailResult.Success(new LocalityDetailResponse(
            IntentPreviewProvenance.Synthetic(row.Id),
            IntentAndGuidanceLimits.Currency,
            LocalityGuidanceUnits.Synthetic(),
            IntentAndGuidanceValidator.ResolveLocale(lang),
            new LocalityDetail(
                row.Id,
                row.Label,
                IntentAndGuidanceLimits.CoverageUnavailable,
                MarketGuidance.FromSampleN(row.SampleN),
                row.AskingPriceState,
                row.RegisteredConsiderationState,
                row.AsrGuidanceState,
                EvidenceLimitations)));
    }

    private static LocalitySummary ToSummary(LocalityGuidanceRow row) =>
        new(row.Id, row.Label, IntentAndGuidanceLimits.CoverageUnavailable,
            MarketGuidance.FromSampleN(row.SampleN));
}

// Either the accepted detail projection or one client-safe error. The host
// serializes the projection at the top level on success and {error} on failure.
public sealed record LocalityDetailResult(
    LocalityDetailResponse? Response, IntentAndGuidanceError? Error)
{
    public static LocalityDetailResult Success(LocalityDetailResponse response) => new(response, null);
    public static LocalityDetailResult Failure(IntentAndGuidanceError error) => new(null, error);
}

public sealed record LocalityGuidanceUnits(
    [property: JsonPropertyName("money")] string Money,
    [property: JsonPropertyName("sampleN")] string SampleN)
{
    public static LocalityGuidanceUnits Synthetic() =>
        new(LocalityGuidanceService.MoneyUnit, IntentAndGuidanceLimits.SampleNUnit);
}

public sealed record LocalitySummary(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("label")] string Label,
    [property: JsonPropertyName("coverage")] string Coverage,
    [property: JsonPropertyName("marketGuidance")] MarketGuidance MarketGuidance);

public sealed record LocalityDetail(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("label")] string Label,
    [property: JsonPropertyName("coverage")] string Coverage,
    [property: JsonPropertyName("marketGuidance")] MarketGuidance MarketGuidance,
    [property: JsonPropertyName("askingPriceState")] string AskingPriceState,
    [property: JsonPropertyName("registeredConsiderationState")] string RegisteredConsiderationState,
    [property: JsonPropertyName("asrGuidanceState")] string AsrGuidanceState,
    [property: JsonPropertyName("evidenceLimitations")] string[] EvidenceLimitations);

public sealed record LocalityListResponse(
    [property: JsonPropertyName("provenance")] IntentPreviewProvenance Provenance,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("units")] LocalityGuidanceUnits Units,
    [property: JsonPropertyName("localeResolution")] LocaleResolution LocaleResolution,
    [property: JsonPropertyName("vocabulary")] string Vocabulary,
    [property: JsonPropertyName("items")] IReadOnlyList<LocalitySummary> Items);

public sealed record LocalityDetailResponse(
    [property: JsonPropertyName("provenance")] IntentPreviewProvenance Provenance,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("units")] LocalityGuidanceUnits Units,
    [property: JsonPropertyName("localeResolution")] LocaleResolution LocaleResolution,
    [property: JsonPropertyName("locality")] LocalityDetail Locality);
