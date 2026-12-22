using System.Globalization;
using System.Numerics;
using Property.Api.Domain;

namespace Property.Api.Application;

// Pure MHP-NET-106 comparable cohort selection over the accepted MHP-NET-102
// typed request. It reuses the reviewed MHP-NET-103 envelope and per-record
// eligibility, the MHP-NET-105 explicit-key deduplication and correction
// resolution, and the MHP-NET-104 exact-rational area normalization. A key is
// selected only when it is a counted live sale document, rate-eligible under
// MHP-NET-103, and matches the request's property class, area basis, geography
// (exact SRO/district/taluka plus optional ordinal locality attribution) and
// inclusive registration-date window exactly. Each selected document is
// assigned one explicit size band for its area basis from normalized exact
// area, and the result reports per-band counted and rate-eligible key counts
// with closed count/rate states under the contract's proposed synthetic
// fixture thresholds (count n>=5, rate n>=10), plus closed exclusion reason
// counts. The result carries no document identifiers, keys or private values.
// No median, mean, percentile, statistical conclusion, title, ownership or
// property-count inference is produced. Synthetic local preview only.
public static class MarketComparableSelectionLimits
{
    public const string Contract = "property-market-comparable-selection";
    public const string ContractStory = "MHP-NET-101";
    public const string ImplementedStory = "MHP-NET-106";
    public const string Provenance = MarketSampleLimits.SyntheticProvenanceKind;

    // Proposed synthetic fixture thresholds from the accepted MHP-NET-101
    // contract. They are a product safety floor, not approved statistical
    // methodology or a real-release guarantee.
    public const int CountMinN = 5;
    public const int RateMinN = 10;
    public const string ThresholdStatus = "SYNTHETIC_FIXTURE_PROPOSAL_NOT_APPROVED_METHODOLOGY";

    // Closed geography precision labels. An SRO-level cell is never labelled or
    // reported as locality, and a locality cell never absorbs unattributed rows.
    public const string GeographyPrecisionSroDistrictTaluka = "SRO_DISTRICT_TALUKA";
    public const string GeographyPrecisionLocality = "LOCALITY";

    // Closed count/rate state vocabulary.
    public const string CountReported = "REPORTED";
    public const string CountSuppressed = "SUPPRESSED";
    public const string RateAvailable = "AVAILABLE";
    public const string RateSuppressed = "SUPPRESSED";
    public const string RateUnavailable = "UNAVAILABLE";

    // Closed reason codes for thin/no-data cohort states.
    public const string ReasonThinSample = "THIN_SAMPLE";
    public const string ReasonNoRateEligibleDocuments = "NO_RATE_ELIGIBLE_DOCUMENTS";

    public static readonly string[] GeographyPrecisions =
    [
        GeographyPrecisionSroDistrictTaluka,
        GeographyPrecisionLocality,
    ];

    public static readonly string[] CountStates = [CountReported, CountSuppressed];
    public static readonly string[] RateStates = [RateAvailable, RateSuppressed, RateUnavailable];
}

// Closed exclusion reason vocabulary. The first six are the accepted
// MHP-NET-105 dedup/correction outcomes, the next three are the MHP-NET-103
// rate-exclusion reasons, and the last five are MHP-NET-106 scope, interval
// and missing/ambiguous-field outcomes. The array order is the contract
// order; the selection never emits a code outside it.
public static class MarketComparableSelectionReasons
{
    // MHP-NET-105 inherited outcomes (a key is counted at most once).
    public const string ExcludedDocumentKind = MarketSaleDeduplication.Reasons.ExcludedDocumentKind;
    public const string ExcludedBundleUnallocatable = MarketSaleDeduplication.Reasons.ExcludedBundleUnallocatable;
    public const string ExcludedFractionalUnallocatable = MarketSaleDeduplication.Reasons.ExcludedFractionalUnallocatable;
    public const string ExcludedSupersededDocument = MarketSaleDeduplication.Reasons.ExcludedSupersededDocument;
    public const string ExcludedConflictingDuplicate = MarketSaleDeduplication.Reasons.ExcludedConflictingDuplicate;
    public const string UnavailableConflictingCorrection = MarketSaleDeduplication.Reasons.UnavailableConflictingCorrection;

