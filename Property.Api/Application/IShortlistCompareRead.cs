using Property.Api.Domain;

namespace Property.Api.Application;

// App-owned read port for the local synthetic shortlist comparison catalogue.
// No transport, identity, provider, EF or persistence dependency crosses this
// boundary. A verified data source would need its own reviewed slice and gates.
public interface IShortlistCompareRead
{
    // Exact ordered lookup against the bounded synthetic fixture catalogue. One
    // entry per requested identifier, in request order; a null entry means that
    // id has no fixture and is never replaced by a different record. An adapter
    // must not hand out mutable fixture state to its caller.
    ValueTask<IReadOnlyList<CompareColumn?>> ReadAsync(
        IReadOnlyList<string> listingIds, CancellationToken cancellationToken);
}
