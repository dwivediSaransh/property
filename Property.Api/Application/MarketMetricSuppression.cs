using Property.Api.Domain;

namespace Property.Api.Application;

// Pure MHP-NET-108 synthetic metric-suppression policy over the accepted
// MHP-NET-101 market-sample aggregate shape. It decides, from a coverage state
// and two distinct count denominators, which of the four independent public
// measures may be released and which must be null with an explicit reason.
// No HTTP endpoint, DI service, persistence, provider, entitlement, deployment
// or client cutover. Synthetic local preview only: the proposed n>=10 price
// and n>=5 count floors are fixture policy, not approved statistical
// methodology or a real-release/privacy guarantee.
//
// Contract (this file is the contract for the exact scoped code/tests):
//   * Four independent measures: saleDocumentCount, registeredRate, asr and
//     asking. Null means unavailable or suppressed, never zero. The only
//     numeric zero allowed is an exact ZERO_RECORDED sale-document count.
//   * Price metrics need rate-eligible n >= 10; counts need distinct sale
//     document keys n >= 5. Thin price samples suppress all four price
//     statistics with THIN_SAMPLE; a thin count sample (1..4) suppresses the
//     count itself, while 5..9 still reports the count.
//   * Coverage UNAVAILABLE, PARTIAL or RESTRICTED suppresses every measure:
//     the count becomes null (UNAVAILABLE only for UNAVAILABLE coverage), the
//     rate becomes null (SUPPRESSED for PARTIAL/RESTRICTED), and ASR/asking
//     are withheld with the coverage reason. No value is released or coerced.
//   * ZERO_RECORDED with zero documents is an exact zero for the count and an
//     UNAVAILABLE rate with n=0 / NO_ELIGIBLE_DOCUMENTS / suppressed false.
//   * ASR and asking are independent point disclosures: their availability is
//     never inferred from the rate or the count, and they have no sample
//     denominator. A suppressed price never suppresses them and vice versa.
//   * Denominators are distinct and labelled: the count uses the distinct sale
//     document key count; the price uses the rate-eligible document count,
//     which may be smaller. Price/asking/ASR labels are distinct.
public static class MarketMetricSuppressionLimits
{
    public const string Contract = "property-market-metric-suppression-preview";
    public const string ContractStory = "MHP-NET-101";
    public const string ImplementedStory = "MHP-NET-108";
    public const string Provenance = MarketSampleLimits.SyntheticProvenanceKind;

    // Proposed synthetic fixture thresholds, not approved statistical
    // methodology or a real-release guarantee. The policy string is carried on
    // every result so a consumer cannot present the floors as an approval.
    public const int PriceMinN = 10;
    public const int CountMinN = 5;
    public const string ThresholdPolicy = "SYNTHETIC_FIXTURE_PROPOSAL_NOT_APPROVED_METHODOLOGY";

    // Closed suppression reasons from the accepted MHP-NET-101 contract. The
    // array order is the contract order; the policy never emits another code.
    public const string ThinSample = "THIN_SAMPLE";
    public const string NoEligibleDocuments = "NO_ELIGIBLE_DOCUMENTS";
    public const string CoverageNotComplete = "COVERAGE_NOT_COMPLETE";
    public const string CoveragePartial = "COVERAGE_PARTIAL";
    public const string CoverageRestricted = "COVERAGE_RESTRICTED";

    public static readonly string[] SuppressionReasons =
    [
        ThinSample,
        NoEligibleDocuments,
        CoverageNotComplete,
        CoveragePartial,
        CoverageRestricted,
    ];

    public static readonly string[] CoverageStates =
    [
        "RECORDED_COUNT",
        "ZERO_RECORDED",
        "UNAVAILABLE",
        "PARTIAL",
        "RESTRICTED",
    ];

    public static readonly string[] CountStates =
    [
        "REPORTED",
        "SUPPRESSED",
        "UNAVAILABLE",
    ];

    public static readonly string[] RateStates =
    [
        "AVAILABLE",
        "SUPPRESSED",
        "UNAVAILABLE",
    ];

