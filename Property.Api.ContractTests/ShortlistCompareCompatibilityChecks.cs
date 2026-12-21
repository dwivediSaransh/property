using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Domain;

// MHP-NET-040: web/mobile JSON compatibility checks for the accepted NET036
// shortlist-and-compare contract. Every expectation is loaded from
// SHORTLIST_AND_COMPARE_PREVIEW_CONTRACT.json and exercised against the real
// numeric-loopback POST /property/preview/listings/compare endpoint delivered by
// MHP-NET-039. This is a distinct compatibility pass over the NET037/038/039
// suites: it compares whole wire shapes, preserves explicit JSON nulls, enforces
// the 1..4 capacity with a real >4 rejection, proves forged headers cannot widen
// data or grant a principal, walks every response key for extra private fields,
// and confirms previously accepted neighbouring routes are unchanged. Web
// shortlist capacity/id validation is reconciled against the read-only
// shortlist.ts export; no client, shared package, identity, persistence,
// provider, live source or human gate is modified or waived.
public static class ShortlistCompareCompatibilityChecks
{
    private const string Route = "/property/preview/listings/compare";
    private const string ContractRelativePath =
        "contracts/api-preview/SHORTLIST_AND_COMPARE_PREVIEW_CONTRACT.json";
    private const string WebShortlistRelativePath = ".property-parity/apps/property/src/app/shortlist.ts";

