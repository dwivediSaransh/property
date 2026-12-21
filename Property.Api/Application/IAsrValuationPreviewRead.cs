using Property.Api.Domain;

namespace Property.Api.Application;

// App-owned read port for the local synthetic Maharashtra Annual Statement of
// Rates (ASR / Ready Reckoner) preview defined by the accepted NET091
// contract. No transport, identity, HTTP, EF, provider or persistence type
// crosses this boundary. A licensed IGR e-ASR feed or certified official
// valuation would need its own reviewed slice and source-rights gates; this
// port is a bounded synthetic projection only.
public interface IAsrValuationPreviewRead
{
    // Exact ordinal lookup against the immutable synthetic fixture catalogue.
    // Null means the validated listing identifier has no live fixture: no
    // fallback to another fixture, no widening into a search and no fabricated
    // substitute. The carrier is an immutable domain value snapshot; an
    // adapter never hands out the mutable catalogue table itself.
    ValueTask<AsrValuationFixture?> GetAsync(
        string listingId, CancellationToken cancellationToken);
}
