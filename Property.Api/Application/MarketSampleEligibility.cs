using Property.Api.Domain;

namespace Property.Api.Application;

// Pure MHP-NET-103 eligibility classifier over the accepted MHP-NET-102 typed
// request. It implements the contract's eligibilityRules: only SALE_DEED is an
// eligible sale instrument for the count; non-sale kinds (mortgage, release,
// lease, charge, gift, POA execution, partition and any unlisted kind) are
// excluded; an unallocatable bundle and an unallocatable/unknown fractional share
// are excluded; an explicit supersedes chain counts only the terminal live
// document; distinct documentKey values count once. The rate sample additionally
// requires a DISCLOSED positive INR consideration and a present area with a
// non-negative finite value and a dimensionally compatible basis/unit pair.
// There is no inference, no fuzzy matching, no input mutation, no title or
// property-count conclusion and no statistical suppression (that is a later
// slice). Synthetic local preview only.
public static class MarketSampleEligibility
{
    public const string Contract = "property-market-sample-eligibility";
    public const string ImplementedStory = "MHP-NET-103";
    public const string Provenance = MarketSampleLimits.SyntheticProvenanceKind;

    // Closed bundle allocation states from MarketSampleLimits.AllocationStatuses.
    private const string AllocationUnallocatable = "UNALLOCATABLE";
    private const string AllocationUnknown = "UNKNOWN";

    public static MarketSampleEligibilityResult Classify(MarketSampleRequest? request)
    {
        if (request is null || !IsAcceptableEnvelope(request))
            return MarketSampleEligibilityResult.Rejected(MarketSampleErrorCodes.InvalidQuery);

        var documents = request.Documents;

        // Index the accepted records by their closed dedup key so a shared key
        // counts once and explicit supersession can be resolved exactly.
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

        // A document is superseded when another accepted record names its
        // documentKey in supersedes. An unknown target names no document and
        // therefore excludes none; the naming document itself stays live unless
        // something else supersedes it.
        var supersededKeys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var document in documents)
        {
            if (document.Supersedes is not null && indicesByKey.ContainsKey(document.Supersedes))
                supersededKeys.Add(document.Supersedes);
        }

        var decisions = new MarketSampleDocumentEligibility[documents.Length];
        for (var index = 0; index < documents.Length; index++)
        {
            decisions[index] = Decide(
                documents[index],
                supersededKeys.Contains(documents[index].DocumentKey));
        }

        // Aggregate at documentKey granularity: a key counts once, and where
        // duplicate records share a key the key is eligible when at least one
        // record for it is an eligible sale instrument. The first such record in
        // input order supplies the consideration and area used for the rate
        // sample, so the result is deterministic and independent of duplicates.
        var distinctSaleDocumentKeyCount = 0;
        var rateEligibleDocumentKeyCount = 0;
        foreach (var pair in indicesByKey)
        {
            if (supersededKeys.Contains(pair.Key))
                continue;

            var counts = false;
            var rateEligible = false;
            foreach (var candidateIndex in pair.Value)
            {
                var decision = decisions[candidateIndex];
                if (decision.CountsAsSaleDocument)
                    counts = true;

                if (decision.RateEligible)
                    rateEligible = true;
            }

            if (counts)
                distinctSaleDocumentKeyCount++;

            if (rateEligible)
                rateEligibleDocumentKeyCount++;
        }

