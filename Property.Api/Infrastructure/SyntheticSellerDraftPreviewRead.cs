using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue for the two accepted NET046
// seller-draft examples. A fixture id is provenance metadata, not a listing,
// title record, source-rights claim or verified ownership. No query mutates a
// fixture and no caller receives mutable fixture state.
public sealed class SyntheticSellerDraftPreviewRead : ISellerDraftPreviewRead
{
    private readonly record struct Fixture(
        string PropertyType, string LocalityId, string SourceFixtureId);

    private static readonly Fixture[] Fixtures =
    [
        new("flat-apartment", "pune", "seller-draft-flat-pune-01"),
        new("agricultural-land", "pcmc", "seller-draft-agri-pcmc-01"),
    ];

    public ValueTask<SellerDraftPreviewFixture?> FindFixtureAsync(
        SellerDraftPreview draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        cancellationToken.ThrowIfCancellationRequested();

        // Exact (propertyType, localityId) lookup. An unmatched pair reports no
        // fixture id; it never widens into a search or a substituted fixture.
        var fixture = Array.Find(Fixtures,
            f => string.Equals(f.PropertyType, draft.PropertyType, StringComparison.Ordinal)
              && string.Equals(f.LocalityId, draft.LocalityId, StringComparison.Ordinal));
        return ValueTask.FromResult<SellerDraftPreviewFixture?>(
            fixture.SourceFixtureId is null
                ? null
                : new SellerDraftPreviewFixture(fixture.SourceFixtureId));
    }
}
