using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue. Every record carries explicit
// provenance; an absent money value stays null. No query mutates a fixture and no
// fixture collection is handed to a caller. This is a local preview only: it is
// not a data source, source-rights claim, title record or live listing store.
public sealed class SyntheticDiscoveryPreviewRead : IDiscoveryPreviewRead
{
    private static readonly DiscoveryPreviewItem[] Fixtures =
    [
        new("listing-1", "Synthetic Pune apartment listing", "pune", "Residential Apartment",
            7_500_000, 7_200_000,
            new AsrGuidance(AsrGuidance.Available, 6_800_000,
                DiscoveryPreviewLimits.AsrUnitPerCarpetSqft, "2026-04-01T00:00:00.000Z"),
            "available", PreviewProvenance.Synthetic("listing-1")),
        new("fixture-pune-flat-01", "Synthetic Pune flat (Fixture)", "pune", "Residential Apartment",
            4_200_000, null, null, "unavailable",
            PreviewProvenance.Synthetic("fixture-pune-flat-01")),
        new("fixture-pune-office-02", "Simulated Commercial Office (Fixture)", "hinjawadi", "Commercial Office",
            null, null, null, "unavailable",
            PreviewProvenance.Synthetic("fixture-pune-office-02")),
        new("fixture-pune-plot-03", "Synthetic Development Plot (Fixture)", "wakad", "Development Plot",
            2_500_000, null,
            new AsrGuidance(AsrGuidance.Available, 3_200, DiscoveryPreviewLimits.AsrUnitPerLandSqm,
                "2026-04-01T00:00:00.000Z"),
            "available", PreviewProvenance.Synthetic("fixture-pune-plot-03")),
    ];

    public ValueTask<IReadOnlyList<DiscoveryPreviewItem>> SearchAsync(
        DiscoverySearchQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        var matches = Fixtures.Where(item => Matches(item, query))
                              .OrderBy(item => item.Id, StringComparer.Ordinal)
                              .ToArray();
        return ValueTask.FromResult<IReadOnlyList<DiscoveryPreviewItem>>(matches);
    }

    public ValueTask<DiscoveryPreviewDetail?> GetDetailAsync(
        DiscoveryDetailQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        // Exact id lookup: a validated but unmatched id never falls back to an
        // arbitrary fixture and never widens into a search over other records.
        var item = Array.Find(Fixtures, fixture =>
            string.Equals(fixture.Id, query.ListingId, StringComparison.Ordinal));
        if (item is null)
            return ValueTask.FromResult<DiscoveryPreviewDetail?>(null);

        var hasEvidence = item.AsrGuidance?.State == AsrGuidance.Available
            || item.AskingPrice is not null
            || item.RegistrationConsideration is not null;
        var state = hasEvidence
            ? DiscoveryPreviewDetail.StateAvailable
            : DiscoveryPreviewDetail.StateUnavailable;
        var checkedAt = hasEvidence ? DiscoveryPreviewLimits.SyntheticCheckedAt : null;
        var registry = hasEvidence ? RegistryTransactions.Synthetic() : RegistryTransactions.None();

        var limitations = new List<string> { DiscoveryPreviewLimits.DetailEvidenceLimitation };
        if (item.AskingPrice is null && item.RegistrationConsideration is null && item.AsrGuidance is null)
            limitations.Add("Asking price, registered consideration and ASR guidance are unavailable in this synthetic preview.");
        else if (item.RegistrationConsideration is null && item.AsrGuidance is null)
            limitations.Add("Registered consideration and ASR guidance are unavailable in this synthetic preview.");
        else if (item.RegistrationConsideration is null)
            limitations.Add("Registered consideration is unavailable in this synthetic preview.");
        else if (item.AsrGuidance is null)
            limitations.Add("ASR guidance is unavailable in this synthetic preview.");

        // Redacted by construction: no contact detail is ever collected, parsed
        // or emitted. The scope text is a fixed, PII-free synthetic label.
        var researchScope = hasEvidence
            ? "Synthetic parcel check for " + DiscoveryPreviewLimits.RedactionMarker + " (contact redacted)"
            : "Synthetic research scope unavailable for this fixture.";

        var detail = DiscoveryPreviewDetail.From(
            item, state, checkedAt, researchScope, limitations.ToArray(), registry);
        return ValueTask.FromResult<DiscoveryPreviewDetail?>(detail);
    }

    private static bool Matches(DiscoveryPreviewItem item, DiscoverySearchQuery query)
    {
        // The mobile 'all' locality is a wildcard within the synthetic catalogue;
        // it never widens to a live or unverified source.
        if (query.Locality is not null && query.Locality != "all"
            && !string.Equals(item.Locality, query.Locality, StringComparison.Ordinal))
            return false;

        if (query.PropertyClass is not null
            && !string.Equals(item.PropertyClass, query.PropertyClass, StringComparison.Ordinal))
            return false;

        // Web propertyType uses the four-value vocabulary. Only the three
        // documented class equivalences are applied; 'villa' has no mobile class
        // and therefore matches no fixture instead of inventing an equivalence.
        if (query.PropertyType is not null)
        {
            var mapped = query.PropertyType switch
            {
                "apartment" => "Residential Apartment",
                "commercial" => "Commercial Office",
                "plot" => "Development Plot",
                _ => null,
            };
            if (mapped is null || !string.Equals(item.PropertyClass, mapped, StringComparison.Ordinal))
                return false;
        }

        // A budget applies only to a present asking amount. An unavailable amount
        // is never coerced to zero and never satisfies a bounded budget filter.
        if (query.BudgetMin is long min && (item.AskingPrice is null || item.AskingPrice.Value < min))
            return false;
        if (query.BudgetMax is long max && (item.AskingPrice is null || item.AskingPrice.Value > max))
            return false;

        return true;
    }
}
