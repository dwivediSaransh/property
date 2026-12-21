using System.Text;

public static class ToolOutputChecks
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

        // Create a synthetic, test-owned Node script in a temp working directory.
        var workDir = Path.Combine(Path.GetTempPath(), "mhp-net-018-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);
        try
        {
            // Bounded payloads larger than typical pipe buffers (64 KiB) on both streams.
            const int stdoutBytes = 100_000;
            const int stderrBytes = 90_000;
            var scriptPath = Path.Combine(workDir, "probe.mjs");
            var script = """
                const stdoutCount = 100000;
                const stderrCount = 90000;
                process.stdout.write('A'.repeat(stdoutCount));
                process.stdout.write('\nUNICODE-STDOUT-\u03A9-\u03B1\n');
                process.stderr.write('B'.repeat(stderrCount));
                process.stderr.write('\nUNICODE-STDERR-\u0394-\u03B2\n');
                // Shell metacharacters must be treated as literal data, never interpreted.
                process.stdout.write('SHELL-META-;|&$()`\n');
                process.exit(42);
                """;
            await File.WriteAllTextAsync(scriptPath, script, Encoding.UTF8, cancellationToken);

            var started = DateTime.UtcNow;
            var result = await ProcessRunner.RunAsync(
                "node",
                $"\"{scriptPath}\"",
                workDir,
                TimeSpan.FromSeconds(10),
                cancellationToken);
            var elapsed = DateTime.UtcNow - started;

            Check(result.ExitCode == 42, "node probe exits with nonzero code 42");
            Check(!result.TimedOut, "node probe did not time out");
            Check(elapsed < TimeSpan.FromSeconds(10), "node probe finished within bounded timeout");
            Check(result.StandardOutput.Length == stdoutBytes + "\nUNICODE-STDOUT-Ω-α\n".Length + "SHELL-META-;|&$()`\n".Length,
                "stdout captured exact byte count");
            Check(result.StandardError.Length == stderrBytes + "\nUNICODE-STDERR-Δ-β\n".Length,
                "stderr captured exact byte count");
            Check(result.StandardOutput.Contains("UNICODE-STDOUT-Ω-α", StringComparison.Ordinal),
                "stdout unicode preserved");
            Check(result.StandardError.Contains("UNICODE-STDERR-Δ-β", StringComparison.Ordinal),
                "stderr unicode preserved");
            Check(result.StandardOutput.Contains("SHELL-META-;|&$()`", StringComparison.Ordinal),
                "shell metacharacters preserved verbatim (no shell interpretation)");
            Check(result.StandardOutput.StartsWith(new string('A', 1000), StringComparison.Ordinal),
                "stdout large payload leading bytes intact");
            Check(result.StandardError.StartsWith(new string('B', 1000), StringComparison.Ordinal),
                "stderr large payload leading bytes intact");

            // No shell interpretation: invoke node with an argument containing shell
            // metacharacters and confirm they reach the process as a single literal argv.
            var argScriptPath = Path.Combine(workDir, "argv.mjs");
            await File.WriteAllTextAsync(argScriptPath, "console.log(JSON.stringify(process.argv.slice(2))); process.exit(0);", Encoding.UTF8, cancellationToken);
            var metaArg = "a;b|c&d$e`f()";
            var argResult = await ProcessRunner.RunAsync(
                "node",
                $"\"{argScriptPath}\" \"{metaArg}\"",
                workDir,
                TimeSpan.FromSeconds(10),
                cancellationToken);
            Check(argResult.ExitCode == 0, "argv probe exits 0");
            Check(argResult.StandardOutput.Trim() == $"[\"{metaArg}\"]", "shell metacharacters passed as single literal argv");

            return checks;
        }
        finally
        {
            try { Directory.Delete(workDir, recursive: true); } catch { /* best effort */ }
        }
    }
}
