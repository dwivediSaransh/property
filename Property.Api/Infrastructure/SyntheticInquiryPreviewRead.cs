using Property.Api.Application;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue for the accepted NET041
// inquiry preview. Every lookup is an exact ordinal id match; an absent id
// returns null and never falls back to another record. No contact, identity,
// title, ownership, registry or live listing data is stored here, and no query
// mutates or exposes the catalogue collection itself.
public sealed class SyntheticInquiryPreviewRead : IInquiryPreviewRead
{
    private static readonly string[] FixtureIds =
        ["listing-1", "listing-2", "listing-3", "listing-4", "listing-5"];

    public ValueTask<InquiryPreviewFixture?> FindByListingIdAsync(
        string? listingId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(listingId))
            return ValueTask.FromResult<InquiryPreviewFixture?>(null);

        // Trimming only normalizes surrounding whitespace; the identifier is
        // otherwise compared verbatim. Hostile, overlong or unknown ids simply
        // have no fixture and never match a different one.
        var normalized = listingId.Trim();
        var found = Array.Exists(FixtureIds,
            id => string.Equals(id, normalized, StringComparison.Ordinal));
        return ValueTask.FromResult<InquiryPreviewFixture?>(
            found ? new InquiryPreviewFixture(normalized) : null);
    }
}