    // MHP-NET-103 rate-sample exclusions (the document is still a counted sale
    // key when its area is bandable; it is excluded from the rate measure).
    public const string RateExcludedConsiderationSuppressed = MarketSampleEligibilityReasons.RateExcludedConsiderationSuppressed;
    public const string RateExcludedConsiderationUnavailable = MarketSampleEligibilityReasons.RateExcludedConsiderationUnavailable;
    public const string RateExcludedAreaUnknownOrUnsupported = MarketSampleEligibilityReasons.RateExcludedAreaUnknownOrUnsupported;

    // MHP-NET-106 scope/interval exclusions for otherwise eligible sale keys.
    public const string OutOfScopePropertyClass = "OUT_OF_SCOPE_PROPERTY_CLASS";
    public const string OutOfScopeAreaBasis = "OUT_OF_SCOPE_AREA_BASIS";
    public const string OutOfScopeGeography = "OUT_OF_SCOPE_GEOGRAPHY";
    public const string OutOfWindow = "OUT_OF_WINDOW";

    // MHP-NET-106 missing/ambiguous field or size exclusions. A zero or
    // overflow area is rate-eligible under 103 but has no measurable size band
    // under 104, so it cannot support a comparable cohort and is excluded here
    // with a closed reason rather than assigned to a boundary band.
    public const string MissingOrAmbiguousField = "EXCLUDED_MISSING_OR_AMBIGUOUS_FIELD";

    public static readonly string[] All =
    [
        ExcludedDocumentKind,
        ExcludedBundleUnallocatable,
        ExcludedFractionalUnallocatable,
        ExcludedSupersededDocument,
        ExcludedConflictingDuplicate,
        UnavailableConflictingCorrection,
        RateExcludedConsiderationSuppressed,
        RateExcludedConsiderationUnavailable,
        RateExcludedAreaUnknownOrUnsupported,
        OutOfScopePropertyClass,
        OutOfScopeAreaBasis,
        OutOfScopeGeography,
        OutOfWindow,
        MissingOrAmbiguousField,
    ];
}

// One explicit size-band definition for one area basis. Bounds are exact
// decimals in the basis standard unit; the first band's lower bound is zero
// exclusive (zero is not a measurable size) and the final band's upper bound
// is unbounded inclusive of everything above its lower bound.
public sealed record SizeBandDefinition(
    string Code,
    decimal? LowerBound,
    bool LowerInclusive,
    decimal? UpperBound,
    bool UpperInclusive,
    string BoundsText);

// Explicit per-basis size bands. Flat bases are banded in SqFt; every LAND_
// basis keeps its own dimension (SqFt, SqM, Acre, Hectare or Guntha) so a flat
// value is never compared with a plot area and a land band never mixes a
// dimension. Bands are contiguous and non-overlapping with deterministic
// lower-inclusive/upper-exclusive membership except the final unbounded band.
public static class MarketSizeBandPolicy
{
    public const string Policy = "EXPLICIT_PER_BASIS_BOUNDS_SMALL_MEDIUM_LARGE_EXTRA_LARGE";

    public static IReadOnlyList<SizeBandDefinition> FlatBands() =>
    [
        new("SMALL", 0m, false, 500m, true, ">0 and <=500 SqFt"),
        new("MEDIUM", 500m, false, 1200m, true, ">500 and <=1200 SqFt"),
        new("LARGE", 1200m, false, 2500m, true, ">1200 and <=2500 SqFt"),
        new("EXTRA_LARGE", 2500m, false, null, false, ">2500 SqFt (no upper bound)"),
    ];

    public static IReadOnlyList<SizeBandDefinition> LandSqFtBands() =>
    [
        new("SMALL", 0m, false, 1000m, true, ">0 and <=1000 SqFt"),
        new("MEDIUM", 1000m, false, 5000m, true, ">1000 and <=5000 SqFt"),
        new("LARGE", 5000m, false, 20000m, true, ">5000 and <=20000 SqFt"),
        new("EXTRA_LARGE", 20000m, false, null, false, ">20000 SqFt (no upper bound)"),
    ];

