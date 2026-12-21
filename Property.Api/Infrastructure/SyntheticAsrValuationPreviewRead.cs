using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue for the accepted NET091
// examples: PCMC Wakad apartment, Hinjawadi development plot and missing
// coverage. No live IGR e-ASR connection, official valuation, stamp-duty
// computation, payment, title approval or legal conclusion is represented.
// Every value carries sourceRightsStatus NOT_APPROVED. The catalogue is frozen
// after first use and is never exposed mutably; callers receive the immutable
// domain snapshot only.
public sealed class SyntheticAsrValuationPreviewRead : IAsrValuationPreviewRead
{
    private static readonly IReadOnlyDictionary<string, AsrValuationFixture> Fixtures =
        AsrValuationFixture.All.ToDictionary(
            fixture => fixture.ListingId,
            fixture => fixture,
            StringComparer.Ordinal);

    public ValueTask<AsrValuationFixture?> GetAsync(
        string listingId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(listingId);
        cancellationToken.ThrowIfCancellationRequested();

        // Exact ordinal lookup. An unmatched id yields null; it never widens
        // into a search or falls back to another fixture. The NOT_INDEXED
        // locality is contract-shape only and is deliberately not a live key.
        return ValueTask.FromResult(
            Fixtures.TryGetValue(listingId, out var fixture) ? fixture : null);
    }
}
