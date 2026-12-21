using System.Text;

public static class SplitUnicodeOutputChecks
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

        // Fixture: emit split UTF-8 multi-byte sequences on both streams, plus a
        // final line without a trailing newline, and verify exact decoded text and
        // stream separation.
        var workDir = Path.Combine(Path.GetTempPath(), "mhp-net-025-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);
        try
        {
            var scriptPath = Path.Combine(workDir, "split.cjs");
            // Node writes raw bytes so a single UTF-8 code point can be split
            // across two separate write calls on each stream.
            var script = """
                // stdout: split Ω (U+03A9, UTF-8 CE A9) across two writes, then a
                // final line with NO trailing newline.
                process.stdout.write(Buffer.from([0xCE]));
                process.stdout.write(Buffer.from([0xA9]));
                process.stdout.write('TAIL-STDOUT');
                // stderr: split Δ (U+0394, UTF-8 CE 94) across two writes.
                process.stderr.write(Buffer.from([0xCE]));
                process.stderr.write(Buffer.from([0x94]));
                process.stderr.write('TAIL-STDERR');
                process.exit(0);
                """;
            await File.WriteAllTextAsync(scriptPath, script, Encoding.UTF8, cancellationToken);

            var result = await ProcessRunner.RunAsync(
                "node",
                $"\"{scriptPath}\"",
                workDir,
                TimeSpan.FromSeconds(10),
                cancellationToken);

            Check(result.ExitCode == 0, "split unicode probe exits 0");
            Check(!result.TimedOut, "split unicode probe did not time out");

            // Exact decoded text: split bytes reassembled into the code point.
            Check(result.StandardOutput == "\u03A9TAIL-STDOUT",
                "stdout exact decoded text with split UTF-8 sequence");
            Check(result.StandardError == "\u0394TAIL-STDERR",
                "stderr exact decoded text with split UTF-8 sequence");

            // Stream separation: no cross-contamination.
            Check(!result.StandardOutput.Contains("TAIL-STDERR", StringComparison.Ordinal),
                "stderr content absent from stdout");
            Check(!result.StandardError.Contains("TAIL-STDOUT", StringComparison.Ordinal),
                "stdout content absent from stderr");
            Check(!result.StandardOutput.Contains("\u0394", StringComparison.Ordinal),
                "stderr code point absent from stdout");
            Check(!result.StandardError.Contains("\u03A9", StringComparison.Ordinal),
                "stdout code point absent from stderr");

            // Final line without newline preserved (no trailing newline added).
            Check(!result.StandardOutput.EndsWith("\n", StringComparison.Ordinal),
                "stdout final line has no trailing newline");
            Check(!result.StandardError.EndsWith("\n", StringComparison.Ordinal),
                "stderr final line has no trailing newline");

            return checks;
        }
        finally
        {
            try { Directory.Delete(workDir, recursive: true); } catch { /* best effort */ }
        }
    }
}