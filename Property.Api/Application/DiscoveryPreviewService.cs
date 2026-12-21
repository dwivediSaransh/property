using System.Text.Json.Serialization;
using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate with the accepted NET027 validator,
// read through the app-owned port, then apply bounded stable pagination. No I/O,
// identity, provider, persistence or transport concern lives here.
public sealed class DiscoveryPreviewService
{
    private readonly IDiscoveryPreviewRead reader;

    public DiscoveryPreviewService(IDiscoveryPreviewRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public async ValueTask<DiscoverySearchResponse> SearchAsync(
        DiscoverySearchRequest? request, CancellationToken cancellationToken = default)
    {
        var validation = DiscoveryPreviewQueryValidator.ValidateSearch(request);
        if (!validation.IsValid)
            return DiscoverySearchResponse.Failed(validation.Error!);

        cancellationToken.ThrowIfCancellationRequested();
        var query = validation.Value!;
        var matches = await reader.SearchAsync(query, cancellationToken);

        // The validator already bounds these values; clamping keeps the service
        // safe for any future caller that supplies a normalized query directly.
        var page = Math.Clamp(query.Page, DiscoveryPreviewLimits.PageMin, int.MaxValue);
        var pageSize = Math.Clamp(query.PageSize, DiscoveryPreviewLimits.PageSizeMin,
            DiscoveryPreviewLimits.PageSizeMax);
        var total = matches.Count;
        long offset = (long)(page - 1) * pageSize;
        var items = offset >= total ? [] : matches.Skip((int)offset).Take(pageSize).ToArray();

        var pagination = new PreviewPagination(page, pageSize, total);
        // No live source rights in this slice: coverage is explicitly unavailable
        // with a null value, never zero or an inferred market figure.
        var market = new MarketComparison("UNAVAILABLE", null, null, "Live source rights not approved");
        return DiscoverySearchResponse.Succeeded(items, pagination, market);
    }

    public async ValueTask<DiscoveryDetailResult> GetDetailAsync(
        DiscoveryDetailRequest? request, CancellationToken cancellationToken = default)
    {
        var validation = DiscoveryPreviewQueryValidator.ValidateDetail(request);
        if (!validation.IsValid)
            return DiscoveryDetailResult.Failure(validation.Error!);

        cancellationToken.ThrowIfCancellationRequested();
        var detail = await reader.GetDetailAsync(validation.Value!, cancellationToken);

        // Defensive only: the validator admits just the four known fixture ids.
        // A missing projection is a bounded, client-safe unknown-id outcome and
        // never a fallback to an arbitrary record or a different fixture.
        return detail is null
            ? DiscoveryDetailResult.Failure(new DiscoveryPreviewError(
                DiscoveryPreviewErrorCodes.UnknownListingId, UnknownListingMessage))
            : DiscoveryDetailResult.Success(detail);
    }

    private const string UnknownListingMessage =
        "Listing identifier is not available in this preview.";
}

// Either the bounded detail projection or a single client-safe error. The host
// serializes the projection at the top level on success and {error:...} on failure,
// so a success carries no error and a failure carries no preview data.
public sealed record DiscoveryDetailResult(
    DiscoveryPreviewDetail? Detail, DiscoveryPreviewError? Error)
{
    public static DiscoveryDetailResult Success(DiscoveryPreviewDetail detail) => new(detail, null);
    public static DiscoveryDetailResult Failure(DiscoveryPreviewError error) => new(null, error);
}

// Explicit wire shape for the two documented envelopes. Null members are omitted
// so a success carries no error and a validation failure carries no data.
public sealed record DiscoverySearchResponse
{
    [JsonPropertyName("items")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<DiscoveryPreviewItem>? Items { get; init; }

    [JsonPropertyName("pagination")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PreviewPagination? Pagination { get; init; }

    [JsonPropertyName("marketComparison")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public MarketComparison? MarketComparison { get; init; }

    [JsonPropertyName("error")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DiscoveryPreviewError? Error { get; init; }

    public static DiscoverySearchResponse Succeeded(
        IReadOnlyList<DiscoveryPreviewItem> items, PreviewPagination pagination, MarketComparison market) =>
        new() { Items = items, Pagination = pagination, MarketComparison = market };

    public static DiscoverySearchResponse Failed(DiscoveryPreviewError error) =>
        new() { Error = error };
}
