using Property.Api.Domain;

namespace Property.Api.Application;

// App-owned read port for the local synthetic discovery preview. No transport,
// identity, provider, EF or persistence dependency crosses this boundary. A
// verified source adapter would need its own reviewed slice and gates.
public interface IDiscoveryPreviewRead
{
    ValueTask<IReadOnlyList<DiscoveryPreviewItem>> SearchAsync(
        DiscoverySearchQuery query, CancellationToken cancellationToken);

    // Bounded detail read through the same app-owned port. A null result means
    // the validated identifier has no fixture; never a fallback to another record.
    ValueTask<DiscoveryPreviewDetail?> GetDetailAsync(
        DiscoveryDetailQuery query, CancellationToken cancellationToken);
}
