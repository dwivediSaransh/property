using Property.Api.Application;

namespace Property.Api.Infrastructure;

public sealed class DenyPropertyAccess : IPropertyAccess
{
    public ValueTask<PropertyServerPrincipal?> CurrentPrincipalAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult<PropertyServerPrincipal?>(null);
    }
}
