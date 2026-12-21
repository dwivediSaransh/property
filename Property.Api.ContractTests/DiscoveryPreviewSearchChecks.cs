using System.Net;
using System.Text.Json.Nodes;
using Property.Api.Domain;

// Focused NET-028 checks: exercise the real GET /property/preview/search endpoint
// on a numeric-loopback Kestrel host. Empty, filtered, paginated and invalid
// results are all driven through HTTP; no helper is called in place of the host.
public static class DiscoveryPreviewSearchChecks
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

        const string route = "/property/preview/search";

        async Task<(HttpStatusCode Status, JsonNode Body, string Text)> GetAsync(string path)
        {
            using var response = await client.GetAsync(path, cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            var body = JsonNode.Parse(text) ?? throw new InvalidOperationException("search response was not JSON: " + path);
            return (response.StatusCode, body, text);
        }

        static string[] Ids(JsonNode body) =>
            body["items"]!.AsArray().Select(node => node!["id"]!.GetValue<string>()).ToArray();

        // Empty/default search applies bounded defaults and returns explicit provenance.
        var empty = await GetAsync(route);
        Check(empty.Status == HttpStatusCode.OK, "empty search succeeds on numeric loopback host");
        var emptyItems = empty.Body["items"]!.AsArray();
        Check(emptyItems.Count == 4, "empty search returns all four synthetic fixtures");
        Check(empty.Body["pagination"]?["page"]?.GetValue<int>() == 1
              && empty.Body["pagination"]?["pageSize"]?.GetValue<int>() == 12
              && empty.Body["pagination"]?["total"]?.GetValue<int>() == 4,
              "empty search reports bounded default pagination and true total");
        Check(empty.Body["error"] is null, "empty search carries no error envelope");
        var market = empty.Body["marketComparison"]!;
        Check(market["state"]?.GetValue<string>() == "UNAVAILABLE" && market["value"] is null,
              "source verification is explicitly unavailable with null value, never zero");
        foreach (var node in emptyItems)
        {
            var item = node!;
            var provenance = item["provenance"]!;
            Check(provenance["kind"]?.GetValue<string>() == DiscoveryPreviewLimits.SyntheticProvenanceKind
                  && provenance["notLive"]?.GetValue<bool>() == true
                  && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
                  && !string.IsNullOrEmpty(provenance["sourceFixtureId"]?.GetValue<string>()),
                  "record carries explicit synthetic provenance: " + item["id"]?.GetValue<string>());
        }
        foreach (var forbidden in new[]
                 { "ownerPhone", "ownerEmail", "governmentId", "directContactAddress", "sellerContact", "ownerName" })
            Check(!empty.Text.Contains(forbidden, StringComparison.OrdinalIgnoreCase),
                  "no forbidden private field in search response: " + forbidden);

        // Stable ordering by id.
        var ordered = Ids(empty.Body);
        Check(ordered.SequenceEqual(ordered.OrderBy(id => id, StringComparer.Ordinal)),
              "results are stably ordered by id");

        // Bounded stable pagination: page 1 and page 2 are disjoint, ordered slices.
        var firstPage = await GetAsync(route + "?page=1&pageSize=2");
        var secondPage = await GetAsync(route + "?page=2&pageSize=2");
        Check(firstPage.Status == HttpStatusCode.OK && secondPage.Status == HttpStatusCode.OK,
              "paginated searches succeed over HTTP");
        Check(Ids(firstPage.Body).SequenceEqual(ordered.Take(2)), "first page is the first stable slice");
        Check(Ids(secondPage.Body).SequenceEqual(ordered.Skip(2).Take(2)), "second page is the next stable slice");
        Check(firstPage.Body["pagination"]?["page"]?.GetValue<int>() == 1
              && firstPage.Body["pagination"]?["pageSize"]?.GetValue<int>() == 2
              && firstPage.Body["pagination"]?["total"]?.GetValue<int>() == 4
              && secondPage.Body["pagination"]?["page"]?.GetValue<int>() == 2,
              "pagination reflects requested page and bounded size");
        var beyond = await GetAsync(route + "?page=99&pageSize=2");
        Check(beyond.Status == HttpStatusCode.OK && beyond.Body["items"]!.AsArray().Count == 0
              && beyond.Body["pagination"]?["total"]?.GetValue<int>() == 4,
              "page beyond the end is an empty slice with the true total");

        // Web locality/type and mobile class filtering.
        var apartments = await GetAsync(route + "?vocabulary=web&locality=pune&propertyType=apartment");
        var apartmentItems = apartments.Body["items"]!.AsArray();
        Check(apartments.Status == HttpStatusCode.OK && apartmentItems.Count > 0
              && apartmentItems.All(node => node!["locality"]?.GetValue<string>() == "pune"
                  && node["propertyClass"]?.GetValue<string>() == "Residential Apartment"),
              "web locality and property type filter the synthetic page");
        Check(apartments.Body["pagination"]?["total"]?.GetValue<int>() == apartmentItems.Count,
              "filtered total matches the filtered item count");
        var plots = await GetAsync(route + "?vocabulary=mobile&locality=wakad&propertyClass=Development Plot");
        Check(plots.Status == HttpStatusCode.OK && Ids(plots.Body).SequenceEqual(["fixture-pune-plot-03"]),
              "mobile locality and property class filter the synthetic page");

        // Empty result is a successful page, never an error and never a false zero.
        var noFixtures = await GetAsync(route + "?vocabulary=web&locality=pcmc");
        Check(noFixtures.Status == HttpStatusCode.OK && noFixtures.Body["items"]!.AsArray().Count == 0
              && noFixtures.Body["pagination"]?["total"]?.GetValue<int>() == 0
              && noFixtures.Body["error"] is null,
              "locality with no fixtures yields an empty successful page");
        Check(noFixtures.Body["marketComparison"]?["value"] is null,
              "empty coverage stays unavailable/null, not zero");
        var villa = await GetAsync(route + "?vocabulary=web&propertyType=villa");
        Check(villa.Status == HttpStatusCode.OK && villa.Body["items"]!.AsArray().Count == 0,
              "villa has no synthetic class; no equivalence is invented");

        // A bounded budget excludes records whose asking amount is unavailable.
        var affordable = await GetAsync(route + "?budgetMax=3000000");
        Check(affordable.Status == HttpStatusCode.OK
              && affordable.Body["items"]!.AsArray().All(node =>
                  node!["askingPrice"]?.GetValue<long>() is > 0 and <= 3_000_000),
              "bounded budget filters on present asking amounts; unavailable is not zero");

        // Invalid queries are bounded client-safe envelopes with accepted codes.
        var invalidCases = new (string Query, string Code)[]
        {
            ("?vocabulary=web&page=0", "INVALID_PAGE"),
            ("?vocabulary=web&pageSize=100", "INVALID_PAGE_SIZE"),
            ("?vocabulary=web&locality=mumbai", "INVALID_LOCALITY"),
            ("?vocabulary=web&propertyType=penthouse", "INVALID_PROPERTY_TYPE"),
            ("?vocabulary=mobile&propertyClass=Studio", "INVALID_PROPERTY_CLASS"),
            ("?vocabulary=web&budgetMin=9000000&budgetMax=1000000", "INVALID_BUDGET_RANGE"),
            ("?vocabulary=web&budgetMin=-1", "INVALID_BUDGET_NEGATIVE"),
            ("?vocabulary=web&budgetMin=NaN", "INVALID_BUDGET_NON_FINITE"),
            ("?vocabulary=web&budgetMin=1000000000001", "INVALID_BUDGET_TOO_LARGE"),
            ("?vocabulary=web&lang=hi", "INVALID_LOCALE"),
        };
        foreach (var (query, code) in invalidCases)
        {
            var response = await GetAsync(route + query);
            Check(response.Status == HttpStatusCode.BadRequest, query + " rejected as HTTP 400");
            var error = response.Body["error"]!;
            Check(error["code"]?.GetValue<string>() == code, query + " reports " + code);
            Check(error["clientSafe"]?.GetValue<bool>() == true, query + " error is client-safe");
            Check(response.Body["items"] is null && response.Body["pagination"] is null
                  && response.Body["marketComparison"] is null,
                  query + " error envelope carries no preview data");
            var message = error["message"]!.GetValue<string>();
            Check(!message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                  && !message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                  && !message.Contains("services/property-api", StringComparison.OrdinalIgnoreCase)
                  && !message.Contains('/') && !message.Contains('\\') && !message.Contains('@'),
                  query + " error message has no diagnostic or private detail");
            Check(!response.Text.Contains("Microsoft.AspNetCore", StringComparison.OrdinalIgnoreCase),
                  query + " error body has no framework detail");
        }

        // Fixtures are immutable: after all filtering, paging and invalid traffic the
        // default response is byte-for-byte identical to the first one.
        var repeated = await GetAsync(route);
        Check(JsonNode.DeepEquals(repeated.Body, empty.Body),
              "fixtures are not mutated by filtered, paginated or invalid requests");

        // The foundation route remains unchanged after search traffic.
        using (var foundationResponse = await client.GetAsync("/property/foundation", cancellationToken))
        {
            Check(foundationResponse.StatusCode == HttpStatusCode.OK,
                  "foundation route still succeeds after search traffic");
            var foundation = JsonNode.Parse(await foundationResponse.Content.ReadAsStringAsync(cancellationToken))!;
            Check(foundation["items"] is null && foundation["error"] is null,
                  "foundation route still returns its own public-status contract");
        }

        // Only GET is a successful search.
        foreach (var method in new[] { HttpMethod.Post, HttpMethod.Put, HttpMethod.Patch, HttpMethod.Delete })
        {
            using var response = await client.SendAsync(new HttpRequestMessage(method, route), cancellationToken);
            Check(response.StatusCode != HttpStatusCode.OK, method.Method + " search is not a successful GET");
        }

        return checks;
    }
}
