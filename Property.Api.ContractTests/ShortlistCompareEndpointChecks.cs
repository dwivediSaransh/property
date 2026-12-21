using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-039: focused checks for POST /property/preview/listings/compare against
// the SAME numeric loopback host used by the accepted contract suite. Every
// expected shape/code is read from the accepted NET036 contract; the only
// parse-level codes come from the established Property.Api error vocabulary.
// No live source, provider, identity, persistence, session or client is involved.
public static class ShortlistCompareEndpointChecks
{
    private const string Route = "/property/preview/listings/compare";

    public static async Task<int> RunAsync(
        HttpClient client, IServiceProvider services, CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        var contract = await LoadContractAsync(cancellationToken);
        Check(contract["story"]?.GetValue<string>() == "MHP-NET-036",
              "accepted NET036 shortlist/compare contract loaded for HTTP checks");
        var operation = contract["operations"]![0]!;
        var errorCodes = operation["constraints"]!["errorCodes"]!.AsArray()
            .Select(entry => entry!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        var currency = contract["units"]!["currency"]!.GetValue<string>();

        var validMax = Example(contract, "compare-req-valid-max-four")["payload"]!.AsObject();
        var validSingle = Example(contract, "compare-req-valid-single")["payload"]!.AsObject();
        var expectedFour = Example(contract, "compare-resp-valid-max-four")["payload"]!.AsObject();
        var expectedMissing = Example(contract, "compare-resp-missing-money-not-zero")["payload"]!.AsObject();

        // ---- Actual host DI wiring: app-owned service, no source adapter. ----
        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<ShortlistCompareService>();
            Check(service is not null, "host DI resolves the scoped stateless comparison service");
            var reader = scope.ServiceProvider.GetRequiredService<IShortlistCompareRead>();
            Check(reader is SyntheticShortlistCompareRead,
                  "comparison service shares the app-owned immutable synthetic shortlist reader");
        }

        // ---- Valid maximum-capacity request: full accepted wire shape. ----
        JsonObject ok;
        {
            var post = await PostAsync(client, validMax.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.OK, "four distinct synthetic ids compare over numeric loopback");
            ok = post.Json!;
            AssertNoLeak(post.Body, "valid four-column compare", Check);
        }
        Check(!ok.ContainsKey("error"), "successful comparison carries no error envelope");
        Check(ok["currency"]?.GetValue<string>() == currency, "response currency is the contract INR value");
        var units = ok["units"]!.AsObject();
        Check(units["askingPrice"]?.GetValue<string>() == "INR_RUPEES"
              && units["registrationConsideration"]?.GetValue<string>() == "INR_RUPEES"
              && units["asrGuidance"]?.GetValue<string>()?.Contains("INR_PER_", StringComparison.Ordinal) == true,
              "units map declares independent INR price bases and ASR units");

        var columns = ok["columns"]!.AsArray();
        var expectedColumns = expectedFour["columns"]!.AsArray();
        Check(columns.Count == validMax["listingIds"]!.AsArray().Count,
              "column count equals the requested item count");
        for (var i = 0; i < Math.Min(columns.Count, expectedColumns.Count); i++)
            Check(JsonNode.DeepEquals(columns[i], expectedColumns[i]),
                  "column " + i + " matches the accepted NET036 response example exactly");
        Check(JsonNode.DeepEquals(ok["priceBasisIndependence"], expectedFour["priceBasisIndependence"]),
              "price-basis independence statement matches the accepted contract");
        Check(JsonNode.DeepEquals(ok["comparativeNotes"], expectedFour["comparativeNotes"]),
              "descriptive per-basis notes match the accepted contract");
        Check(JsonNode.DeepEquals(ok["crossLocality"], expectedFour["crossLocality"]),
              "pune/pcmc cross-locality disclosure matches the accepted contract");
        Check(JsonNode.DeepEquals(ok["provenance"], expectedFour["provenance"]),
              "envelope provenance matches the accepted synthetic/no-persistence example");
        Check(!HasZeroNumber(ok), "valid comparison body contains no numeric zero money");
        foreach (var forbidden in ShortlistCompareVocabularies.PrivateFields)
            Check(!HasKey(ok, forbidden), "success response has no private field " + forbidden);
        // Price-basis disclosures are legitimate response fields even though
        // supplying them in a request is rejected; assert only the remaining
        // mutation/claim keys never appear in the wire payload.
        var responseMutationFields = ShortlistCompareVocabularies.MutationFields.Except(
            new[] { "askingPrice", "registrationConsideration", "asrGuidance" }, StringComparer.Ordinal);
        foreach (var forbidden in responseMutationFields)
            Check(!HasKey(ok, forbidden), "success response has no mutation field " + forbidden);

        // ---- Single item: no invented cross-locality equivalence. ----
        JsonObject one;
        {
            var post = await PostAsync(client, validSingle.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.OK, "single item is a valid comparison input over HTTP");
            one = post.Json!;
            Check(one["columns"]!.AsArray().Count == 1, "single item yields exactly one column");
            Check(one["crossLocality"] is null, "single-locality comparison carries no cross-locality disclosure");
        }

        // ---- Missing money stays null/unavailable; never zero or copied. ----
        {
            var missingRequest = JsonNode.Parse("{\"listingIds\":[\"listing-5\"]}")!.AsObject();
            var post = await PostAsync(client, missingRequest.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.OK, "unavailable-money fixture compares successfully");
            Check(JsonNode.DeepEquals(post.Json!["columns"]![0], expectedMissing["columns"]![0]),
                  "missing-money column matches the accepted null/unavailable example exactly");
            var column = post.Json!["columns"]![0]!.AsObject();
            Check(column.ContainsKey("registrationConsideration") && column["registrationConsideration"] is null
                  && column["asrGuidance"] is null,
                  "absent money is explicit null in both independent fields, never zero");
        }

        // ---- Every contract negative request example yields a bounded 400. ----
        var negativeIds = new[]
        {
            "compare-req-empty", "compare-req-five-items", "compare-req-duplicate",
            "compare-req-hostile-id", "compare-req-unknown-id", "compare-req-contact-fields",
            "compare-req-mutation-fields", "compare-req-unknown-field",
        };
        foreach (var id in negativeIds)
        {
            var example = Example(contract, id);
            var payload = example["payload"]!.AsObject();
            var expectedCode = example["expect"]!["errorCode"]!.GetValue<string>();
            Check(errorCodes.Contains(expectedCode), id + " uses a code from the accepted NET036 errorCodes");
            var post = await PostAsync(client, payload.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest, id + " returns a bounded 400");
            Check(post.Json?["error"]?["code"]?.GetValue<string>() == expectedCode,
                  id + " uses the accepted contract error code " + expectedCode);
            Check(post.Json?["error"]?["clientSafe"]?.GetValue<bool>() == true,
                  id + " error is marked client-safe");
            Check(post.Json is not null && !post.Json.ContainsKey("columns"),
                  id + " carries no partial comparison payload");
            AssertNoLeak(post.Body, id, Check);
            AssertValuesAbsent(post.Body, payload, Check, id);
        }

        // ---- Malformed / non-object / oversized bodies rejected before evaluation. ----
        var malformed = "{ \"listingIds\": [\"listing-1\", ";
        {
            var post = await PostAsync(client, malformed, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest, "malformed JSON returns 400");
            Check(post.Json?["error"]?["code"]?.GetValue<string>() == IntentAndGuidanceErrorCodes.InvalidJson,
                  "malformed JSON uses the bounded INVALID_JSON code");
            Check(post.Json?["error"]?["clientSafe"]?.GetValue<bool>() == true,
                  "malformed JSON error is client-safe");
            AssertNoLeak(post.Body, "malformed JSON", Check);
        }
        foreach (var nonObject in new[] { "[]", "null", "42", "\"text\"" })
        {
            var post = await PostAsync(client, nonObject, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json?["error"]?["code"]?.GetValue<string>() == IntentAndGuidanceErrorCodes.InvalidJson,
                  "non-object JSON is rejected: " + nonObject);
        }
        var oversized = "{\"listingIds\":[\"listing-1\"],\"lang\":\""
                        + new string('a', 16 * 1024 + 64) + "\"}";
        {
            var post = await PostAsync(client, oversized, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest, "oversized body returns 400");
            Check(post.Json?["error"]?["code"]?.GetValue<string>() == IntentAndGuidanceErrorCodes.InvalidPayloadSize,
                  "oversized body uses the bounded INVALID_PAYLOAD_SIZE code");
            Check(!post.Body.Contains('a', StringComparison.Ordinal) || post.Body.Length < 16 * 1024,
                  "oversized payload content is not echoed");
            AssertNoLeak(post.Body, "oversized body", Check);
        }

        // ---- Nested forbidden keys and non-array shapes cannot bypass validation. ----
        var nestedPrivate = "{\"listingIds\":[\"listing-1\"],\"note\":{\"ownerPhone\":\"9999999999\"}}";
        {
            var post = await PostAsync(client, nestedPrivate, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json?["error"]?["code"]?.GetValue<string>() == ShortlistCompareErrorCodes.PrivateFieldsPresent,
                  "a forbidden key nested in an otherwise allowed object is rejected");
            Check(!post.Body.Contains("9999999999", StringComparison.Ordinal),
                  "nested forbidden value is never echoed");
        }
        foreach (var nonArray in new[]
                 { "{\"listingIds\":\"listing-1\"}", "{\"listingIds\":[1,2]}", "{\"listingIds\":{}}" })
        {
            var post = await PostAsync(client, nonArray, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest, "non-array/malformed id shape rejected: " + nonArray);
            Check(errorCodes.Contains(post.Json?["error"]?["code"]?.GetValue<string>() ?? ""),
                  "non-array shape uses an accepted contract error code");
        }

        // ---- Stateless repeatability: no accumulating shortlist session. ----
        {
            var repeat = await PostAsync(client, validMax.ToJsonString(), cancellationToken);
            Check(repeat.Status == HttpStatusCode.OK
                  && JsonNode.DeepEquals(repeat.Json, ok),
                  "an identical repeat request yields an identical stateless comparison");
        }

        // ---- Method safety and unchanged neighbouring routes. ----
        foreach (var method in new[] { HttpMethod.Get, HttpMethod.Put, HttpMethod.Delete, HttpMethod.Patch })
        {
            using var request = new HttpRequestMessage(method, Route);
            using var response = await client.SendAsync(request, cancellationToken);
            Check(response.StatusCode != HttpStatusCode.OK,
                  method.Method + " " + Route + " is not a successful comparison");
        }
        foreach (var path in new[]
                 {
                     "/property/foundation", "/property/preview/search", "/property/preview/localities",
                     "/property/preview/listings/listing-1",
                 })
        {
            using var response = await client.GetAsync(path, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK, "previously accepted route unchanged: " + path);
        }

        return checks;
    }