    public static readonly string[] AsrStates =
    [
        "AVAILABLE",
        "UNAVAILABLE",
        "NOT_INDEXED",
    ];

    public static readonly string[] AskingStates =
    [
        "AVAILABLE",
        "UNAVAILABLE",
    ];

    // Closed, constant, client-safe rejection codes. Messages never echo a value.
    public const string InvalidCount = "MARKET_METRIC_INVALID_COUNT";
    public const string InvalidInput = "MARKET_METRIC_INVALID_INPUT";

    // Distinct, closed metric labels and denominator labels. The two
    // denominators are never interchangeable; point disclosures have none.
    public const string SaleDocumentCountLabel = "sale_document_count";
    public const string RegisteredRateLabel = "registered_rate";
    public const string AsrLabel = "asr_guidance";
    public const string AskingLabel = "listing_asking";
    public const string DistinctSaleDocumentKeyDenominator = "distinct_sale_document_key_count";
    public const string RateEligibleDenominator = "rate_eligible_document_count";
    public const string NoSampleDenominator = "none_point_disclosure";
}

public enum MarketMetricCoverageState
{
    RECORDED_COUNT,
    ZERO_RECORDED,
    UNAVAILABLE,
    PARTIAL,
    RESTRICTED,
}

public enum MarketMetricAsrAvailability
{
    AVAILABLE,
    UNAVAILABLE,
    NOT_INDEXED,
}

public enum MarketMetricAskingAvailability
{
    AVAILABLE,
    UNAVAILABLE,
}

public sealed record MarketMetricSuppressionThresholds(int PriceMinN, int CountMinN, string Policy)
{
    public static MarketMetricSuppressionThresholds Synthetic() => new(
        MarketMetricSuppressionLimits.PriceMinN,
        MarketMetricSuppressionLimits.CountMinN,
        MarketMetricSuppressionLimits.ThresholdPolicy);

    public void Validate()
    {
        if (PriceMinN != MarketMetricSuppressionLimits.PriceMinN
            || CountMinN != MarketMetricSuppressionLimits.CountMinN
            || Policy != MarketMetricSuppressionLimits.ThresholdPolicy)
        {
            throw new InvalidOperationException(
                "Suppression thresholds must be the proposed synthetic fixture 10/5 policy.");
        }
    }
}

// Count measure: the distinct eligible sale document key count before any
// reporting suppression. Value is null when suppressed or unavailable; the
// only zero value is an exact ZERO_RECORDED count.
public sealed record MarketMetricSaleDocumentCount(
    string MetricLabel,
    string DenominatorLabel,
    int? Value,
    string State,
    string? Reason,
    int? DenominatorN)
{
    public bool Suppressed => State == MarketMetricSuppressionStates.Suppressed;
}

// Price measure: rate-eligible n is its own denominator and may be smaller
// than the sale-document count. Median/p25/p75/mean are produced later by
// MHP-NET-107 from exactly these n values; this policy never computes them.
public sealed record MarketMetricRegisteredRate(
    string MetricLabel,
    string DenominatorLabel,
    int? N,
    bool Suppressed,
    string State,
    string? Reason,
    MarketMetricSuppressionThresholds Thresholds)
{
    public bool IsAvailable => State == MarketMetricSuppressionStates.Available;
}

// Point disclosure (ASR guidance or listing asking). It has no sample
// denominator: availability is an independent input, never derived from a rate
// or a count, and it carries no n.
public sealed record MarketMetricPointDisclosure(
    string MetricLabel,
    string DenominatorLabel,
    string State,
    bool Suppressed,
    string? Reason);

public static class MarketMetricSuppressionStates
{
    public const string Reported = "REPORTED";
    public const string Suppressed = "SUPPRESSED";
    public const string Unavailable = "UNAVAILABLE";
    public const string Available = "AVAILABLE";
    public const string NotIndexed = "NOT_INDEXED";
}

