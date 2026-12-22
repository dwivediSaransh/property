using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-108 checks: the synthetic fixture suppression policy at the
// n>=10 price / n>=5 count boundaries, exact-zero vs missing vs thin vs
// restricted coverage, distinct price/count/ASR/asking labels and denominators,
// independence of the four measures, consumer gates that never compute metrics
// on suppressed/empty data, closed rejection codes and determinism. Also
// validates the five accepted MARKET_SAMPLE_PREVIEW_CONTRACT.json goldens
// offline against the policy. No HTTP endpoint, live source, provider,
// persistence, entitlement, statistical computation, title inference or
// property-count inference is exercised.
public static class MarketMetricSuppressionChecks
{
    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        return await Run(cancellationToken);
    }

    private static async Task<int> Run(CancellationToken cancellationToken)
    {
        int checks = 0;

        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        void Throws<TException>(string label, Action action) where TException : Exception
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

        static MarketMetricSuppressionInput Input(
            MarketMetricCoverageState coverage,
            int saleN,
            int rateN,
            MarketMetricAsrAvailability asr = MarketMetricAsrAvailability.AVAILABLE,
            string? asrReason = null,
            MarketMetricAskingAvailability asking = MarketMetricAskingAvailability.AVAILABLE,
            string? askingReason = null)
        {
            asrReason ??= asr == MarketMetricAsrAvailability.AVAILABLE ? null : "Synthetic test ASR reason.";
            askingReason ??= asking == MarketMetricAskingAvailability.AVAILABLE ? null : "Synthetic test asking reason.";
            return new MarketMetricSuppressionInput(
                coverage, saleN, rateN, asr, asrReason, asking, askingReason);
        }

        static string? Str(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

        static int? Int(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<int>(out var number) ? number : null;

        static bool? Bool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;

        static MarketMetricAsrAvailability ParseAsr(string state) => state switch
        {
            "AVAILABLE" => MarketMetricAsrAvailability.AVAILABLE,
            "UNAVAILABLE" => MarketMetricAsrAvailability.UNAVAILABLE,
            "NOT_INDEXED" => MarketMetricAsrAvailability.NOT_INDEXED,
            _ => throw new InvalidOperationException("Unknown ASR state in contract example: " + state),
        };

        // Consumer gate: statistics may only be requested when the policy left
        // the price AVAILABLE. Any other state throws instead of returning a
        // zero, a null mean or a partial percentile.
        static decimal[] RequireRateMetrics(MarketMetricRegisteredRate rate)
        {
            if (rate.State != MarketMetricSuppressionStates.Available)
                throw new InvalidOperationException($"Rate metrics suppressed: {rate.State}/{rate.Reason}.");

            return [10m, 11m, 12m];
        }

        // Consumer gate: the sale count may only be read when REPORTED. This
        // forbids substituting zero for a thin or missing count.
        static int RequireReportedCount(MarketMetricSaleDocumentCount count) =>
            count.State == MarketMetricSuppressionStates.Reported
                ? count.Value ?? throw new InvalidOperationException("Reported count has no value.")
                : throw new InvalidOperationException($"Count not reportable: {count.State}/{count.Reason}.");

        // ---- Contract constants and closed vocabularies ----

        Check(MarketMetricSuppressionLimits.Contract == "property-market-metric-suppression-preview",
            "contract name is the closed suppression preview id");
        Check(MarketMetricSuppressionLimits.ContractStory == "MHP-NET-101",
            "contract provenance names the accepted MHP-NET-101 contract");
        Check(MarketMetricSuppressionLimits.ImplementedStory == "MHP-NET-108",
            "implementation story is MHP-NET-108");
        Check(MarketMetricSuppressionLimits.Provenance == MarketSampleLimits.SyntheticProvenanceKind,
            "provenance is the synthetic local preview kind");
        Check(MarketMetricSuppressionLimits.PriceMinN == 10, "proposed price floor is n>=10");
        Check(MarketMetricSuppressionLimits.CountMinN == 5, "proposed count floor is n>=5");
        Check(MarketMetricSuppressionLimits.ThresholdPolicy == "SYNTHETIC_FIXTURE_PROPOSAL_NOT_APPROVED_METHODOLOGY",
            "threshold policy is explicitly not approved methodology");
        Check(MarketMetricSuppressionLimits.SuppressionReasons.SequenceEqual([
            MarketMetricSuppressionLimits.ThinSample,
            MarketMetricSuppressionLimits.NoEligibleDocuments,
            MarketMetricSuppressionLimits.CoverageNotComplete,
            MarketMetricSuppressionLimits.CoveragePartial,
            MarketMetricSuppressionLimits.CoverageRestricted,
        ]), "suppression reasons are the closed contract set in contract order");
        Check(MarketMetricSuppressionLimits.CoverageStates.Length == 5, "coverage states are closed to five values");
        Check(MarketMetricSuppressionLimits.RateStates.SequenceEqual(["AVAILABLE", "SUPPRESSED", "UNAVAILABLE"]),
            "rate states are closed to AVAILABLE/SUPPRESSED/UNAVAILABLE");
        Check(MarketMetricSuppressionLimits.AsrStates.SequenceEqual(["AVAILABLE", "UNAVAILABLE", "NOT_INDEXED"]),
            "ASR states include the distinct NOT_INDEXED shape");
        Check(MarketMetricSuppressionLimits.AskingStates.SequenceEqual(["AVAILABLE", "UNAVAILABLE"]),
            "asking states are closed to AVAILABLE/UNAVAILABLE");
        var thresholds = MarketMetricSuppressionThresholds.Synthetic();
        thresholds.Validate();
        Check(thresholds.PriceMinN == 10 && thresholds.CountMinN == 5
              && thresholds.Policy == MarketMetricSuppressionLimits.ThresholdPolicy,
            "synthetic threshold metadata validates and carries 10/5 with the policy label");

        // ---- Distinct labels and denominators ----

        var adequate = Input(MarketMetricCoverageState.RECORDED_COUNT, 10, 10).Apply();
        Check(adequate.SaleDocumentCount.MetricLabel == "sale_document_count",
            "count metric label is sale_document_count");
        Check(adequate.RegisteredRate.MetricLabel == "registered_rate",
            "price metric label is registered_rate");
        Check(adequate.Asr.MetricLabel == "asr_guidance", "ASR metric label is asr_guidance");
        Check(adequate.Asking.MetricLabel == "listing_asking", "asking metric label is listing_asking");
        Check(new[]
        {
            adequate.SaleDocumentCount.MetricLabel,
            adequate.RegisteredRate.MetricLabel,
            adequate.Asr.MetricLabel,
            adequate.Asking.MetricLabel,
}.Distinct().Count() == 4, "the four metric labels are distinct");
        Check(adequate.SaleDocumentCount.DenominatorLabel == "distinct_sale_document_key_count",
            "count denominator is the distinct sale document key count");
        Check(adequate.RegisteredRate.DenominatorLabel == "rate_eligible_document_count",
            "price denominator is the rate-eligible document count");
        Check(adequate.SaleDocumentCount.DenominatorLabel != adequate.RegisteredRate.DenominatorLabel,
            "count and price denominators are never interchangeable");
        Check(adequate.Asr.DenominatorLabel == "none_point_disclosure"
              && adequate.Asking.DenominatorLabel == "none_point_disclosure",
            "ASR and asking carry no sample denominator");
        Check(!adequate.Asr.Suppressed && !adequate.Asking.Suppressed,
            "complete-coverage point disclosures are not suppressed");

        // ---- n>=10 price and n>=5 count: adequate window ----

        Check(adequate.SaleDocumentCount.State == "REPORTED"
              && adequate.SaleDocumentCount.Value == 10
              && adequate.SaleDocumentCount.DenominatorN == 10,
            "n=10 count is REPORTED with value and underlying denominator 10");
        Check(adequate.RegisteredRate.State == "AVAILABLE"
              && !adequate.RegisteredRate.Suppressed
              && adequate.RegisteredRate.N == 10
              && adequate.RegisteredRate.Reason is null,
            "n=10 price is AVAILABLE with no reason and no suppression flag");
        Check(RequireRateMetrics(adequate.RegisteredRate).Length == 3,
            "n=10 price passes the consumer metric gate");
        Check(RequireReportedCount(adequate.SaleDocumentCount) == 10,
            "n=10 count passes the consumer count gate");

        var twelve = Input(MarketMetricCoverageState.RECORDED_COUNT, 12, 12).Apply();
        Check(twelve.SaleDocumentCount.Value == 12 && twelve.RegisteredRate.N == 12,
            "n=12 count and price both report");
        Check(twelve.RegisteredRate.Thresholds.PriceMinN == 10
              && twelve.RegisteredRate.Thresholds.CountMinN == 5
              && twelve.RegisteredRate.Thresholds.Policy == MarketMetricSuppressionLimits.ThresholdPolicy,
            "every price result carries the 10/5 synthetic thresholds and policy label");

        // ---- n=9 vs n=10: count reported, price thin ----

        var nine = Input(MarketMetricCoverageState.RECORDED_COUNT, 9, 9).Apply();
        Check(nine.SaleDocumentCount.State == "REPORTED" && nine.SaleDocumentCount.Value == 9,
            "n=9 count is still REPORTED (count floor is 5)");
        Check(nine.RegisteredRate.State == "SUPPRESSED"
              && nine.RegisteredRate.Suppressed
              && nine.RegisteredRate.N == 9
              && nine.RegisteredRate.Reason == "THIN_SAMPLE",
            "n=9 price is SUPPRESSED with THIN_SAMPLE and no metrics");
        Check(nine.Asr.State == "AVAILABLE" && !nine.Asr.Suppressed,
            "n=9 thin price does not suppress the independent ASR disclosure");
        Check(nine.Asking.State == "AVAILABLE" && !nine.Asking.Suppressed,
            "n=9 thin price does not suppress the independent asking disclosure");
        Throws<InvalidOperationException>("n=9 price blocks the statistics consumer gate",
            () => RequireRateMetrics(nine.RegisteredRate));

        var ten = Input(MarketMetricCoverageState.RECORDED_COUNT, 10, 10).Apply();
        Check(ten.RegisteredRate.State == "AVAILABLE" && !ten.RegisteredRate.Suppressed,
            "n=10 price is AVAILABLE (floor boundary, inclusive)");
        Check(ten.SaleDocumentCount.State == "REPORTED" && ten.SaleDocumentCount.Value == 10,
            "n=10 count remains REPORTED");
        Check(RequireRateMetrics(ten.RegisteredRate).Length == 3,
            "n=10 price passes the statistics consumer gate");

        // ---- Count thin 1..4 vs 5..9 ----

        foreach (var n in new[] { 1, 2, 3, 4 })
        {
            var thinCount = Input(MarketMetricCoverageState.RECORDED_COUNT, n, Math.Min(n, 9)).Apply();
            Check(thinCount.SaleDocumentCount.State == "SUPPRESSED"
                  && thinCount.SaleDocumentCount.Value is null
                  && thinCount.SaleDocumentCount.Reason == "THIN_SAMPLE"
                  && thinCount.SaleDocumentCount.DenominatorN == n,
                $"count n={n} is SUPPRESSED/null with THIN_SAMPLE and retains the denominator");
            Throws<InvalidOperationException>($"count n={n} blocks the count consumer gate",
                () => RequireReportedCount(thinCount.SaleDocumentCount));
        }

        foreach (var n in new[] { 5, 6, 7, 8, 9 })
        {
            var reportedCount = Input(MarketMetricCoverageState.RECORDED_COUNT, n, Math.Min(n, 9)).Apply();
            Check(reportedCount.SaleDocumentCount.State == "REPORTED"
                  && reportedCount.SaleDocumentCount.Value == n,
                $"count n={n} is REPORTED above the count floor");
            Check(reportedCount.RegisteredRate.State == "SUPPRESSED"
                  && reportedCount.RegisteredRate.Reason == "THIN_SAMPLE",
                $"price n={n} stays SUPPRESSED below the price floor");
        }

        // ---- Rate n=0: unavailable, never zero, count unaffected ----

        var rateZero = Input(MarketMetricCoverageState.RECORDED_COUNT, 12, 0).Apply();
        Check(rateZero.SaleDocumentCount.State == "REPORTED" && rateZero.SaleDocumentCount.Value == 12,
            "rate n=0 does not suppress the reported sale count");
        Check(rateZero.RegisteredRate.State == "UNAVAILABLE"
              && !rateZero.RegisteredRate.Suppressed
              && rateZero.RegisteredRate.N == 0
              && rateZero.RegisteredRate.Reason == "NO_ELIGIBLE_DOCUMENTS",
            "rate n=0 is UNAVAILABLE with NO_ELIGIBLE_DOCUMENTS, suppressed false and n=0");
        Throws<InvalidOperationException>("rate n=0 blocks the statistics consumer gate",
            () => RequireRateMetrics(rateZero.RegisteredRate));

        // ---- Exact ZERO_RECORDED: count 0 reported, rate unavailable ----

        var zero = Input(
            coverage: MarketMetricCoverageState.ZERO_RECORDED,
            saleN: 0,
            rateN: 0,
            asking: MarketMetricAskingAvailability.UNAVAILABLE,
            askingReason: "No synthetic asking disclosure exists for this fully covered zero-document fixture.").Apply();
        Check(zero.Coverage == MarketMetricCoverageState.ZERO_RECORDED
              && zero.SaleDocumentCount.State == "REPORTED"
              && zero.SaleDocumentCount.Value == 0
              && zero.SaleDocumentCount.DenominatorN == 0,
            "ZERO_RECORDED is the only exact zero: count 0/REPORTED with denominator 0");
        Check(zero.RegisteredRate.State == "UNAVAILABLE"
              && !zero.RegisteredRate.Suppressed
              && zero.RegisteredRate.N == 0
              && zero.RegisteredRate.Reason == "NO_ELIGIBLE_DOCUMENTS",
            "ZERO_RECORDED rate is UNAVAILABLE n=0/NO_ELIGIBLE_DOCUMENTS, suppressed false");
        Check(zero.Asr.State == "AVAILABLE" && !zero.Asr.Suppressed,
            "ZERO_RECORDED keeps an independent AVAILABLE ASR when disclosed");
        Check(zero.Asking.State == "UNAVAILABLE" && !zero.Asking.Suppressed,
            "ZERO_RECORDED keeps an independent UNAVAILABLE asking with its own reason");
        Check(RequireReportedCount(zero.SaleDocumentCount) == 0,
            "ZERO_RECORDED count 0 is the only reportable zero");
        Throws<InvalidOperationException>("ZERO_RECORDED rate still blocks the statistics gate",
            () => RequireRateMetrics(zero.RegisteredRate));

        // ---- Coverage UNAVAILABLE: null metrics, never zero ----

        var unavailable = Input(
            coverage: MarketMetricCoverageState.UNAVAILABLE,
            saleN: 12,
            rateN: 12,
            asking: MarketMetricAskingAvailability.AVAILABLE).Apply();
        Check(unavailable.CoverageReason == "COVERAGE_NOT_COMPLETE", "UNAVAILABLE coverage uses COVERAGE_NOT_COMPLETE");
        Check(unavailable.SaleDocumentCount.State == "UNAVAILABLE"
              && unavailable.SaleDocumentCount.Value is null
              && unavailable.SaleDocumentCount.Reason == "COVERAGE_NOT_COMPLETE"
              && unavailable.SaleDocumentCount.DenominatorN is null,
            "UNAVAILABLE coverage count is null/UNAVAILABLE with the coverage reason and no denominator");
        Check(unavailable.RegisteredRate.State == "UNAVAILABLE"
              && !unavailable.RegisteredRate.Suppressed
              && unavailable.RegisteredRate.N is null
              && unavailable.RegisteredRate.Reason == "COVERAGE_NOT_COMPLETE",
            "UNAVAILABLE coverage rate is null/UNAVAILABLE, suppressed false, reason COVERAGE_NOT_COMPLETE");
        Check(unavailable.Asr.State == "UNAVAILABLE" && unavailable.Asr.Suppressed
              && unavailable.Asr.Reason == "COVERAGE_NOT_COMPLETE",
            "UNAVAILABLE coverage withholds an otherwise available ASR");
        Check(unavailable.Asking.State == "UNAVAILABLE" && unavailable.Asking.Suppressed
              && unavailable.Asking.Reason == "COVERAGE_NOT_COMPLETE",
            "UNAVAILABLE coverage withholds an otherwise available asking");
        Check(unavailable.AnyMeasureSuppressed, "UNAVAILABLE coverage suppresses every measure");
        Throws<InvalidOperationException>("UNAVAILABLE coverage blocks both consumer gates",
            () =>
            {
                RequireReportedCount(unavailable.SaleDocumentCount);
                RequireRateMetrics(unavailable.RegisteredRate);
            });

        // ---- Coverage PARTIAL: suppressed, never zero ----

        var partial = Input(
            coverage: MarketMetricCoverageState.PARTIAL,
            saleN: 12,
            rateN: 12,
            asking: MarketMetricAskingAvailability.AVAILABLE).Apply();
        Check(partial.CoverageReason == "COVERAGE_PARTIAL", "PARTIAL coverage uses COVERAGE_PARTIAL");
        Check(partial.SaleDocumentCount.State == "SUPPRESSED"
              && partial.SaleDocumentCount.Value is null
              && partial.SaleDocumentCount.Reason == "COVERAGE_PARTIAL"
              && partial.SaleDocumentCount.DenominatorN is null,
            "PARTIAL coverage count is null/SUPPRESSED with COVERAGE_PARTIAL and no denominator");
        Check(partial.RegisteredRate.State == "SUPPRESSED"
              && partial.RegisteredRate.Suppressed
              && partial.RegisteredRate.N is null
              && partial.RegisteredRate.Reason == "COVERAGE_PARTIAL",
            "PARTIAL coverage rate is null/SUPPRESSED with COVERAGE_PARTIAL");
        Check(partial.Asr.State == "UNAVAILABLE" && partial.Asr.Suppressed
              && partial.Asking.State == "UNAVAILABLE" && partial.Asking.Suppressed,
            "PARTIAL coverage withholds ASR and asking even when disclosed");
        Throws<InvalidOperationException>("PARTIAL coverage blocks both consumer gates",
            () =>
            {
                RequireReportedCount(partial.SaleDocumentCount);
                RequireRateMetrics(partial.RegisteredRate);
            });

        // ---- Coverage RESTRICTED: suppressed, NOT_INDEXED preserved ----

        var restricted = Input(
            coverage: MarketMetricCoverageState.RESTRICTED,
            saleN: 12,
            rateN: 12,
            asr: MarketMetricAsrAvailability.NOT_INDEXED,
            asrReason: "Synthetic registry index has no ASR zone row for this listing or locality.",
            asking: MarketMetricAskingAvailability.AVAILABLE).Apply();
        Check(restricted.CoverageReason == "COVERAGE_RESTRICTED", "RESTRICTED coverage uses COVERAGE_RESTRICTED");
        Check(restricted.SaleDocumentCount.State == "SUPPRESSED"
              && restricted.SaleDocumentCount.Value is null
              && restricted.SaleDocumentCount.Reason == "COVERAGE_RESTRICTED",
            "RESTRICTED coverage count is null/SUPPRESSED with COVERAGE_RESTRICTED");
        Check(restricted.RegisteredRate.State == "SUPPRESSED"
              && restricted.RegisteredRate.Suppressed
              && restricted.RegisteredRate.N is null
              && restricted.RegisteredRate.Reason == "COVERAGE_RESTRICTED",
            "RESTRICTED coverage rate is null/SUPPRESSED with COVERAGE_RESTRICTED");
        Check(restricted.Asr.State == "NOT_INDEXED" && !restricted.Asr.Suppressed,
            "RESTRICTED preserves the distinct NOT_INDEXED ASR shape without releasing a value");
        Check(restricted.Asking.State == "UNAVAILABLE" && restricted.Asking.Suppressed,
            "RESTRICTED withholds an otherwise available asking");
        Throws<InvalidOperationException>("RESTRICTED coverage blocks both consumer gates",
            () =>
            {
                RequireReportedCount(restricted.SaleDocumentCount);
                RequireRateMetrics(restricted.RegisteredRate);
            });

        // A NOT_INDEXED ASR under complete coverage stays NOT_INDEXED, never zero.
        var notIndexed = Input(
            MarketMetricCoverageState.RECORDED_COUNT, 12, 12,
            MarketMetricAsrAvailability.NOT_INDEXED,
            "Synthetic registry index has no ASR zone row for this listing or locality.",
            MarketMetricAskingAvailability.UNAVAILABLE,
            "No synthetic asking disclosure exists for this covered fixture.").Apply();
        Check(notIndexed.Asr.State == "NOT_INDEXED" && !notIndexed.Asr.Suppressed,
            "complete coverage preserves NOT_INDEXED for ASR");
        Check(notIndexed.Asking.State == "UNAVAILABLE" && !notIndexed.Asking.Suppressed,
            "complete coverage preserves asking UNAVAILABLE with its own reason");
        Check(notIndexed.RegisteredRate.State == "AVAILABLE",
            "ASR NOT_INDEXED does not suppress an adequate registered rate");

        // ---- Independence: every combination of measure availability ----

        var rateAvailableAsrMissing = Input(
            MarketMetricCoverageState.RECORDED_COUNT, 12, 12,
            MarketMetricAsrAvailability.UNAVAILABLE,
            "Missing synthetic ASR zone coverage for this preview fixture or locality",
            MarketMetricAskingAvailability.AVAILABLE).Apply();
        Check(rateAvailableAsrMissing.RegisteredRate.State == "AVAILABLE"
              && rateAvailableAsrMissing.Asr.State == "UNAVAILABLE"
              && !rateAvailableAsrMissing.Asr.Suppressed
              && rateAvailableAsrMissing.Asr.Reason == "Missing synthetic ASR zone coverage for this preview fixture or locality",
            "available price coexists with an independent UNAVAILABLE ASR and its own reason");
        Check(rateAvailableAsrMissing.Asking.State == "AVAILABLE",
            "available price coexists with an independent AVAILABLE asking");

        var rateThinAsrAvailable = Input(MarketMetricCoverageState.RECORDED_COUNT, 9, 9).Apply();
        Check(rateThinAsrAvailable.RegisteredRate.State == "SUPPRESSED"
              && rateThinAsrAvailable.Asr.State == "AVAILABLE"
              && rateThinAsrAvailable.Asking.State == "AVAILABLE",
            "thin price does not infer or suppress either independent point disclosure");

        var countReportedRateThinAsrMissing = Input(
            MarketMetricCoverageState.RECORDED_COUNT, 12, 9,
            MarketMetricAsrAvailability.UNAVAILABLE,
            "Missing synthetic ASR zone coverage for this preview fixture or locality",
            MarketMetricAskingAvailability.UNAVAILABLE,
            "No synthetic asking disclosure exists for this covered fixture.").Apply();
        Check(countReportedRateThinAsrMissing.SaleDocumentCount.Value == 12
              && countReportedRateThinAsrMissing.RegisteredRate.State == "SUPPRESSED"
              && countReportedRateThinAsrMissing.Asr.State == "UNAVAILABLE"
              && countReportedRateThinAsrMissing.Asking.State == "UNAVAILABLE",
            "count/price/ASR/asking are four independent decisions, not one aggregate flag");

        // ---- Input validation: closed rejection codes ----

        Throws<ArgumentException>("negative sale count is rejected",
            () => Input(MarketMetricCoverageState.RECORDED_COUNT, -1, 0).Apply());
        Throws<ArgumentException>("negative rate count is rejected",
            () => Input(MarketMetricCoverageState.RECORDED_COUNT, 12, -1).Apply());
        Throws<ArgumentException>("rate count above sale count is rejected",
            () => Input(MarketMetricCoverageState.RECORDED_COUNT, 5, 6).Apply());
        Throws<ArgumentException>("ZERO_RECORDED with a non-zero sale count is rejected",
            () => Input(MarketMetricCoverageState.ZERO_RECORDED, 1, 0).Apply());
        Throws<ArgumentException>("ZERO_RECORDED with a non-zero rate count is rejected",
            () => Input(MarketMetricCoverageState.ZERO_RECORDED, 0, 1).Apply());
        Throws<ArgumentException>("RECORDED_COUNT with zero sale documents is rejected",
            () => Input(MarketMetricCoverageState.RECORDED_COUNT, 0, 0).Apply());
        Throws<ArgumentException>("missing ASR reason is rejected",
            () => new MarketMetricSuppressionInput(
                MarketMetricCoverageState.RECORDED_COUNT, 12, 12,
                MarketMetricAsrAvailability.UNAVAILABLE, null,
                MarketMetricAskingAvailability.AVAILABLE, null).Apply());
        Throws<ArgumentException>("missing asking reason is rejected",
            () => new MarketMetricSuppressionInput(
                MarketMetricCoverageState.RECORDED_COUNT, 12, 12,
                MarketMetricAsrAvailability.AVAILABLE, null,
                MarketMetricAskingAvailability.UNAVAILABLE, null).Apply());
        Throws<ArgumentNullException>("null input is rejected",
            () => MarketMetricSuppression.Apply(null!));

        // Invalid results are rejected rather than silently accepted.
        Throws<InvalidOperationException>("a zero count outside ZERO_RECORDED is rejected",
            () => new MarketMetricSuppressionResult(
                MarketMetricCoverageState.RECORDED_COUNT,
                null,
                new MarketMetricSaleDocumentCount(
                    "sale_document_count",
                    "distinct_sale_document_key_count",
                    0,
                    "REPORTED",
                    null,
                    0),
                new MarketMetricRegisteredRate(
                    "registered_rate",
                    "rate_eligible_document_count",
                    10,
                    false,
                    "AVAILABLE",
                    null,
                    MarketMetricSuppressionThresholds.Synthetic()),
                new MarketMetricPointDisclosure(
                    "asr_guidance", "none_point_disclosure", "AVAILABLE", false, null),
                new MarketMetricPointDisclosure(
                    "listing_asking", "none_point_disclosure", "AVAILABLE", false, null)).Validate());

        // ---- Determinism ----

        var first = Input(MarketMetricCoverageState.RECORDED_COUNT, 9, 9).Apply();
        var second = Input(MarketMetricCoverageState.RECORDED_COUNT, 9, 9).Apply();
        Check(first == second, "identical inputs produce equal results (deterministic, no randomness)");
        Check(first.GetHashCode() == second.GetHashCode(), "equal results share deterministic hash codes");

        // ---- Accepted contract goldens validated offline ----

        var repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview",
                    "MARKET_SAMPLE_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }

        Check(!string.IsNullOrWhiteSpace(repoRoot), "MARKET_SAMPLE_PREVIEW_CONTRACT.json is discoverable offline");
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("Market sample contract not found; set PROPERTY_REPO_ROOT.");

        var contract = JsonNode.Parse(await File.ReadAllTextAsync(
            Path.Combine(repoRoot, "contracts", "api-preview", "MARKET_SAMPLE_PREVIEW_CONTRACT.json"),
            cancellationToken))!;
        var units = contract["units"]!;
        var proposed = units["proposedThresholds"]!;
        Check(Int(proposed["priceMinN"]) == 10 && Int(proposed["countMinN"]) == 5,
            "contract proposed thresholds are price 10 / count 5");
        Check(Str(proposed["status"]) == "SYNTHETIC_FIXTURE_PROPOSAL_NOT_APPROVED_METHODOLOGY",
            "contract proposed thresholds are labelled proposal-only, not approved methodology");
        var rateThresholds = contract["aggregateSchema"]!["registeredRate"]!["thresholds"]!;
        Check(Str(rateThresholds["policy"]) == MarketMetricSuppressionLimits.ThresholdPolicy,
            "contract rate threshold policy label matches the implementation");
        var rules = contract["suppressionRules"]!;
        Check(Int(rules["priceMinN"]) == 10 && Int(rules["countMinN"]) == 5,
            "contract suppression rules carry the same 10/5 fixture floors");
        var privacyPromise = Str(rules["noPrivacyPromise"]);
        Check(privacyPromise is not null
              && privacyPromise.Contains("not a promise", StringComparison.OrdinalIgnoreCase),
            "contract records that suppression is not a privacy promise");

        var examples = contract["examples"] as JsonArray
            ?? throw new InvalidOperationException("Contract has no examples array");
        Check(examples.Count == 5, "accepted contract carries five golden examples");

        foreach (var example in examples)
        {
            if (example is null)
                throw new InvalidOperationException("Contract contains a null example");

            var payload = example["payload"] ?? throw new InvalidOperationException("Example has no payload");
            var coverageState = Str(payload["coverage"]?["state"]) ?? throw new InvalidOperationException("Example has no coverage state");
            var saleCount = payload["saleDocumentCount"]!;
            var rate = payload["registeredRate"]!;
            var asr = payload["asr"]!;
            var asking = payload["asking"]!;

            var input = new MarketMetricSuppressionInput(
                Enum.Parse<MarketMetricCoverageState>(coverageState, ignoreCase: true),
                Int(saleCount["n"]) ?? 0,
                Int(rate["n"]) ?? 0,
                ParseAsr(Str(asr["state"])!),
                Str(asr["reason"]),
                Str(asking["state"]) == "AVAILABLE"
                    ? MarketMetricAskingAvailability.AVAILABLE
                    : MarketMetricAskingAvailability.UNAVAILABLE,
                Str(asking["reason"]));

            var result = input.Apply();
            var label = Str(example["id"]) ?? "example";

            Check(result.SaleDocumentCount.Value == Int(saleCount["value"]),
                $"{label}: count value matches the contract golden");
            Check(result.SaleDocumentCount.State == Str(saleCount["state"]),
                $"{label}: count state matches the contract golden");
            Check(result.SaleDocumentCount.Reason == Str(saleCount["reason"]),
                $"{label}: count reason matches the contract golden");
            Check(result.SaleDocumentCount.DenominatorN == Int(saleCount["n"]),
                $"{label}: count denominator n matches the contract golden");
            Check(result.RegisteredRate.State == Str(rate["state"]),
                $"{label}: rate state matches the contract golden");
            Check(result.RegisteredRate.Suppressed == Bool(rate["suppressed"]),
                $"{label}: rate suppressed flag matches the contract golden");
            Check(result.RegisteredRate.Reason == Str(rate["reason"]),
                $"{label}: rate reason matches the contract golden");
            Check(result.RegisteredRate.N == Int(rate["n"]),
                $"{label}: rate denominator n matches the contract golden");
            Check(result.Asr.State == Str(asr["state"]),
                $"{label}: ASR state matches the contract golden");
            Check(result.Asking.State == Str(asking["state"]),
                $"{label}: asking state matches the contract golden");

            // Non-coercion over every golden: no metric value is released on a
            // suppressed/unavailable measure, and zero never appears outside an
            // exact ZERO_RECORDED count.
            if (Str(rate["state"]) != "AVAILABLE")
                Check(result.RegisteredRate.State != "AVAILABLE",
                    $"{label}: a non-available rate never becomes AVAILABLE");
            if (Str(saleCount["state"]) != "REPORTED")
                Check(result.SaleDocumentCount.Value is null,
                    $"{label}: a non-reported count never carries a value");
            if (Str(payload["coverage"]!["state"]) != "ZERO_RECORDED")
                Check(result.SaleDocumentCount.Value != 0,
                    $"{label}: zero is not used outside an exact ZERO_RECORDED count");
        }

        // The five goldens must include the required boundary cases explicitly.
        static JsonNode? Assertions(JsonNode? example) => example?["expect"]?["assertions"];

        Check(examples.Any(e => Int(Assertions(e)?["registeredRate.n"]) == 9),
            "contract includes the n=9 thin-price golden");
        Check(examples.Any(e => Int(Assertions(e)?["registeredRate.n"]) == 12),
            "contract includes the n=12 adequate-price golden");
        Check(examples.Any(e => Str(Assertions(e)?["coverage.state"]) == "ZERO_RECORDED"),
            "contract includes the exact ZERO_RECORDED golden");
        Check(examples.Any(e => Str(Assertions(e)?["coverage.state"]) == "UNAVAILABLE"),
            "contract includes the UNAVAILABLE coverage golden");
        Check(examples.Any(e => Str(Assertions(e)?["coverage.state"]) == "RESTRICTED"),
            "contract includes the RESTRICTED coverage golden");

        return checks;
    }
}