using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-105 checks: the pure explicit-key deduplication and
// correction-resolution slice over the accepted MHP-NET-102 typed request.
// Exercises contract parity for the dedup/supersession rules, exact identity
// (ordinal, case-sensitive, no fuzzy/alias linking), identical duplicates
// counting once with absorbed duplicate records, conflicting duplicates
// excluding the whole key rather than picking a record, joint-party records
// counting once, explicit supersedes chains and terminal-only counting, cycles,
// ambiguous multi-superseder correction components, rejection envelope parity
// with MHP-NET-103, determinism and ordering, input immutability, closed
// status/reason vocabularies, and consistency with the 103 classifier whenever
// 103 does not silently pick a conflicting record. No HTTP endpoint, live
// source, provider, persistence, entitlement, title inference, property-count
// inference, deployment or client cutover is exercised.
public static class MarketSaleDeduplicationChecks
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

        static MarketSaleDocumentDecision Decision(MarketSaleDeduplicationResult result, int index) =>
            result.Documents[index];

        static MarketSaleDocumentGroup Group(MarketSaleDeduplicationResult result, string key) =>
            result.Groups.First(group => group.DocumentKey == key);

        static MarketSampleDocument Document(
            string documentId = "D1",
            string documentKey = "K1",
            string? supersedes = null,
            string kind = MarketSampleLimits.DocumentKindSale,
            long? amount = 1_000_000,
            string availability = MarketSampleLimits.ConsiderationDisclosed,
            decimal areaValue = 1000m,
            string areaUnit = MarketSampleLimits.AreaUnitSqFt,
            string areaBasis = MarketSampleLimits.AreaBasisCarpetSqft,
            string propertyClass = MarketSampleLimits.PropertyClassResaleFlat,
            int jointPartyCount = 1,
            decimal? fractionalShare = null,
            bool isBundle = false,
            string allocationStatus = "ALLOCATABLE",
            string? locality = null,
            string? sroCode = null,
            string? district = null,
            string? taluka = null,
            string[]? sourceFixtureIds = null,
            DateOnly? registrationDate = null,
            bool invalidDate = false,
            bool invalidGeography = false)
        {
            return new MarketSampleDocument(
                DocumentId: documentId,
                DocumentKey: documentKey,
                DocumentKind: kind,
                RegistrationDate: invalidDate
                    ? default(DateOnly)
                    : (registrationDate ?? new DateOnly(2026, 3, 1)),
                Consideration: new MarketSampleConsideration(
                    amount,
                    MarketSampleLimits.ConsiderationCurrency,
                    availability),
                Area: new MarketSampleArea(areaValue, areaUnit, areaBasis),
                PropertyClass: propertyClass,
                Geography: invalidGeography
                    ? null!
                    : new MarketSampleGeography(
                        sroCode ?? "SRO-PUNE-CITY-03",
                        district ?? "Pune",
                        taluka ?? "Pune",
                        locality),
                SourceFixtureIds: ImmutableArray.CreateRange(
                    sourceFixtureIds ?? ["SYN-MKT-DEDUP-001"]),
                Bundle: new MarketSampleBundle(isBundle, allocationStatus),
                FractionalShare: fractionalShare,
                Supersedes: supersedes,
                JointPartyCount: jointPartyCount);
        }

        static MarketSampleRequest Request(params MarketSampleDocument[] documents) =>
            new(
                Scope: new MarketSampleScope(
                    MarketSampleLimits.PropertyClassResaleFlat,
                    MarketSampleLimits.AreaBasisCarpetSqft,
                    new MarketSampleGeography("SRO-PUNE-CITY-03", "Pune", "Pune", null)),
                Window: new MarketSampleWindow(WindowFrom, WindowTo),
                Documents: ImmutableArray.CreateRange(documents),
                AsOf: AsOf,
                Locale: MarketSampleLimits.LocaleEn);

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

        var contract = Object(JsonNode.Parse(
            await File.ReadAllTextAsync(Path.Combine(repoRoot, "contracts", "api-preview",
                "MARKET_SAMPLE_PREVIEW_CONTRACT.json"), cancellationToken)));

        var countRules = Strings(contract["eligibilityRules"]?["countRules"]);
        Check(countRules.Contains("Distinct documentKey values count once; duplicate/joint-party records do not multiply the count."),
              "contract requires distinct documentKey count once and duplicate/joint-party records not to multiply");
        Check(countRules.Contains("An explicit supersedes chain counts only the terminal live document; superseded documents are excluded with EXCLUDED_SUPERSEDED_DOCUMENT."),
              "contract requires explicit supersedes chains to count only the terminal live document");
        Check(countRules.Contains("Distinct documentKey values count once; duplicate/joint-party records do not multiply the count.")
              && countRules.Any(rule => rule.Contains("supersedes", StringComparison.OrdinalIgnoreCase)),
              "contract dedup and supersession rules are both present");

        // ---------- closed surface and constants ----------
        Check(MarketSaleDeduplication.Contract == "property-market-sale-deduplication",
              "dedup contract id is closed and exact");
        Check(MarketSaleDeduplication.ContractStory == "MHP-NET-101",
              "dedup provenance names the accepted contract story");
        Check(MarketSaleDeduplication.ImplementedStory == "MHP-NET-105",
              "dedup implementation story is MHP-NET-105");
        Check(MarketSaleDeduplication.Provenance == MarketSampleLimits.SyntheticProvenanceKind,
              "dedup provenance is the shared synthetic local preview marker");
        Check(MarketSaleDeduplication.EligibilityContract == MarketSampleLimits.Contract,
              "dedup reuses the accepted market sample contract id");
        Check(MarketSaleDeduplication.KeyIdentityPolicy == "EXPLICIT_DOCUMENT_KEY_ORDINAL_EXACT",
              "key identity policy is explicit ordinal exact");
        Check(MarketSaleDeduplication.SupersessionPolicy ==
              "EXPLICIT_SUPERSEDES_CHAIN_TERMINAL_ONLY_CYCLES_AND_AMBIGUOUS_MULTI_SUPERSEDER_COMPONENTS_UNAVAILABLE",
              "supersession policy is explicit and conservative");
        Check(MarketSaleDeduplication.DuplicatePolicy ==
              "EXACT_KEY_EQUIVALENT_DUPLICATES_COUNT_ONCE_CONFLICTING_DUPLICATES_EXCLUDED_OR_UNAVAILABLE",
              "duplicate policy is explicit and excludes conflicts");
        Check(MarketSaleDeduplication.JointPartyPolicy == "JOINT_PARTY_RECORDS_COUNT_ONCE_PER_EXPLICIT_KEY",
              "joint-party policy counts once per explicit key");
        Check(MarketSaleDeduplication.EquivalencePolicy.Contains("DOCUMENT_ID_AND_SOURCE_FIXTURE_IDS_ARE_RECORD_METADATA_NOT_IDENTITY"),
              "equivalence policy records that record identifiers are not identity");
        Check(MarketSaleDeduplication.NoFuzzyIdentityLinking
              && MarketSaleDeduplication.NoPropertyCountInference
              && MarketSaleDeduplication.NoTitleInference
              && MarketSaleDeduplication.NoStatisticalConclusion,
              "dedup carries all four non-inference guarantees");
        Check(MarketSaleDeduplication.Reasons.All.Length == 6,
              "dedup reason vocabulary is closed at six entries");
        Check(MarketSaleDeduplication.Reasons.All.Distinct(StringComparer.Ordinal).Count() == 6,
              "dedup reasons have no duplicates");
        Check(MarketSaleDeduplication.Reasons.All.All(reason => reason.Length > 0 && reason.All(c => (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_')),
              "dedup reasons use the closed uppercase vocabulary");
        Check(MarketSaleDeduplication.Statuses.All.Length == 8,
              "dedup status vocabulary is closed at eight entries");
        Check(MarketSaleDeduplication.Statuses.All.Distinct(StringComparer.Ordinal).Count() == 8,
              "dedup statuses have no duplicates");
        Check(MarketSaleDeduplication.Statuses.All.All(status => status.Length > 0 && status.All(c => (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_')),
              "dedup statuses use the closed uppercase vocabulary");
        Check(MarketSaleDeduplication.Reasons.All.SequenceEqual(new[]
        {
            MarketSampleEligibilityReasons.ExcludedDocumentKind,
            MarketSampleEligibilityReasons.ExcludedBundleUnallocatable,
            MarketSampleEligibilityReasons.ExcludedFractionalUnallocatable,
            MarketSampleEligibilityReasons.ExcludedSupersededDocument,
            "EXCLUDED_CONFLICTING_DUPLICATE",
            "UNAVAILABLE_CONFLICTING_CORRECTION",
        }), "dedup reasons extend the accepted 103 vocabulary in contract order");

        // ---------- basic counting ----------
        var single = MarketSaleDeduplication.Dedupe(Request(Document()));
        Check(single.RequestAccepted && !single.IsRejected, "single accepted request is not rejected");
        Check(single.Reason is null, "successful result carries no rejection reason");
        Check(single.DistinctDocumentKeyCount == 1, "single request has one distinct document key");
        Check(single.CountedDocumentKeyCount == 1, "single eligible sale key counts once");
        Check(single.RateEligibleDocumentKeyCount == 1, "single rate-eligible key rate-samples once");
        Check(single.Documents.Count == 1, "single request reports one record decision");
        Check(single.Groups.Count == 1, "single request has one key group");
        Check(Group(single, "K1").Status == MarketSaleDeduplication.Statuses.Counted,
              "single key group is counted");
        Check(Group(single, "K1").CountsAsSaleDocument, "single key group counts as a sale document");
        Check(Group(single, "K1").RateEligible, "single key group is rate eligible");
        Check(Decision(single, 0).Status == MarketSaleDeduplication.Statuses.Counted,
              "single record is counted");
        Check(Decision(single, 0).CountsAsSaleDocument, "single record counts as a sale document");
        Check(Decision(single, 0).RateEligible, "single record is rate eligible");
        Check(Decision(single, 0).ExclusionReason is null, "counted record carries no exclusion reason");
        Check(Group(single, "K1").RecordIndexes.SequenceEqual(new[] { 0 }),
              "single key group carries the single input index");

        var twoKeys = MarketSaleDeduplication.Dedupe(Request(Document("D1", "K1"), Document("D2", "K2")));
        Check(twoKeys.CountedDocumentKeyCount == 2, "two distinct keys count twice");
        Check(twoKeys.RateEligibleDocumentKeyCount == 2, "two distinct rate-eligible keys rate-sample twice");
        Check(twoKeys.DistinctDocumentKeyCount == 2, "two distinct keys report two distinct keys");

        var nonSale = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", kind: MarketSampleLimits.DocumentKindMortgage)));
        Check(nonSale.CountedDocumentKeyCount == 0, "non-sale kind does not count");
        Check(nonSale.DistinctDocumentKeyCount == 1, "non-sale key remains a distinct document key");
        Check(Group(nonSale, "K1").Status == MarketSaleDeduplication.Reasons.ExcludedDocumentKind,
              "non-sale key uses EXCLUDED_DOCUMENT_KIND");
        Check(Decision(nonSale, 0).Status == MarketSaleDeduplication.Reasons.ExcludedDocumentKind,
              "non-sale record is excluded with the closed kind reason");
        Check(Decision(nonSale, 0).ExclusionReason == MarketSaleDeduplication.Reasons.ExcludedDocumentKind,
              "non-sale record carries the exclusion reason");
        Check(!Decision(nonSale, 0).CountsAsSaleDocument && !Decision(nonSale, 0).RateEligible,
              "non-sale record neither counts nor rate-samples");

        var unallocatableBundle = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", isBundle: true, allocationStatus: "UNALLOCATABLE")));
        Check(unallocatableBundle.CountedDocumentKeyCount == 0,
              "UNALLOCATABLE bundle does not count");
        Check(Group(unallocatableBundle, "K1").Status == MarketSaleDeduplication.Reasons.ExcludedBundleUnallocatable,
              "UNALLOCATABLE bundle uses EXCLUDED_BUNDLE_UNALLOCATABLE");

        var unknownBundle = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", isBundle: true, allocationStatus: "UNKNOWN")));
        Check(unknownBundle.CountedDocumentKeyCount == 0,
              "UNKNOWN bundle does not count");
        Check(Group(unknownBundle, "K1").Status == MarketSaleDeduplication.Reasons.ExcludedBundleUnallocatable,
              "UNKNOWN bundle uses EXCLUDED_BUNDLE_UNALLOCATABLE");

        var allocatableBundle = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", isBundle: true, allocationStatus: "ALLOCATABLE")));
        Check(allocatableBundle.CountedDocumentKeyCount == 1,
              "ALLOCATABLE bundle counts once");

        var nonBundleUnknown = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", isBundle: false, allocationStatus: "UNKNOWN")));
        Check(nonBundleUnknown.CountedDocumentKeyCount == 1,
              "UNKNOWN allocation on a non-bundle record does not exclude it");

        var zeroFraction = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", fractionalShare: 0m)));
        Check(zeroFraction.CountedDocumentKeyCount == 0,
              "zero fractional share does not count");
        Check(Group(zeroFraction, "K1").Status == MarketSaleDeduplication.Reasons.ExcludedFractionalUnallocatable,
              "zero fractional share uses EXCLUDED_FRACTIONAL_UNALLOCATABLE");

        var overFraction = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", fractionalShare: 1.5m)));
        Check(overFraction.CountedDocumentKeyCount == 0,
              "fractional share above one does not count");
        Check(Group(overFraction, "K1").Status == MarketSaleDeduplication.Reasons.ExcludedFractionalUnallocatable,
              "fractional share above one uses EXCLUDED_FRACTIONAL_UNALLOCATABLE");

        var halfFraction = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", fractionalShare: 0.5m)));
        Check(halfFraction.CountedDocumentKeyCount == 1,
              "allocatable fractional share counts once");

        // ---------- identical duplicates ----------
        var duplicate = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1"), Document("D2", "K1")));
        Check(duplicate.DistinctDocumentKeyCount == 1, "identical duplicates report one distinct key");
        Check(duplicate.CountedDocumentKeyCount == 1, "identical duplicates count once");
        Check(duplicate.RateEligibleDocumentKeyCount == 1, "identical duplicates do not multiply the rate sample");
        Check(duplicate.DuplicateRecordCount == 1, "one duplicate record is absorbed");
        Check(duplicate.Documents.Count == 2, "both duplicate records remain reported for transparency");
        Check(duplicate.Groups.Count == 1, "identical duplicates form one key group");
        Check(Group(duplicate, "K1").RecordIndexes.SequenceEqual(new[] { 0, 1 }),
              "duplicate group preserves input order indexes");
        Check(Decision(duplicate, 0).Status == MarketSaleDeduplication.Statuses.Counted,
              "first duplicate record is canonical");
        Check(Decision(duplicate, 1).Status == MarketSaleDeduplication.Statuses.DuplicateOfCounted,
              "second duplicate record is marked duplicate");
        Check(!Decision(duplicate, 1).CountsAsSaleDocument, "absorbed duplicate does not count");
        Check(!Decision(duplicate, 1).RateEligible, "absorbed duplicate does not rate-sample");
        Check(Decision(duplicate, 1).ExclusionReason is null, "absorbed duplicate is not an exclusion");

        var tripleDuplicate = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1"), Document("D2", "K1"), Document("D3", "K1")));
        Check(tripleDuplicate.CountedDocumentKeyCount == 1, "three identical duplicates count once");
        Check(tripleDuplicate.DuplicateRecordCount == 2, "two duplicate records are absorbed");
        Check(tripleDuplicate.RateEligibleDocumentKeyCount == 1, "three duplicates still rate-sample once");

        var duplicateDifferentId = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1"), Document("DIFFERENT-ID", "K1")));
        Check(duplicateDifferentId.CountedDocumentKeyCount == 1,
              "different documentId alone does not create a second document");
        Check(duplicateDifferentId.DuplicateRecordCount == 1,
              "different documentId is record metadata, not identity");

        var duplicateDifferentFixtures = MarketSaleDeduplication.Dedupe(
            Request(
                Document("D1", "K1", sourceFixtureIds: ["SYN-MKT-DEDUP-001"]),
                Document("D2", "K1", sourceFixtureIds: ["SYN-MKT-DEDUP-002"])));
        Check(duplicateDifferentFixtures.CountedDocumentKeyCount == 1,
              "different source fixture provenance alone does not create a second document");
        Check(duplicateDifferentFixtures.DuplicateRecordCount == 1,
              "source fixture ids are record metadata, not identity");

        var duplicateSwappedOrder = MarketSaleDeduplication.Dedupe(
            Request(Document("D2", "K1"), Document("D1", "K1")));
        Check(duplicateSwappedOrder.CountedDocumentKeyCount == 1,
              "swapped duplicate input order still counts once");
        Check(duplicateSwappedOrder.DuplicateRecordCount == 1,
              "swapped duplicate input order still absorbs one record");
        Check(Decision(duplicateSwappedOrder, 0).DocumentId == "D2",
              "the first input record is the canonical duplicate record");
        Check(Decision(duplicateSwappedOrder, 1).DocumentId == "D1",
              "the second input record is the absorbed duplicate");

        // ---------- joint parties ----------
        var joint = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", jointPartyCount: 3)));
        Check(joint.CountedDocumentKeyCount == 1, "joint-party key counts once");
        Check(joint.CountedJointPartyDocumentKeyCount == 1, "joint-party counted key is reported once");
        Check(joint.DuplicateRecordCount == 0, "single joint-party record is not a duplicate");

        var soleParty = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", jointPartyCount: 1)));
        Check(soleParty.CountedDocumentKeyCount == 1, "sole-party record counts once");
        Check(soleParty.CountedJointPartyDocumentKeyCount == 0,
              "sole-party count of one is not a joint-party key");

        var zeroParty = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", jointPartyCount: 0)));
        Check(zeroParty.CountedDocumentKeyCount == 1, "zero-party record still counts once");
        Check(zeroParty.CountedJointPartyDocumentKeyCount == 0,
              "zero-party record is not a joint-party key");

        var jointDuplicates = MarketSaleDeduplication.Dedupe(
            Request(
                Document("D1", "K1", jointPartyCount: 2),
                Document("D2", "K1", jointPartyCount: 2)));
        Check(jointDuplicates.CountedDocumentKeyCount == 1, "joint-party duplicates count once");
        Check(jointDuplicates.DuplicateRecordCount == 1, "joint-party duplicates absorb one record");
        Check(jointDuplicates.CountedJointPartyDocumentKeyCount == 1,
              "joint-party duplicates do not multiply the joint-party key count");

        var jointConflict = MarketSaleDeduplication.Dedupe(
            Request(
                Document("D1", "K1", jointPartyCount: 3),
                Document("D2", "K1", jointPartyCount: 4)));
        Check(jointConflict.CountedDocumentKeyCount == 0,
              "differing joint-party counts are a conflicting duplicate, not a merge");
        Check(jointConflict.ConflictingDuplicateKeyCount == 1,
              "differing joint-party counts exclude the key once");
        Check(Decision(jointConflict, 0).Status == MarketSaleDeduplication.Statuses.ExcludedConflictingDuplicate,
              "joint-party count conflict excludes every record");

        // ---------- supersession ----------
        var chain = MarketSaleDeduplication.Dedupe(Request(
            Document("OLD", "K1"),
            Document("MID", "K2", supersedes: "K1"),
            Document("NEW", "K3", supersedes: "K2")));
        Check(chain.CountedDocumentKeyCount == 1, "three-link correction chain counts once");
        Check(chain.SupersededDocumentKeyCount == 2, "both intermediate corrections are superseded");
        Check(chain.DistinctDocumentKeyCount == 3, "correction chain reports three distinct keys");
        Check(Group(chain, "K1").Status == MarketSaleDeduplication.Statuses.ExcludedSupersededDocument,
              "first link is excluded as superseded");
        Check(Group(chain, "K2").Status == MarketSaleDeduplication.Statuses.ExcludedSupersededDocument,
              "intermediate link is excluded as superseded");
        Check(Group(chain, "K3").Status == MarketSaleDeduplication.Statuses.Counted,
              "terminal correction is counted");
        Check(Decision(chain, 0).Status == MarketSaleDeduplication.Statuses.ExcludedSupersededDocument,
              "superseded first link record is excluded");
        Check(Decision(chain, 2).Status == MarketSaleDeduplication.Statuses.Counted,
              "terminal correction record is counted");
        Check(chain.RateEligibleDocumentKeyCount == 1, "corrected chain rate-samples the terminal only");

        var unknownTarget = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", supersedes: "DOES-NOT-EXIST")));
        Check(unknownTarget.CountedDocumentKeyCount == 1,
              "supersedes naming an unknown key excludes nothing");
        Check(unknownTarget.SupersededDocumentKeyCount == 0,
              "unknown supersede target creates no superseded key");

        var selfSupersede = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", supersedes: "K1")));
        Check(selfSupersede.CountedDocumentKeyCount == 0,
              "self-supersede is a cycle and counts nothing");
        Check(selfSupersede.SupersededDocumentKeyCount == 1,
              "self-supersede marks its key superseded");
        Check(Group(selfSupersede, "K1").Status == MarketSaleDeduplication.Statuses.ExcludedSupersededDocument,
              "self-supersede key is excluded as superseded");

        var cycle = MarketSaleDeduplication.Dedupe(Request(
            Document("A", "K1", supersedes: "K2"),
            Document("B", "K2", supersedes: "K1")));
        Check(cycle.CountedDocumentKeyCount == 0, "two-key correction cycle counts nothing");
        Check(cycle.SupersededDocumentKeyCount == 2, "both cycle participants are superseded");
        Check(Group(cycle, "K1").Status == MarketSaleDeduplication.Statuses.ExcludedSupersededDocument,
              "cycle participant K1 is excluded");
        Check(Group(cycle, "K2").Status == MarketSaleDeduplication.Statuses.ExcludedSupersededDocument,
              "cycle participant K2 is excluded");

        var ambiguous = MarketSaleDeduplication.Dedupe(Request(
            Document("OLD", "K1"),
            Document("C1", "K2", supersedes: "K1"),
            Document("C2", "K3", supersedes: "K1")));
        Check(ambiguous.CountedDocumentKeyCount == 0,
              "ambiguous correction with no terminal counts nothing");
        Check(ambiguous.SupersededDocumentKeyCount == 1, "ambiguous target is superseded");
        Check(ambiguous.UnavailableConflictingCorrectionKeyCount == 2,
              "both ambiguous superseders are unavailable");
        Check(Group(ambiguous, "K1").Status == MarketSaleDeduplication.Statuses.ExcludedSupersededDocument,
              "ambiguous target is excluded as superseded");
        Check(Group(ambiguous, "K2").Status == MarketSaleDeduplication.Statuses.UnavailableConflictingCorrection,
              "first ambiguous superseder is unavailable");
        Check(Group(ambiguous, "K3").Status == MarketSaleDeduplication.Statuses.UnavailableConflictingCorrection,
              "second ambiguous superseder is unavailable");
        Check(Decision(ambiguous, 1).Status == MarketSaleDeduplication.Statuses.UnavailableConflictingCorrection,
              "ambiguous superseder record is unavailable");
        Check(!Decision(ambiguous, 1).CountsAsSaleDocument && !Decision(ambiguous, 1).RateEligible,
              "ambiguous superseder neither counts nor rate-samples");
        Check(ambiguous.HasUnavailableCorrections, "result exposes unavailable corrections");

        var ambiguousComponent = MarketSaleDeduplication.Dedupe(Request(
            Document("OLD", "K1"),
            Document("C1", "K2", supersedes: "K1"),
            Document("C2", "K3", supersedes: "K1"),
            Document("LATE", "K4", supersedes: "K2")));
        Check(ambiguousComponent.CountedDocumentKeyCount == 0,
              "correction component with ambiguity counts nothing");
        Check(ambiguousComponent.SupersededDocumentKeyCount == 2,
              "ambiguous target and its superseded branch are excluded as superseded");
        Check(ambiguousComponent.UnavailableConflictingCorrectionKeyCount == 2,
              "ambiguous terminal branches are unavailable");
        Check(Group(ambiguousComponent, "K1").Status == MarketSaleDeduplication.Statuses.ExcludedSupersededDocument,
              "ambiguous target is excluded as superseded");
        Check(Group(ambiguousComponent, "K2").Status == MarketSaleDeduplication.Statuses.ExcludedSupersededDocument,
              "K2 superseded by the later branch is excluded as superseded");
        Check(Group(ambiguousComponent, "K3").Status == MarketSaleDeduplication.Statuses.UnavailableConflictingCorrection,
              "ambiguous terminal K3 is unavailable");
        Check(Group(ambiguousComponent, "K4").Status == MarketSaleDeduplication.Statuses.UnavailableConflictingCorrection,
              "later correction on an ambiguous branch is unavailable");

        // ---------- conflicting duplicates ----------
        var conflictAmount = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", amount: 1000), Document("D2", "K1", amount: 2000)));
        Check(conflictAmount.CountedDocumentKeyCount == 0,
              "conflicting consideration amounts exclude the key");
        Check(conflictAmount.ConflictingDuplicateKeyCount == 1, "conflicting amount key is reported once");
        Check(conflictAmount.DuplicateRecordCount == 0,
              "conflicting duplicate key absorbs no record as a duplicate");
        Check(Decision(conflictAmount, 0).Status == MarketSaleDeduplication.Statuses.ExcludedConflictingDuplicate,
              "conflicting first record is excluded");
        Check(Decision(conflictAmount, 1).Status == MarketSaleDeduplication.Statuses.ExcludedConflictingDuplicate,
              "conflicting second record is excluded");
        Check(Decision(conflictAmount, 0).ExclusionReason == MarketSaleDeduplication.Reasons.ExcludedConflictingDuplicate,
              "conflicting amount carries the closed conflict reason");
        Check(!Decision(conflictAmount, 0).CountsAsSaleDocument && !Decision(conflictAmount, 0).RateEligible,
              "conflicting amount record neither counts nor rate-samples");

        var conflictArea = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K1", areaValue: 1000m), Document("D2", "K1", areaValue: 1200m)));
        Check(conflictArea.CountedDocumentKeyCount == 0, "conflicting area values exclude the key");

        var conflictKind = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1", kind: MarketSampleLimits.DocumentKindSale),
            Document("D2", "K1", kind: MarketSampleLimits.DocumentKindGift)));
        Check(conflictKind.CountedDocumentKeyCount == 0,
              "sale/non-sale duplicate is conflicting, not silently counted once");
        Check(conflictKind.ConflictingDuplicateKeyCount == 1, "sale/non-sale duplicate is reported conflicting");
        Check(Decision(conflictKind, 0).Status == MarketSaleDeduplication.Statuses.ExcludedConflictingDuplicate,
              "sale record in a conflicting group is excluded rather than selected");

        var conflictDate = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1", registrationDate: new DateOnly(2026, 3, 1)),
            Document("D2", "K1", registrationDate: new DateOnly(2026, 4, 1))));
        Check(conflictDate.CountedDocumentKeyCount == 0, "conflicting registration dates exclude the key");

        var conflictClass = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1", propertyClass: MarketSampleLimits.PropertyClassResaleFlat),
            Document("D2", "K1", propertyClass: MarketSampleLimits.PropertyClassPrimaryFlat)));
        Check(conflictClass.CountedDocumentKeyCount == 0, "conflicting property classes exclude the key");

        var conflictDistrict = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1", district: "Pune"),
            Document("D2", "K1", district: "Mumbai")));
        Check(conflictDistrict.CountedDocumentKeyCount == 0, "conflicting districts exclude the key");

        var conflictBundle = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1", isBundle: false, allocationStatus: "ALLOCATABLE"),
            Document("D2", "K1", isBundle: true, allocationStatus: "ALLOCATABLE")));
        Check(conflictBundle.CountedDocumentKeyCount == 0, "conflicting bundle flags exclude the key");

        var conflictFractional = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1", fractionalShare: null),
            Document("D2", "K1", fractionalShare: 0.5m)));
        Check(conflictFractional.CountedDocumentKeyCount == 0, "conflicting fractional shares exclude the key");

        var conflictSupersedes = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1", supersedes: null),
            Document("D2", "K1", supersedes: "K2")));
        Check(conflictSupersedes.CountedDocumentKeyCount == 0,
              "conflicting supersedes relationships exclude the key");

        var conflictAvailability = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1", availability: MarketSampleLimits.ConsiderationDisclosed, amount: 1000),
            Document("D2", "K1", availability: MarketSampleLimits.ConsiderationSuppressed, amount: null)));
        Check(conflictAvailability.CountedDocumentKeyCount == 0,
              "conflicting consideration availability excludes the key");

        var threeWayConflict = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1", amount: 1000),
            Document("D2", "K1", amount: 1000),
            Document("D3", "K1", amount: 3000)));
        Check(threeWayConflict.CountedDocumentKeyCount == 0,
              "one conflicting record excludes the whole key");
        Check(threeWayConflict.DuplicateRecordCount == 0,
              "a conflicting key has no absorbed duplicate winner");
        Check(Decision(threeWayConflict, 0).Status == MarketSaleDeduplication.Statuses.ExcludedConflictingDuplicate,
              "identical records in a conflicting key are still excluded");

        // ---------- mixed cohort ----------
        var mixed = MarketSaleDeduplication.Dedupe(Request(
            Document("M1", "K1"),
            Document("M2", "K2", availability: MarketSampleLimits.ConsiderationSuppressed),
            Document("M3", "K3"),
            Document("M4", "K4", supersedes: "K3"),
            Document("M5", "K5"),
            Document("M6", "K5"),
            Document("M7", "K6", amount: 1000),
            Document("M8", "K6", amount: 2000),
            Document("M9", "K7"),
            Document("M10", "K8", supersedes: "K7"),
            Document("M11", "K9", supersedes: "K7"),
            Document("M12", "K10", supersedes: "K8")));
        Check(mixed.RequestAccepted, "mixed cohort is accepted");
        Check(mixed.DistinctDocumentKeyCount == 10, "mixed cohort reports ten distinct keys");
        Check(mixed.Documents.Count == 12, "mixed cohort reports all twelve records");
        Check(mixed.CountedDocumentKeyCount == 4, "mixed cohort counts four keys: K1, K2, K4, K5");
        Check(mixed.RateEligibleDocumentKeyCount == 3, "mixed cohort rate-samples K1, K4 and K5 only");
        Check(mixed.SupersededDocumentKeyCount == 3, "mixed cohort supersedes K3, K7 and K8");
        Check(mixed.ConflictingDuplicateKeyCount == 1, "mixed cohort conflicts on K6");
        Check(mixed.UnavailableConflictingCorrectionKeyCount == 2, "mixed cohort leaves K9/K10 unavailable");
        Check(mixed.DuplicateRecordCount == 1, "mixed cohort absorbs the duplicate K5 record");
        Check(mixed.CountedJointPartyDocumentKeyCount == 0, "mixed cohort has no counted joint-party keys");
        Check(Group(mixed, "K1").Status == MarketSaleDeduplication.Statuses.Counted, "mixed K1 counted");
        Check(Group(mixed, "K2").Status == MarketSaleDeduplication.Statuses.Counted, "mixed K2 counted though suppressed");
        Check(!Group(mixed, "K2").RateEligible, "mixed K2 counts but is not rate eligible");
        Check(Group(mixed, "K3").Status == MarketSaleDeduplication.Statuses.ExcludedSupersededDocument, "mixed K3 superseded");
        Check(Group(mixed, "K4").Status == MarketSaleDeduplication.Statuses.Counted, "mixed K4 terminal correction counted");
        Check(Group(mixed, "K5").Status == MarketSaleDeduplication.Statuses.Counted, "mixed K5 duplicate key counted once");
        Check(Group(mixed, "K6").Status == MarketSaleDeduplication.Statuses.ExcludedConflictingDuplicate, "mixed K6 conflicting");
        Check(Group(mixed, "K7").Status == MarketSaleDeduplication.Statuses.ExcludedSupersededDocument, "mixed K7 ambiguous target superseded");
        Check(Group(mixed, "K8").Status == MarketSaleDeduplication.Statuses.ExcludedSupersededDocument, "mixed K8 superseded by K10");
        Check(Group(mixed, "K9").Status == MarketSaleDeduplication.Statuses.UnavailableConflictingCorrection, "mixed K9 ambiguous correction unavailable");
        Check(Group(mixed, "K10").Status == MarketSaleDeduplication.Statuses.UnavailableConflictingCorrection, "mixed K10 ambiguous branch unavailable");
        Check(mixed.DuplicateRecordCount == mixed.Documents.Count(decision => decision.IsDuplicate),
              "mixed cohort duplicate record count matches marked duplicates");

        // group index coverage and determinism of indexes
        var covered = new HashSet<int>();
        foreach (var group in mixed.Groups)
        {
            Check(group.RecordIndexes.SequenceEqual(group.RecordIndexes.OrderBy(index => index)),
                  "group indexes are ascending for " + group.DocumentKey);
            foreach (var index in group.RecordIndexes)
                Check(covered.Add(index), "each record index belongs to exactly one group: " + index);
        }

        Check(covered.Count == mixed.Documents.Count, "group indexes cover every record exactly once");
        Check(mixed.Documents.Select(decision => decision.Index).SequenceEqual(Enumerable.Range(0, mixed.Documents.Count)),
              "document decisions are in input order with contiguous indexes");

        // ---------- determinism and ordering ----------
        var ordered = MarketSaleDeduplication.Dedupe(Request(
            Document("D2", "K2"), Document("D1", "K1"), Document("D10", "K10"), Document("D3", "K3")));
        Check(ordered.Groups.Select(group => group.DocumentKey)
                .SequenceEqual(new[] { "K1", "K10", "K2", "K3" }),
              "groups are ordered by explicit key ordinal, not input order");
        Check(ordered.Documents.Select(decision => decision.Index)
                .SequenceEqual(new[] { 0, 1, 2, 3 }),
              "document decisions remain in input order");

        var reversed = MarketSaleDeduplication.Dedupe(Request(
            Document("D3", "K3"), Document("D10", "K10"), Document("D1", "K1"), Document("D2", "K2")));
        Check(reversed.Groups.Select(group => group.DocumentKey)
                .SequenceEqual(ordered.Groups.Select(group => group.DocumentKey)),
              "reordered input produces the same key-ordered groups");
        Check(reversed.CountedDocumentKeyCount == ordered.CountedDocumentKeyCount,
              "reordered input counts the same keys");
        Check(reversed.RateEligibleDocumentKeyCount == ordered.RateEligibleDocumentKeyCount,
              "reordered input rate-samples the same keys");
        Check(reversed.SupersededDocumentKeyCount == ordered.SupersededDocumentKeyCount,
              "reordered input supersedes the same keys");

        var firstCall = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1"), Document("D2", "K1"), Document("D3", "K2")));
        var secondCall = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1"), Document("D2", "K1"), Document("D3", "K2")));
        Check(firstCall.CountedDocumentKeyCount == secondCall.CountedDocumentKeyCount
              && firstCall.RateEligibleDocumentKeyCount == secondCall.RateEligibleDocumentKeyCount
              && firstCall.DuplicateRecordCount == secondCall.DuplicateRecordCount,
              "repeated calls produce identical aggregates");
        Check(firstCall.Groups.Select(group => (group.DocumentKey, group.Status))
                .SequenceEqual(secondCall.Groups.Select(group => (group.DocumentKey, group.Status))),
              "repeated calls produce identical group status sequences");

        // ---------- immutability and reference behavior ----------
        var immutable = Request(Document("D1", "K1"), Document("D2", "K1"));
        var before = immutable.Documents.Select(document => (
            document.DocumentId,
            document.DocumentKey,
            document.Consideration.AmountInr,
            document.Area.Value,
            document.Supersedes,
            document.JointPartyCount)).ToArray();
        var immutableResult = MarketSaleDeduplication.Dedupe(immutable);
        Check(ReferenceEquals(immutableResult.Request, immutable),
              "successful result returns the same request instance");
        Check(immutable.Documents.Select(document => (
            document.DocumentId,
            document.DocumentKey,
            document.Consideration.AmountInr,
            document.Area.Value,
            document.Supersedes,
            document.JointPartyCount)).SequenceEqual(before),
              "input documents are not mutated by deduplication");
        Check(immutableResult.Documents.Count == 2, "result reports every input record");

        // ---------- rejection envelope parity with MHP-NET-103 ----------
        var nullResult = MarketSaleDeduplication.Dedupe(null);
        Check(nullResult.IsRejected, "null request is rejected");
        Check(!nullResult.RequestAccepted, "null request is not accepted");
        Check(nullResult.Reason == MarketSampleErrorCodes.InvalidQuery, "null rejection uses INVALID_QUERY");
        Check(nullResult.Request is null, "rejection carries no request");
        Check(nullResult.Documents.Count == 0 && nullResult.Groups.Count == 0,
              "rejection carries no record or group decisions");
        Check(nullResult.DistinctDocumentKeyCount == 0 && nullResult.CountedDocumentKeyCount == 0
              && nullResult.RateEligibleDocumentKeyCount == 0 && nullResult.SupersededDocumentKeyCount == 0
              && nullResult.ConflictingDuplicateKeyCount == 0
              && nullResult.UnavailableConflictingCorrectionKeyCount == 0
              && nullResult.DuplicateRecordCount == 0 && nullResult.CountedJointPartyDocumentKeyCount == 0,
              "rejection has zero partial counts");

        Check(!MarketSaleDeduplication.Dedupe(Request(Document(documentId: ""))).RequestAccepted,
              "empty document id is rejected");
        Check(!MarketSaleDeduplication.Dedupe(Request(Document(documentKey: ""))).RequestAccepted,
              "empty document key is rejected");
        Check(!MarketSaleDeduplication.Dedupe(Request(Document(invalidDate: true))).RequestAccepted,
              "default/impossible registration date is rejected");
        Check(!MarketSaleDeduplication.Dedupe(Request(Document(invalidGeography: true))).RequestAccepted,
              "null geography is rejected");
        Check(!MarketSaleDeduplication.Dedupe(Request(Document(sroCode: ""))).RequestAccepted,
              "empty SRO code is rejected");
        Check(!MarketSaleDeduplication.Dedupe(Request(Document(district: ""))).RequestAccepted,
              "empty district is rejected");
        Check(!MarketSaleDeduplication.Dedupe(Request(Document(taluka: ""))).RequestAccepted,
              "empty taluka is rejected");
        Check(!MarketSaleDeduplication.Dedupe(Request(
            Document(sourceFixtureIds: Array.Empty<string>()))).RequestAccepted,
              "empty source fixture id array is rejected");
        Check(!MarketSaleDeduplication.Dedupe(Request(
            Document(sourceFixtureIds: ["REAL-1"]))).RequestAccepted,
              "non-synthetic fixture id is rejected");
        Check(!MarketSaleDeduplication.Dedupe(Request(
            Document(availability: MarketSampleLimits.ConsiderationDisclosed, amount: 0))).RequestAccepted,
              "zero disclosed consideration is rejected");
        Check(!MarketSaleDeduplication.Dedupe(Request(
            Document(availability: MarketSampleLimits.ConsiderationDisclosed, amount: -5))).RequestAccepted,
              "negative disclosed consideration is rejected");

        var unavailableConsideration = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1", availability: MarketSampleLimits.ConsiderationUnavailable, amount: null)));
        Check(unavailableConsideration.RequestAccepted && unavailableConsideration.CountedDocumentKeyCount == 1,
              "UNAVAILABLE consideration still counts as a sale document");
        Check(unavailableConsideration.RateEligibleDocumentKeyCount == 0,
              "UNAVAILABLE consideration is excluded from the rate sample");

        var suppressedConsideration = MarketSaleDeduplication.Dedupe(Request(
            Document("D1", "K1", availability: MarketSampleLimits.ConsiderationSuppressed, amount: null)));
        Check(suppressedConsideration.RequestAccepted && suppressedConsideration.CountedDocumentKeyCount == 1,
              "SUPPRESSED consideration still counts as a sale document");
        Check(suppressedConsideration.RateEligibleDocumentKeyCount == 0,
              "SUPPRESSED consideration is excluded from the rate sample");

        // ---------- consistency with the MHP-NET-103 classifier ----------
        var consistent = Request(
            Document("D1", "K1"),
            Document("D2", "K1"),
            Document("D3", "K2"),
            Document("D4", "K3", supersedes: "K2"));
        var baseline = MarketSampleEligibility.Classify(consistent);
        var dedupConsistent = MarketSaleDeduplication.Dedupe(consistent);
        Check(baseline.RequestAccepted, "baseline classifier accepts the consistent request");
        Check(dedupConsistent.CountedDocumentKeyCount == baseline.DistinctSaleDocumentKeyCount,
              "dedup counted keys equal 103 distinct keys when there is no conflict");
        Check(dedupConsistent.RateEligibleDocumentKeyCount == baseline.RateEligibleDocumentKeyCount,
              "dedup rate-eligible keys equal 103 rate-eligible keys when there is no conflict");

        var conflictingBaselineRequest = Request(
            Document("D1", "K1", amount: 1000),
            Document("D2", "K1", amount: 2000));
        var conflictingBaseline = MarketSampleEligibility.Classify(conflictingBaselineRequest);
        var conflictingDedup = MarketSaleDeduplication.Dedupe(conflictingBaselineRequest);
        Check(conflictingBaseline.RequestAccepted && conflictingBaseline.DistinctSaleDocumentKeyCount == 1,
              "103 still counts a conflicting duplicate key once (its documented first-record behaviour)");
        Check(conflictingDedup.CountedDocumentKeyCount == 0,
              "105 supersedes the silent pick by excluding the conflicting key");
        Check(conflictingDedup.ConflictingDuplicateKeyCount == 1,
              "105 reports the divergent key as a conflicting duplicate");

        // ---------- closed-set invariants over the mixed result ----------
        foreach (var decision in mixed.Documents)
        {
            Check(MarketSaleDeduplication.Statuses.All.Contains(decision.Status),
                  "record status is closed: " + decision.Status);
            if (decision.ExclusionReason is not null)
                Check(MarketSaleDeduplication.Reasons.All.Contains(decision.ExclusionReason),
                      "record exclusion reason is closed: " + decision.ExclusionReason);
        }

        foreach (var group in mixed.Groups)
        {
            Check(MarketSaleDeduplication.Statuses.All.Contains(group.Status),
                  "group status is closed: " + group.Status);
            if (group.ExclusionReason is not null)
                Check(MarketSaleDeduplication.Reasons.All.Contains(group.ExclusionReason),
                      "group exclusion reason is closed: " + group.ExclusionReason);
        }

        Check(mixed.Policy.KeyIdentityPolicy == MarketSaleDeduplication.KeyIdentityPolicy,
              "mixed result carries the key identity policy");
        Check(mixed.Policy.SupersessionPolicy == MarketSaleDeduplication.SupersessionPolicy,
              "mixed result carries the supersession policy");
        Check(mixed.Policy.DuplicatePolicy == MarketSaleDeduplication.DuplicatePolicy,
              "mixed result carries the duplicate policy");
        Check(mixed.Policy.JointPartyPolicy == MarketSaleDeduplication.JointPartyPolicy,
              "mixed result carries the joint-party policy");
        Check(mixed.Policy.EquivalencePolicy == MarketSaleDeduplication.EquivalencePolicy,
              "mixed result carries the equivalence policy");
        Check(mixed.Policy.NoFuzzyIdentityLinking && mixed.Policy.NoPropertyCountInference
              && mixed.Policy.NoTitleInference && mixed.Policy.NoStatisticalConclusion,
              "mixed result carries all non-inference guarantees");

        // ---------- scale: many duplicates of one key ----------
        var many = Enumerable.Range(0, 101)
            .Select(index => Document($"D{index:000}", "K1"))
            .ToArray();
        var manyResult = MarketSaleDeduplication.Dedupe(Request(many));
        Check(manyResult.CountedDocumentKeyCount == 1, "101 identical duplicates count one key");
        Check(manyResult.DuplicateRecordCount == 100, "101 duplicates absorb 100 records");
        Check(manyResult.DistinctDocumentKeyCount == 1, "101 duplicates remain one distinct key");
        Check(manyResult.Documents.Count == 101, "all 101 records are reported");
        Check(manyResult.RateEligibleDocumentKeyCount == 1, "101 duplicates rate-sample once");

        // ---------- no fuzzy identity linking ----------
        var fuzzy = MarketSaleDeduplication.Dedupe(Request(Document("D1", "K1"), Document("D2", "K2")));
        Check(fuzzy.CountedDocumentKeyCount == 2, "identical content under different keys is not merged");

        var caseKeys = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "k1"), Document("D2", "K1")));
        Check(caseKeys.CountedDocumentKeyCount == 2,
              "keys are case-sensitive and never case-folded");

        var punctuationKeys = MarketSaleDeduplication.Dedupe(
            Request(Document("D1", "K-1"), Document("D2", "K1")));
        Check(punctuationKeys.CountedDocumentKeyCount == 2,
              "keys differing only by punctuation are distinct");

        Console.WriteLine($"{checks} MHP-NET-105 market sale deduplication checks passed (focused)");
        return checks;
    }
}