public sealed record MarketMetricSuppressionInput(
    MarketMetricCoverageState Coverage,
    int SaleDocumentCountN,
    int RateEligibleDocumentCountN,
    MarketMetricAsrAvailability Asr,
    string? AsrReason,
    MarketMetricAskingAvailability Asking,
    string? AskingReason)
{
    public MarketMetricSuppressionResult Apply() => MarketMetricSuppression.Apply(this);
}

public sealed record MarketMetricSuppressionResult(
    MarketMetricCoverageState Coverage,
    string? CoverageReason,
    MarketMetricSaleDocumentCount SaleDocumentCount,
    MarketMetricRegisteredRate RegisteredRate,
    MarketMetricPointDisclosure Asr,
    MarketMetricPointDisclosure Asking)
{
    public bool AnyMeasureSuppressed =>
        SaleDocumentCount.Suppressed || RegisteredRate.Suppressed || Asr.Suppressed || Asking.Suppressed;

    public void Validate()
    {
        if (!MarketMetricSuppressionLimits.CoverageStates.Contains(Coverage.ToString()))
            throw new InvalidOperationException("Unknown coverage state.");

        var expectedCoverageReason = CoverageReasonFor(Coverage);
        if (expectedCoverageReason is null)
        {
            if (CoverageReason is not null)
                throw new InvalidOperationException("Complete coverage must not carry a coverage reason.");
        }
        else if (CoverageReason != expectedCoverageReason)
        {
            throw new InvalidOperationException("Coverage reason does not match the coverage state.");
        }

        ValidateCount(SaleDocumentCount);
        ValidateRate(RegisteredRate);
        ValidatePoint(Asr, MarketMetricSuppressionLimits.AsrStates);
        ValidatePoint(Asking, MarketMetricSuppressionLimits.AskingStates);

        if (SaleDocumentCount.MetricLabel != MarketMetricSuppressionLimits.SaleDocumentCountLabel
            || SaleDocumentCount.DenominatorLabel != MarketMetricSuppressionLimits.DistinctSaleDocumentKeyDenominator)
            throw new InvalidOperationException("Sale-document count label/denominator drift.");

        if (RegisteredRate.MetricLabel != MarketMetricSuppressionLimits.RegisteredRateLabel
            || RegisteredRate.DenominatorLabel != MarketMetricSuppressionLimits.RateEligibleDenominator)
            throw new InvalidOperationException("Registered-rate label/denominator drift.");

        if (Asr.MetricLabel == Asking.MetricLabel
            || Asr.MetricLabel == SaleDocumentCount.MetricLabel
            || Asr.MetricLabel == RegisteredRate.MetricLabel
            || Asking.MetricLabel == SaleDocumentCount.MetricLabel
            || Asking.MetricLabel == RegisteredRate.MetricLabel)
        {
            throw new InvalidOperationException("Metric labels are not distinct.");
        }

        if (Asr.DenominatorLabel != MarketMetricSuppressionLimits.NoSampleDenominator
            || Asking.DenominatorLabel != MarketMetricSuppressionLimits.NoSampleDenominator)
        {
            throw new InvalidOperationException("Point disclosures must not carry a sample denominator.");
        }

        RegisteredRate.Thresholds.Validate();
    }

    private void ValidateCount(MarketMetricSaleDocumentCount count)
    {
        if (count.State is not (MarketMetricSuppressionStates.Reported
                or MarketMetricSuppressionStates.Suppressed
                or MarketMetricSuppressionStates.Unavailable))
        {
            throw new InvalidOperationException("Unknown sale-document-count state.");
        }

        if (count.Value is < 0)
            throw new InvalidOperationException("Sale-document count cannot be negative.");

        if (count.Value is 0 && Coverage != MarketMetricCoverageState.ZERO_RECORDED)
            throw new InvalidOperationException("A zero count is only allowed for an exact ZERO_RECORDED window.");

        if (count.State == MarketMetricSuppressionStates.Reported && count.Value is null)
            throw new InvalidOperationException("A reported count must carry its value.");

        if (count.State != MarketMetricSuppressionStates.Reported && count.Value is not null)
            throw new InvalidOperationException("A suppressed/unavailable count must be null.");

        if (count.State == MarketMetricSuppressionStates.Suppressed && count.Reason is null)
            throw new InvalidOperationException("A suppressed count requires a reason.");

        if (count.State == MarketMetricSuppressionStates.Unavailable && count.Reason is null)
            throw new InvalidOperationException("An unavailable count requires a reason.");

        if (count.DenominatorN is not null && count.DenominatorN < 0)
            throw new InvalidOperationException("Count denominator cannot be negative.");
    }

    private static void ValidateRate(MarketMetricRegisteredRate rate)
    {
        if (rate.State is not (MarketMetricSuppressionStates.Available
                or MarketMetricSuppressionStates.Suppressed
                or MarketMetricSuppressionStates.Unavailable))
        {
            throw new InvalidOperationException("Unknown registered-rate state.");
        }

        if (rate.State == MarketMetricSuppressionStates.Available)
        {
            if (rate.Suppressed || rate.Reason is not null)
                throw new InvalidOperationException("An available rate must not be suppressed and must have no reason.");
        }
        else if (rate.State == MarketMetricSuppressionStates.Suppressed)
        {
            if (!rate.Suppressed || rate.Reason is null)
                throw new InvalidOperationException("A suppressed rate must be flagged with a reason.");
        }
        else if (rate.Suppressed)
        {
            throw new InvalidOperationException("An unavailable rate must not be flagged suppressed.");
        }

        if (rate.N is < 0)
            throw new InvalidOperationException("Rate denominator cannot be negative.");

        if (rate.N == 0 && rate.State != MarketMetricSuppressionStates.Unavailable)
            throw new InvalidOperationException("A zero rate-eligible count is never available.");

        rate.Thresholds.Validate();
    }

    private static void ValidatePoint(MarketMetricPointDisclosure point, string[] allowedStates)
    {
        if (!allowedStates.Contains(point.State))
            throw new InvalidOperationException("Unknown point-disclosure state.");

        if (point.State == MarketMetricSuppressionStates.Available && point.Suppressed)
            throw new InvalidOperationException("An available point disclosure must not be suppressed.");

        if (point.State != MarketMetricSuppressionStates.Available && point.State != MarketMetricSuppressionStates.NotIndexed)
        {
            // UNAVAILABLE must carry the coverage or source reason.
            if (point.Reason is null)
                throw new InvalidOperationException("An unavailable point disclosure requires a reason.");
        }
    }

    private static string? CoverageReasonFor(MarketMetricCoverageState coverage) => coverage switch
    {
        MarketMetricCoverageState.UNAVAILABLE => MarketMetricSuppressionLimits.CoverageNotComplete,
        MarketMetricCoverageState.PARTIAL => MarketMetricSuppressionLimits.CoveragePartial,
        MarketMetricCoverageState.RESTRICTED => MarketMetricSuppressionLimits.CoverageRestricted,
        _ => null,
    };
}

