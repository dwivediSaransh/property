public static class ToolCancellationChecks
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

        var workDir = Path.Combine(Path.GetTempPath(), "mhp-net-019-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);
        try
        {
            // Invalid timeout.
            try
            {
                await ProcessRunner.RunAsync("node", "--version", workDir, TimeSpan.Zero, cancellationToken);
                throw new InvalidOperationException("invalid timeout did not throw");
            }
            catch (ArgumentOutOfRangeException) { Check(true, "invalid timeout throws ArgumentOutOfRangeException"); }

            // Missing executable.
            try
            {
                await ProcessRunner.RunAsync("definitely-missing-tool-xyz-12345", "", workDir, TimeSpan.FromSeconds(2), cancellationToken);
                throw new InvalidOperationException("missing executable did not throw");
            }
            catch (InvalidOperationException ex)
            {
                Check(ex.Message.Contains("not available", StringComparison.Ordinal), "missing executable throws InvalidOperationException");
            }

            // Pre-cancelled caller token.
            using (var cts = new CancellationTokenSource())
            {
                cts.Cancel();
                try
                {
                    await ProcessRunner.RunAsync("node", "-e \"setTimeout(()=>{},10000)\"", workDir, TimeSpan.FromSeconds(10), cts.Token);
                    throw new InvalidOperationException("pre-cancelled token did not throw");
                }
                catch (OperationCanceledException) { Check(true, "pre-cancelled caller token throws OperationCanceledException"); }
            }

            // Caller cancellation after owned child startup.
            using (var cts = new CancellationTokenSource())
            {
                var task = ProcessRunner.RunAsync("node", "-e \"setTimeout(()=>{},10000)\"", workDir, TimeSpan.FromSeconds(10), cts.Token);
                await Task.Delay(200, cancellationToken);
                cts.Cancel();
                try
                {
                    await task;
                    throw new InvalidOperationException("caller cancellation after startup did not throw");
                }
                catch (OperationCanceledException) { Check(true, "caller cancellation after child startup throws OperationCanceledException"); }
            }

            // Genuine deadline timeout.
            try
            {
                await ProcessRunner.RunAsync("node", "-e \"setTimeout(()=>{},10000)\"", workDir, TimeSpan.FromMilliseconds(200), cancellationToken);
                throw new InvalidOperationException("deadline timeout did not throw");
            }
            catch (TimeoutException) { Check(true, "genuine deadline timeout throws TimeoutException"); }

            // Later healthy child invocation succeeds.
            var healthy = await ProcessRunner.RunAsync("node", "--version", workDir, TimeSpan.FromSeconds(10), cancellationToken);
            Check(healthy.ExitCode == 0, "later healthy child invocation succeeds");
            Check(!healthy.TimedOut, "healthy invocation not timed out");

            return checks;
        }
        finally
        {
            try { Directory.Delete(workDir, recursive: true); } catch { /* best effort */ }
        }
    }
}