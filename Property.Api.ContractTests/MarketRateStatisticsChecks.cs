using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-107 checks: pure per-transaction registered-rate statistics
// over hand-calculated odd/even/endpoint fixtures, linear P25/P75 interpolation,
// the defined 2-decimal half-up output precision, bounded arithmetic, empty/
// non-positive/overflow/precision rejections, outlier inclusion, determinism and
// input immutability. No HTTP endpoint, live source, provider, persistence,
// entitlement, statistical conclusion, title inference or property-count
// inference is exercised.
public static class MarketRateStatisticsChecks
{
    public static Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        int checks = Run();
        return Task.FromResult(checks);
    }

    private static int Run()
    {
        int checks = 0;

        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        void AssertThrows<TException>(string label, Action action) where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException)
            {
                checks++;
                Console.WriteLine($"PASS {label}");
                return;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"{label}: expected {typeof(TException).Name}, got {ex.GetType().Name}: {ex.Message}");
            }

            throw new InvalidOperationException($"{label}: expected {typeof(TException).Name}, nothing thrown");
        }

        void AssertThrowsCode<TException>(string label, string expectedCode, Action action)
            where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException ex) when (ex.Message.Contains(expectedCode, StringComparison.Ordinal))
            {
                checks++;
                Console.WriteLine($"PASS {label}");
                return;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"{label}: expected {typeof(TException).Name} containing '{expectedCode}', " +
                    $"got {ex.GetType().Name}: {ex.Message}");
            }

            throw new InvalidOperationException(
                $"{label}: expected {typeof(TException).Name} containing '{expectedCode}', nothing thrown");
        }

        static decimal Round2(decimal value) =>
            decimal.Round(value, 2, MidpointRounding.AwayFromZero);

        static MarketRateStatisticsResult Stats(params decimal[] rates) =>
            MarketRateStatistics.Compute(rates);

        // ---------- contract and precision ----------
        Check(MarketRateStatisticsLimits.Contract == "property-market-rate-statistics-preview",
              "contract id is the closed synthetic rate-statistics preview");
        Check(MarketRateStatisticsLimits.ContractStory == "MHP-NET-101"
              && MarketRateStatisticsLimits.ImplementedStory == "MHP-NET-107",
              "contract/implemented story IDs are MHP-NET-101/MHP-NET-107");
        Check(MarketRateStatisticsLimits.Provenance == MarketSampleLimits.SyntheticProvenanceKind,
              "provenance reuses the accepted synthetic kind");
        Check(MarketRateStatisticsLimits.OutputScale == 2
              && MarketRateStatisticsLimits.Rounding == MidpointRounding.AwayFromZero,
              "output precision is exactly 2 decimal places with half-up rounding");
        Check(MarketRateStatisticsLimits.MaxRateMagnitude == 1_000_000_000_000m
              && MarketRateStatisticsLimits.MaxInputScale == 6
              && MarketRateStatisticsLimits.MaxSampleN == 100_000,
              "bounded arithmetic caps are 1e12 per rate, 6 input decimals and 100000 samples");
        Check(MarketRateStatisticsLimits.EmptyInput == "RATE_STATISTICS_EMPTY_INPUT"
              && MarketRateStatisticsLimits.NonPositiveRate == "RATE_STATISTICS_NON_POSITIVE_RATE"
              && MarketRateStatisticsLimits.RatePrecisionExceeded == "RATE_STATISTICS_RATE_PRECISION_EXCEEDED"
              && MarketRateStatisticsLimits.RateOverflow == "RATE_STATISTICS_RATE_OVERFLOW"
              && MarketRateStatisticsLimits.SampleTooLarge == "RATE_STATISTICS_SAMPLE_TOO_LARGE",
              "all five rejection codes are closed, constant and client-safe");

        // ---------- hand-calculated odd/even/endpoint fixtures ----------
        var odd3 = Stats(10m, 20m, 30m);
        Check(odd3.N == 3 && odd3.Mean == 20m && odd3.Median == 20m
              && odd3.P25 == 15m && odd3.P75 == 25m,
              "odd n=3 [10,20,30]: mean/median 20, linear P25 15/P75 25");

        var even4 = Stats(10m, 20m, 30m, 40m);
        Check(even4.N == 4 && even4.Mean == 25m && even4.Median == 25m
              && even4.P25 == 17.5m && even4.P75 == 32.5m,
              "even n=4 [10,20,30,40]: mean/median 25, linear P25 17.5/P75 32.5");

        var single = Stats(7m);
        Check(single.N == 1 && single.Mean == 7m && single.Median == 7m
              && single.P25 == 7m && single.P75 == 7m,
              "n=1 [7] is the exact min/max endpoint for every statistic");

        var pair = Stats(4m, 6m);
        Check(pair.N == 2 && pair.Mean == 5m && pair.Median == 5m
              && pair.P25 == 4.5m && pair.P75 == 5.5m,
              "n=2 [4,6]: mean/median 5, P25 4.5/P75 5.5");

        var odd5 = Stats(100m, 200m, 300m, 400m, 500m);
        Check(odd5.N == 5 && odd5.Mean == 300m && odd5.Median == 300m
              && odd5.P25 == 200m && odd5.P75 == 400m,
              "odd n=5 [100..500]: mean/median 300, P25 200/P75 400");

        var even6 = Stats(10m, 20m, 30m, 40m, 50m, 60m);
        Check(even6.N == 6 && even6.Mean == 35m && even6.Median == 35m
              && even6.P25 == 22.5m && even6.P75 == 47.5m,
              "even n=6 [10..60]: mean/median 35, P25 22.5/P75 47.5");

        var odd7 = Stats(10m, 20m, 30m, 40m, 50m, 60m, 70m);
        Check(odd7.N == 7 && odd7.Mean == 40m && odd7.Median == 40m
              && odd7.P25 == 25m && odd7.P75 == 55m,
              "odd n=7 [10..70]: mean/median 40, P25 25/P75 55");

        var duplicates = Stats(5m, 5m, 5m, 5m);
        Check(duplicates.N == 4 && duplicates.Mean == 5m && duplicates.Median == 5m
              && duplicates.P25 == 5m && duplicates.P75 == 5m,
              "duplicates [5,5,5,5] do not change any statistic");

        var unsorted = Stats(30m, 10m, 20m);
        Check(unsorted.N == 3 && unsorted.Mean == 20m && unsorted.Median == 20m
              && unsorted.P25 == 15m && unsorted.P75 == 25m,
              "input order does not affect odd n=3 results");

        var small = Stats(0.01m, 0.02m, 0.03m);
        Check(small.N == 3 && small.Mean == 0.02m && small.Median == 0.02m
              && small.P25 == 0.02m && small.P75 == 0.03m,
              "small positive rates keep exact decimals and half-up P25 0.015->0.02");

        var nine = Stats(10m, 20m, 30m, 40m, 50m, 60m, 70m, 80m, 90m);
        Check(nine.N == 9 && nine.Mean == 50m && nine.Median == 50m
              && nine.P25 == 30m && nine.P75 == 70m,
              "odd n=9 [10..90]: mean/median 50, P25 30/P75 70");

        // ---------- contract precision: 2-decimal half-up output ----------
        var repeating = Stats(1m, 1m, 1m, 1m, 1m, 1m, 2m);
        Check(repeating.Mean == Round2(8m / 7m) && repeating.Mean == 1.14m,
              "repeating mean 8/7 rounds half-up to 1.14 at 2 decimals");

        var halfCent = Stats(1000.005m, 1000.005m);
        Check(halfCent.Mean == 1000.01m,
              "exact half-cent 1000.005 rounds half-up to 1000.01");

        var scale6 = Stats(1.234567m, 2.345678m);
        Check(scale6.Mean == 1.79m && scale6.Median == 1.79m
              && scale6.P25 == 1.51m && scale6.P75 == 2.07m,
              "6-decimal inputs are accepted and all outputs quantize to 2 decimals");
        Check(Stats(1.234567m).Median == 1.23m,
              "single 6-decimal input median 1.234567 quantizes to 1.23");

        // ---------- no silent outlier removal ----------
        var outlier = Stats(100m, 100m, 100m, 1_000_000m);
        Check(outlier.N == 4 && outlier.Mean == 250075m && outlier.Median == 100m
              && outlier.P25 == 100m && outlier.P75 == 250075m,
              "extreme outlier is retained: mean/P75 shift, n stays 4, median stays 100");

        var farOutlier = Stats(1m, 2m, 3m, 1_000_000_000_000m);
        Check(farOutlier.N == 4 && farOutlier.Mean == 250000000001.5m
              && farOutlier.Median == 2.5m && farOutlier.P25 == 1.75m
              && farOutlier.P75 == 250000000002.25m,
              "upper-bound outlier is retained with exact mean/median/linear P75");

        // ---------- bounds and rejections (no output on empty/invalid) ----------
        AssertThrowsCode<ArgumentException>("empty input throws instead of emitting a metric",
            MarketRateStatisticsLimits.EmptyInput,
            () => MarketRateStatistics.Compute(Array.Empty<decimal>()));

        AssertThrows<ArgumentNullException>("null input rejects before any metric",
            () => MarketRateStatistics.Compute(null!));

        AssertThrowsCode<ArgumentException>("zero rate rejects with the non-positive code",
            MarketRateStatisticsLimits.NonPositiveRate,
            () => Stats(0m));

        AssertThrowsCode<ArgumentException>("negative rate rejects with the non-positive code",
            MarketRateStatisticsLimits.NonPositiveRate,
            () => Stats(-0.01m, 1m));

        AssertThrowsCode<ArgumentException>("rate above 1e12 rejects with the overflow code",
            MarketRateStatisticsLimits.RateOverflow,
            () => Stats(1_000_000_000_000m + 0.01m));

        Check(Stats(1_000_000_000_000m).Mean == 1_000_000_000_000m,
              "rate exactly 1e12 is accepted at the magnitude boundary");

        AssertThrowsCode<ArgumentException>("7-decimal input rejects with the precision code",
            MarketRateStatisticsLimits.RatePrecisionExceeded,
            () => Stats(1.2345678m));

        AssertThrowsCode<ArgumentException>("100001 samples reject with the sample-too-large code",
            MarketRateStatisticsLimits.SampleTooLarge,
            () => MarketRateStatistics.Compute(Enumerable.Repeat(1m, 100_001).ToArray()));

        var bound = MarketRateStatistics.Compute(Enumerable.Repeat(1_000_000_000_000m, 100_000).ToArray());
        Check(bound.N == 100_000 && bound.Mean == 1_000_000_000_000m
              && bound.Median == 1_000_000_000_000m
              && bound.P25 == 1_000_000_000_000m && bound.P75 == 1_000_000_000_000m,
              "100000 samples at 1e12 stay inside the bounded decimal sum without overflow");

        // ---------- determinism and input immutability ----------
        var reordered = Stats(40m, 10m, 30m, 20m);
        Check(reordered == even4,
              "reordered input produces an equal result for n=4");

        var mutable = new[] { 30m, 10m, 20m };
        var snapshot = (decimal[])mutable.Clone();
        var immutableResult = MarketRateStatistics.Compute(mutable);
        Check(mutable.SequenceEqual(snapshot)
              && immutableResult.Median == 20m && immutableResult.P25 == 15m,
              "caller input is not mutated and the result matches the sorted fixture");

        Check(Stats(10m, 20m, 30m) == odd3
              && Stats(10m, 20m, 30m) == odd3,
              "repeated identical calls are deterministic");

        var result = Stats(10m, 20m, 30m);
        Check(result.HasOutput && result.OutputScale == 2 && result.Rounding == MidpointRounding.AwayFromZero,
              "result carries n, the four statistics and the applied precision metadata");

        Console.WriteLine($"{checks} MHP-NET-107 market rate statistics checks passed (focused)");
        return checks;
    }
}