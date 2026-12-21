namespace Property.Api.Application;

// App-owned read port for the local synthetic locality-guidance preview. No
// transport, identity, provider, EF or persistence type crosses this boundary.
// A verified source adapter would need its own reviewed slice and gates.
public interface ILocalityGuidanceRead
{
    // Immutable fixture rows only. Callers never receive the underlying table.
    ValueTask<IReadOnlyList<LocalityGuidanceRow>> ListAsync(CancellationToken cancellationToken);

    // Exact id lookup. Null means the validated id has no fixture; there is no
    // fallback to another locality and no widening into a search.
    ValueTask<LocalityGuidanceRow?> GetAsync(string id, CancellationToken cancellationToken);
}

// Application-facing fixture projection. The three money concepts are separate
// disclosure states; this slice emits no numeric money, so an absent value is
// never coerced to zero or derived from another concept.
public sealed record LocalityGuidanceRow(
    string Id,
    string Label,
    int? SampleN,
    string AskingPriceState,
    string RegisteredConsiderationState,
    string AsrGuidanceState);