        return new MarketSampleEligibilityResult(
            true,
            request,
            decisions,
            distinctSaleDocumentKeyCount,
            rateEligibleDocumentKeyCount,
            null);
    }

    private static MarketSampleDocumentEligibility Decide(
        MarketSampleDocument document,
        bool superseded)
    {
        if (superseded)
            return new MarketSampleDocumentEligibility(
                document.DocumentId,
                document.DocumentKey,
                document.DocumentKind,
                CountsAsSaleDocument: false,
                RateEligible: false,
                ExclusionReason: MarketSampleEligibilityReasons.ExcludedSupersededDocument);

        if (!IsSaleKind(document.DocumentKind))
            return new MarketSampleDocumentEligibility(
                document.DocumentId,
                document.DocumentKey,
                document.DocumentKind,
                CountsAsSaleDocument: false,
                RateEligible: false,
                ExclusionReason: MarketSampleEligibilityReasons.ExcludedDocumentKind);

        if (IsUnallocatableBundle(document.Bundle))
            return new MarketSampleDocumentEligibility(
                document.DocumentId,
                document.DocumentKey,
                document.DocumentKind,
                CountsAsSaleDocument: false,
                RateEligible: false,
                ExclusionReason: MarketSampleEligibilityReasons.ExcludedBundleUnallocatable);

        if (!IsFractionalAllocatable(document.FractionalShare))
            return new MarketSampleDocumentEligibility(
                document.DocumentId,
                document.DocumentKey,
                document.DocumentKind,
                CountsAsSaleDocument: false,
                RateEligible: false,
                ExclusionReason: MarketSampleEligibilityReasons.ExcludedFractionalUnallocatable);

        var rateEligible = IsRateEligible(document);
        return new MarketSampleDocumentEligibility(
            document.DocumentId,
            document.DocumentKey,
            document.DocumentKind,
            CountsAsSaleDocument: true,
            RateEligible: rateEligible,
            ExclusionReason: rateEligible ? null : RateExclusionReason(document));
    }

    private static bool IsSaleKind(string? documentKind) =>
        string.Equals(
            documentKind,
            MarketSampleLimits.DocumentKindSale,
            StringComparison.Ordinal);

    // The contract excludes a bundle with UNALLOCATABLE or UNKNOWN allocation.
    // UNALLOCATABLE is excluded even when the bundle flag is absent because the
    // record itself asserts it cannot be allocated; UNKNOWN only excludes a
    // bundle, because a non-bundle record carries no allocation claim.
    private static bool IsUnallocatableBundle(MarketSampleBundle bundle)
    {
        if (string.Equals(bundle.AllocationStatus, AllocationUnallocatable, StringComparison.Ordinal))
            return true;

        return bundle.IsBundle
            && string.Equals(bundle.AllocationStatus, AllocationUnknown, StringComparison.Ordinal);
    }

    private static bool IsFractionalAllocatable(decimal? fractionalShare) =>
        fractionalShare is null || MarketSampleLimits.IsValidFractionalShare(fractionalShare);

    private static bool IsRateEligible(MarketSampleDocument document)
    {
        if (document.Consideration.Availability != MarketSampleLimits.ConsiderationDisclosed)
            return false;

        if (document.Consideration.Currency != MarketSampleLimits.ConsiderationCurrency)
            return false;

        if (document.Consideration.AmountInr is not { } amount || amount <= 0)
            return false;

        return IsUsableArea(document.Area);
    }

    private static bool IsUsableArea(MarketSampleArea area) =>
        area.Value >= 0m
        && MarketSampleLimits.IsCompatibleArea(area.Basis, area.Unit);

    private static string RateExclusionReason(MarketSampleDocument document) =>
        document.Consideration.Availability == MarketSampleLimits.ConsiderationSuppressed
            ? MarketSampleEligibilityReasons.RateExcludedConsiderationSuppressed
            : document.Consideration.Availability == MarketSampleLimits.ConsiderationUnavailable
                ? MarketSampleEligibilityReasons.RateExcludedConsiderationUnavailable
                : MarketSampleEligibilityReasons.RateExcludedAreaUnknownOrUnsupported;

    // The classifier consumes an already-validated request. These preconditions
    // are the envelope rules that make counting unambiguous: a stable non-empty
    // dedup key, a real registration date, non-empty geography and synthetic
    // market fixture ids, and a DISCLOSED consideration that is a positive
    // amount. Any violation rejects the whole request (never a partial count)
    // with the closed INVALID_QUERY envelope code.
    private static bool IsAcceptableEnvelope(MarketSampleRequest request)
    {
        if (request.Scope is null)
            return false;

        foreach (var document in request.Documents)
        {
            if (string.IsNullOrWhiteSpace(document.DocumentId)
                || string.IsNullOrWhiteSpace(document.DocumentKey))
                return false;

            if (document.RegistrationDate == default)
                return false;

            if (document.Geography is null
                || string.IsNullOrWhiteSpace(document.Geography.SroCode)
                || string.IsNullOrWhiteSpace(document.Geography.District)
                || string.IsNullOrWhiteSpace(document.Geography.Taluka))
                return false;

            if (document.SourceFixtureIds.IsEmpty)
                return false;

            foreach (var fixtureId in document.SourceFixtureIds)
            {
                if (!MarketSampleLimits.IsSyntheticMarketFixture(fixtureId))
                    return false;
            }

            if (document.Consideration.Availability == MarketSampleLimits.ConsiderationDisclosed
                && (document.Consideration.AmountInr is not { } amount || amount <= 0))
                return false;
        }

        return true;
    }
}

