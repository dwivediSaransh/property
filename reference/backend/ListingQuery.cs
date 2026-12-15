// ASP.NET Core + Hot Chocolate reference only. Requires actual DbContext, policies and services.
// This is an implementation sketch, not compiled/running product code.
using HotChocolate;
using HotChocolate.Authorization;
using HotChocolate.Types;

public sealed class ListingQuery
{
    public async Task<ListingPageDto> SearchListings(
        ListingFiltersInput filters,
        int first,
        string? after,
        [Service] IListingSearchService service,
        CancellationToken ct)
    {
        if (first < 1 || first > 100) throw new GraphQLException("INVALID_PAGE_SIZE");
        var validated = filters.ValidateAndNormalize(); // Validate distance, money, area and geo IDs
        return await service.SearchPublishedAsync(validated, first, after, ct);
    }
}

// IListingSearchService should query only published/approved listings, use indexed geography,
// perform deterministic cursor pagination, and return listing research status as NOT_ASSESSED
// unless research is separately approved. Never expose a seller phone in ListingPageDto.
