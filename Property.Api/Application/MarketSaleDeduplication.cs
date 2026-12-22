using Property.Api.Domain;

namespace Property.Api.Application;

// Pure MHP-NET-105 deduplication and correction resolution over the accepted
// MHP-NET-102 typed request. Identity is the explicit synthetic documentKey,
// compared ordinally and exactly: there is no fuzzy, alias, case-folded or
// inferred linking. Records sharing a key are one document; duplicate records
// that agree on every document-defining field count once, while records that
// disagree are a conflicting duplicate and the key is excluded or unavailable
// rather than resolved by picking one record. Explicit supersedes edges resolve
// correction chains to their terminal live key; cycles and ambiguous corrections
// (one target superseded by multiple distinct keys, including everything in the
// same correction component) are unavailable. Joint-party records never
// multiply a count. The result carries no property count, title, ownership or
// statistical conclusion. Synthetic local preview only.
public static class MarketSaleDeduplication
{
    public const string Contract = "property-market-sale-deduplication";
    public const string ContractStory = "MHP-NET-101";
    public const string ImplementedStory = "MHP-NET-105";
    public const string Provenance = MarketSampleLimits.SyntheticProvenanceKind;
    public const string EligibilityContract = MarketSampleLimits.Contract;

    // Closed policy surface. Every value is explicit, constant and testable so
    // a future slice cannot silently change identity, correction or duplicate
    // semantics without a contract version and review.
    public const string KeyIdentityPolicy = "EXPLICIT_DOCUMENT_KEY_ORDINAL_EXACT";
    public const string SupersessionPolicy =
        "EXPLICIT_SUPERSEDES_CHAIN_TERMINAL_ONLY_CYCLES_AND_AMBIGUOUS_MULTI_SUPERSEDER_COMPONENTS_UNAVAILABLE";
    public const string DuplicatePolicy =
        "EXACT_KEY_EQUIVALENT_DUPLICATES_COUNT_ONCE_CONFLICTING_DUPLICATES_EXCLUDED_OR_UNAVAILABLE";
    public const string JointPartyPolicy = "JOINT_PARTY_RECORDS_COUNT_ONCE_PER_EXPLICIT_KEY";
    public const string EquivalencePolicy =
        "ALL_DOCUMENT_DEFINING_FIELDS_MUST_AGREE_EXACTLY_ORDINALLY; DOCUMENT_ID_AND_SOURCE_FIXTURE_IDS_ARE_RECORD_METADATA_NOT_IDENTITY";
    public const bool NoFuzzyIdentityLinking = true;
    public const bool NoPropertyCountInference = true;
    public const bool NoTitleInference = true;
    public const bool NoStatisticalConclusion = true;

    // Closed exclusion reasons. The first five are the accepted MHP-NET-101
    // eligibility reasons; the last two are this story's dedup and correction
    // outcomes. A result never emits anything outside this array.
    public static class Reasons
    {
        public const string InvalidQuery = MarketSampleErrorCodes.InvalidQuery;
        public const string ExcludedDocumentKind = MarketSampleEligibilityReasons.ExcludedDocumentKind;
        public const string ExcludedBundleUnallocatable = MarketSampleEligibilityReasons.ExcludedBundleUnallocatable;
        public const string ExcludedFractionalUnallocatable = MarketSampleEligibilityReasons.ExcludedFractionalUnallocatable;
        public const string ExcludedSupersededDocument = MarketSampleEligibilityReasons.ExcludedSupersededDocument;
        public const string ExcludedConflictingDuplicate = "EXCLUDED_CONFLICTING_DUPLICATE";
        public const string UnavailableConflictingCorrection = "UNAVAILABLE_CONFLICTING_CORRECTION";

        public static readonly string[] All =
        [
            ExcludedDocumentKind,
            ExcludedBundleUnallocatable,
            ExcludedFractionalUnallocatable,
            ExcludedSupersededDocument,
            ExcludedConflictingDuplicate,
            UnavailableConflictingCorrection,
        ];
    }

    // Closed record/group status surface. DUPLICATE_OF_COUNTED is record-level
    // only: a group is either counted once or excluded/unavailable.
    public static class Statuses
    {
        public const string Counted = "COUNTED";
        public const string DuplicateOfCounted = "DUPLICATE_OF_COUNTED";
        public const string ExcludedDocumentKind = "EXCLUDED_DOCUMENT_KIND";
        public const string ExcludedBundleUnallocatable = "EXCLUDED_BUNDLE_UNALLOCATABLE";
        public const string ExcludedFractionalUnallocatable = "EXCLUDED_FRACTIONAL_UNALLOCATABLE";
        public const string ExcludedSupersededDocument = "EXCLUDED_SUPERSEDED_DOCUMENT";
        public const string ExcludedConflictingDuplicate = "EXCLUDED_CONFLICTING_DUPLICATE";
        public const string UnavailableConflictingCorrection = "UNAVAILABLE_CONFLICTING_CORRECTION";

