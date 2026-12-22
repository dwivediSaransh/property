using Property.Api.Domain;

namespace Property.Api.Application;

// Pure MHP-NET-107 registered-rate statistics over the accepted MHP-NET-101
// per-transaction normalized rate. No HTTP, DI, persistence, provider,
// entitlement, deployment or client cutover.
//
// Contract (this file is the contract for the exact scoped code/tests):
//   * Input: one decimal per eligible sale transaction, already normalized to
//     one declared area basis (INR per that basis). The component never sees or
//     mixes raw prices, areas or bases, and applies no weighting.
//   * Precision: inputs carry at most 6 decimal places and at most 1e12 INR per
//     unit. Output is quantized to exactly 2 decimal places (paise) with
//     half-up (MidpointRounding.AwayFromZero) after decimal computation. Inputs
//     are never silently rounded; a value with a larger decimal scale is
//     rejected explicitly.
//   * Statistics: unweighted mean = sum / n; median = middle value for odd n
//     or the exact average of the two middle values for even n; P25/P75 use
//     linear interpolation (type 7, 0-based rank (n - 1) * p), so p = 0 and
//     p = 1 return the exact minimum/maximum. Every input is included: no
//     outlier flag, trimming, winsorization or silent removal.
//   * Empty input emits no metric: Compute throws a constant, client-safe
//     ArgumentException instead of returning 0 or a null metric. The consumer
//     maps that to UNAVAILABLE / NO_ELIGIBLE_DOCUMENTS.
//   * Bounds: at most 100000 rates and 1e12 per rate bound the exact sum to
//     1e17 with 6 decimals (24 significant digits), inside decimal's 28-29
//     digit range; checked arithmetic converts any unforeseen overflow to the
//     explicit overflow error rather than leaking an exception.
public static class MarketRateStatisticsLimits
{
    public const string Contract = "property-market-rate-statistics-preview";
    public const string ContractStory = "MHP-NET-101";
    public const string ImplementedStory = "MHP-NET-107";
    public const string Provenance = MarketSampleLimits.SyntheticProvenanceKind;

    // Contract precision: exactly 2 decimal places (INR paise), half-up for the
    // positive rates in this slice. Inputs carry at most MaxInputScale decimals
    // and are never rounded by the component.
    public const int OutputScale = 2;
    public const MidpointRounding Rounding = MidpointRounding.AwayFromZero;

    // Bounded arithmetic: 1e12 is the shared MHP-NET-104 normalized-value bound,
    // 6 decimals bounds the input scale, and 100000 samples bound the exact sum
    // to 1e17 with 6 decimals (24 significant digits), far inside decimal's
    // 28-29 digit range.
    public const decimal MaxRateMagnitude = 1_000_000_000_000m;
    public const int MaxInputScale = 6;
    public const int MaxSampleN = 100_000;

    // Closed, constant, client-safe rejection codes. Messages never echo a value.
    public const string EmptyInput = "RATE_STATISTICS_EMPTY_INPUT";
    public const string NonPositiveRate = "RATE_STATISTICS_NON_POSITIVE_RATE";
    public const string RatePrecisionExceeded = "RATE_STATISTICS_RATE_PRECISION_EXCEEDED";
    public const string RateOverflow = "RATE_STATISTICS_RATE_OVERFLOW";
    public const string SampleTooLarge = "RATE_STATISTICS_SAMPLE_TOO_LARGE";
}

// Immutable result: sample n plus the four unweighted statistics and the
// precision metadata actually applied. No confidence interval, significance,
// outlier flag, title, ownership or property-count inference.
public sealed record MarketRateStatisticsResult(
    int N,
    decimal Mean,
    decimal Median,
    decimal P25,
    decimal P75,
    int OutputScale,
    MidpointRounding Rounding)
{
    public bool HasOutput => N > 0;
}

public static class MarketRateStatistics
{
    public static MarketRateStatisticsResult Compute(IReadOnlyList<decimal> rates)
    {
        if (rates is null)
        {
            throw new ArgumentNullException(nameof(rates));
        }

        if (rates.Count == 0)
        {
            // No output on empty: fail closed with a constant, client-safe code
            // rather than a zero mean or a null metric embedded in a result.
            throw new ArgumentException(MarketRateStatisticsLimits.EmptyInput, nameof(rates));
        }

        if (rates.Count > MarketRateStatisticsLimits.MaxSampleN)
        {
            throw new ArgumentException(MarketRateStatisticsLimits.SampleTooLarge, nameof(rates));
        }

        var values = new decimal[rates.Count];
        for (int i = 0; i < rates.Count; i++)
        {
            decimal rate = rates[i];
            if (rate <= 0m)
            {
                throw new ArgumentException(MarketRateStatisticsLimits.NonPositiveRate, nameof(rates));
            }

            if (rate > MarketRateStatisticsLimits.MaxRateMagnitude)
            {
                throw new ArgumentException(MarketRateStatisticsLimits.RateOverflow, nameof(rates));
            }

            int scale = (decimal.GetBits(rate)[3] >> 16) & 0xFF;
            if (scale > MarketRateStatisticsLimits.MaxInputScale)
            {
                throw new ArgumentException(MarketRateStatisticsLimits.RatePrecisionExceeded, nameof(rates));
            }

            values[i] = rate;
        }

        decimal sum = 0m;
        decimal mean = 0m;
        decimal median = 0m;
        decimal p25 = 0m;
        decimal p75 = 0m;
        try
        {
            checked
            {
                foreach (decimal value in values)
                {
                    sum += value;
                }

                mean = sum / values.Length;
            }

            Array.Sort(values);
            median = values.Length % 2 == 1
                ? values[values.Length / 2]
                : (values[values.Length / 2 - 1] + values[values.Length / 2]) / 2m;
            p25 = LinearPercentile(values, 0.25m);
            p75 = LinearPercentile(values, 0.75m);
        }
        catch (OverflowException)
        {
            throw new ArgumentException(MarketRateStatisticsLimits.RateOverflow, nameof(rates));
        }

        return new MarketRateStatisticsResult(
            values.Length,
            RoundToOutput(mean),
            RoundToOutput(median),
            RoundToOutput(p25),
            RoundToOutput(p75),
            MarketRateStatisticsLimits.OutputScale,
            MarketRateStatisticsLimits.Rounding);
    }

    // Linear interpolation (type 7 / Hyndman-Fan): 0-based rank (n - 1) * p,
    // lower/upper neighbours and the fractional distance between them. p = 0 and
    // p = 1 return the exact minimum/maximum. Inputs are sorted and non-empty;
    // the caller enforces that and the rate bounds.
    private static decimal LinearPercentile(decimal[] sorted, decimal probability)
    {
        decimal rank = (sorted.Length - 1) * probability;
        int lower = (int)decimal.Floor(rank);
        int upper = (int)decimal.Ceiling(rank);
        decimal fraction = rank - lower;
        return sorted[lower] + fraction * (sorted[upper] - sorted[lower]);
    }

    private static decimal RoundToOutput(decimal value) =>
        decimal.Round(value, MarketRateStatisticsLimits.OutputScale, MarketRateStatisticsLimits.Rounding);
}