public static class MarketMetricSuppression
{
    public static MarketMetricSuppressionResult Apply(MarketMetricSuppressionInput input)
    {
        if (input is null)
            throw new ArgumentNullException(nameof(input));

        if (input.SaleDocumentCountN < 0 || input.RateEligibleDocumentCountN < 0)
            throw new ArgumentException(MarketMetricSuppressionLimits.InvalidCount, nameof(input));

        if (input.RateEligibleDocumentCountN > input.SaleDocumentCountN)
            throw new ArgumentException(MarketMetricSuppressionLimits.InvalidCount, nameof(input));

        if (input.Coverage == MarketMetricCoverageState.ZERO_RECORDED
            && (input.SaleDocumentCountN != 0 || input.RateEligibleDocumentCountN != 0))
        {
            throw new ArgumentException(MarketMetricSuppressionLimits.InvalidCount, nameof(input));
        }

        if (input.Coverage == MarketMetricCoverageState.RECORDED_COUNT && input.SaleDocumentCountN == 0)
        {
            throw new ArgumentException(MarketMetricSuppressionLimits.InvalidCount, nameof(input));
        }

        if (input.Asr != MarketMetricAsrAvailability.AVAILABLE && string.IsNullOrWhiteSpace(input.AsrReason))
            throw new ArgumentException(MarketMetricSuppressionLimits.InvalidInput, nameof(input));

        if (input.Asking != MarketMetricAskingAvailability.AVAILABLE && string.IsNullOrWhiteSpace(input.AskingReason))
            throw new ArgumentException(MarketMetricSuppressionLimits.InvalidInput, nameof(input));

        var coverageReason = CoverageReasonFor(input.Coverage);
        var result = new MarketMetricSuppressionResult(
            input.Coverage,
            coverageReason,
            BuildCount(input, coverageReason),
            BuildRate(input, coverageReason),
            BuildPoint(
                MarketMetricSuppressionLimits.AsrLabel,
                input.Asr,
                input.AsrReason,
                coverageReason),
            BuildPoint(
                MarketMetricSuppressionLimits.AskingLabel,
                input.Asking == MarketMetricAskingAvailability.AVAILABLE,
                input.AskingReason,
                coverageReason));

        result.Validate();
        return result;
    }

