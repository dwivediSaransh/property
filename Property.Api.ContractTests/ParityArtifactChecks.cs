using System.Text.Json.Nodes;

public static class ParityArtifactChecks
{
    public static async Task<string> ReadSharedParityAsync(
        string repoRoot,
        string relativeArtifactPath = ".property-parity/packages/property-foundation/dist/public-status.js",
        TimeSpan timeout = default)
    {
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new ArgumentException("A repository root is required.", nameof(repoRoot));
        if (timeout == default)
            timeout = TimeSpan.FromSeconds(10);

        var normalizedRelative = relativeArtifactPath.Replace('/', Path.DirectorySeparatorChar);
        var artifactPath = Path.Combine(repoRoot, normalizedRelative);
        if (!File.Exists(artifactPath))
            throw new InvalidOperationException("shared parity artifact not found; set PROPERTY_REPO_ROOT or prepare the local cross-layer parity projection with scripts/prepare_property_parity.py");

        var relativeImport = "./" + relativeArtifactPath.Replace('\\', '/');
        var nodeResult = await ProcessRunner.RunAsync(
            "node",
            $"--input-type=module -e \"import('{relativeImport}').then(m=>console.log(JSON.stringify(m.foundationStatus()))).catch(e=>{{console.error(e);process.exit(1);}})\"",
            repoRoot,
            timeout);
        if (nodeResult.ExitCode != 0)
            throw new InvalidOperationException("shared export node invocation failed: " + nodeResult.StandardError);

        var expected = nodeResult.StandardOutput.Trim();
        if (string.IsNullOrWhiteSpace(expected))
            throw new InvalidOperationException("shared export produced empty output");

        JsonNode parsed;
        try { parsed = JsonNode.Parse(expected)!; }
        catch (Exception ex) { throw new InvalidOperationException("shared export produced malformed/non-object JSON: " + ex.Message); }
        if (parsed is not JsonObject)
            throw new InvalidOperationException("shared export produced malformed/non-object JSON");

        return expected;
    }

    public static async Task<int> RunAsync()
    {
        var checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, ".property-parity", "packages", "property-foundation", "dist", "public-status.js")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot) || !File.Exists(Path.Combine(repoRoot, ".property-parity", "packages", "property-foundation", "dist", "public-status.js")))
            throw new InvalidOperationException("shared parity artifact not found; set PROPERTY_REPO_ROOT or prepare the local cross-layer parity projection with scripts/prepare_property_parity.py");

        // Known-good fixture: the real accepted shared export.
        var good = await ReadSharedParityAsync(repoRoot!);
        Check(!string.IsNullOrWhiteSpace(good), "parity reader: known-good artifact produces non-empty JSON");
        Check(JsonNode.Parse(good) is JsonObject, "parity reader: known-good artifact is JSON object");

        // Missing artifact fixture.
        var missingRoot = Path.Combine(Path.GetTempPath(), "mhp-net-020-missing-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(missingRoot);
        try
        {
            try
            {
                await ReadSharedParityAsync(missingRoot, "does/not/exist.js");
                throw new InvalidOperationException("parity reader: missing artifact did not fail");
            }
            catch (InvalidOperationException ex)
            {
                Check(ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase),
                      "parity reader: missing artifact fails with actionable message");
            }
        }
        finally { Directory.Delete(missingRoot, true); }

        // Invalid artifact fixture (throws at runtime).
        var invalidRoot = Path.Combine(Path.GetTempPath(), "mhp-net-020-invalid-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(invalidRoot);
        try
        {
            File.WriteAllText(Path.Combine(invalidRoot, "invalid.js"), "export function foundationStatus(){ throw new Error('boom'); }");
            try
            {
                await ReadSharedParityAsync(invalidRoot, "invalid.js");
                throw new InvalidOperationException("parity reader: invalid artifact did not fail");
            }
            catch (InvalidOperationException ex)
            {
                Check(ex.Message.Contains("node invocation failed", StringComparison.OrdinalIgnoreCase),
                      "parity reader: invalid artifact fails with actionable message");
            }
        }
        finally { Directory.Delete(invalidRoot, true); }

        // Malformed (non-object) artifact fixture.
        var malformedRoot = Path.Combine(Path.GetTempPath(), "mhp-net-020-malformed-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(malformedRoot);
        try
        {
            File.WriteAllText(Path.Combine(malformedRoot, "malformed.js"), "export function foundationStatus(){ return 'not-an-object'; }");
            try
            {
                await ReadSharedParityAsync(malformedRoot, "malformed.js");
                throw new InvalidOperationException("parity reader: malformed artifact did not fail");
            }
            catch (InvalidOperationException ex)
            {
                Check(ex.Message.Contains("malformed/non-object", StringComparison.OrdinalIgnoreCase),
                      "parity reader: malformed artifact fails with actionable message");
            }
        }
        finally { Directory.Delete(malformedRoot, true); }

        // Empty-output artifact fixture (zero-byte module).
        var emptyRoot = Path.Combine(Path.GetTempPath(), "mhp-net-020-empty-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(emptyRoot);
        try
        {
            File.WriteAllText(Path.Combine(emptyRoot, "empty.js"), string.Empty);
            try
            {
                await ReadSharedParityAsync(emptyRoot, "empty.js");
                throw new InvalidOperationException("parity reader: empty artifact did not fail");
            }
            catch (InvalidOperationException ex)
            {
                Check(ex.Message.Contains("node invocation failed", StringComparison.OrdinalIgnoreCase)
                      || ex.Message.Contains("empty output", StringComparison.OrdinalIgnoreCase)
                      || ex.Message.Contains("malformed", StringComparison.OrdinalIgnoreCase),
                      "parity reader: empty artifact fails with actionable message");
            }
        }
        finally { Directory.Delete(emptyRoot, true); }

        return checks;
    }
}