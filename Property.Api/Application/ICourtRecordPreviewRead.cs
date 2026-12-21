using Property.Api.Domain;

namespace Property.Api.Application;

// App-owned read port for the local synthetic Court Record (eCourts CNR /
// civil jurisdiction / interim stay) and tribunal scope preview defined by the
// accepted NET071 contract. No transport, identity, HTTP, EF, provider or
// persistence type crosses this boundary. A licensed eCourts/CIS or DRT source
// would need its own reviewed slice and source-rights gates; this port is a
// bounded synthetic projection only.
public interface ICourtRecordPreviewRead
{
    // Exact ordinal id lookup against the immutable synthetic fixture catalogue.
    // Null means the validated id has no fixture: no fallback to another
    // listing, no widening into a search and no fabricated substitute. The
    // domain CourtFixture is an immutable record; an adapter never hands out
    // the mutable catalogue table itself.
    ValueTask<CourtFixture?> GetAsync(string listingId, CancellationToken cancellationToken);
}