        public static readonly string[] All =
        [
            Counted,
            DuplicateOfCounted,
            ExcludedDocumentKind,
            ExcludedBundleUnallocatable,
            ExcludedFractionalUnallocatable,
            ExcludedSupersededDocument,
            ExcludedConflictingDuplicate,
            UnavailableConflictingCorrection,
        ];
    }

    public static MarketSaleDeduplicationResult Dedupe(MarketSampleRequest? request)
    {
        if (request is null)
            return MarketSaleDeduplicationResult.Rejected(Reasons.InvalidQuery);

        // The reviewed MHP-NET-103 classifier owns the accepted envelope and the
        // per-record contract eligibility; dedup never re-implements either and
        // rejects exactly what 103 rejects.
        var baseline = MarketSampleEligibility.Classify(request);
        if (baseline.IsRejected)
            return MarketSaleDeduplicationResult.Rejected(baseline.Reason ?? Reasons.InvalidQuery);

        var documents = request.Documents;

        // Index by the explicit key, ordinal and case-sensitive, preserving input
        // order inside each key group.
        var indicesByKey = new Dictionary<string, List<int>>(StringComparer.Ordinal);
        for (var index = 0; index < documents.Length; index++)
        {
            var key = documents[index].DocumentKey;
            if (!indicesByKey.TryGetValue(key, out var indices))
            {
                indices = new List<int>();
                indicesByKey.Add(key, indices);
            }

            indices.Add(index);
        }

        // Exact explicit supersedes edges. An unknown target names no document
        // and therefore excludes none (the same rule as the MHP-NET-103
        // classifier); duplicate edges to one target collapse to one distinct
        // superseder.
        var supersedersByTarget = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        foreach (var document in documents)
        {
            if (document.Supersedes is null || !indicesByKey.ContainsKey(document.Supersedes))
                continue;

            if (!supersedersByTarget.TryGetValue(document.Supersedes, out var superseders))
            {
                superseders = new SortedSet<string>(StringComparer.Ordinal);
                supersedersByTarget.Add(document.Supersedes, superseders);
            }

            superseders.Add(document.DocumentKey);
        }

        var supersededKeys = new HashSet<string>(supersedersByTarget.Keys, StringComparer.Ordinal);

        // Ambiguous correction: a target with more than one distinct superseder.
        // Every key in the connected component of the explicit supersession graph
        // that contains an ambiguous target is unavailable, so a later correction
        // built on an uncertain branch can never silently win.
        var ambiguousTargets = supersedersByTarget
            .Where(pair => pair.Value.Count > 1)
            .Select(pair => pair.Key)
            .ToHashSet(StringComparer.Ordinal);

        var adjacency = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (var pair in supersedersByTarget)
        {
            foreach (var superseder in pair.Value)
            {
                if (!adjacency.TryGetValue(pair.Key, out var targetNeighbors))
                {
                    targetNeighbors = new HashSet<string>(StringComparer.Ordinal);
                    adjacency.Add(pair.Key, targetNeighbors);
                }

                targetNeighbors.Add(superseder);

                if (!adjacency.TryGetValue(superseder, out var supersederNeighbors))
                {
                    supersederNeighbors = new HashSet<string>(StringComparer.Ordinal);
                    adjacency.Add(superseder, supersederNeighbors);
                }

                supersederNeighbors.Add(pair.Key);
            }
        }

        var unavailableKeys = new HashSet<string>(StringComparer.Ordinal);
        var queue = new Queue<string>();
        foreach (var target in ambiguousTargets)
        {
            if (unavailableKeys.Add(target))
                queue.Enqueue(target);

            foreach (var superseder in supersedersByTarget[target])
                if (unavailableKeys.Add(superseder))
                    queue.Enqueue(superseder);
        }

        while (queue.Count > 0)
        {
            var key = queue.Dequeue();
            if (!adjacency.TryGetValue(key, out var neighbors))
                continue;

            foreach (var neighbor in neighbors)
                if (unavailableKeys.Add(neighbor))
                    queue.Enqueue(neighbor);
        }

        var decisions = new MarketSaleDocumentDecision[documents.Length];
        var groups = new List<MarketSaleDocumentGroup>(indicesByKey.Count);

        foreach (var pair in indicesByKey.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            var key = pair.Key;
            var indexes = pair.Value;
            var canonical = documents[indexes[0]];
            var equivalent = indexes.All(index => AreEquivalent(canonical, documents[index]));

            string status;
            string? reason;
            var counts = false;
            var rateEligible = false;

            if (supersededKeys.Contains(key))
            {
                status = Statuses.ExcludedSupersededDocument;
                reason = Reasons.ExcludedSupersededDocument;
            }
            else if (unavailableKeys.Contains(key))
            {
                status = Statuses.UnavailableConflictingCorrection;
                reason = Reasons.UnavailableConflictingCorrection;
            }
            else if (!equivalent)
            {
                status = Statuses.ExcludedConflictingDuplicate;
                reason = Reasons.ExcludedConflictingDuplicate;
            }
            else
            {
                // 103 owns the contract eligibility; its baseline decision for a
                // live key is the same for every equivalent record.
                var baselineDecision = baseline.Documents[indexes[0]];
                if (!baselineDecision.CountsAsSaleDocument)
                {
                    status = baselineDecision.ExclusionReason ?? Reasons.ExcludedDocumentKind;
                    reason = baselineDecision.ExclusionReason;
                }
                else
                {
                    status = Statuses.Counted;
                    reason = null;
                    counts = true;
                    rateEligible = baselineDecision.RateEligible;
                }
            }

            for (var i = 0; i < indexes.Count; i++)
            {
                var index = indexes[i];
                var recordStatus = status == Statuses.Counted && i > 0
                    ? Statuses.DuplicateOfCounted
                    : status;
                var isCounted = recordStatus == Statuses.Counted;

                decisions[index] = new MarketSaleDocumentDecision(
                    Index: index,
                    DocumentId: documents[index].DocumentId,
                    DocumentKey: key,
                    DocumentKind: documents[index].DocumentKind,
                    Status: recordStatus,
                    ExclusionReason: recordStatus == Statuses.Counted || recordStatus == Statuses.DuplicateOfCounted
                        ? null
                        : reason,
                    CountsAsSaleDocument: isCounted,
                    RateEligible: isCounted && rateEligible);
            }

            groups.Add(new MarketSaleDocumentGroup(
                DocumentKey: key,
                RecordIndexes: indexes.ToArray(),
                Status: status,
                ExclusionReason: reason,
                CountsAsSaleDocument: counts,
                RateEligible: counts && rateEligible));
        }

        var countedGroups = groups.Where(group => group.CountsAsSaleDocument).ToArray();
        // Joint-party means more than one recorded party; the normal sole-party
        // baseline is 1 and must not inflate the joint-party key count.
        var countedJointParty = countedGroups.Count(group => documents[group.RecordIndexes[0]].JointPartyCount > 1);

        return new MarketSaleDeduplicationResult(
            RequestAccepted: true,
            Request: request,
            Documents: decisions,
            Groups: groups,
            DistinctDocumentKeyCount: indicesByKey.Count,
            CountedDocumentKeyCount: countedGroups.Length,
            RateEligibleDocumentKeyCount: countedGroups.Count(group => group.RateEligible),
            SupersededDocumentKeyCount: groups.Count(group => group.Status == Statuses.ExcludedSupersededDocument),
            ConflictingDuplicateKeyCount: groups.Count(group => group.Status == Statuses.ExcludedConflictingDuplicate),
            UnavailableConflictingCorrectionKeyCount: groups.Count(group => group.Status == Statuses.UnavailableConflictingCorrection),
            DuplicateRecordCount: decisions.Count(decision => decision.Status == Statuses.DuplicateOfCounted),
            CountedJointPartyDocumentKeyCount: countedJointParty,
            Policy: new MarketSaleDeduplicationPolicy(
                KeyIdentityPolicy,
                SupersessionPolicy,
                DuplicatePolicy,
                JointPartyPolicy,
                EquivalencePolicy,
                NoFuzzyIdentityLinking,
                NoPropertyCountInference,
                NoTitleInference,
                NoStatisticalConclusion),
            Reason: null);
    }

