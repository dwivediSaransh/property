using Property.Api.Domain;

namespace Property.Api.Application;

public sealed class PropertyAccessDeniedException() : Exception("Property access is not authorized");

public sealed class PropertyFoundationService(IPropertyAccess access)
{
    public FoundationStatus PublicStatus() =>
        new("property", "UNAVAILABLE", "NotAssessed", "UNAVAILABLE", false, "FOUNDATION_ONLY");

    public async ValueTask<ResearchAvailability> ResearchAvailabilityAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var principal = await access.CurrentPrincipalAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (principal is null || string.IsNullOrWhiteSpace(principal.SubjectId)
            || principal.AppSlug != "property" || principal.Permissions is null
            || !principal.Permissions.Contains("property:research:read", StringComparer.Ordinal))
        {
            throw new PropertyAccessDeniedException();
        }

        // A durable app grant never grants source rights or paid entitlement.
        return new("UNAVAILABLE", "SOURCE_RIGHTS_AND_OPERATIONS_PENDING", null);
    }
}
