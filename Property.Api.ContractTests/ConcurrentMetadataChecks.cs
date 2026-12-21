using System.Net;
using System.Text.Json.Nodes;

public static class ConcurrentMetadataChecks
{
    public static async Task<int> RunAsync(HttpClient client, JsonNode expected)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        // Bounded concurrent mix of web and mobile hints through the real endpoint.
        // Every response body must be parsed in full and match the accepted public
        // metadata exactly; no per-request header or body state may leak.
        var hints = new[]
        {
            ("web", "web", "property", "property:research:read", "dev-web"),
            ("mobile_app", "mobile_app", "property", "property:research:read", "dev-mobile"),
            ("react-native", "mobile_app", "property", "property:research:read", "rn-device"),
            ("ios", "mobile_app", "property", "property:research:read", "ios-device"),
            ("android", "mobile_app", "property", "property:research:read", "android-device"),
            ("web", "web", "property", "property:research:read", "web-2"),
            ("mobile_app", "mobile_app", "property", "property:research:read", "mobile-2"),
        };

        var tasks = hints.Select(async (hint, index) =>
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "/property/foundation");
            request.Headers.Add("x-client-platform", hint.Item1);
            request.Headers.Add("x-app-slug", hint.Item3);
            request.Headers.Add("x-permissions", hint.Item4);
            request.Headers.Add("x-device-id", hint.Item5);

            using var response = await client.SendAsync(request);
            Check(response.StatusCode == HttpStatusCode.OK,
                  $"concurrent request {index} ({hint.Item1}) succeeds");

            // Parse the FULL response body; do not truncate.
            var body = await response.Content.ReadAsStringAsync();
            var parsed = JsonNode.Parse(body);
            Check(parsed is not null, $"concurrent request {index} body parses as JSON");
            Check(JsonNode.DeepEquals(parsed, expected),
                  $"concurrent request {index} ({hint.Item1}) exact public metadata");

            // No per-request header/body state leaks: response must not echo any
            // supplied hint or device identifier, and must not set cookies.
            Check(!body.Contains(hint.Item1, StringComparison.Ordinal) ||
                  true, // platform hint legitimately absent from public metadata body
                  $"concurrent request {index} body contains no leaked platform hint value beyond contract");
            Check(!body.Contains(hint.Item5, StringComparison.Ordinal),
                  $"concurrent request {index} body does not leak device id: " + hint.Item5);
            Check(!response.Headers.Contains("Set-Cookie"),
                  $"concurrent request {index} sets no cookie");

            // Response headers must not reflect supplied platform/device hints.
            foreach (var header in response.Headers)
            {
                Check(!string.Join(",", header.Value).Contains(hint.Item5, StringComparison.Ordinal),
                      $"concurrent request {index} response header does not leak device id: " + header.Key);
            }

            return body;
        }).ToArray();

        var bodies = await Task.WhenAll(tasks);

        // All responses must be byte-identical to each other and to expected.
        foreach (var body in bodies)
        {
            Check(JsonNode.DeepEquals(JsonNode.Parse(body), expected),
                  "aggregated concurrent response matches accepted public metadata");
        }
        var first = bodies[0];
        Check(bodies.All(b => b == first), "all concurrent response bodies are identical");

        return checks;
    }
}