    // Two records are duplicates exactly when every document-defining field
    // agrees ordinally. documentId and sourceFixtureIds are record/ingest
    // metadata, not identity: the explicit documentKey is the only identity, so
    // differing record identifiers never create a second count and never merge
    // different keys. supersedes and jointPartyCount are document content and
    // must agree, because a correction relationship or a party count is a
    // substantive difference, not a duplicate.
    private static bool AreEquivalent(MarketSampleDocument left, MarketSampleDocument right) =>
        left.DocumentKind == right.DocumentKind
        && left.RegistrationDate == right.RegistrationDate
        && left.Consideration.AmountInr == right.Consideration.AmountInr
        && left.Consideration.Currency == right.Consideration.Currency
        && left.Consideration.Availability == right.Consideration.Availability
        && left.Area.Value == right.Area.Value
        && left.Area.Unit == right.Area.Unit
        && left.Area.Basis == right.Area.Basis
        && left.PropertyClass == right.PropertyClass
        && left.Geography.SroCode == right.Geography.SroCode
        && left.Geography.District == right.Geography.District
        && left.Geography.Taluka == right.Geography.Taluka
        && left.Geography.Locality == right.Geography.Locality
        && left.Bundle.IsBundle == right.Bundle.IsBundle
        && left.Bundle.AllocationStatus == right.Bundle.AllocationStatus
        && left.FractionalShare == right.FractionalShare
        && left.Supersedes == right.Supersedes
        && left.JointPartyCount == right.JointPartyCount;
}