    public static IReadOnlyList<SizeBandDefinition> LandSqmBands() =>
    [
        new("SMALL", 0m, false, 100m, true, ">0 and <=100 SqM"),
        new("MEDIUM", 100m, false, 500m, true, ">100 and <=500 SqM"),
        new("LARGE", 500m, false, 2000m, true, ">500 and <=2000 SqM"),
        new("EXTRA_LARGE", 2000m, false, null, false, ">2000 SqM (no upper bound)"),
    ];

    public static IReadOnlyList<SizeBandDefinition> LandAcreBands() =>
    [
        new("SMALL", 0m, false, 1m, true, ">0 and <=1 Acre"),
        new("MEDIUM", 1m, false, 5m, true, ">1 and <=5 Acres"),
        new("LARGE", 5m, false, 20m, true, ">5 and <=20 Acres"),
        new("EXTRA_LARGE", 20m, false, null, false, ">20 Acres (no upper bound)"),
    ];

    public static IReadOnlyList<SizeBandDefinition> LandHectareBands() =>
    [
        new("SMALL", 0m, false, 0.1m, true, ">0 and <=0.1 Hectare"),
        new("MEDIUM", 0.1m, false, 1m, true, ">0.1 and <=1 Hectare"),
        new("LARGE", 1m, false, 10m, true, ">1 and <=10 Hectare"),
        new("EXTRA_LARGE", 10m, false, null, false, ">10 Hectare (no upper bound)"),
    ];

    public static IReadOnlyList<SizeBandDefinition> LandGunthaBands() =>
    [
        new("SMALL", 0m, false, 20m, true, ">0 and <=20 Guntha"),
        new("MEDIUM", 20m, false, 100m, true, ">20 and <=100 Guntha"),
        new("LARGE", 100m, false, 1000m, true, ">100 and <=1000 Guntha"),
        new("EXTRA_LARGE", 1000m, false, null, false, ">1000 Guntha (no upper bound)"),
    ];

    private static readonly Dictionary<string, Func<IReadOnlyList<SizeBandDefinition>>> ByBasis = new(StringComparer.Ordinal)
    {
        [MarketSampleLimits.AreaBasisCarpetSqft] = FlatBands,
        [MarketSampleLimits.AreaBasisBuiltupSqft] = FlatBands,
        [MarketSampleLimits.AreaBasisSuperbuiltupSqft] = FlatBands,
        [MarketSampleLimits.AreaBasisLandSqft] = LandSqFtBands,
        [MarketSampleLimits.AreaBasisLandSqm] = LandSqmBands,
        [MarketSampleLimits.AreaBasisLandAcre] = LandAcreBands,
        [MarketSampleLimits.AreaBasisLandHectare] = LandHectareBands,
        [MarketSampleLimits.AreaBasisLandGuntha] = LandGunthaBands,
    };

    public static IReadOnlyList<SizeBandDefinition> For(string? basis) =>
        basis is not null && ByBasis.TryGetValue(basis, out var bands)
            ? bands()
            : Array.Empty<SizeBandDefinition>();

    // Resolves the single band containing the exact normalized area. The
    // comparison uses the exact rational numerator/denominator, never the
    // rounded display value, so a boundary document lands in exactly one band
    // and a value just below a bound is not rounded into it.
    public static SizeBandDefinition? Resolve(string? basis, MarketAreaNormalizedArea normalized)
    {
        var bands = For(basis);
        if (bands.Count == 0)
            return null;

        foreach (var band in bands)
        {
            if (Contains(band, normalized.ExactNumerator, normalized.ExactDenominator))
                return band;
        }

        return null;
    }

    private static bool Contains(SizeBandDefinition band, BigInteger numerator, BigInteger denominator)
    {
        if (denominator.Sign <= 0)
            return false;

        var lower = band.LowerBound;
        if (lower is not null)
        {
            var (lowerNumerator, lowerDenominator) = ToRational(lower.Value);
            var left = numerator * lowerDenominator;
            var right = lowerNumerator * denominator;
            if (band.LowerInclusive ? left < right : left <= right)
                return false;
        }

        if (band.UpperBound is { } upper)
        {
            var (upperNumerator, upperDenominator) = ToRational(upper);
            var left = numerator * upperDenominator;
            var right = upperNumerator * denominator;
            if (band.UpperInclusive ? left > right : left >= right)
                return false;
        }

        return true;
    }