    private static MarketMetricSaleDocumentCount BuildCount(
        MarketMetricSuppressionInput input,
        string? coverageReason)
    {
        if (coverageReason is not null)
        {
            return new MarketMetricSaleDocumentCount(
                MarketMetricSuppressionLimits.SaleDocumentCountLabel,
                MarketMetricSuppressionLimits.DistinctSaleDocumentKeyDenominator,
                null,
                input.Coverage == MarketMetricCoverageState.UNAVAILABLE
                    ? MarketMetricSuppressionStates.Unavailable
                    : MarketMetricSuppressionStates.Suppressed,
                coverageReason,
                null);
        }

        if (input.Coverage == MarketMetricCoverageState.ZERO_RECORDED)
        {
            return new MarketMetricSaleDocumentCount(
                MarketMetricSuppressionLimits.SaleDocumentCountLabel,
                MarketMetricSuppressionLimits.DistinctSaleDocumentKeyDenominator,
                0,
                MarketMetricSuppressionStates.Reported,
                null,
                0);
        }

        var n = input.SaleDocumentCountN;
        if (n < MarketMetricSuppressionLimits.CountMinN)
        {
            return new MarketMetricSaleDocumentCount(
                MarketMetricSuppressionLimits.SaleDocumentCountLabel,
                MarketMetricSuppressionLimits.DistinctSaleDocumentKeyDenominator,
                null,
                MarketMetricSuppressionStates.Suppressed,
                MarketMetricSuppressionLimits.ThinSample,
                n);
        }

        return new MarketMetricSaleDocumentCount(
            MarketMetricSuppressionLimits.SaleDocumentCountLabel,
            MarketMetricSuppressionLimits.DistinctSaleDocumentKeyDenominator,
            n,
            MarketMetricSuppressionStates.Reported,
            null,
            n);
    }