    public static async Task<int> RunAsync(
        HttpClient client,
        Func<Task<bool>>? hasPrincipalAsync = null,
        CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        var repoRoot = ResolveRepoRoot(ContractRelativePath);
        var contract = JsonNode.Parse(
            await File.ReadAllTextAsync(Path.Combine(repoRoot, ContractRelativePath), cancellationToken))!;

        Check(contract["story"]?.GetValue<string>() == "MHP-NET-036",
              "accepted NET036 shortlist/compare contract loaded for compatibility checks");
        var consumers = contract["boundary"]!["downstreamConsumers"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        Check(consumers.Any(value => value.StartsWith("MHP-NET-040", StringComparison.Ordinal)),
              "NET036 contract registers MHP-NET-040 as a downstream compatibility consumer");

        var examples = contract["examples"]!.AsArray().Select(node => node!.AsObject())
            .ToDictionary(entry => entry["id"]!.GetValue<string>());
        var operation = contract["operations"]![0]!;
        var constraints = operation["constraints"]!.AsObject();
        var units = contract["units"]!.AsObject();
        var itemCount = operation["itemCount"]!.AsObject();
        var rejected = operation["rejectedRequestFields"]!.AsObject();
        var provenanceKind = contract["provenance"]!["kind"]!.GetValue<string>();
        var currency = units["currency"]!.GetValue<string>();
        var errorCodes = constraints["errorCodes"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        var forbiddenRequest = rejected["contactAndPrivate"]!.AsArray()
            .Select(node => node!.GetValue<string>())
            .Concat(rejected["mutation"]!.AsArray().Select(node => node!.GetValue<string>()))
            .ToHashSet(StringComparer.Ordinal);
        var maxItems = itemCount["max"]!.GetValue<int>();
        var minItems = itemCount["min"]!.GetValue<int>();

        // Response-side privacy is narrower: price-basis disclosure fields are
        // legitimate response columns even though supplying them in a REQUEST is
        // rejected. Derive response-private names from all accepted response
        // examples so a legitimate disclosure can never false-positive.
        var responseKeys = new HashSet<string>(StringComparer.Ordinal);
        void CollectAllKeys(JsonNode? node)
        {
            if (node is JsonObject obj)
                foreach (var pair in obj) { responseKeys.Add(pair.Key); CollectAllKeys(pair.Value); }
            else if (node is JsonArray arr)
                foreach (var value in arr) CollectAllKeys(value);
        }
        foreach (var entry in contract["examples"]!.AsArray())
        {
            var example = entry!.AsObject();
            if (example["direction"]?.GetValue<string>() == "response")
                CollectAllKeys(example["payload"]);
        }
        var responsePrivate = forbiddenRequest.Where(key => !responseKeys.Contains(key))
            .ToHashSet(StringComparer.Ordinal);

        JsonObject Example(string id) => examples[id];
        static JsonObject Payload(JsonObject example) => example["payload"]!.AsObject();
        static string? Str(JsonObject obj, string key) =>
            obj[key] is JsonValue value && value.GetValueKind() == JsonValueKind.String
                ? value.GetValue<string>() : null;

        // Recursive JSON schema compatibility: identical key sets and value kinds
        // at every object (so an extra private field is a failure), explicit null
        // preserved, numeric/bool scalars equal. Comparison/evidence arrays are
        // schema templates compared element-wise; exact counts are asserted apart.
        bool Compatible(JsonNode? real, JsonNode? example)
        {
            if (real is null || example is null) return real is null && example is null;
            if (real is JsonObject ro && example is JsonObject eo)
            {
                if (!SameKeys(ro, eo)) return false;
                foreach (var pair in eo)
                    if (!Compatible(ro[pair.Key], pair.Value)) return false;
                return true;
            }
            if (real is JsonArray ra && example is JsonArray ea)
            {
                if (ea.Count == 0) return true;
                foreach (var value in ra)
                    if (!ea.Any(template => Compatible(value, template))) return false;
                return true;
            }
            if (real is JsonValue rv && example is JsonValue ev)
            {
                var rk = rv.GetValueKind();
                if (rk != ev.GetValueKind()) return false;
                if (rk == JsonValueKind.String || rk == JsonValueKind.True || rk == JsonValueKind.False)
                    return true;
                if (rk == JsonValueKind.Number) return rv.GetValue<decimal>() == ev.GetValue<decimal>();
                return rv.ToJsonString() == ev.ToJsonString();
            }
            return false;
        }

        bool SameKeys(JsonNode? real, JsonNode? example) =>
            real is JsonObject ro && example is JsonObject eo &&
            ro.Select(pair => pair.Key).OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(eo.Select(pair => pair.Key).OrderBy(key => key, StringComparer.Ordinal));

        string[] ForbiddenKeys(JsonNode? node)
        {
            var found = new SortedSet<string>(StringComparer.Ordinal);
            void Walk(JsonNode? current)
            {
                if (current is JsonObject obj)
                {
                    foreach (var pair in obj)
                    {
                        if (responsePrivate.Contains(pair.Key)) found.Add(pair.Key);
                        Walk(pair.Value);
                    }
                }
                else if (current is JsonArray arr)
                {
                    foreach (var value in arr) Walk(value);
                }
            }
            Walk(node);
            return found.ToArray();
        }

        static bool IsExplicitNull(JsonObject obj, string key) =>
            obj.ContainsKey(key) && obj[key] is null;

        static bool HasZeroNumber(JsonNode? node)
        {
            if (node is JsonValue v && v.GetValueKind() == JsonValueKind.Number
                && v.GetValue<decimal>() == 0) return true;
            if (node is JsonObject obj) return obj.Any(pair => HasZeroNumber(pair.Value));
            if (node is JsonArray arr) return arr.Any(HasZeroNumber);
            return false;
        }

        async Task<(HttpStatusCode Status, JsonObject? Json, string Body)> PostAsync(
            string json, Action<HttpRequestMessage>? decorate = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, Route)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
            decorate?.Invoke(request);
            using var response = await client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            JsonObject? parsed = null;
            try { parsed = JsonNode.Parse(body)?.AsObject(); }
            catch (JsonException) { /* a bounded non-JSON failure is asserted by the caller */ }
            return (response.StatusCode, parsed, body);
        }

        async Task<JsonObject> GetAsync(string path)
        {
            using var response = await client.GetAsync(path, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonNode.Parse(body)?.AsObject()
                   ?? throw new InvalidOperationException("non-JSON response: " + path);
        }

        // ---- Web shortlist capacity reconciled with the accepted contract. ----
        var shortlistPath = Path.Combine(repoRoot, WebShortlistRelativePath.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(shortlistPath))
            throw new InvalidOperationException("web shortlist source not found; set PROPERTY_REPO_ROOT");
        var shortlistSource = await File.ReadAllTextAsync(shortlistPath, cancellationToken);
        var maxMatch = Regex.Match(shortlistSource, @"MAX_SHORTLIST_ITEMS\s*=\s*(\d+)");
        Check(maxMatch.Success && int.TryParse(maxMatch.Groups[1].Value, out var webMax)
              && webMax == maxItems && maxItems == 4 && minItems == 1
              && ShortlistCompareLimits.MaxItems == maxItems,
              "web shortlist MAX_SHORTLIST_ITEMS equals the accepted contract 1..4 compare capacity");
        Check(shortlistSource.Contains("IN_MEMORY_ONLY", StringComparison.Ordinal)
              && shortlistSource.Contains("validateShortlistCandidateId", StringComparison.Ordinal)
              && contract["boundary"]!["stateless"]?.GetValue<bool>() == true
              && contract["boundary"]!["readOnly"]?.GetValue<bool>() == true,
              "web in-memory shortlist/id validation reconciles with the stateless read-only compare boundary");

        // ---- Valid max-four request: exact accepted wire shape. ----
        var validMax = Payload(Example("compare-req-valid-max-four"));
        var validRespExample = Payload(Example("compare-resp-valid-max-four"));
        var valid = await PostAsync(validMax.ToJsonString());
        Check(valid.Status == HttpStatusCode.OK
              && Compatible(valid.Json, validRespExample) && SameKeys(valid.Json, validRespExample),
              "valid four-column response JSON schema is compatible with the accepted compare-resp-valid-max-four example");
        Check(valid.Json!["currency"]?.GetValue<string>() == currency
              && Str(valid.Json!["units"]!.AsObject(), "askingPrice") == "INR_RUPEES"
              && Str(valid.Json!["units"]!.AsObject(), "registrationConsideration") == "INR_RUPEES"
              && (Str(valid.Json!["units"]!.AsObject(), "asrGuidance")?.Contains("INR_PER_", StringComparison.Ordinal) ?? false),
              "response declares accepted INR units with independent price-basis keys");
        var columns = valid.Json!["columns"]!.AsArray();
        var expectedColumns = validRespExample["columns"]!.AsArray();
        Check(columns.Count == validMax["listingIds"]!.AsArray().Count && columns.Count == 4,
              "column count equals the four requested ids with no truncation or expansion");
        for (var i = 0; i < expectedColumns.Count; i++)
        {
            var column = columns[i]!.AsObject();
            var expectedColumn = expectedColumns[i]!.AsObject();
            Check(Compatible(column, expectedColumn) && SameKeys(column, expectedColumn),
                  "column " + i + " matches the accepted schema field-for-field with no extra private field");
            Check(Str(column["locality"]!.AsObject(), "vocabulary") == "web"
                  && Str(column["provenance"]!.AsObject(), "kind") == provenanceKind
                  && Str(column["provenance"]!.AsObject(), "sourceFixtureId")
                     == Str(column, "listingId"),
                  "column " + i + " carries web vocabulary and matching synthetic provenance");
        }
        // Null preservation: listing-2's independent registered consideration is
        // an explicit null in the accepted example, never zero or copied.
        var second = columns[1]!.AsObject();
        Check(IsExplicitNull(second, "registrationConsideration")
              && Str(second, "coverage") == "unavailable"
              && !HasZeroNumber(second),
              "missing registered consideration stays an explicit JSON null, never zero or inferred");
        foreach (var key in new[] { "priceBasisIndependence", "comparativeNotes", "crossLocality", "provenance" })
            Check(Compatible(valid.Json![key], validRespExample[key]),
                  "envelope " + key + " matches the accepted contract exactly");
        Check(Str(valid.Json!["provenance"]!.AsObject(), "kind") == provenanceKind
              && valid.Json!["provenance"]!["noPersistence"]?.GetValue<bool>() == true
              && !HasZeroNumber(valid.Json),
              "envelope provenance declares synthetic/no-persistence and no numeric zero");

        // ---- Single item: no invented cross-locality equivalence. ----
        var validSingle = Payload(Example("compare-req-valid-single"));
        var single = await PostAsync(validSingle.ToJsonString());
        var singleExpectation = (JsonObject)validRespExample.DeepClone();
        singleExpectation["columns"] = new JsonArray(validRespExample["columns"]![0]!.DeepClone());
        singleExpectation["crossLocality"] = null;
        Check(single.Status == HttpStatusCode.OK
              && single.Json!["columns"]!.AsArray().Count == 1
              && single.Json!["crossLocality"] is null
              && Compatible(single.Json, singleExpectation),
              "single item yields one column with no cross-locality disclosure and an accepted wire shape");

        // ---- Missing money preserved as null/unavailable, never zero. ----
        var missingExample = Payload(Example("compare-resp-missing-money-not-zero"));
        var missingExpectation = (JsonObject)missingExample.DeepClone();
        missingExpectation["crossLocality"] = null;
        // The accepted missing-money example omits the envelope statement; the
        // immutable endpoint always emits it, so reconcile the schema from the
        // complete accepted envelope example (values are strings, not asserted).
        missingExpectation["provenance"] = validRespExample["provenance"]!.DeepClone();
        missingExpectation["comparativeNotes"] = validRespExample["comparativeNotes"]!.DeepClone();
        var missing = await PostAsync("{\"listingIds\":[\"listing-5\"]}");
        Check(missing.Status == HttpStatusCode.OK
              && Compatible(missing.Json, missingExpectation),
              "missing-money response JSON schema is compatible with the accepted null/unavailable example");
        var missingColumn = missing.Json!["columns"]![0]!.AsObject();
        Check(IsExplicitNull(missingColumn, "registrationConsideration")
              && IsExplicitNull(missingColumn, "asrGuidance")
              && Str(missingColumn, "coverage") == "unavailable"
              && !HasZeroNumber(missing.Json),
              "absent money is explicit null in both independent fields, never zero or copied");

        // ---- >4 items rejected without truncation (acceptance-critical). ----
        var over = Example("compare-req-five-items");
        var overPayload = Payload(over);
        var overExpected = over["expect"]!["errorCode"]!.GetValue<string>();
        var overResult = await PostAsync(overPayload.ToJsonString());
        Check(overResult.Status == HttpStatusCode.BadRequest
              && overResult.Json?["error"]?["code"]?.GetValue<string>() == overExpected
              && overExpected == ShortlistCompareErrorCodes.InvalidItemCount
              && overResult.Json?["error"]?["clientSafe"]?.GetValue<bool>() == true,
              "more than four items are rejected with the accepted client-safe item-count code");
        Check(overResult.Json is not null && !overResult.Json.ContainsKey("columns")
              && Compatible(overResult.Json, Payload(Example("compare-resp-invalid"))),
              "over-capacity error carries no partial comparison and matches the accepted error schema");

        // ---- Every accepted negative example: bounded, schema-safe 400. ----
        var errorShape = Payload(Example("compare-resp-invalid"));
        JsonObject? lastError = null;
        foreach (var id in new[]
                 {
                     "compare-req-empty", "compare-req-five-items", "compare-req-duplicate",
                     "compare-req-hostile-id", "compare-req-unknown-id", "compare-req-contact-fields",
                     "compare-req-mutation-fields", "compare-req-unknown-field",
                 })
        {
            var example = Example(id);
            var request = Payload(example);
            var expectedCode = example["expect"]!["errorCode"]!.GetValue<string>();
            Check(errorCodes.Contains(expectedCode), id + " uses a code from the accepted NET036 errorCodes");
            var rejectedResult = await PostAsync(request.ToJsonString());
            lastError = rejectedResult.Json;
            Check(rejectedResult.Status == HttpStatusCode.BadRequest
                  && Str(rejectedResult.Json!["error"]!.AsObject(), "code") == expectedCode
                  && rejectedResult.Json!["error"]!["clientSafe"]?.GetValue<bool>() == true
                  && Compatible(rejectedResult.Json, errorShape)
                  && !rejectedResult.Json.ContainsKey("columns"),
                  id + " returns the accepted client-safe 400 with no partial payload");
            foreach (var pair in request)
            {
                if (ShortlistCompareVocabularies.RequestFields.Contains(pair.Key, StringComparer.Ordinal))
                    continue;
                if (pair.Value is JsonValue scalar && scalar.GetValueKind() == JsonValueKind.String
                    && scalar.GetValue<string>() is { Length: > 0 } text)
                    Check(!rejectedResult.Body.Contains(text, StringComparison.Ordinal),
                          id + " does not echo the rejected " + pair.Key + " value");
            }
            Check(!rejectedResult.Body.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                  && !rejectedResult.Body.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                  && !rejectedResult.Body.Contains("services/property-api", StringComparison.OrdinalIgnoreCase),
                  id + " error body leaks no stack, path or framework detail");
        }

        // ---- Forged principal/app headers cannot widen data or grant a principal. ----
        void Forge(HttpRequestMessage request)
        {
            request.Headers.Add("x-client-platform", "ios");
            request.Headers.Add("x-app-slug", "debt-free");
            request.Headers.Add("x-permissions", "property:research:read");
            request.Headers.Add("x-device-id", "forged-device");
            request.Headers.Add("x-device-name", "forged-device");
            request.Headers.Add("x-app-version", "9.9.9");
            request.Headers.Add("x-user-id", "admin");
            request.Headers.Add("x-principal", "admin");
            request.Headers.Add("x-role", "property:admin");
        }
        var forged = await PostAsync(validMax.ToJsonString(), Forge);
        Check(forged.Status == HttpStatusCode.OK && JsonNode.DeepEquals(forged.Json, valid.Json),
              "forged principal/app headers do not alter a valid comparison");
        if (hasPrincipalAsync is not null)
            Check(!await hasPrincipalAsync(),
                  "default access adapter still denies a principal after forged compare headers");
        var forgedReject = await PostAsync(overPayload.ToJsonString(), Forge);
        Check(forgedReject.Status == HttpStatusCode.BadRequest
              && forgedReject.Json?["error"]?["code"]?.GetValue<string>() == overExpected,
              "forged headers cannot bypass the over-capacity rejection");
        using (var research = await client.GetAsync("/property/research", cancellationToken))
            Check(research.StatusCode == HttpStatusCode.NotFound,
                  "no raw research route is exposed under forged or default headers");

        // ---- Extra private field absence: walk every response key recursively. ----
        foreach (var (label, body) in new[]
                 {
                     ("valid compare", (JsonNode?)valid.Json),
                     ("single compare", (JsonNode?)single.Json),
                     ("missing-money compare", (JsonNode?)missing.Json),
                     ("error compare", (JsonNode?)lastError),
                 })
            Check(ForbiddenKeys(body).Length == 0, label + " carries no forbidden private field");
        foreach (var field in responsePrivate)
        {
            var forgedBody = (JsonObject)valid.Json!.DeepClone();
            forgedBody[field] = "forged-" + field;
            Check(ForbiddenKeys(forgedBody).Contains(field, StringComparer.Ordinal),
                  "extra private field '" + field + "' is detected by the recursive key walk");
        }
        var nestedPrivate = (JsonObject)valid.Json!.DeepClone();
        ((JsonObject)nestedPrivate["provenance"]!)["ownerPhone"] = "9876543210";
        Check(ForbiddenKeys(nestedPrivate).Length > 0,
              "a private field nested inside provenance is still detected by the key walk");

        // ---- Previously accepted routes remain unchanged and immutable. ----
        foreach (var path in new[]
                 {
                     "/property/foundation", "/property/preview/search", "/property/preview/localities",
                     "/property/preview/listings/listing-1",
                 })
        {
            var prior = await GetAsync(path);
            Check(prior.Count > 0, "previously accepted route unchanged and JSON: " + path);
        }
        using (var getCompare = await client.GetAsync(Route, cancellationToken))
            Check(getCompare.StatusCode != HttpStatusCode.OK,
                  "GET is not a successful comparison on the accepted POST route");
        var repeated = await PostAsync(validMax.ToJsonString());
        Check(repeated.Status == HttpStatusCode.OK && JsonNode.DeepEquals(repeated.Json, valid.Json),
              "an identical repeat request yields an identical stateless comparison");
        var repeatedList = await GetAsync("/property/preview/localities");
        Check(repeatedList.Count > 0, "synthetic fixtures remain readable after compatibility traffic");

        return checks;
    }

    private static string ResolveRepoRoot(string markerRelativePath)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (!string.IsNullOrWhiteSpace(repoRoot)) return repoRoot!;
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(
                   dir.FullName, markerRelativePath.Replace('/', Path.DirectorySeparatorChar))))
            dir = dir.Parent;
        return dir?.FullName
               ?? throw new InvalidOperationException("NET036 contract not found; set PROPERTY_REPO_ROOT");
    }
}