// Per-record decision. Documents keeps input order and one decision per
// accepted record, including excluded and duplicate ones, so every record is
// explainable. The request instance is returned by reference and never copied
// or mutated; the decision array is newly allocated.
public sealed record MarketSaleDocumentDecision(
    int Index,
    string DocumentId,
    string DocumentKey,
    string DocumentKind,
    string Status,
    string? ExclusionReason,
    bool CountsAsSaleDocument,
    bool RateEligible)
{
    public bool IsDuplicate => Status == MarketSaleDeduplication.Statuses.DuplicateOfCounted;
}

// One explicit documentKey with its input-order record indexes and the
// key-level outcome. Groups are ordered by key ordinal, never by input order,
// so output is deterministic for identical synthetic input.
public sealed record MarketSaleDocumentGroup(
    string DocumentKey,
    IReadOnlyList<int> RecordIndexes,
    string Status,
    string? ExclusionReason,
    bool CountsAsSaleDocument,
    bool RateEligible);

// Explicit, immutable policy carried by every successful result.
public sealed record MarketSaleDeduplicationPolicy(
    string KeyIdentityPolicy,
    string SupersessionPolicy,
    string DuplicatePolicy,
    string JointPartyPolicy,
    string EquivalencePolicy,
    bool NoFuzzyIdentityLinking,
    bool NoPropertyCountInference,
    bool NoTitleInference,
    bool NoStatisticalConclusion);

// Dedup result. Counts are distinct explicit document keys, never properties,
// unique homes or a statistical estimate. Rejection carries no request and no
// partial counts; a successful result keeps every record and group for audit.
public sealed record MarketSaleDeduplicationResult(
    bool RequestAccepted,
    MarketSampleRequest? Request,
    IReadOnlyList<MarketSaleDocumentDecision> Documents,
    IReadOnlyList<MarketSaleDocumentGroup> Groups,
    int DistinctDocumentKeyCount,
    int CountedDocumentKeyCount,
    int RateEligibleDocumentKeyCount,
    int SupersededDocumentKeyCount,
    int ConflictingDuplicateKeyCount,
    int UnavailableConflictingCorrectionKeyCount,
    int DuplicateRecordCount,
    int CountedJointPartyDocumentKeyCount,
    MarketSaleDeduplicationPolicy Policy,
    string? Reason)
{
    public bool IsRejected => !RequestAccepted;

    public bool HasConflictingDuplicates => ConflictingDuplicateKeyCount > 0;

    public bool HasUnavailableCorrections => UnavailableConflictingCorrectionKeyCount > 0;

    public static MarketSaleDeduplicationResult Rejected(string reason) => new(
        RequestAccepted: false,
        Request: null,
        Documents: Array.Empty<MarketSaleDocumentDecision>(),
        Groups: Array.Empty<MarketSaleDocumentGroup>(),
        DistinctDocumentKeyCount: 0,
        CountedDocumentKeyCount: 0,
        RateEligibleDocumentKeyCount: 0,
        SupersededDocumentKeyCount: 0,
        ConflictingDuplicateKeyCount: 0,
        UnavailableConflictingCorrectionKeyCount: 0,
        DuplicateRecordCount: 0,
        CountedJointPartyDocumentKeyCount: 0,
        Policy: new MarketSaleDeduplicationPolicy(
            MarketSaleDeduplication.KeyIdentityPolicy,
            MarketSaleDeduplication.SupersessionPolicy,
            MarketSaleDeduplication.DuplicatePolicy,
            MarketSaleDeduplication.JointPartyPolicy,
            MarketSaleDeduplication.EquivalencePolicy,
            MarketSaleDeduplication.NoFuzzyIdentityLinking,
            MarketSaleDeduplication.NoPropertyCountInference,
            MarketSaleDeduplication.NoTitleInference,
            MarketSaleDeduplication.NoStatisticalConclusion),
        Reason: reason);
}