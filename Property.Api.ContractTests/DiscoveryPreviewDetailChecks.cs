using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Domain;

// Focused NET-029 checks: exercise the real GET /property/preview/listings/{id}
// endpoint on a numeric-loopback Kestrel host. Success projections, independent
// JSON nulls, hostile/unknown identifiers, private-field absence, fixture
// immutability and unchanged foundation/search routes are all driven over HTTP;
// no helper is called in place of the host.
public static class DiscoveryPreviewDetailChecks
{
    public static async Task<int> RunAsync(HttpClient client, CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        const string route = "/property/preview/listings/";

        async Task<(HttpStatusCode Status, JsonNode Body, string Text)> GetAsync(string path)
        {
            using var response = await client.GetAsync(path, cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            var body = JsonNode.Parse(text) ?? throw new InvalidOperationException("detail response was not JSON: " + path);
            return (response.StatusCode, body, text);
        }

        // Negative ids may be rejected by Kestrel before routing (for example a
        // null byte). That is a valid fail-closed outcome, so parse tolerantly.
        async Task<(HttpStatusCode Status, JsonNode? Body, string Text)> GetRawAsync(string path)
        {
            using var response = await client.GetAsync(path, cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            JsonNode? body = null;
            try { body = JsonNode.Parse(text); }
            catch (JsonException) { }
            return (response.StatusCode, body, text);
        }

        string[] Forbidden() =>
        [
            "ownerPhone", "ownerEmail", "governmentId", "directContactAddress",
            "sellerContact", "ownerName", "courtCheck", "rorExtract",
        ];

        void NoPrivateFields(string text, string label)
        {
            foreach (var forbidden in Forbidden())
                Check(!text.Contains(forbidden, StringComparison.OrdinalIgnoreCase),
                      label + " has no private/reserved field: " + forbidden);
        }

        void NoLeak(string text, string label)
        {
            Check(!text.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                  && !text.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                  && !text.Contains("Microsoft.AspNetCore", StringComparison.OrdinalIgnoreCase)
                  && !text.Contains("services/property-api", StringComparison.OrdinalIgnoreCase),
                  label + " carries no framework, stack or source-path detail");
        }

        // Locate the accepted NET026 contract independent of the caller's cwd.
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(
                dir.FullName, "contracts", "api-preview", "DISCOVERY_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET026 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "DISCOVERY_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!;

        // 1. The accepted available-detail example must match the real HTTP body
        //    field-for-field. This is the bounded public projection, not a copy.
        var acceptedExample = contract["examples"]!.AsArray()
            .Select(entry => entry!.AsObject())
            .First(entry => entry["id"]?.GetValue<string>() == "detail-resp-available")["payload"]!;
        var known = await GetAsync(route + "listing-1");
        Check(known.Status == HttpStatusCode.OK, "known synthetic listing succeeds over real loopback HTTP");
        Check(JsonNode.DeepEquals(known.Body, acceptedExample),
              "detail response matches the accepted NET026 available-detail example exactly");
        NoPrivateFields(known.Text, "known listing detail");
        NoLeak(known.Text, "known listing detail");
        var knownProvenance = known.Body["provenance"]!;
        Check(knownProvenance["kind"]?.GetValue<string>() == DiscoveryPreviewLimits.SyntheticProvenanceKind
              && knownProvenance["notLive"]?.GetValue<bool>() == true
              && knownProvenance["noSourceRightsClaim"]?.GetValue<bool>() == true
              && knownProvenance["sourceFixtureId"]?.GetValue<string>() == "listing-1",
              "known detail carries explicit synthetic provenance with no source-rights claim");

        // 2. Independent nullable money states: absence is JSON null, never zero,
        //    never equality with another value, never an inferred market figure.
        var flat = await GetAsync(route + "fixture-pune-flat-01");
        Check(flat.Status == HttpStatusCode.OK, "flat fixture detail succeeds");
        Check(flat.Body["askingPrice"]?.GetValue<long>() == 4_200_000
              && flat.Body["registrationConsideration"] is null
              && flat.Body["asrGuidance"] is null,
              "absent consideration/ASR stay JSON null while asking price is independent");
        Check(flat.Body["coverage"]?.GetValue<string>() == "unavailable",
              "unavailable evidence section is explicit, not an inferred value");
        NoPrivateFields(flat.Text, "flat fixture detail");

        var office = await GetAsync(route + "fixture-pune-office-02");
        Check(office.Status == HttpStatusCode.OK, "all-null office fixture detail succeeds");
        Check(office.Body["askingPrice"] is null
              && office.Body["registrationConsideration"] is null
              && office.Body["asrGuidance"] is null,
              "all three money values are preserved as JSON null, never coerced to zero");
        Check(office.Body["state"]?.GetValue<string>() == DiscoveryPreviewDetail.StateUnavailable
              && office.Body["checkedAt"] is null
              && office.Body["registryTransactions"]?["recordedTransactions"] is null,
              "unavailable evidence has null count/timestamp, not a false zero");
        Check(office.Body["evidenceLimitations"]!.AsArray().Count > 0,
              "unavailable detail explains the evidence boundary");
        NoPrivateFields(office.Text, "office fixture detail");

        var plot = await GetAsync(route + "fixture-pune-plot-03");
        Check(plot.Status == HttpStatusCode.OK, "plot fixture detail succeeds");
        Check(plot.Body["askingPrice"]?.GetValue<long>() == 2_500_000
              && plot.Body["registrationConsideration"] is null
              && plot.Body["asrGuidance"]?["amountInr"]?.GetValue<long>() == 3_200
              && plot.Body["asrGuidance"]?["unit"]?.GetValue<string>() == DiscoveryPreviewLimits.AsrUnitPerLandSqm,
              "available ASR keeps its own value and land unit while consideration is null");

        // Every accepted synthetic fixture id is reachable via HTTP.
        foreach (var id in DiscoveryPreviewVocabularies.KnownSyntheticListingIds)
        {
            var fixture = await GetAsync(route + id);
            Check(fixture.Status == HttpStatusCode.OK
                  && fixture.Body["id"]?.GetValue<string>() == id
                  && fixture.Body["provenance"]?["sourceFixtureId"]?.GetValue<string>() == id,
                  "fixture id resolves to its own detail without fallback: " + id);
        }

        // 3. Unknown and hostile identifiers are bounded client-safe errors.
        //    None may fall back to another fixture or disclose private data.
        var invalidCases = new (string Segment, string Code)[]
        {
            ("does-not-exist", "UNKNOWN_LISTING_ID"),
            ("..%2F..%2Fetc%2Fpasswd", "INVALID_LISTING_ID"),
            ("%3Cscript%3Ealert(1)%3C%2Fscript%3E", "INVALID_LISTING_ID"),
            ("a%00b", "INVALID_LISTING_ID"),
            (new string('a', 65), "INVALID_LISTING_ID"),
            ("listing-1%2Fextra", "INVALID_LISTING_ID"),
        };
        foreach (var (segment, code) in invalidCases)
        {
            var response = await GetRawAsync(route + segment);
            Check(response.Status == HttpStatusCode.BadRequest, "invalid id '" + segment + "' is HTTP 400");
            NoPrivateFields(response.Text, "invalid id '" + segment + "'");
            NoLeak(response.Text, "invalid id '" + segment + "'");
            if (response.Body is null)
            {
                // Kestrel rejected the request before routing. Fail-closed with no
                // projection body is the correct bounded outcome for that input.
                Check(string.IsNullOrWhiteSpace(response.Text)
                      || !response.Text.Contains("askingPrice", StringComparison.OrdinalIgnoreCase),
                      "invalid id '" + segment + "' rejected at the transport boundary without a detail body");
                continue;
            }
            var error = response.Body["error"]!;
            Check(error["code"]?.GetValue<string>() == code, "invalid id '" + segment + "' reports " + code);
            Check(error["clientSafe"]?.GetValue<bool>() == true, "invalid id '" + segment + "' error is client-safe");
            Check(response.Body["id"] is null && response.Body["askingPrice"] is null
                  && response.Body["provenance"] is null,
                  "invalid id '" + segment + "' carries no detail projection");
            var message = error["message"]!.GetValue<string>();
            Check(!message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                  && !message.Contains('/') && !message.Contains('\\') && !message.Contains('@'),
                  "invalid id '" + segment + "' error message is bounded and client-safe");
        }

        var badLang = await GetAsync(route + "listing-1?lang=hi");
        Check(badLang.Status == HttpStatusCode.BadRequest
              && badLang.Body["error"]?["code"]?.GetValue<string>() == "INVALID_LOCALE",
              "unsupported language on a known listing is bounded INVALID_LOCALE");

        // 4. Spoofed platform/grant/device headers cannot change the bounded body.
        using (var spoofRequest = new HttpRequestMessage(HttpMethod.Get, route + "listing-1"))
        {
            spoofRequest.Headers.Add("x-client-platform", "react-native");
            spoofRequest.Headers.Add("x-app-slug", "debt-free");
            spoofRequest.Headers.Add("x-permissions", "property:research:read");
            spoofRequest.Headers.Add("x-device-id", "spoofed");
            using var spoofResponse = await client.SendAsync(spoofRequest, cancellationToken);
            var spoofBody = JsonNode.Parse(await spoofResponse.Content.ReadAsStringAsync(cancellationToken))!;
            Check(spoofResponse.StatusCode == HttpStatusCode.OK && JsonNode.DeepEquals(spoofBody, known.Body),
                  "spoofed headers do not alter the bounded detail projection");
        }

        // 5. Fixtures remain immutable across success and hostile traffic.
        var repeated = await GetAsync(route + "listing-1");
        Check(JsonNode.DeepEquals(repeated.Body, known.Body),
              "detail fixtures are not mutated by reads or invalid requests");

        // 6. Existing routes are unchanged after detail traffic.
        using (var foundationResponse = await client.GetAsync("/property/foundation", cancellationToken))
        {
            Check(foundationResponse.StatusCode == HttpStatusCode.OK,
                  "foundation route still succeeds after detail traffic");
            var foundation = JsonNode.Parse(await foundationResponse.Content.ReadAsStringAsync(cancellationToken))!;
            Check(foundation["items"] is null && foundation["error"] is null,
                  "foundation route still returns its own public-status contract");
        }
        var search = await GetAsync("/property/preview/search");
        Check(search.Status == HttpStatusCode.OK
              && search.Body["items"]!.AsArray().Count == DiscoveryPreviewVocabularies.KnownSyntheticListingIds.Length
              && search.Body["pagination"]?["total"]?.GetValue<int>() == 4
              && search.Body["error"] is null,
              "search route still returns its bounded page after detail traffic");

        // 7. Only GET is a successful detail read.
        foreach (var method in new[] { HttpMethod.Post, HttpMethod.Put, HttpMethod.Patch, HttpMethod.Delete })
        {
            using var response = await client.SendAsync(
                new HttpRequestMessage(method, route + "listing-1"), cancellationToken);
            Check(response.StatusCode != HttpStatusCode.OK,
                  method.Method + " detail is not a successful GET");
        }

        return checks;
    }
}
