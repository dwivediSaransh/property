public static class PipeDrainDeadlineChecks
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

        // Fixture 1: a parent that spawns a short-lived descendant inheriting
        // stdout/stderr, then exits. The complete operation (including pipe drains)
        // must finish within the deadline and preserve all output.
        var workDir1 = Path.Combine(Path.GetTempPath(), "mhp-net-022-normal-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir1);
        try
        {
            var scriptPath = Path.Combine(workDir1, "parent.cjs");
            var script = """
                const { spawn } = require('child_process');
                process.stdout.write('PARENT-STDOUT\n');
                process.stderr.write('PARENT-STDERR\n');
                const child = spawn(process.execPath, ['-e', "setTimeout(()=>{process.stdout.write('DESCENDANT-STDOUT\\n');process.stderr.write('DESCENDANT-STDERR\\n');process.exit(0);},50)"], { stdio: 'inherit', detached: true });
                child.unref();
                process.exit(0);
                """;
            await File.WriteAllTextAsync(scriptPath, script, cancellationToken);

            var started = DateTime.UtcNow;
            var result = await ProcessRunner.RunAsync("node", $"\"{scriptPath}\"", workDir1, TimeSpan.FromSeconds(10), cancellationToken);
            var elapsed = DateTime.UtcNow - started;

            Check(result.ExitCode == 0, "pipe-drain normal: parent exits 0");
            Check(!result.TimedOut, "pipe-drain normal: not timed out");
            Check(elapsed < TimeSpan.FromSeconds(10), "pipe-drain normal: finished within bounded deadline");
            Check(result.StandardOutput.Contains("PARENT-STDOUT", StringComparison.Ordinal), "pipe-drain normal: parent stdout preserved");
            Check(result.StandardOutput.Contains("DESCENDANT-STDOUT", StringComparison.Ordinal), "pipe-drain normal: descendant stdout preserved");
            Check(result.StandardError.Contains("PARENT-STDERR", StringComparison.Ordinal), "pipe-drain normal: parent stderr preserved");
            Check(result.StandardError.Contains("DESCENDANT-STDERR", StringComparison.Ordinal), "pipe-drain normal: descendant stderr preserved");
        }
        finally
        {
            try { Directory.Delete(workDir1, recursive: true); } catch { /* best effort */ }
        }

        // Fixture 2: a parent that exits immediately while a descendant holds the
        // inherited pipes beyond the deadline. The operation must be bounded and
        // throw TimeoutException rather than hang.
        var workDir2 = Path.Combine(Path.GetTempPath(), "mhp-net-022-timeout-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir2);
        try
        {
            var scriptPath = Path.Combine(workDir2, "parent.cjs");
            var script = """
                const { spawn } = require('child_process');
                const child = spawn(process.execPath, ['-e', "setTimeout(()=>{process.stdout.write('LATE-OUTPUT\\n');process.exit(0);},5000)"], { stdio: 'inherit', detached: true });
                child.unref();
                process.exit(0);
                """;
            await File.WriteAllTextAsync(scriptPath, script, cancellationToken);

            var started = DateTime.UtcNow;
            bool threwTimeout = false;
            try
            {
                await ProcessRunner.RunAsync("node", $"\"{scriptPath}\"", workDir2, TimeSpan.FromMilliseconds(500), cancellationToken);
            }
            catch (TimeoutException)
            {
                threwTimeout = true;
            }
            var elapsed = DateTime.UtcNow - started;

            Check(threwTimeout, "pipe-drain deadline: descendant holding pipes throws TimeoutException");
            Check(elapsed < TimeSpan.FromSeconds(5), "pipe-drain deadline: operation bounded, not hung");
        }
        finally
        {
            try { Directory.Delete(workDir2, recursive: true); } catch { /* best effort */ }
        }

        // Caller cancellation still propagates even with pipe drains.
        var workDir3 = Path.Combine(Path.GetTempPath(), "mhp-net-022-cancel-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir3);
        try
        {
            var scriptPath = Path.Combine(workDir3, "parent.cjs");
            var script = """
                const { spawn } = require('child_process');
                const child = spawn(process.execPath, ['-e', "setTimeout(()=>{},10000)"], { stdio: 'inherit', detached: true });
                child.unref();
                setTimeout(()=>{}, 10000);
                """;
            await File.WriteAllTextAsync(scriptPath, script, cancellationToken);

            using (var cts = new CancellationTokenSource())
            {
                var task = ProcessRunner.RunAsync("node", $"\"{scriptPath}\"", workDir3, TimeSpan.FromSeconds(10), cts.Token);
                await Task.Delay(200, cancellationToken);
                cts.Cancel();
                bool threwCancel = false;
                try { await task; }
                catch (OperationCanceledException) { threwCancel = true; }
                Check(threwCancel, "pipe-drain cancel: caller cancellation throws OperationCanceledException");
            }
        }
        finally
        {
            try { Directory.Delete(workDir3, recursive: true); } catch { /* best effort */ }
        }

        return checks;
    }
}
