public static class PreCancelledLaunchChecks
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

        var workDir = Path.Combine(Path.GetTempPath(), "mhp-net-021-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);
        try
        {
            var markerPath = Path.Combine(workDir, "marker.txt");
            // Node writes the marker only if it is actually launched.
            var nodeScript = $"require('fs').writeFileSync({JsonQuote(markerPath)}, 'launched')";

            using (var cts = new CancellationTokenSource())
            {
                cts.Cancel();
                try
                {
                    await ProcessRunner.RunAsync("node", $"-e \"{nodeScript}\"", workDir, TimeSpan.FromSeconds(10), cts.Token);
                    throw new InvalidOperationException("pre-cancelled token did not throw");
                }
                catch (OperationCanceledException) { Check(true, "pre-cancelled token throws OperationCanceledException before launch"); }
            }

            Check(!File.Exists(markerPath), "no child launch or marker write on pre-cancelled token");

            // Successful invocation still works.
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

    private static string JsonQuote(string value) => "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
}