    private static (BigInteger Numerator, BigInteger Denominator) ToRational(decimal value)
    {
        var bits = decimal.GetBits(value);
        var unscaled = ((BigInteger)(uint)bits[2] << 64) | ((BigInteger)(uint)bits[1] << 32) | (uint)bits[0];
        if ((bits[3] & unchecked((int)0x80000000)) != 0)
            unscaled = -unscaled;
        var scale = (bits[3] >> 16) & 0x7F;
        return (unscaled, BigInteger.Pow(10, scale));
    }
}

public sealed record MarketComparableReasonCount(string Reason, int Count);

public sealed record MarketComparableCohort(
    string SizeBand,
    string StandardUnit,
    string BoundsText,
    int CountedDocumentKeyCount,
    int RateEligibleDocumentKeyCount,
    string CountState,
    string? CountReason,
    string RateState,
    string? RateReason,
    int CountThreshold,
    int RateThreshold);

public sealed record MarketComparableScopeEcho(
    string PropertyClass,
    string AreaBasis,
    string SroCode,
    string District,
    string Taluka,
    string? Locality,
    string GeographyPrecision,
    DateOnly WindowFrom,
    DateOnly WindowTo,
    DateOnly AsOf,
    string Locale);

public sealed record MarketComparablePolicy(
    string SizeBandPolicy,
    string GeographyPolicy,
    string IntervalPolicy,
    string ExclusionPrecedence,
    string CountThresholdPolicy,
    string RateThresholdPolicy,
    int CountMinN,
    int RateMinN,
    bool NoStatisticalConclusion,
    bool NoTitleInference,
    bool NoPropertyCountInference,
    bool NoFuzzyLinking,
    bool NoPrivateIdentifiers);

public sealed record MarketComparableProvenance(
    string Kind,
    bool NotLive,
    bool NoSourceRightsClaim,
    bool NoTitleOrClearanceClaim,
    bool NoStatisticalOrLegalSignoff,
    bool NoRealInputs,
    string Statement);

public sealed record MarketComparableSelectionResult(
    bool RequestAccepted,
    string? Reason,
    MarketComparableScopeEcho? Scope,
    int TotalDocumentKeyCount,
    int CountedDocumentKeyCount,
    int RateEligibleDocumentKeyCount,
    int InScopeCountedDocumentKeyCount,
    int InScopeRateEligibleDocumentKeyCount,
    IReadOnlyList<MarketComparableCohort> Cohorts,
    IReadOnlyList<MarketComparableReasonCount> ExcludedReasonCounts,
    IReadOnlyList<MarketComparableReasonCount> InScopeExcludedReasonCounts,
    MarketComparablePolicy Policy,
    MarketComparableProvenance Provenance)
{
    public bool IsRejected => !RequestAccepted;

    public int CohortCountedDocumentKeyCount => Cohorts.Sum(cohort => cohort.CountedDocumentKeyCount);

    public int CohortRateEligibleDocumentKeyCount => Cohorts.Sum(cohort => cohort.RateEligibleDocumentKeyCount);
}

// Pure MHP-NET-106 selection entry point. See the file header for the
// composition, precedence, determinism and non-inference contract.
public static class MarketComparableSelection
{
    public const string Contract = MarketComparableSelectionLimits.Contract;
    public const string ContractStory = MarketComparableSelectionLimits.ContractStory;
    public const string ImplementedStory = MarketComparableSelectionLimits.ImplementedStory;
    public const string Provenance = MarketComparableSelectionLimits.Provenance;

    public const string SizeBandPolicy = MarketSizeBandPolicy.Policy;
    public const string GeographyPolicy =
        "EXACT_SRO_DISTRICT_TALUKA_MATCH_WITH_OPTIONAL_ORDINAL_LOCALITY_ATTRIBUTION_SRO_LEVEL_CELLS_ARE_LABELLED_SRO_DISTRICT_TALUKA_AND_NEVER_LOCALITY";
    public const string IntervalPolicy =
        "INCLUSIVE_REGISTRATION_DATE_WINDOW_FROM_TO_WITH_ASOF_VALIDATED_BY_MHP-NET-102";
    public const string ExclusionPrecedence =
        "MHP-NET-105_GROUP_STATUS_THEN_SCOPE_CLASS_BASIS_GEOGRAPHY_INTERVAL_THEN_MHP-NET-103_RATE_REASON_THEN_SIZE_BAND_MISSING_OR_AMBIGUOUS";
    public const string CountThresholdPolicy =
        "PROPOSED_SYNTHETIC_FIXTURE_MIN_COUNT_N_5_NOT_APPROVED_METHODOLOGY";
    public const string RateThresholdPolicy =
        "PROPOSED_SYNTHETIC_FIXTURE_MIN_RATE_N_10_NOT_APPROVED_METHODOLOGY";

