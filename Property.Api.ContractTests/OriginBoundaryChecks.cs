using System.Net;
using System.Text.Json.Nodes;

public static class OriginBoundaryChecks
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

        static string? AllowOrigin(HttpResponseMessage response) =>
            response.Headers.TryGetValues("Access-Control-Allow-Origin", out var values)
                ? string.Join(",", values)
                : null;

        var origins = new[] { "http://127.0.0.1:5087", "https://evil.example", "null" };

        // Real GET with same-origin, hostile-origin and null-origin request headers.
        foreach (var origin in origins)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "/property/foundation");
            request.Headers.TryAddWithoutValidation("Origin", origin);
            using var response = await client.SendAsync(request);

            Check(response.StatusCode == HttpStatusCode.OK,
                  "origin boundary GET succeeds for Origin: " + origin);
            Check(!response.Headers.Contains("Set-Cookie"),
                  "no authentication Set-Cookie on GET for Origin: " + origin);

            var allowOrigin = AllowOrigin(response);
            Check(allowOrigin is null || (allowOrigin != "*" && allowOrigin != origin),
                  "no wildcard/reflected credentialed CORS grant on GET for Origin: " + origin);

            var body = await response.Content.ReadAsStringAsync();
            Check(JsonNode.DeepEquals(JsonNode.Parse(body), expected),
                  "unchanged six-field public metadata for Origin: " + origin);
        }

        // Real OPTIONS preflight with same-origin, hostile-origin and null-origin.
        foreach (var origin in origins)
        {
            using var preflight = new HttpRequestMessage(HttpMethod.Options, "/property/foundation");
            preflight.Headers.TryAddWithoutValidation("Origin", origin);
            preflight.Headers.TryAddWithoutValidation("Access-Control-Request-Method", "GET");
            using var response = await client.SendAsync(preflight);

            Check(!response.Headers.Contains("Set-Cookie"),
                  "no authentication Set-Cookie on OPTIONS for Origin: " + origin);

            var allowOrigin = AllowOrigin(response);
            Check(allowOrigin is null || (allowOrigin != "*" && allowOrigin != origin),
                  "no wildcard/reflected credentialed CORS grant on OPTIONS for Origin: " + origin);
        }

        // Credential-like request headers must not produce a CORS grant or cookie.
        using (var credentialed = new HttpRequestMessage(HttpMethod.Get, "/property/foundation"))
        {
            credentialed.Headers.TryAddWithoutValidation("Origin", "https://evil.example");
            credentialed.Headers.TryAddWithoutValidation("Cookie", "session=secret");
            credentialed.Headers.TryAddWithoutValidation("Authorization", "Bearer secret-token");
            using var response = await client.SendAsync(credentialed);

            Check(!response.Headers.Contains("Set-Cookie"),
                  "credentialed request produces no authentication Set-Cookie");
            var allowOrigin = AllowOrigin(response);
            Check(allowOrigin is null || (allowOrigin != "*" && allowOrigin != "https://evil.example"),
                  "credentialed request produces no wildcard/reflected CORS grant");
        }

        // No research route exposed.
        using (var research = await client.GetAsync("/property/research"))
        {
            Check(research.StatusCode == HttpStatusCode.NotFound, "no research route exposed");
        }

        return checks;
    }
}
