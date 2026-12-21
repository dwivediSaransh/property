using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue for the accepted NET066
// Record of Rights examples. Only the ids approved by the contract exist. No
// live Mahabhulekh, IGR Maharashtra, e-Search or revenue-office connection,
// certified 7/12 extract, mutation certificate, survey record, title opinion,
// source-rights claim or payment data is represented. Every value carries the
// domain's synthetic provenance and sourceRightsStatus NOT_APPROVED.
public sealed class SyntheticRecordOfRightsPreviewRead : IRecordOfRightsPreviewRead
{
    public ValueTask<RorFixture?> GetAsync(
        string listingId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(listingId);
        cancellationToken.ThrowIfCancellationRequested();

        // Exact ordinal lookup through the domain helper. An unmatched id
        // yields null; it never widens into a search or falls back to another
        // fixture. Callers receive the immutable record, never the catalogue.
        var fixture = RorFixtures.ByListingId(listingId);
        return ValueTask.FromResult(fixture);
    }
}