    public const bool NoStatisticalConclusion = true;
    public const bool NoTitleInference = true;
    public const bool NoPropertyCountInference = true;
    public const bool NoFuzzyLinking = true;
    public const bool NoPrivateIdentifiers = true;

    private static readonly MarketComparablePolicy Policy = new(
        SizeBandPolicy,
        GeographyPolicy,
        IntervalPolicy,
        ExclusionPrecedence,
        CountThresholdPolicy,
        RateThresholdPolicy,
        MarketComparableSelectionLimits.CountMinN,
        MarketComparableSelectionLimits.RateMinN,
        NoStatisticalConclusion,
        NoTitleInference,
        NoPropertyCountInference,
        NoFuzzyLinking,
        NoPrivateIdentifiers);

    private static readonly MarketComparableProvenance ProvenanceDocument = new(
        "SYNTHETIC_LOCAL_COMPARABLE_COHORT_SELECTION_PREVIEW",
        true,
        true,
        true,
        true,
        true,
        "Pure local synthetic comparable cohort selection only. Not production, statistical, legal, title or clearance advice; no real records, PII, source rights, deployment, market recommendation or data release is asserted.");

    public static MarketComparableSelectionResult Select(MarketSampleRequest? request)
    {
        if (request is null)
            return Rejected(MarketSampleErrorCodes.InvalidQuery);

        // MHP-NET-103 owns the accepted envelope and per-record contract
        // eligibility. A missing/ambiguous source fixture or any other envelope
        // violation rejects the whole request with no partial cohort.
        var baseline = MarketSampleEligibility.Classify(request);
        if (baseline.IsRejected)
            return Rejected(baseline.Reason ?? MarketSampleErrorCodes.InvalidQuery);

        // MHP-NET-105 owns explicit-key deduplication and correction
        // resolution. Its rejection is exactly 103's rejection by contract.
        var dedup = MarketSaleDeduplication.Dedupe(request);
        if (dedup.IsRejected)
            return Rejected(dedup.Reason ?? MarketSampleErrorCodes.InvalidQuery);

        var scope = request.Scope;
        var window = request.Window;
        var precision = scope.Geography.Locality is null
            ? MarketComparableSelectionLimits.GeographyPrecisionSroDistrictTaluka
            : MarketComparableSelectionLimits.GeographyPrecisionLocality;

        var accumulators = new Dictionary<string, CohortAccumulator>(StringComparer.Ordinal);
        var excluded = new Dictionary<string, int>(StringComparer.Ordinal);
        var inScopeExcluded = new Dictionary<string, int>(StringComparer.Ordinal);

        var inScopeCounted = 0;
        var inScopeRateEligible = 0;

        foreach (var group in dedup.Groups)
        {
            var canonicalIndex = group.RecordIndexes[0];
            var document = request.Documents[canonicalIndex];

            // Non-counted keys are MHP-NET-105 outcomes and never enter a
            // cohort; duplicates inside a counted key are absorbed by 105.
            if (!group.CountsAsSaleDocument)
            {
                Add(excluded, group.ExclusionReason ?? MarketComparableSelectionReasons.ExcludedDocumentKind);
                continue;
            }

            var scopeReason = FirstScopeReason(document, scope, window);
            if (scopeReason is not null)
            {
                Add(excluded, scopeReason);
                continue;
            }

            // The key matches the requested class, basis, geography and
            // inclusive interval, so it is in scope for both measures.
            inScopeCounted++;

            if (!group.RateEligible)
            {
                // MHP-NET-103 owns the rate reason. A cohort is comparable, so
                // a key without a disclosed positive INR consideration or a
                // usable area is excluded from every cohort and reported with
                // its closed rate reason; it is never silently counted as a
                // comparable or folded into a size band.
                var rateReason = baseline.Documents[canonicalIndex].ExclusionReason
                    ?? MarketComparableSelectionReasons.RateExcludedAreaUnknownOrUnsupported;

                Add(excluded, rateReason);
                Add(inScopeExcluded, rateReason);
                continue;
            }

            // Contract rate-eligible. It also needs a measurable size band:
            // 104 rejects zero and overflow areas that 103 accepts as usable.
            if (!TryBand(document, out var rateBand, out var rateStandardUnit, out var rateBoundsText))
            {
                Add(excluded, MarketComparableSelectionReasons.MissingOrAmbiguousField);
                Add(inScopeExcluded, MarketComparableSelectionReasons.MissingOrAmbiguousField);
                continue;
            }

            Accumulate(accumulators, rateBand, rateStandardUnit, rateBoundsText);
            inScopeRateEligible++;
        }

        var cohorts = new List<MarketComparableCohort>();
        foreach (var band in MarketSizeBandPolicy.For(scope.AreaBasis))
        {
            if (!accumulators.TryGetValue(band.Code, out var accumulator))
                continue;

            cohorts.Add(new MarketComparableCohort(
                SizeBand: band.Code,
                StandardUnit: accumulator.StandardUnit,
                BoundsText: accumulator.BoundsText,
                CountedDocumentKeyCount: accumulator.Counted,
                RateEligibleDocumentKeyCount: accumulator.RateEligible,
                CountState: accumulator.Counted >= MarketComparableSelectionLimits.CountMinN
                    ? MarketComparableSelectionLimits.CountReported
                    : MarketComparableSelectionLimits.CountSuppressed,
                CountReason: accumulator.Counted >= MarketComparableSelectionLimits.CountMinN
                    ? null
                    : MarketComparableSelectionLimits.ReasonThinSample,
                RateState: accumulator.RateEligible >= MarketComparableSelectionLimits.RateMinN
                    ? MarketComparableSelectionLimits.RateAvailable
                    : accumulator.RateEligible > 0
                        ? MarketComparableSelectionLimits.RateSuppressed
                        : MarketComparableSelectionLimits.RateUnavailable,
                RateReason: accumulator.RateEligible >= MarketComparableSelectionLimits.RateMinN
                    ? null
                    : accumulator.RateEligible > 0
                        ? MarketComparableSelectionLimits.ReasonThinSample
                        : MarketComparableSelectionLimits.ReasonNoRateEligibleDocuments,
                CountThreshold: MarketComparableSelectionLimits.CountMinN,
                RateThreshold: MarketComparableSelectionLimits.RateMinN));
        }

        var scopeEcho = new MarketComparableScopeEcho(
            PropertyClass: scope.PropertyClass,
            AreaBasis: scope.AreaBasis,
            SroCode: scope.Geography.SroCode,
            District: scope.Geography.District,
            Taluka: scope.Geography.Taluka,
            Locality: scope.Geography.Locality,
            GeographyPrecision: precision,
            WindowFrom: window.From,
            WindowTo: window.To,
            AsOf: request.AsOf,
            Locale: request.Locale);

        return new MarketComparableSelectionResult(
            RequestAccepted: true,
            Reason: null,
            Scope: scopeEcho,
            TotalDocumentKeyCount: dedup.DistinctDocumentKeyCount,
            CountedDocumentKeyCount: dedup.CountedDocumentKeyCount,
            RateEligibleDocumentKeyCount: dedup.RateEligibleDocumentKeyCount,
            InScopeCountedDocumentKeyCount: inScopeCounted,
            InScopeRateEligibleDocumentKeyCount: inScopeRateEligible,
            Cohorts: cohorts,
            ExcludedReasonCounts: OrderedCounts(excluded),
            InScopeExcludedReasonCounts: OrderedCounts(inScopeExcluded),
            Policy: Policy,
            Provenance: ProvenanceDocument);
    }

