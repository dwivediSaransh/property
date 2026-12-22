using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-103 checks: the pure eligibility classifier over the accepted
// MHP-NET-102 typed request. Exercises every closed MHP-NET-101 eligibility rule
// and reason code against the contract JSON, all eight document kinds, bundle and
// fractional allocation states, explicit supersession chains, duplicate
// documentKey dedup, rate-sample exclusion precedence, envelope rejection,
// determinism, order independence, immutability and the absence of any
// suppression/threshold behaviour (that is a later slice). No HTTP endpoint, live
// source, provider, persistence, entitlement, title inference, property-count
// inference, deployment or client cutover is exercised here.
public static class MarketSampleEligibilityChecks
{
    private static readonly DateOnly AsOf = new(2026, 12, 22);
    private static readonly DateOnly WindowFrom = new(2026, 1, 1);
    private static readonly DateOnly WindowTo = new(2026, 12, 31);

    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        static string[] Strings(JsonNode? node) =>
            node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();

        static JsonObject Object(JsonNode? node) => node!.AsObject();

        // ---------- contract parity ----------
        var repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null
                   && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview",
                       "MARKET_SAMPLE_PREVIEW_CONTRACT.json")))
            {
                dir = dir.Parent;
            }

            repoRoot = dir?.FullName;
        }

        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("MHP-NET-101 contract not found; set PROPERTY_REPO_ROOT");

        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "MARKET_SAMPLE_PREVIEW_CONTRACT.json");
        var contract = Object(JsonNode.Parse(
            await File.ReadAllTextAsync(contractPath, cancellationToken)));

        var contractReasons = Strings(contract["eligibilityRules"]?["reasonCodes"]);
        Check(contractReasons.Length == 7, "contract declares seven eligibility reason codes");
        Check(contractReasons.Distinct(StringComparer.Ordinal).Count() == 7,
              "contract eligibility reason codes are unique");
        Check(Strings(contract["closedEnums"]?["eligibilityReasons"]).SequenceEqual(contractReasons,
                      StringComparer.Ordinal),
              "closed eligibilityReasons enum equals eligibilityRules.reasonCodes");
        Check(Strings(contract["eligibilityRules"]?["countRules"]).Length == 7,
              "contract countRules carry seven clauses");
        Check(Strings(contract["eligibilityRules"]?["rateRules"]).Length == 5,
              "contract rateRules carry five clauses");
        Check(MarketSampleLimits.EligibilityReasons.SequenceEqual(contractReasons, StringComparer.Ordinal),
              "domain eligibility vocabulary equals the contract order and content");
        Check(MarketSampleEligibilityReasons.All.SequenceEqual(contractReasons, StringComparer.Ordinal),
              "classifier reason vocabulary equals the contract order and content");
        Check(MarketSampleEligibilityReasons.All.Distinct(StringComparer.Ordinal).Count() == 7,
              "classifier reason codes are unique");
        Check(MarketSampleLimits.ImplementedStory == "MHP-NET-102",
              "predecessor domain still names the accepted MHP-NET-102 implementation");

        // The classifier emits no code outside the closed set, in any fixture below.
        var closedReasons = new HashSet<string>(contractReasons, StringComparer.Ordinal);

        // ---------- fixtures and builders ----------
        static MarketSampleGeography Geography(
            string sro = "SRO-PUNE-HAVELI-01",
            string district = "Pune",
            string taluka = "Haveli",
            string? locality = null) => new(sro, district, taluka, locality);

        static MarketSampleArea Area(decimal value, string unit, string basis) => new(value, unit, basis);

        static MarketSampleDocument Document(
            string id,
            string key,
            string kind = MarketSampleLimits.DocumentKindSale,
            DateOnly? registrationDate = null,
            MarketSampleConsideration? consideration = null,
            MarketSampleArea? area = null,
            string propertyClass = MarketSampleLimits.PropertyClassResaleFlat,
            MarketSampleGeography? geography = null,
            string[]? fixtures = null,
            bool isBundle = false,
            string allocationStatus = "ALLOCATABLE",
            decimal? fractionalShare = null,
            string? supersedes = null,
            int jointPartyCount = 1) =>
            new(
                DocumentId: id,
                DocumentKey: key,
                DocumentKind: kind,
                RegistrationDate: registrationDate ?? new DateOnly(2026, 6, 1),
                Consideration: consideration ?? MarketSampleConsideration.Disclosed(8000),
                Area: area ?? Area(750m, "SqFt", "CARPET_SQFT"),
                PropertyClass: propertyClass,
                Geography: geography ?? Geography(),
                SourceFixtureIds: (fixtures ?? new[] { "SYN-MKT-" + key }).ToImmutableArray(),
                Bundle: new MarketSampleBundle(isBundle, allocationStatus),
                FractionalShare: fractionalShare,
                Supersedes: supersedes,
                JointPartyCount: jointPartyCount);

        static MarketSampleRequest Request(params MarketSampleDocument[] documents) =>
            new(
                Scope: new MarketSampleScope(
                    MarketSampleLimits.PropertyClassResaleFlat,
                    MarketSampleLimits.AreaBasisCarpetSqft,
                    Geography()),
                Window: new MarketSampleWindow(WindowFrom, WindowTo),
                Documents: documents.ToImmutableArray(),
                AsOf: AsOf,
                Locale: MarketSampleLimits.LocaleEn);

        static MarketSampleEligibilityResult Classify(MarketSampleDocument[] documents) =>
            MarketSampleEligibility.Classify(Request(documents));

        static MarketSampleDocumentEligibility Decision(MarketSampleEligibilityResult eligibility, string documentId) =>
            eligibility.Documents.FirstOrDefault(document => document.DocumentId == documentId)
            ?? throw new InvalidOperationException("missing decision for " + documentId);

        static List<string> Reasons(MarketSampleEligibilityResult eligibility) =>
            eligibility.Documents
                .Where(document => document.ExclusionReason is not null)
                .Select(document => document.ExclusionReason!)
                .ToList();

        static int DistinctKeys(MarketSampleEligibilityResult eligibility, Func<MarketSampleDocumentEligibility, bool> predicate)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var document in eligibility.Documents)
            {
                if (predicate(document))
                    keys.Add(document.DocumentKey);
            }

            return keys.Count;
        }

        static MarketSampleDocument[] Cohort(int count, string prefix = "K")
        {
            var documents = new MarketSampleDocument[count];
            for (var index = 0; index < count; index++)
                documents[index] = Document($"{prefix}{index + 1:D3}", $"{prefix}{index + 1:D3}");
            return documents;
        }

        // ---------- contract fixture scenarios ----------
        var adequate = Classify(Cohort(12));
        Check(adequate.RequestAccepted, "adequate cohort request is accepted");
        Check(!adequate.IsRejected, "adequate cohort is not rejected");
        Check(adequate.DistinctSaleDocumentKeyCount == 12, "adequate cohort counts 12 distinct sale keys");
        Check(adequate.RateEligibleDocumentKeyCount == 12, "adequate cohort rate-samples 12 keys");
        Check(adequate.Documents.All(document => document.IsSaleAndRateEligible),
              "adequate cohort decisions are fully eligible with no reasons");
        Check(Reasons(adequate).Count == 0, "adequate cohort emits no exclusion reason");

        var thin = Classify(Cohort(9));
        Check(thin.DistinctSaleDocumentKeyCount == 9, "negative thin cohort counts 9 distinct sale keys");
        Check(thin.RateEligibleDocumentKeyCount == 9,
              "negative thin cohort rate-samples 9 keys without classifier suppression");
        Check(thin.Documents.All(document => document.IsSaleAndRateEligible),
              "negative thin cohort has no classifier exclusions");

        var empty = Classify(Array.Empty<MarketSampleDocument>());
        Check(empty.RequestAccepted, "empty document window is accepted as a valid synthetic request");
        Check(empty.DistinctSaleDocumentKeyCount == 0 && empty.RateEligibleDocumentKeyCount == 0,
              "empty document window counts zero sale and rate keys");
        Check(empty.Documents.Count == 0, "empty document window yields no decisions");

        // Contract fixture counts are the classifier counts for same-shape cohorts.
        Check(adequate.DistinctSaleDocumentKeyCount == 12
              && adequate.RateEligibleDocumentKeyCount == 12,
              "adequate fixture scenario matches contract documentCount and rateEligibleCount");
        Check(thin.DistinctSaleDocumentKeyCount == 9
              && thin.RateEligibleDocumentKeyCount == 9,
              "negative fixture scenario matches contract documentCount and rateEligibleCount");

        // Namespace rule: SYN-ASR-* is a different fixture family and must never
        // be joined into a market document.
        var wrongFamily = Document("W1", "K1", fixtures: new[] { "SYN-ASR-WAKAD" });
        var wrongFamilyResult = MarketSampleEligibility.Classify(Request(wrongFamily));
        Check(wrongFamilyResult.IsRejected, "non-market fixture family is rejected at the envelope");
        Check(wrongFamilyResult.Reason == MarketSampleErrorCodes.InvalidQuery,
              "non-market fixture family rejection uses the closed INVALID_QUERY code");
        Check(wrongFamilyResult.DistinctSaleDocumentKeyCount == 0
              && wrongFamilyResult.RateEligibleDocumentKeyCount == 0,
              "rejected non-market fixture family counts zero keys");

        // ---------- closed document kinds ----------
        string[] nonSaleKinds =
        [
            MarketSampleLimits.DocumentKindMortgage,
            MarketSampleLimits.DocumentKindRelease,
            MarketSampleLimits.DocumentKindLease,
            MarketSampleLimits.DocumentKindCharge,
            MarketSampleLimits.DocumentKindGift,
            MarketSampleLimits.DocumentKindPoaExecution,
            MarketSampleLimits.DocumentKindPartition,
        ];

        foreach (var kind in nonSaleKinds)
        {
            var kindResult = Classify(new[]
            {
                Document("N1", "K1", kind),
                Document("N2", "K2"),
            });

            Check(!kindResult.Documents[0].CountsAsSaleDocument,
                  $"{kind} does not count as a sale document");
            Check(!kindResult.Documents[0].RateEligible, $"{kind} is not rate eligible");
            Check(kindResult.Documents[0].ExclusionReason == MarketSampleEligibilityReasons.ExcludedDocumentKind,
                  $"{kind} uses EXCLUDED_DOCUMENT_KIND");
            Check(kindResult.DistinctSaleDocumentKeyCount == 1 && kindResult.RateEligibleDocumentKeyCount == 1,
                  $"{kind} leaves the eligible sale cohort unchanged");
            Check(closedReasons.Contains(kindResult.Documents[0].ExclusionReason!),
                  $"{kind} reason is in the closed contract set");
        }

        var gift = Classify(new[] { Document("G1", "K1", MarketSampleLimits.DocumentKindGift) });
        Check(gift.DistinctSaleDocumentKeyCount == 0 && gift.RateEligibleDocumentKeyCount == 0,
              "gift deed is excluded from both count and rate");
        Check(gift.Documents[0].ExclusionReason == MarketSampleEligibilityReasons.ExcludedDocumentKind,
              "gift deed carries EXCLUDED_DOCUMENT_KIND");

        var mortgage = Classify(new[] { Document("M1", "K1", MarketSampleLimits.DocumentKindMortgage) });
        Check(mortgage.DistinctSaleDocumentKeyCount == 0,
              "mortgage deed is excluded from the sale count");

        var lease = Classify(new[] { Document("L1", "K1", MarketSampleLimits.DocumentKindLease) });
        Check(lease.RateEligibleDocumentKeyCount == 0, "lease deed is excluded from the rate sample");

        var poa = Classify(new[] { Document("P1", "K1", MarketSampleLimits.DocumentKindPoaExecution) });
        Check(poa.DistinctSaleDocumentKeyCount == 0, "POA execution is excluded from the sale count");

        var partition = Classify(new[] { Document("T1", "K1", MarketSampleLimits.DocumentKindPartition) });
        Check(partition.DistinctSaleDocumentKeyCount == 0, "partition deed is excluded from the sale count");

        var release = Classify(new[] { Document("R1", "K1", MarketSampleLimits.DocumentKindRelease) });
        Check(release.DistinctSaleDocumentKeyCount == 0, "release deed is excluded from the sale count");

        var charge = Classify(new[] { Document("C1", "K1", MarketSampleLimits.DocumentKindCharge) });
        Check(charge.DistinctSaleDocumentKeyCount == 0, "charge deed is excluded from the sale count");

        var unknownKind = Classify(new[] { Document("U1", "K1", "SOME_UNRECOGNISED_KIND") });
        Check(unknownKind.DistinctSaleDocumentKeyCount == 0,
              "unlisted document kind is excluded rather than assumed");
        Check(unknownKind.Documents[0].ExclusionReason == MarketSampleEligibilityReasons.ExcludedDocumentKind,
              "unlisted document kind uses EXCLUDED_DOCUMENT_KIND");

        var lowerCaseKind = Classify(new[] { Document("Lc1", "K1", "sale_deed") });
        Check(lowerCaseKind.DistinctSaleDocumentKeyCount == 0,
              "document kind is case-sensitive and never fuzzy-matched");

        var sale = Classify(new[] { Document("S1", "K1") });
        Check(sale.DistinctSaleDocumentKeyCount == 1 && sale.RateEligibleDocumentKeyCount == 1,
              "SALE_DEED counts and rate-samples when otherwise eligible");

        // ---------- bundle allocation states ----------
        var bundleAllocatable = Classify(new[]
        {
            Document("B1", "K1", isBundle: true, allocationStatus: "ALLOCATABLE"),
            Document("B2", "K2"),
        });
        Check(bundleAllocatable.DistinctSaleDocumentKeyCount == 2,
              "ALLOCATABLE bundle counts once");
        Check(bundleAllocatable.RateEligibleDocumentKeyCount == 2,
              "ALLOCATABLE bundle rate-samples once");

        var bundleUnallocatable = Classify(new[]
        {
            Document("U1", "K1", isBundle: true, allocationStatus: "UNALLOCATABLE"),
            Document("U2", "K2"),
        });
        Check(bundleUnallocatable.DistinctSaleDocumentKeyCount == 1,
              "UNALLOCATABLE bundle is excluded from the count");
        Check(bundleUnallocatable.RateEligibleDocumentKeyCount == 1,
              "UNALLOCATABLE bundle is excluded from the rate sample");
        Check(bundleUnallocatable.Documents[0].ExclusionReason
              == MarketSampleEligibilityReasons.ExcludedBundleUnallocatable,
              "UNALLOCATABLE bundle uses EXCLUDED_BUNDLE_UNALLOCATABLE");

        var bundleUnknown = Classify(new[]
        {
            Document("X1", "K1", isBundle: true, allocationStatus: "UNKNOWN"),
            Document("X2", "K2"),
        });
        Check(bundleUnknown.DistinctSaleDocumentKeyCount == 1,
              "UNKNOWN bundle is excluded under the literal contract bundle clause");
        Check(bundleUnknown.Documents[0].ExclusionReason
              == MarketSampleEligibilityReasons.ExcludedBundleUnallocatable,
              "UNKNOWN bundle uses EXCLUDED_BUNDLE_UNALLOCATABLE");

        var plainUnallocatable = Classify(new[]
        {
            Document("Y1", "K1", isBundle: false, allocationStatus: "UNALLOCATABLE"),
            Document("Y2", "K2"),
        });
        Check(plainUnallocatable.DistinctSaleDocumentKeyCount == 1,
              "a non-bundle record asserting UNALLOCATABLE is excluded as unallocatable");
        Check(plainUnallocatable.Documents[0].ExclusionReason
              == MarketSampleEligibilityReasons.ExcludedBundleUnallocatable,
              "non-bundle UNALLOCATABLE uses EXCLUDED_BUNDLE_UNALLOCATABLE");

        var plainUnknown = Classify(new[]
        {
            Document("Z1", "K1", isBundle: false, allocationStatus: "UNKNOWN"),
            Document("Z2", "K2"),
        });
        Check(plainUnknown.DistinctSaleDocumentKeyCount == 2,
              "a non-bundle record with UNKNOWN allocation carries no allocation claim and counts");

        // ---------- fractional shares ----------
        var fractional = Classify(new[]
        {
            Document("F1", "K1", fractionalShare: 0.25m),
            Document("F2", "K2"),
        });
        Check(fractional.DistinctSaleDocumentKeyCount == 2 && fractional.RateEligibleDocumentKeyCount == 2,
              "valid fractional share counts and rate-samples");

        var fractionalWhole = Classify(new[] { Document("F3", "K1", fractionalShare: 1m) });
        Check(fractionalWhole.DistinctSaleDocumentKeyCount == 1,
              "fractional share of exactly one is allowed");

        var fractionalNull = Classify(new[] { Document("F4", "K1", fractionalShare: null) });
        Check(fractionalNull.DistinctSaleDocumentKeyCount == 1,
              "absent fractional share means a whole record and counts");

        foreach (var invalidShare in new decimal?[] { 0m, 1.5m, -0.5m })
        {
            var text = invalidShare.HasValue
                ? invalidShare.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : "null";
            var invalid = Classify(new[]
            {
                Document("I1", "K1", fractionalShare: invalidShare),
                Document("I2", "K2"),
            });
            Check(!invalid.Documents[0].CountsAsSaleDocument,
                  $"fractional share {text} is excluded");
            Check(!invalid.Documents[0].RateEligible,
                  $"fractional share {text} is not rate eligible");
            Check(invalid.Documents[0].ExclusionReason
                  == MarketSampleEligibilityReasons.ExcludedFractionalUnallocatable,
                  $"fractional share {text} uses EXCLUDED_FRACTIONAL_UNALLOCATABLE");
            Check(invalid.DistinctSaleDocumentKeyCount == 1,
                  $"fractional share {text} leaves the cohort unchanged");
        }

        // ---------- explicit supersession ----------
        var superseded = Classify(new[]
        {
            Document("OLD1", "K1", supersedes: null),
            Document("NEW1", "K2", supersedes: "K1"),
        });
        Check(superseded.DistinctSaleDocumentKeyCount == 1,
              "explicit supersession counts only the terminal document");
        Check(superseded.RateEligibleDocumentKeyCount == 1,
              "explicit supersession leaves one rate-eligible key");
        Check(Decision(superseded, "OLD1").ExclusionReason
              == MarketSampleEligibilityReasons.ExcludedSupersededDocument,
              "superseded document uses EXCLUDED_SUPERSEDED_DOCUMENT");
        Check(Decision(superseded, "NEW1").IsSaleAndRateEligible,
              "superseding document is fully eligible");

        var chain = Classify(new[]
        {
            Document("A1", "K1"),
            Document("B1", "K2", supersedes: "K1"),
            Document("C1", "K3", supersedes: "K2"),
        });
        Check(chain.DistinctSaleDocumentKeyCount == 1,
              "supersession chains count only the terminal live document");
        Check(chain.RateEligibleDocumentKeyCount == 1,
              "supersession chains leave one rate-eligible key");
        Check(Decision(chain, "A1").ExclusionReason
              == MarketSampleEligibilityReasons.ExcludedSupersededDocument
              && Decision(chain, "B1").ExclusionReason
                  == MarketSampleEligibilityReasons.ExcludedSupersededDocument,
              "both intermediate chain documents are excluded as superseded");

        var unknownTarget = Classify(new[]
        {
            Document("T1", "K1", supersedes: "DOES-NOT-EXIST"),
            Document("T2", "K2"),
        });
        Check(unknownTarget.DistinctSaleDocumentKeyCount == 2,
              "supersedes naming an unknown key excludes no document");
        Check(unknownTarget.Documents[0].IsSaleAndRateEligible,
              "document superseding an unknown key remains fully eligible");

        var cycle = Classify(new[]
        {
            Document("C1a", "K1", supersedes: "K2"),
            Document("C2a", "K2", supersedes: "K1"),
        });
        Check(cycle.DistinctSaleDocumentKeyCount == 0 && cycle.RateEligibleDocumentKeyCount == 0,
              "supersession cycle excludes every participating key deterministically");
        Check(cycle.Documents.All(document => document.ExclusionReason
              == MarketSampleEligibilityReasons.ExcludedSupersededDocument),
              "cycle participants use EXCLUDED_SUPERSEDED_DOCUMENT");

        var selfSupersede = Classify(new[]
        {
            Document("Z1", "K1", supersedes: "K1"),
            Document("Z2", "K2"),
        });
        Check(selfSupersede.DistinctSaleDocumentKeyCount == 1,
              "a self-referencing document is excluded and does not suppress unrelated keys");
        Check(selfSupersede.Documents[0].ExclusionReason
              == MarketSampleEligibilityReasons.ExcludedSupersededDocument,
              "self-referencing document uses EXCLUDED_SUPERSEDED_DOCUMENT");

        var supersededRateCandidate = Classify(new[]
        {
            Document("SR1", "K1"),
            Document("SR2", "K2", supersedes: "K1"),
        });
        Check(supersededRateCandidate.RateEligibleDocumentKeyCount == 1,
              "a superseded document is removed from the rate sample too");

        var supersededBundle = Classify(new[]
        {
            Document("SB1", "K1", isBundle: true, allocationStatus: "UNALLOCATABLE"),
            Document("SB2", "K2", supersedes: "K1"),
        });
        Check(supersededBundle.Documents[0].ExclusionReason
              == MarketSampleEligibilityReasons.ExcludedSupersededDocument,
              "supersession takes precedence over the bundle exclusion for reporting");
        Check(supersededBundle.DistinctSaleDocumentKeyCount == 1,
              "superseded unallocatable bundle does not reduce the surviving cohort");

        // ---------- duplicate documentKey values ----------
        var duplicateIdentical = Classify(new[]
        {
            Document("D1", "K1"),
            Document("D2", "K1"),
            Document("D3", "K2"),
        });
        Check(duplicateIdentical.DistinctSaleDocumentKeyCount == 2,
              "duplicate documentKey values count once");
        Check(duplicateIdentical.RateEligibleDocumentKeyCount == 2,
              "duplicate documentKey values do not multiply the rate sample");
        Check(duplicateIdentical.Documents.Count == 3,
              "duplicate records remain individually reported for transparency");
        Check(duplicateIdentical.Documents.All(document => document.IsSaleAndRateEligible),
              "identical duplicate records are both eligible at record level");

        var duplicateWithNonSale = Classify(new[]
        {
            Document("DN1", "K1", MarketSampleLimits.DocumentKindGift),
            Document("DN2", "K1"),
            Document("DN3", "K2"),
        });
        Check(duplicateWithNonSale.DistinctSaleDocumentKeyCount == 2,
              "a duplicate key with a sale record counts once");
        Check(duplicateWithNonSale.RateEligibleDocumentKeyCount == 2,
              "duplicate key with a rate-eligible sale record rate-samples once");
        Check(Decision(duplicateWithNonSale, "DN1").ExclusionReason
              == MarketSampleEligibilityReasons.ExcludedDocumentKind,
              "the non-sale duplicate still reports its own exclusion reason");

        var duplicateFive = Classify(new[]
        {
            Document("DF1", "K1"),
            Document("DF2", "K1"),
            Document("DF3", "K1"),
            Document("DF4", "K2"),
            Document("DF5", "K3"),
        });
        Check(duplicateFive.DistinctSaleDocumentKeyCount == 3,
              "many duplicates of three keys still count three");

        // ---------- rate eligibility: consideration ----------
        var suppressedConsideration = Classify(new[]
        {
            Document("CS1", "K1", consideration: MarketSampleConsideration.Suppressed()),
            Document("CS2", "K2"),
        });
        Check(suppressedConsideration.DistinctSaleDocumentKeyCount == 2,
              "SUPPRESSED consideration still counts as a sale document");
        Check(suppressedConsideration.RateEligibleDocumentKeyCount == 1,
              "SUPPRESSED consideration is excluded from the rate sample only");
        Check(Decision(suppressedConsideration, "CS1").ExclusionReason
              == MarketSampleEligibilityReasons.RateExcludedConsiderationSuppressed,
              "SUPPRESSED consideration uses RATE_EXCLUDED_CONSIDERATION_SUPPRESSED");

        var unavailableConsideration = Classify(new[]
        {
            Document("CU1", "K1", consideration: MarketSampleConsideration.Unavailable()),
            Document("CU2", "K2"),
        });
        Check(unavailableConsideration.DistinctSaleDocumentKeyCount == 2,
              "UNAVAILABLE consideration still counts as a sale document");
        Check(unavailableConsideration.RateEligibleDocumentKeyCount == 1,
              "UNAVAILABLE consideration is excluded from the rate sample only");
        Check(Decision(unavailableConsideration, "CU1").ExclusionReason
              == MarketSampleEligibilityReasons.RateExcludedConsiderationUnavailable,
              "UNAVAILABLE consideration uses RATE_EXCLUDED_CONSIDERATION_UNAVAILABLE");

        var mixedConsiderations = Classify(new[]
        {
            Document("CM1", "K1", consideration: MarketSampleConsideration.Suppressed()),
            Document("CM2", "K2", consideration: MarketSampleConsideration.Unavailable()),
            Document("CM3", "K3"),
        });
        Check(mixedConsiderations.DistinctSaleDocumentKeyCount == 3,
              "all three consideration states remain sale documents for the count");
        Check(mixedConsiderations.RateEligibleDocumentKeyCount == 1,
              "only DISCLOSED positive consideration enters the rate sample");
        Check(Reasons(mixedConsiderations).Contains(
                  MarketSampleEligibilityReasons.RateExcludedConsiderationSuppressed),
              "mixed consideration reports the suppressed rate reason");
        Check(Reasons(mixedConsiderations).Contains(
                  MarketSampleEligibilityReasons.RateExcludedConsiderationUnavailable),
              "mixed consideration reports the unavailable rate reason");

        // ---------- rate eligibility: area and basis ----------
        var landArea = Classify(new[]
        {
            Document("LA1", "K1", area: Area(2.5m, "Acre", "LAND_ACRE")),
            Document("LA2", "K2"),
        });
        Check(landArea.RateEligibleDocumentKeyCount == 2,
              "LAND_ACRE with Acre is dimensionally compatible and rate eligible");

        var gunthaArea = Classify(new[]
        {
            Document("GA1", "K1", area: Area(20m, "Guntha", "LAND_GUNTHA")),
        });
        Check(gunthaArea.RateEligibleDocumentKeyCount == 1,
              "LAND_GUNTHA with Guntha is rate eligible");

        var landSqmWithSqFt = Classify(new[]
        {
            Document("LS1", "K1", area: Area(100m, "SqFt", "LAND_SQM")),
        });
        Check(landSqmWithSqFt.RateEligibleDocumentKeyCount == 1,
              "LAND_SQM accepts a compatible SqFt area without conversion");

        var builtupArea = Classify(new[]
        {
            Document("BU1", "K1", area: Area(1200m, "SqFt", "BUILTUP_SQFT")),
        });
        Check(builtupArea.RateEligibleDocumentKeyCount == 1,
              "BUILTUP_SQFT with SqFt is rate eligible");

        var superBuiltupArea = Classify(new[]
        {
            Document("SB1", "K1", area: Area(1500m, "SqFt", "SUPERBUILTUP_SQFT")),
        });
        Check(superBuiltupArea.RateEligibleDocumentKeyCount == 1,
              "SUPERBUILTUP_SQFT with SqFt is rate eligible");

        var incompatibleArea = Classify(new[]
        {
            Document("IA1", "K1", area: Area(750m, "Acre", "CARPET_SQFT")),
            Document("IA2", "K2"),
        });
        Check(incompatibleArea.DistinctSaleDocumentKeyCount == 2,
              "an incompatible area still counts as a sale document");
        Check(incompatibleArea.RateEligibleDocumentKeyCount == 1,
              "an incompatible area is excluded from the rate sample only");
        Check(Decision(incompatibleArea, "IA1").ExclusionReason
              == MarketSampleEligibilityReasons.RateExcludedAreaUnknownOrUnsupported,
              "incompatible basis/unit uses RATE_EXCLUDED_AREA_UNKNOWN_OR_UNSUPPORTED");

        var unknownBasis = Classify(new[]
        {
            Document("UB1", "K1", area: Area(750m, "SqFt", "NOT_A_BASIS")),
        });
        Check(unknownBasis.RateEligibleDocumentKeyCount == 0,
              "an unclosed area basis is not rate eligible");
        Check(unknownBasis.Documents[0].ExclusionReason
              == MarketSampleEligibilityReasons.RateExcludedAreaUnknownOrUnsupported,
              "unclosed basis uses the closed area exclusion reason");

        var negativeArea = Classify(new[]
        {
            Document("NA1", "K1", area: Area(-1m, "SqFt", "CARPET_SQFT")),
        });
        Check(negativeArea.DistinctSaleDocumentKeyCount == 1,
              "a negative area still counts as a sale document per the count rules");
        Check(negativeArea.RateEligibleDocumentKeyCount == 0,
              "a negative area is excluded from the rate sample");
        Check(negativeArea.Documents[0].ExclusionReason
              == MarketSampleEligibilityReasons.RateExcludedAreaUnknownOrUnsupported,
              "negative area uses the closed area exclusion reason");

        var zeroLandArea = Classify(new[]
        {
            Document("ZL1", "K1", area: Area(0m, "SqM", "LAND_SQM")),
        });
        Check(zeroLandArea.RateEligibleDocumentKeyCount == 1,
              "a zero LAND area is non-negative and rate eligible per the contract rule");

        var zeroNonLandArea = Classify(new[]
        {
            Document("ZN1", "K1", area: Area(0m, "SqFt", "CARPET_SQFT")),
        });
        Check(zeroNonLandArea.RateEligibleDocumentKeyCount == 1,
              "zero carpet area is non-negative and rate eligible per the contract rule");

        var usdConsideration = Classify(new[]
        {
            Document("US1", "K1", consideration: new MarketSampleConsideration(8000L, "USD", "DISCLOSED")),
        });
        Check(usdConsideration.RateEligibleDocumentKeyCount == 0,
              "a non-INR disclosed consideration is not rate eligible");
        Check(usdConsideration.Documents[0].ExclusionReason
              == MarketSampleEligibilityReasons.RateExcludedAreaUnknownOrUnsupported,
              "non-INR consideration falls through to the closed area reason");

        // ---------- rate n can be smaller than count n ----------
        var twelveWithTwoSuppressed = Classify(Cohort(10).Concat(new[]
        {
            Document("X1", "K11", consideration: MarketSampleConsideration.Suppressed()),
            Document("X2", "K12", consideration: MarketSampleConsideration.Unavailable()),
        }).ToArray());
        Check(twelveWithTwoSuppressed.DistinctSaleDocumentKeyCount == 12,
              "twelve documents count twelve sale keys");
        Check(twelveWithTwoSuppressed.RateEligibleDocumentKeyCount == 10,
              "rate n is independently smaller when consideration is suppressed or unavailable");

        var fourDisclosedEightSuppressed = Classify(Cohort(4).Concat(
            Cohort(8, "S").Select(document => Document(
                document.DocumentId,
                document.DocumentKey,
                consideration: MarketSampleConsideration.Suppressed()))).ToArray());
        Check(fourDisclosedEightSuppressed.DistinctSaleDocumentKeyCount == 12,
              "twelve documents remain twelve sale keys with eight suppressed considerations");
        Check(fourDisclosedEightSuppressed.RateEligibleDocumentKeyCount == 4,
              "rate n is exactly the disclosed count");

        // ---------- envelope rejections ----------
        var nullRequest = MarketSampleEligibility.Classify(null);
        Check(nullRequest.IsRejected, "null request is rejected rather than throwing");
        Check(nullRequest.Reason == MarketSampleErrorCodes.InvalidQuery,
              "null request uses the closed INVALID_QUERY code");
        Check(nullRequest.Request is null && nullRequest.Documents.Count == 0,
              "rejected request carries no request and no decisions");
        Check(nullRequest.DistinctSaleDocumentKeyCount == 0
              && nullRequest.RateEligibleDocumentKeyCount == 0,
              "rejected request counts zero keys");

        var nullScope = MarketSampleEligibility.Classify(new MarketSampleRequest(
            Scope: null!,
            Window: new MarketSampleWindow(WindowFrom, WindowTo),
            Documents: Array.Empty<MarketSampleDocument>().ToImmutableArray(),
            AsOf: AsOf,
            Locale: MarketSampleLimits.LocaleEn));
        Check(nullScope.IsRejected && nullScope.Reason == MarketSampleErrorCodes.InvalidQuery,
              "null scope is rejected with INVALID_QUERY");

        var defaultDate = Classify(new[]
        {
            Document("DD1", "K1", registrationDate: new DateOnly()),
            Document("DD2", "K2"),
        });
        Check(defaultDate.IsRejected && defaultDate.Reason == MarketSampleErrorCodes.InvalidQuery,
              "a document with a default/missing registration date rejects the envelope");
        Check(defaultDate.DistinctSaleDocumentKeyCount == 0,
              "a missing registration date never produces a partial count");

        var emptyGeography = Classify(new[]
        {
            Document("EG1", "K1", geography: Geography(sro: " ", district: "Pune", taluka: "Haveli")),
            Document("EG2", "K2"),
        });
        Check(emptyGeography.IsRejected && emptyGeography.Reason == MarketSampleErrorCodes.InvalidQuery,
              "an empty SRO code rejects the envelope");

        var emptyDistrict = Classify(new[]
        {
            Document("ED1", "K1", geography: Geography(district: "")),
            Document("ED2", "K2"),
        });
        Check(emptyDistrict.IsRejected && emptyDistrict.Reason == MarketSampleErrorCodes.InvalidQuery,
              "an empty district rejects the envelope");

        var emptyTaluka = Classify(new[]
        {
            Document("ET1", "K1", geography: Geography(taluka: "")),
            Document("ET2", "K2"),
        });
        Check(emptyTaluka.IsRejected && emptyTaluka.Reason == MarketSampleErrorCodes.InvalidQuery,
              "an empty taluka rejects the envelope");

        var emptyFixtures = Classify(new[]
        {
            Document("EF1", "K1", fixtures: Array.Empty<string>()),
            Document("EF2", "K2"),
        });
        Check(emptyFixtures.IsRejected && emptyFixtures.Reason == MarketSampleErrorCodes.InvalidQuery,
              "missing source fixture ids reject the envelope");

        var malformedFixture = Classify(new[]
        {
            Document("MF1", "K1", fixtures: new[] { "REAL-RECORD-1" }),
            Document("MF2", "K2"),
        });
        Check(malformedFixture.IsRejected && malformedFixture.Reason == MarketSampleErrorCodes.InvalidQuery,
              "a malformed/non-synthetic fixture id rejects the envelope");

        var zeroDisclosed = Classify(new[]
        {
            Document("ZD1", "K1", consideration: MarketSampleConsideration.Disclosed(0)),
            Document("ZD2", "K2"),
        });
        Check(zeroDisclosed.IsRejected && zeroDisclosed.Reason == MarketSampleErrorCodes.InvalidQuery,
              "a DISCLOSED zero consideration rejects the envelope");

        var negativeDisclosed = Classify(new[]
        {
            Document("ND1", "K1", consideration: MarketSampleConsideration.Disclosed(-500)),
            Document("ND2", "K2"),
        });
        Check(negativeDisclosed.IsRejected && negativeDisclosed.Reason == MarketSampleErrorCodes.InvalidQuery,
              "a DISCLOSED negative consideration rejects the envelope");

        var blankDocumentId = Classify(new[]
        {
            Document("   ", "K1"),
            Document("BD2", "K2"),
        });
        Check(blankDocumentId.IsRejected && blankDocumentId.Reason == MarketSampleErrorCodes.InvalidQuery,
              "a blank document id rejects the envelope");

        var blankDocumentKey = Classify(new[]
        {
            Document("BK1", "  "),
            Document("BK2", "K2"),
        });
        Check(blankDocumentKey.IsRejected && blankDocumentKey.Reason == MarketSampleErrorCodes.InvalidQuery,
              "a blank document key rejects the envelope");

        // ---------- immutability and determinism ----------
        var source = Cohort(6);
        var sourceRequest = Request(source);
        var snapshot = source.ToArray();
        var result = MarketSampleEligibility.Classify(sourceRequest);
        Check(ReferenceEquals(result.Request, sourceRequest),
              "accepted result returns the validated request by reference");
        var secondResult = MarketSampleEligibility.Classify(sourceRequest);
        Check(ReferenceEquals(secondResult.Request, sourceRequest),
              "repeated classification still returns the same request instance");
        Check(secondResult.DistinctSaleDocumentKeyCount == result.DistinctSaleDocumentKeyCount
              && secondResult.RateEligibleDocumentKeyCount == result.RateEligibleDocumentKeyCount,
              "classification is deterministic across repeated calls");
        Check(result.Documents.Count == source.Length,
              "result keeps one decision per input record");
        Check(!ReferenceEquals(result.Documents, source),
              "result decisions are a new collection, not the input array");
        Check(source.SequenceEqual(snapshot),
              "input documents are not mutated by classification");
        Check(source.All(document => document.SourceFixtureIds.Length == 1),
              "input fixture ids are not mutated by classification");

        var permuted = Classify(source.Reverse().ToArray());
        Check(permuted.DistinctSaleDocumentKeyCount == result.DistinctSaleDocumentKeyCount
              && permuted.RateEligibleDocumentKeyCount == result.RateEligibleDocumentKeyCount,
              "document order does not change aggregate counts");
        var decisionsById = result.Documents.ToDictionary(
            document => document.DocumentId,
            document => document,
            StringComparer.Ordinal);
        Check(permuted.Documents.All(permutedDocument =>
            decisionsById.TryGetValue(permutedDocument.DocumentId, out var original)
            && original.CountsAsSaleDocument == permutedDocument.CountsAsSaleDocument
            && original.RateEligible == permutedDocument.RateEligible
            && original.ExclusionReason == permutedDocument.ExclusionReason),
              "per-record decisions are stable under input reordering");

        var withExpression = source[0] with { FractionalShare = 0.5m };
        var mixed = Request(source.Take(1).Concat(new[] { withExpression }).Concat(source.Skip(1)).ToArray());
        var mixedResult = MarketSampleEligibility.Classify(mixed);
        Check(mixedResult.DistinctSaleDocumentKeyCount == result.DistinctSaleDocumentKeyCount,
              "a with-expression copy does not mutate the original request");
        Check(source[0].FractionalShare is null,
              "the original document keeps its original fractional share");

        // ---------- scope agnosticism / no inference ----------
        var scopeA = MarketSampleEligibility.Classify(new MarketSampleRequest(
            Scope: new MarketSampleScope(
                MarketSampleLimits.PropertyClassPrimaryFlat,
                MarketSampleLimits.AreaBasisLandSqft,
                Geography("SRO-PUNE-CITY-03", "Pune", "City", "Kothrud")),
            Window: new MarketSampleWindow(WindowFrom, WindowTo),
            Documents: Cohort(5).ToImmutableArray(),
            AsOf: AsOf,
            Locale: MarketSampleLimits.LocaleMr));
        Check(scopeA.DistinctSaleDocumentKeyCount == 5 && scopeA.RateEligibleDocumentKeyCount == 5,
              "classifier is scope-agnostic: property class, basis, geography and locale do not change counts");

        var giftHugeAmount = Classify(new[]
        {
            Document("GH1", "K1", kind: MarketSampleLimits.DocumentKindGift,
                consideration: MarketSampleConsideration.Disclosed(10_000_000),
                area: Area(10_000m, "SqFt", "CARPET_SQFT")),
        });
        Check(giftHugeAmount.DistinctSaleDocumentKeyCount == 0,
              "a gift with a huge amount is still excluded; kind is never inferred from amount");

        var saleZeroArea = Classify(new[]
        {
            Document("SZ1", "K1", area: Area(0m, "SqM", "LAND_SQM"),
                consideration: MarketSampleConsideration.Disclosed(1)),
        });
        Check(saleZeroArea.DistinctSaleDocumentKeyCount == 1 && saleZeroArea.RateEligibleDocumentKeyCount == 1,
              "a sale with minimal valid consideration and zero land area is still eligible by explicit fields");

        // ---------- closed result invariants ----------
        foreach (var (label, candidate) in new[]
                 {
                     ("adequate", adequate),
                     ("thin", thin),
                     ("empty", empty),
                     ("gift", gift),
                     ("suppressedConsideration", suppressedConsideration),
                     ("incompatibleArea", incompatibleArea),
                     ("duplicateIdentical", duplicateIdentical),
                     ("superseded", superseded),
                 })
        {
            foreach (var document in candidate.Documents)
            {
                Check(document.ExclusionReason is null
                      == (document.CountsAsSaleDocument && document.RateEligible),
                  $"{label}: reason is null exactly when the record is fully eligible");
                Check(!document.CountsAsSaleDocument || document.RateEligible || document.ExclusionReason is not null,
                  $"{label}: a non-rate record always carries a reason");
                Check(!document.RateEligible || document.CountsAsSaleDocument,
                  $"{label}: a rate-eligible record always counts as a sale document");
                if (document.ExclusionReason is not null)
                    Check(closedReasons.Contains(document.ExclusionReason),
                          $"{label}: exclusion reason is in the closed contract set");
            }

            Check(candidate.DistinctSaleDocumentKeyCount
                  == DistinctKeys(candidate, document => document.CountsAsSaleDocument),
                  $"{label}: aggregate count equals distinct eligible keys");
            Check(candidate.RateEligibleDocumentKeyCount
                  == DistinctKeys(candidate, document => document.RateEligible),
                  $"{label}: rate count equals distinct rate-eligible keys");
            Check(candidate.RequestAccepted && candidate.Reason is null,
                  $"{label}: accepted result has no rejection reason");
        }

        // ---------- no suppression/threshold behaviour in the classifier ----------
        var classifierMembers = typeof(MarketSampleEligibility).GetProperties()
            .Select(property => property.Name)
            .Concat(typeof(MarketSampleEligibility).GetMethods().Select(method => method.Name))
            .ToArray();
        Check(!classifierMembers.Any(name => name.Contains("Suppress", StringComparison.OrdinalIgnoreCase)
              || name.Contains("Threshold", StringComparison.OrdinalIgnoreCase)
              || name.Contains("MinN", StringComparison.Ordinal)),
              "classifier exposes no suppression or threshold behaviour");
        Check(thin.RateEligibleDocumentKeyCount == 9,
              "the synthetic n>=5/n>=10 policy is not applied by the classifier");
        Check(adequate.DistinctSaleDocumentKeyCount == 12,
              "the classifier reports raw counts rather than suppressed cells");

        // ---------- larger bounded cohort ----------
        var large = Classify(Cohort(250));
        Check(large.DistinctSaleDocumentKeyCount == 250
              && large.RateEligibleDocumentKeyCount == 250,
              "a 250-document synthetic cohort is counted and rate-sampled completely");

        var largeWithOneSuperseded = Classify(Cohort(250).Append(
            Document("L251", "K0", supersedes: "K001")).ToArray());
        Check(largeWithOneSuperseded.DistinctSaleDocumentKeyCount == 250,
              "superseding one record in a large cohort leaves 250 distinct keys");

        // ---------- contract fixture parity for count-bearing scenarios ----------
        var scenarios = contract["fixtures"]?["scenarios"]?.AsArray();
        if (scenarios is null)
            throw new InvalidOperationException("contract fixture scenarios are missing");

        foreach (var scenario in scenarios)
        {
            var scenarioObject = Object(scenario);
            var documentCount = scenarioObject["documentCount"]?.GetValue<int?>();
            var rateCount = scenarioObject["rateEligibleCount"]?.GetValue<int?>();
            if (documentCount is null || rateCount is null)
                continue;

            var candidate = Classify(Cohort(documentCount.Value));
            Check(candidate.DistinctSaleDocumentKeyCount == documentCount.Value
                  && candidate.RateEligibleDocumentKeyCount == rateCount.Value,
                  $"contract fixture {RawString(scenarioObject["id"])} matches classifier counts");
        }

        Console.WriteLine($"{checks} MHP-NET-103 market sample eligibility checks passed");
        return checks;
    }

    private static string? RawString(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
}