using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue for the locality preview. Only
// the two ids approved by the accepted NET-031 contract exist. No live registry,
// title, ownership, contact or payment data is represented. The fixture table is
// static readonly and is never handed to a caller.
public sealed class SyntheticLocalityGuidanceRead : ILocalityGuidanceRead
{
    private const string Unavailable = IntentAndGuidanceLimits.UnavailableState;

    private static readonly LocalityGuidanceRow[] Fixtures =
    [
        // Below the accepted cohort threshold: SUPPRESSED with a null median.
        new("pune", "Pune", 4, Unavailable, Unavailable, Unavailable),
        // No approved cohort: UNAVAILABLE with a null sampleN and null median.
        new("pcmc", "PCMC", null, Unavailable, Unavailable, Unavailable),
    ];

    public ValueTask<IReadOnlyList<LocalityGuidanceRow>> ListAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult<IReadOnlyList<LocalityGuidanceRow>>(Fixtures.ToArray());
    }

    public ValueTask<LocalityGuidanceRow?> GetAsync(string id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(id);
        cancellationToken.ThrowIfCancellationRequested();

        // Exact id lookup on the immutable table. An approved but unmatched id
        // never falls back to another fixture or widens into a search.
        var row = Array.Find(Fixtures, fixture =>
            string.Equals(fixture.Id, id, StringComparison.Ordinal));
        return ValueTask.FromResult(row);
    }
}