    private static bool TryBand(
        MarketSampleDocument document,
        out SizeBandDefinition band,
        out string standardUnit,
        out string boundsText)
    {
        band = null!;
        standardUnit = string.Empty;
        boundsText = string.Empty;

        var normalized = MarketAreaNormalizer.Normalize(
            new MarketAreaNormalizationInput(document.Area.Value, document.Area.Unit, document.Area.Basis));

        if (!normalized.IsValid || normalized.Normalized is null)
            return false;

        var resolved = MarketSizeBandPolicy.Resolve(document.Area.Basis, normalized.Normalized);
        if (resolved is null)
            return false;

        band = resolved;
        standardUnit = normalized.Normalized.StandardUnit;
        boundsText = resolved.BoundsText;
        return true;
    }

    private static void Accumulate(
        Dictionary<string, CohortAccumulator> accumulators,
        SizeBandDefinition band,
        string standardUnit,
        string boundsText)
    {
        if (!accumulators.TryGetValue(band.Code, out var accumulator))
        {
            accumulator = new CohortAccumulator(band, standardUnit, boundsText);
            accumulators.Add(band.Code, accumulator);
        }

        // A cohort is comparable, so every accumulated key is both counted and
        // rate-eligible; the two counts move together by construction.
        accumulator.Counted++;
        accumulator.RateEligible++;
    }

