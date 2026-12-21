namespace Property.Api.Application;

public sealed record PropertyServerPrincipal(
    string SubjectId, string AppSlug, IReadOnlyCollection<string> Permissions);

// A future verified platform session/grant adapter implements this port.
// Request headers, UI role declarations and app slugs are not principal sources.
public interface IPropertyAccess
{
    ValueTask<PropertyServerPrincipal?> CurrentPrincipalAsync(CancellationToken cancellationToken);
}
