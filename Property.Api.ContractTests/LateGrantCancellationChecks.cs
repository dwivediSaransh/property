using Property.Api;
using Property.Api.Application;

public static class LateGrantCancellationChecks
{
    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        var access = new LateGrantAccess(new("synthetic", "property", ["property:research:read"]));
        using (var cts = new CancellationTokenSource())
        {
            var task = new PropertyFoundationService(access).ResearchAvailabilityAsync(cts.Token);
            // Give the adapter a chance to enter its wait on the test-owned signal.
            await Task.Delay(50, cancellationToken);
            cts.Cancel();
            try
            {
                await task;
                throw new InvalidOperationException("cancellation was not observed");
            }
            catch (OperationCanceledException ex)
            {
                Check(ex.CancellationToken == cts.Token,
                      "cancellation carries the original token");
            }
        }

        // Now release the completion signal so a later uncancelled call can proceed
        // and receive the (now valid) grant; the service still yields unavailable/null.
        access.Signal.TrySetResult();
        var result = await new PropertyFoundationService(access).ResearchAvailabilityAsync(cancellationToken);
        Check(result.State == "UNAVAILABLE", "subsequent uncancelled call state is UNAVAILABLE");
        Check(result.Reason == "SOURCE_RIGHTS_AND_OPERATIONS_PENDING",
              "subsequent uncancelled call reason is pending");
        Check(result.Value is null, "subsequent uncancelled call value is null");

        return checks;
    }

    sealed class LateGrantAccess(PropertyServerPrincipal principal) : IPropertyAccess
    {
        public TaskCompletionSource Signal { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public async ValueTask<PropertyServerPrincipal?> CurrentPrincipalAsync(CancellationToken cancellationToken)
        {
            await Signal.Task.WaitAsync(cancellationToken);
            return principal;
        }
    }
}