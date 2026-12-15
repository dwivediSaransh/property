// ASP.NET Core + Hot Chocolate reference only. Needs real services, DTOs, policies, tests.
using HotChocolate;
using HotChocolate.Authorization;

public sealed class ListingMutation
{
    [Authorize(Policy = "Seller")]
    public Task<ListingDraftDto> SaveListingDraftAsync(
        ListingDraftInput input, string idempotencyKey,
        [Service] IListingDraftService service,
        [Service] IUserContext user, CancellationToken ct)
    {
        // Prevent client-supplied owner IDs; current principal must own the draft.
        // Documents/photos are NOT mandatory. Staff research is a separate workflow.
        return service.SaveAsync(user.UserId, input, idempotencyKey, ct);
    }
}
