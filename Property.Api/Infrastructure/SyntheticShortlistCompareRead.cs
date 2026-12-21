using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue for the accepted NET036
// comparison examples. Every projection carries synthetic provenance; an absent
// money value stays null. No query mutates a fixture and no caller ever receives
// the stored arrays. This is a local preview catalogue, not a data source,
// source-rights claim, title record or live listing store.
public sealed class SyntheticShortlistCompareRead : IShortlistCompareRead
{
    private sealed record Fixture(
        string Id,
        string Title,
        string LocalityId,
        string LocalityLabel,
        string PropertyType,
        string? PropertyClass,
        long? AskingPrice,
        long? RegistrationConsideration,
        AsrGuidance? AsrGuidance,
        string Coverage,
        string[] EvidenceLimitations);

    private static readonly Fixture[] Fixtures =
    [
        new("listing-1", "Synthetic Pune apartment listing", "pune", "Pune",
            "apartment", "Residential Apartment", 7_500_000, 7_200_000,
            new AsrGuidance(AsrGuidance.Available, 6_800_000,
                DiscoveryPreviewLimits.AsrUnitPerCarpetSqft, "2026-04-01T00:00:00.000Z"),
            ShortlistCompareLimits.CoverageAvailable,
            [DiscoveryPreviewLimits.DetailEvidenceLimitation]),
        new("listing-2", "Synthetic Pune 3 BHK apartment preview", "pune", "Pune",
            "apartment", "Residential Apartment", 9_200_000, null,
            new AsrGuidance(AsrGuidance.Available, 8_100_000,
                DiscoveryPreviewLimits.AsrUnitPerCarpetSqft, "2026-04-01T00:00:00.000Z"),
            ShortlistCompareLimits.CoverageUnavailable,
            ["Synthetic fixture data; registered consideration is unavailable and not verified title."]),
        new("listing-3", "Synthetic PCMC residential villa preview", "pcmc", "PCMC",
            "villa", null, 11_500_000, 10_800_000,
            new AsrGuidance(AsrGuidance.Available, 9_900_000,
                DiscoveryPreviewLimits.AsrUnitPerCarpetSqft, "2026-04-01T00:00:00.000Z"),
            ShortlistCompareLimits.CoverageUnavailable,
            ["Synthetic fixture data; villa has no mobile property class; not a verified title."]),
        new("listing-4", "Synthetic Pune residential plot preview", "pune", "Pune",
            "plot", "Development Plot", 5_400_000, null,
            new AsrGuidance(AsrGuidance.Available, 4_900_000,
                DiscoveryPreviewLimits.AsrUnitPerLandSqm, "2026-04-01T00:00:00.000Z"),
            ShortlistCompareLimits.CoverageUnavailable,
            ["Synthetic fixture data; plot boundary and title checks remain unassessed."]),
        new("listing-5", "Synthetic PCMC commercial unit preview", "pcmc", "PCMC",
            "commercial", "Commercial Office", 13_000_000, null, null,
            ShortlistCompareLimits.CoverageUnavailable,
            ["Synthetic fixture data; registered consideration and ASR guidance are unavailable."]),
    ];

    public ValueTask<IReadOnlyList<CompareColumn?>> ReadAsync(
        IReadOnlyList<string> listingIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(listingIds);
        cancellationToken.ThrowIfCancellationRequested();

        var columns = new CompareColumn?[listingIds.Count];
        for (var i = 0; i < listingIds.Count; i++)
        {
            // Exact id lookup. An unmatched id yields a null slot; it never
            // widens into a search or falls back to another fixture.
            var fixture = Array.Find(Fixtures,
                f => string.Equals(f.Id, listingIds[i], StringComparison.Ordinal));
            columns[i] = fixture is null ? null : Project(fixture);
        }
        return ValueTask.FromResult<IReadOnlyList<CompareColumn?>>(columns);
    }

    private static CompareColumn Project(Fixture fixture) =>
        new(
            fixture.Id,
            fixture.Title,
            new CompareLocality(fixture.LocalityId, fixture.LocalityLabel,
                ShortlistCompareLimits.VocabularyWeb),
            fixture.PropertyType,
            fixture.PropertyClass,
            fixture.AskingPrice,
            fixture.RegistrationConsideration,
            fixture.AsrGuidance,
            fixture.Coverage,
            (string[])fixture.EvidenceLimitations.Clone(),
            PreviewProvenance.Synthetic(fixture.Id));
}