    private static async Task<(HttpStatusCode Status, string Body, JsonObject? Json)> PostAsync(
        HttpClient client, string json, CancellationToken cancellationToken)
    {
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await client.PostAsync(Route, content, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        JsonObject? parsed = null;
        try { parsed = JsonNode.Parse(body)?.AsObject(); }
        catch (JsonException) { /* a bounded non-JSON failure is asserted by the caller */ }
        return (response.StatusCode, body, parsed);
    }

    private static async Task<JsonNode> LoadContractAsync(CancellationToken cancellationToken)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "SHORTLIST_AND_COMPARE_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET036 contract not found; set PROPERTY_REPO_ROOT");
        var path = Path.Combine(repoRoot, "contracts", "api-preview",
            "SHORTLIST_AND_COMPARE_PREVIEW_CONTRACT.json");
        return JsonNode.Parse(await File.ReadAllTextAsync(path, cancellationToken))!;
    }

    private static JsonObject Example(JsonNode contract, string id) =>
        contract["examples"]!.AsArray().Select(entry => entry!.AsObject())
            .Single(example => example["id"]?.GetValue<string>() == id);

    private static bool HasKey(JsonNode? node, string key)
    {
        if (node is JsonObject obj)
            return obj.Any(pair => string.Equals(pair.Key, key, StringComparison.Ordinal) || HasKey(pair.Value, key));
        if (node is JsonArray arr)
            return arr.Any(item => HasKey(item, key));
        return false;
    }

    private static bool HasZeroNumber(JsonNode? node)
    {
        if (node is JsonValue value && value.TryGetValue<long>(out var number) && number == 0) return true;
        if (node is JsonObject obj) return obj.Any(pair => HasZeroNumber(pair.Value));
        if (node is JsonArray arr) return arr.Any(HasZeroNumber);
        return false;
    }

    private static void AssertNoLeak(string body, string label, Action<bool, string> check)
    {
        foreach (var marker in new[]
                 { "Exception", "StackTrace", "services/property-api", "Microsoft.AspNetCore" })
            check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
    }

    private static void AssertValuesAbsent(
        string body, JsonObject payload, Action<bool, string> check, string label)
    {
        foreach (var pair in payload)
        {
            if (ShortlistCompareVocabularies.RequestFields.Contains(pair.Key, StringComparer.Ordinal)) continue;
            if (pair.Value is JsonValue scalar && scalar.TryGetValue<string>(out var text)
                && !string.IsNullOrEmpty(text))
                check(!body.Contains(text, StringComparison.Ordinal), label + " does not echo " + pair.Key);
        }
    }
}