// Per-document and aggregate eligibility result. Documents keeps the input
// order and one decision per accepted record, including excluded ones, so a
// caller can explain every exclusion with a closed reason code. The request
// instance is returned by reference and never copied or mutated; the decision
// array is newly allocated and holds no references into mutable input.
public sealed record MarketSampleDocumentEligibility(
    string DocumentId,
    string DocumentKey,
    string DocumentKind,
    bool CountsAsSaleDocument,
    bool RateEligible,
    string? ExclusionReason)
{
    public bool IsSaleAndRateEligible => CountsAsSaleDocument && RateEligible;
}

public sealed record MarketSampleEligibilityResult(
    bool RequestAccepted,
    MarketSampleRequest? Request,
    IReadOnlyList<MarketSampleDocumentEligibility> Documents,
    int DistinctSaleDocumentKeyCount,
    int RateEligibleDocumentKeyCount,
    string? Reason)
{
    public bool IsRejected => !RequestAccepted;

    public static MarketSampleEligibilityResult Rejected(string reason) =>
        new(
            RequestAccepted: false,
            Request: null,
            Documents: Array.Empty<MarketSampleDocumentEligibility>(),
            DistinctSaleDocumentKeyCount: 0,
            RateEligibleDocumentKeyCount: 0,
            Reason: reason);
}

// Closed eligibility reason vocabulary from the accepted MHP-NET-101 contract.
// The array order is the contract order; the classifier never emits a code
// outside this array.
public static class MarketSampleEligibilityReasons
{
    public const string ExcludedDocumentKind = "EXCLUDED_DOCUMENT_KIND";
    public const string ExcludedBundleUnallocatable = "EXCLUDED_BUNDLE_UNALLOCATABLE";
    public const string ExcludedFractionalUnallocatable = "EXCLUDED_FRACTIONAL_UNALLOCATABLE";
    public const string ExcludedSupersededDocument = "EXCLUDED_SUPERSEDED_DOCUMENT";
    public const string RateExcludedConsiderationSuppressed = "RATE_EXCLUDED_CONSIDERATION_SUPPRESSED";
    public const string RateExcludedConsiderationUnavailable = "RATE_EXCLUDED_CONSIDERATION_UNAVAILABLE";
    public const string RateExcludedAreaUnknownOrUnsupported = "RATE_EXCLUDED_AREA_UNKNOWN_OR_UNSUPPORTED";

    public static readonly string[] All =
    [
        ExcludedDocumentKind,
        ExcludedBundleUnallocatable,
        ExcludedFractionalUnallocatable,
        ExcludedSupersededDocument,
        RateExcludedConsiderationSuppressed,
        RateExcludedConsiderationUnavailable,
        RateExcludedAreaUnknownOrUnsupported,
    ];
}