    private static string? FirstScopeReason(
        MarketSampleDocument document,
        MarketSampleScope scope,
        MarketSampleWindow window)
    {
        if (!string.Equals(document.PropertyClass, scope.PropertyClass, StringComparison.Ordinal))
            return MarketComparableSelectionReasons.OutOfScopePropertyClass;

        if (!string.Equals(document.Area.Basis, scope.AreaBasis, StringComparison.Ordinal))
            return MarketComparableSelectionReasons.OutOfScopeAreaBasis;

        if (!GeographyMatches(document.Geography, scope.Geography))
            return MarketComparableSelectionReasons.OutOfScopeGeography;

        if (document.RegistrationDate < window.From || document.RegistrationDate > window.To)
            return MarketComparableSelectionReasons.OutOfWindow;

        return null;
    }

    private static bool GeographyMatches(MarketSampleGeography document, MarketSampleGeography scope)
    {
        if (!string.Equals(document.SroCode, scope.SroCode, StringComparison.Ordinal))
            return false;

        if (!string.Equals(document.District, scope.District, StringComparison.Ordinal))
            return false;

        if (!string.Equals(document.Taluka, scope.Taluka, StringComparison.Ordinal))
            return false;

        // A null request locality is an SRO-level cell: every locality inside
        // the exact SRO/district/taluka is aggregated, but the cell is labelled
        // SRO_DISTRICT_TALUKA and never as locality. A non-null request locality
        // requires exact ordinal attribution; an unattributed document cannot
        // be silently folded into that locality.
        return scope.Locality is null
            || string.Equals(document.Locality, scope.Locality, StringComparison.Ordinal);
    }

    private static void Add(Dictionary<string, int> counts, string reason) =>
        counts[reason] = counts.GetValueOrDefault(reason) + 1;

    private static List<MarketComparableReasonCount> OrderedCounts(Dictionary<string, int> counts) =>
        MarketComparableSelectionReasons.All
            .Where(reason => counts.TryGetValue(reason, out var count) && count > 0)
            .Select(reason => new MarketComparableReasonCount(reason, counts[reason]))
            .ToList();

    private static MarketComparableSelectionResult Rejected(string reason) => new(
        RequestAccepted: false,
        Reason: reason,
        Scope: null,
        TotalDocumentKeyCount: 0,
        CountedDocumentKeyCount: 0,
        RateEligibleDocumentKeyCount: 0,
        InScopeCountedDocumentKeyCount: 0,
        InScopeRateEligibleDocumentKeyCount: 0,
        Cohorts: Array.Empty<MarketComparableCohort>(),
        ExcludedReasonCounts: Array.Empty<MarketComparableReasonCount>(),
        InScopeExcludedReasonCounts: Array.Empty<MarketComparableReasonCount>(),
        Policy: Policy,
        Provenance: ProvenanceDocument);

    private sealed class CohortAccumulator
    {
        public CohortAccumulator(SizeBandDefinition band, string standardUnit, string boundsText)
        {
            SizeBand = band.Code;
            StandardUnit = standardUnit;
            BoundsText = boundsText;
        }

        public string SizeBand { get; }

        public string StandardUnit { get; }

        public string BoundsText { get; }

        public int Counted { get; set; }

        public int RateEligible { get; set; }
    }
}