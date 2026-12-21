namespace Property.Api.Application;

// App-owned read model for the local synthetic inquiry preview. It carries only
// a benign fixture identity; no contact, identity, title, ownership, provider or
// transport data crosses this port. A verified listing source needs its own
// reviewed slice and gates before anything implements this port differently.
public sealed record InquiryPreviewFixture(string Id);

// App-owned read port for the synthetic inquiry catalogue. No transport,
// identity, provider, EF or persistence dependency crosses this boundary.
public interface IInquiryPreviewRead
{
    // Exact normalized-id lookup against the bounded synthetic fixture
    // catalogue. A null result means the identifier has no fixture; it is never
    // replaced by a different record and never widened into a search. An
    // adapter must not hand mutable catalogue state to its caller.
    ValueTask<InquiryPreviewFixture?> FindByListingIdAsync(
        string? listingId, CancellationToken cancellationToken);
}