    private static MarketMetricRegisteredRate BuildRate(
        MarketMetricSuppressionInput input,
        string? coverageReason)
    {
        if (coverageReason is not null)
        {
            return new MarketMetricRegisteredRate(
                MarketMetricSuppressionLimits.RegisteredRateLabel,
                MarketMetricSuppressionLimits.RateEligibleDenominator,
                null,
                input.Coverage != MarketMetricCoverageState.UNAVAILABLE,
                input.Coverage == MarketMetricCoverageState.UNAVAILABLE
                    ? MarketMetricSuppressionStates.Unavailable
                    : MarketMetricSuppressionStates.Suppressed,
                coverageReason,
                MarketMetricSuppressionThresholds.Synthetic());
        }

        if (input.Coverage == MarketMetricCoverageState.ZERO_RECORDED)
        {
            return new MarketMetricRegisteredRate(
                MarketMetricSuppressionLimits.RegisteredRateLabel,
                MarketMetricSuppressionLimits.RateEligibleDenominator,
                0,
                false,
                MarketMetricSuppressionStates.Unavailable,
                MarketMetricSuppressionLimits.NoEligibleDocuments,
                MarketMetricSuppressionThresholds.Synthetic());
        }

        var n = input.RateEligibleDocumentCountN;
        if (n == 0)
        {
            return new MarketMetricRegisteredRate(
                MarketMetricSuppressionLimits.RegisteredRateLabel,
                MarketMetricSuppressionLimits.RateEligibleDenominator,
                0,
                false,
                MarketMetricSuppressionStates.Unavailable,
                MarketMetricSuppressionLimits.NoEligibleDocuments,
                MarketMetricSuppressionThresholds.Synthetic());
        }

        if (n < MarketMetricSuppressionLimits.PriceMinN)
        {
            return new MarketMetricRegisteredRate(
                MarketMetricSuppressionLimits.RegisteredRateLabel,
                MarketMetricSuppressionLimits.RateEligibleDenominator,
                n,
                true,
                MarketMetricSuppressionStates.Suppressed,
                MarketMetricSuppressionLimits.ThinSample,
                MarketMetricSuppressionThresholds.Synthetic());
        }

        return new MarketMetricRegisteredRate(
            MarketMetricSuppressionLimits.RegisteredRateLabel,
            MarketMetricSuppressionLimits.RateEligibleDenominator,
            n,
            false,
            MarketMetricSuppressionStates.Available,
            null,
            MarketMetricSuppressionThresholds.Synthetic());
    }

    private static MarketMetricPointDisclosure BuildPoint(
        string label,
        bool available,
        string? reason,
        string? coverageReason) =>
        BuildPoint(
            label,
            available ? MarketMetricAsrAvailability.AVAILABLE : MarketMetricAsrAvailability.UNAVAILABLE,
            reason,
            coverageReason);

    private static MarketMetricPointDisclosure BuildPoint(
        string label,
        MarketMetricAsrAvailability availability,
        string? reason,
        string? coverageReason)
    {
        if (coverageReason is not null)
        {
            // A missing/unavailable/partial/restricted window withholds every
            // measure. NOT_INDEXED stays distinct because it releases no value.
            if (availability == MarketMetricAsrAvailability.NOT_INDEXED)
            {
                return new MarketMetricPointDisclosure(
                    label,
                    MarketMetricSuppressionLimits.NoSampleDenominator,
                    MarketMetricSuppressionStates.NotIndexed,
                    false,
                    coverageReason);
            }

            return new MarketMetricPointDisclosure(
                label,
                MarketMetricSuppressionLimits.NoSampleDenominator,
                MarketMetricSuppressionStates.Unavailable,
                availability == MarketMetricAsrAvailability.AVAILABLE,
                coverageReason);
        }

        if (availability == MarketMetricAsrAvailability.AVAILABLE)
        {
            return new MarketMetricPointDisclosure(
                label,
                MarketMetricSuppressionLimits.NoSampleDenominator,
                MarketMetricSuppressionStates.Available,
                false,
                null);
        }

        return new MarketMetricPointDisclosure(
            label,
            MarketMetricSuppressionLimits.NoSampleDenominator,
            availability == MarketMetricAsrAvailability.NOT_INDEXED
                ? MarketMetricSuppressionStates.NotIndexed
                : MarketMetricSuppressionStates.Unavailable,
            false,
            reason);
    }

    private static string? CoverageReasonFor(MarketMetricCoverageState coverage) => coverage switch
    {
        MarketMetricCoverageState.UNAVAILABLE => MarketMetricSuppressionLimits.CoverageNotComplete,
        MarketMetricCoverageState.PARTIAL => MarketMetricSuppressionLimits.CoveragePartial,
        MarketMetricCoverageState.RESTRICTED => MarketMetricSuppressionLimits.CoverageRestricted,
        _ => null,
    };
}