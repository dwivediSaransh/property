using Property.Api.Domain;

namespace Property.Api.Application;

// App-owned read port for the local synthetic Record of Rights (RoR / 7-12
// Satbara Utara) revenue extract and mutation (Ferfar) register preview
// (accepted NET066 contract). No transport, identity, entitlement, provider,
// EF or persistence type crosses this boundary. A licensed Mahabhulekh / IGR
// source would need its own reviewed slice and gates; this port is a bounded
// synthetic projection only.
public interface IRecordOfRightsPreviewRead
{
    // Exact ordinal id lookup against the immutable synthetic fixture catalogue.
    // Null means the validated id has no fixture: no fallback to another
    // listing, no widening into a search and no fabricated substitute. The
    // domain RorFixture is an immutable record; an adapter never hands out the
    // mutable catalogue table itself.
    ValueTask<RorFixture?> GetAsync(string listingId, CancellationToken cancellationToken);
}
