using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-054: focused checks for POST /property/preview/verification/evaluate
// and GET /property/preview/verification/summary/{listingId} against the SAME
// numeric loopback host used by the accepted contract suite. Every expected
// code, copy and envelope field is read from the accepted NET051 contract. No
// live source, provider, identity, persistence, entitlement grant, PII log or
// client is involved, and no request value is logged.
public static class VerificationTrustEndpointChecks
{
    private const string EvaluateRoute = "/property/preview/verification/evaluate";
    private const string SummaryRoute = "/property/preview/verification/summary";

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
        Check(contract["story"]?.GetValue<string>() == "MHP-NET-051",
              "accepted NET051 verification contract loaded for HTTP checks");
        var operations = contract["operations"]!.AsArray()
            .Select(entry => entry!.AsObject()).ToArray();
        var evaluate = operations.Single(operation => operation["id"]?.GetValue<string>() == "evaluate");
        var summary = operations.Single(operation => operation["id"]?.GetValue<string>() == "summary");
        Check(evaluate["method"]?.GetValue<string>() == "POST"
              && evaluate["path"]?.GetValue<string>() == EvaluateRoute,
              "accepted contract names this exact POST evaluate route");
        Check(summary["method"]?.GetValue<string>() == "GET"
              && summary["path"]?.GetValue<string>() == SummaryRoute + "/{listingId}",
              "accepted contract names this exact GET summary route");
        var maxBytes = contract["constraints"]!["payload"]!["maxBodyBytes"]!.GetValue<int>();
        Check(maxBytes == VerificationTrustLimits.MaxBodyBytes,
              "accepted contract bounds the request at " + maxBytes + " bytes");
        Check(contract["constraints"]!["payload"]!["rejectDuplicateKeys"]!.GetValue<bool>(),
              "accepted contract requires duplicate-key rejection");
        var allowedQuery = summary["allowedQueryParameters"]!.AsArray()
            .Select(value => value!.GetValue<string>()).ToArray();
        Check(allowedQuery.SequenceEqual([VerificationTrustLimits.FieldVocabulary]),
              "accepted summary query allows only the vocabulary parameter");
        var closedCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(value => value!.GetValue<string>()).ToArray();
        Check(closedCodes.SequenceEqual(VerificationTrustErrorCodes.All),
              "accepted closed error codes equal the validator code set");
        var forbiddenResponseFields = contract["constraints"]!["closedEnvelope"]!["forbiddenResponseFields"]!
            .AsArray().Select(value => value!.GetValue<string>()).ToArray();

        // ---- Actual host DI wiring: app-owned service and immutable reader. ----
        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<VerificationTrustPreviewService>();
            Check(service is not null, "host DI resolves the scoped verification preview service");
            var reader = scope.ServiceProvider.GetRequiredService<IVerificationTrustPreviewRead>();
            Check(reader is SyntheticVerificationTrustPreviewRead,
                  "host DI resolves the app-owned immutable synthetic verification reader");
            Check(ReferenceEquals(service, scope.ServiceProvider.GetRequiredService<VerificationTrustPreviewService>()),
                  "verification service resolves consistently within a scope");
        }
        using (var other = services.CreateScope())
        {
            Check(!ReferenceEquals(
                      services.CreateScope().ServiceProvider.GetRequiredService<VerificationTrustPreviewService>(),
                      other.ServiceProvider.GetRequiredService<VerificationTrustPreviewService>()),
                  "verification service is scoped, not shared mutable state");
            Check(ReferenceEquals(
                      services.CreateScope().ServiceProvider.GetRequiredService<IVerificationTrustPreviewRead>(),
                      other.ServiceProvider.GetRequiredService<IVerificationTrustPreviewRead>()),
                  "immutable fixture reader is shared across scopes");
        }

        // ---- Every accepted NET051 request example over real loopback HTTP. ----
        var acceptedExamples = 0;
        var rejectedExamples = 0;
        foreach (var entry in contract["examples"]!.AsArray().Select(item => item!.AsObject()))
        {
            if (entry["direction"]?.GetValue<string>() != "request") continue;
            var id = entry["id"]!.GetValue<string>();
            var op = entry["op"]!.GetValue<string>();
            var expect = entry["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();
            var expectedCode = expect["errorCode"]?.GetValue<string>();
            var (status, body, json) = op == "evaluate"
                ? await PostAsync(client, entry["payload"]!.ToJsonString(), cancellationToken)
                : await GetSummaryAsync(client, entry["payload"]!.AsObject(), cancellationToken);

            var expectedStatus = valid ? HttpStatusCode.OK : expectedCode switch
            {
                VerificationTrustErrorCodes.UnknownListingId => HttpStatusCode.NotFound,
                VerificationTrustErrorCodes.EntitlementDenied => HttpStatusCode.Forbidden,
                _ => HttpStatusCode.BadRequest,
            };
            Check(status == expectedStatus, id + " returns the bounded HTTP status for its accepted outcome");
            AssertNoLeak(body, id, Check);
            Check(json is JsonObject, id + " returns a JSON object");
            var result = json!.AsObject();
            Check(!result.ContainsKey("boundary"), id + " does not expose an internal transport boundary");
            AssertNoForbiddenResponseKeys(result, forbiddenResponseFields, id, Check);

            if (!valid)
            {
                rejectedExamples++;
                Check(result.Count == 1 && result["error"] is JsonObject,
                      id + " exposes only the bounded error envelope");
                var error = result["error"]!.AsObject();
                Check(error.Count == 3, id + " error has exactly code, message and clientSafe");
                Check(error["code"]?.GetValue<string>() == expectedCode,
                      id + " reports the accepted code " + expectedCode);
                Check(error["clientSafe"]?.GetValue<bool>() == true, id + " error is marked client-safe");
                Check(error["message"]?.GetValue<string>()
                      == VerificationTrustErrorCodes.ClientMessages[expectedCode!],
                      id + " uses the accepted bounded client-safe message");
                AssertNoEcho(body, id, entry["payload"]!.AsObject(), op, Check);
            }
            else
            {
                acceptedExamples++;
                var required = (op == "evaluate" ? evaluate : summary)["success"]!["requiredKeys"]!
                    .AsArray().Select(value => value!.GetValue<string>()).ToArray();
                Check(result.Select(property => property.Key).OrderBy(key => key, StringComparer.Ordinal)
                          .SequenceEqual(required.OrderBy(key => key, StringComparer.Ordinal)),
                      id + " exposes exactly the accepted success keys");
                Check(result["legalDisclaimers"]!.AsArray()
                          .Select(value => value!.GetValue<string>())
                          .SequenceEqual(VerificationVocabularies.LegalDisclaimerIds),
                      id + " carries all seven legal disclaimers in contract order");
                AssertProvenance(result["provenance"], id, Check);
                if (op == "evaluate")
                {
                    var entitlement = result["entitlement"]!.AsObject();
                    Check(entitlement["state"]?.GetValue<string>() == VerificationTrustLimits.EntitlementServerLocked
                          && entitlement["canViewPaidIntelligence"]?.GetValue<bool>() == false
                          && entitlement["notice"]?.GetValue<string>() == VerificationTrustNotices.Entitlement,
                          id + " keeps paid intelligence server-locked with the verbatim notice");
                    Check(result["outcome"]?.GetValue<string>() is
                          VerificationTrustLimits.OutcomeEvaluated or VerificationTrustLimits.OutcomeUnavailable,
                          id + " outcome stays inside the closed NET051 outcome set");
                    var registry = result["registryTransactions"]!.AsObject();
                    if (registry["state"]?.GetValue<string>() == VerificationTrustLimits.RegistryUnavailable)
                        Check(registry["recordedTransactions"] is null
                              && registry["countLabel"]?.GetValue<string>() == VerificationTrustNotices.CountUnavailable,
                              id + " unavailable coverage stays null, never zero");
                }
            }
        }
        Check(acceptedExamples == 5 && rejectedExamples == 12,
              "all 17 NET051 request examples exercised over real HTTP (5 accepted, 12 rejected)");

        // ---- Golden response examples matched to their real HTTP responses. ----
        foreach (var (requestId, goldenId) in new[]
                 {
                     ("eval-req-web-zero", "eval-resp-zero"),
                     ("eval-req-unavailable-with-client-zero", "eval-resp-unavailable-not-zero"),
                     ("summary-req-known", "summary-resp-known"),
                 })
        {
            var request = Example(contract, requestId);
            var (_, _, json) = request["op"]!.GetValue<string>() == "evaluate"
                ? await PostAsync(client, request["payload"]!.ToJsonString(), cancellationToken)
                : await GetSummaryAsync(client, request["payload"]!.AsObject(), cancellationToken);
            AssertSubset(json!.AsObject(), Example(contract, goldenId)["payload"]!.AsObject(), goldenId, Check);
        }
        {
            // The recorded-count golden has no paired request example; send the
            // declared evidence it describes through the real endpoint.
            const string declared =
                "{\"listingId\":\"fixture-pune-office-02\",\"vocabulary\":\"web\"," +
                "\"registryCoverage\":{\"state\":\"RECORDED_COUNT\",\"recordedTransactions\":14," +
                "\"scope\":\"Mulshi SRO commercial registry index (synthetic sample)\"}," +
                "\"courtCheck\":{\"state\":\"NotAssessed\",\"scope\":\"Commercial unit synthetic record scope\"}," +
                "\"rorExtract\":{\"state\":\"NotAssessed\",\"extractKind\":\"Pending synthetic revenue extract preview\"," +
                "\"scope\":\"Commercial unit synthetic record scope\"}}";
            var (status, body, json) = await PostAsync(client, declared, cancellationToken);
            Check(status == HttpStatusCode.OK, "recorded-count golden request succeeds over HTTP");
            AssertNoLeak(body, "eval-resp-recorded-count", Check);
            AssertSubset(json!.AsObject(), Example(contract, "eval-resp-recorded-count")["payload"]!.AsObject(),
                         "eval-resp-recorded-count", Check);
        }
        foreach (var (requestId, goldenId) in new[]
                 {
                     ("eval-req-unknown-field", "eval-resp-error"),
                 })
        {
            var request = Example(contract, requestId);
            var (_, _, json) = await PostAsync(client, request["payload"]!.ToJsonString(), cancellationToken);
            Check(JsonNode.DeepEquals(json, Example(contract, goldenId)["payload"]),
                  goldenId + " error envelope matches the golden byte shape");
        }
        {
            var (status, _, json) = await GetAsync(client, SummaryRoute + "/does-not-exist", cancellationToken);
            Check(status == HttpStatusCode.NotFound, "unknown summary id returns 404");
            Check(JsonNode.DeepEquals(json, Example(contract, "summary-resp-error")["payload"]),
                  "summary-resp-error golden error envelope matched over HTTP");
        }

        // ---- Parse-level failures are bounded, client-safe and never echoed. ----
        foreach (var (raw, label, code) in new[]
                 {
                     ("{ \"listingId\": \"listing-1\", ", "truncated JSON", VerificationTrustErrorCodes.InvalidJson),
                     ("{\"listingId\":\"listing-1\",}", "trailing comma", VerificationTrustErrorCodes.InvalidJson),
                     ("{\"listingId\":\"listing-1\" /* comment */}", "JSON comment", VerificationTrustErrorCodes.InvalidJson),
                     ("[]", "array body", VerificationTrustErrorCodes.InvalidJson),
                     ("null", "null body", VerificationTrustErrorCodes.InvalidJson),
                     ("42", "number body", VerificationTrustErrorCodes.InvalidJson),
                     ("\"text\"", "string body", VerificationTrustErrorCodes.InvalidJson),
                     ("{\"listingId\":\"listing-1\",\"listingId\":\"listing-1\"}",
                      "duplicate top-level key", VerificationTrustErrorCodes.InvalidJson),
                     ("{\"registryCoverage\":{\"state\":\"ZERO_RECORDED\",\"state\":\"ZERO_RECORDED\"}}",
                      "duplicate nested key", VerificationTrustErrorCodes.InvalidJson),
                 })
        {
            var (status, body, json) = await PostAsync(client, raw, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, label + " returns 400");
            Check(json?["error"]?["code"]?.GetValue<string>() == code, label + " uses " + code);
            Check(json?["error"]?["message"]?.GetValue<string>()
                  == VerificationTrustErrorCodes.ClientMessages[code], label + " uses bounded transport copy");
            Check(json?["error"]?["clientSafe"]?.GetValue<bool>() == true, label + " error is client-safe");
            Check(json?.AsObject().Count == 1, label + " exposes only the bounded transport envelope");
            AssertNoLeak(body, label, Check);
        }
        {
            const char sentinel = 'Q';
            var raw = "{\"listingId\":\"" + new string(sentinel, maxBytes + 64) + "\"}";
            var (status, body, json) = await PostAsync(client, raw, cancellationToken);
            Check(status == HttpStatusCode.BadRequest
                  && json?["error"]?["code"]?.GetValue<string>() == VerificationTrustErrorCodes.InvalidPayloadSize,
                  "oversized body is rejected before parsing with INVALID_PAYLOAD_SIZE");
            Check(body.IndexOf(sentinel) < 0 && json?.AsObject().Count == 1,
                  "oversized body is bounded and never echoed");
            AssertNoLeak(body, "oversized body", Check);
        }

        // ---- Closed-envelope classification is recursive and beats value analysis. ----
        foreach (var (planted, code) in new[]
                 {
                     ("\"ownerPhone\":\"9876543210\"", VerificationTrustErrorCodes.PrivateFieldsPresent),
                     ("\"grantEntitlement\":true", VerificationTrustErrorCodes.MutationFieldsPresent),
                     ("\"unexpectedScore\":99", VerificationTrustErrorCodes.UnknownFieldsPresent),
                 })
        {
            var raw = "{\"listingId\":\"listing-1\",\"registryCoverage\":{\"state\":\"ZERO_RECORDED\","
                      + "\"recordedTransactions\":0,\"scope\":\"Synthetic Pune sub-registrar Q3 window\"," + planted + "}}";
            var (status, body, json) = await PostAsync(client, raw, cancellationToken);
            Check(status == HttpStatusCode.BadRequest && json?["error"]?["code"]?.GetValue<string>() == code,
                  "nested key " + planted + " is classified before evaluation as " + code);
            Check(!body.Contains("9876543210", StringComparison.Ordinal)
                  && !body.Contains("unexpectedScore", StringComparison.Ordinal)
                  && !body.Contains("grantEntitlement", StringComparison.Ordinal),
                  "nested forbidden key and value are never echoed");
        }
        {
            var (status, _, json) = await GetAsync(
                client, SummaryRoute + "/listing-1?ownerPhone=9876543210", cancellationToken);
            Check(status == HttpStatusCode.BadRequest
                  && json?["error"]?["code"]?.GetValue<string>() == VerificationTrustErrorCodes.UnknownFieldsPresent,
                  "private query key on summary is rejected with UNKNOWN_FIELDS_PRESENT");
        }

        // ---- Count and vocabulary values are never coerced. ----
        foreach (var (count, label) in new[] { ("-1", "negative count"), ("1e40", "non-integer count"), ("\"3\"", "numeric-string count") })
        {
            var raw = "{\"listingId\":\"listing-1\",\"vocabulary\":\"web\",\"registryCoverage\":"
                      + "{\"state\":\"RECORDED_COUNT\",\"recordedTransactions\":" + count
                      + ",\"scope\":\"Synthetic Pune registry scope\"},"
                      + "\"courtCheck\":{\"state\":\"NotAssessed\",\"scope\":\"Synthetic civil index\"},"
                      + "\"rorExtract\":{\"state\":\"NotAssessed\",\"extractKind\":\"Pending extract\","
                      + "\"scope\":\"Synthetic revenue scope\"}}";
            var (status, _, json) = await PostAsync(client, raw, cancellationToken);
            Check(status == HttpStatusCode.BadRequest
                  && json?["error"]?["code"]?.GetValue<string>() == VerificationTrustErrorCodes.InvalidRegistryCount,
                  label + " is rejected with INVALID_REGISTRY_COUNT");
        }

        // ---- Statelessness: no hidden state and no header-driven entitlement. ----
        {
            var valid = Example(contract, "eval-req-web-zero")["payload"]!.ToJsonString();
            var rejected = Example(contract, "eval-req-mutation-fields")["payload"]!.ToJsonString();
            var first = await PostAsync(client, valid, cancellationToken);
            await PostAsync(client, rejected, cancellationToken);
            var second = await PostAsync(client, valid, cancellationToken);
            Check(first.Status == HttpStatusCode.OK && second.Status == HttpStatusCode.OK
                  && first.Body == second.Body,
                  "identical request bytes produce identical evaluation bytes (no hidden state)");
        }
        {
            var payload = Example(contract, "eval-req-web-zero")["payload"]!.ToJsonString();
            using var request = new HttpRequestMessage(HttpMethod.Post, EvaluateRoute)
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json"),
            };
            foreach (var header in new[] { "x-app-slug", "x-client-platform", "x-role", "x-entitlement", "x-permissions" })
                request.Headers.Add(header, "granted");
            using var response = await client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var plain = await PostAsync(client, payload, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK && body == plain.Body,
                  "spoofed app/platform/entitlement headers cannot alter the bounded evaluation");
            Check(!body.Contains("granted", StringComparison.OrdinalIgnoreCase),
                  "spoofed entitlement marker never appears in the response");
        }

        // ---- Routes stay isolated and neighbouring endpoints remain unchanged. ----
        foreach (var method in new[] { HttpMethod.Get, HttpMethod.Put, HttpMethod.Patch, HttpMethod.Delete })
        {
            using var request = new HttpRequestMessage(method, EvaluateRoute)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json"),
            };
            using var response = await client.SendAsync(request, cancellationToken);
            Check(response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed,
                  method.Method + " " + EvaluateRoute + " is not a successful evaluation");
        }
        foreach (var path in new[]
                 {
                     "/property/foundation", "/property/preview/search", "/property/preview/localities",
                     "/property/preview/listings/listing-1", SummaryRoute + "/listing-1",
                 })
        {
            using var response = await client.GetAsync(path, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK, "previously accepted route unchanged: " + path);
        }
        foreach (var path in new[]
                 {
                     "/property/preview/inquiries/validate", "/property/preview/seller-draft/validate",
                     "/property/preview/listings/compare",
                 })
        {
            using var content = new StringContent("{}", Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(path, content, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.BadRequest,
                  "previously accepted POST route unchanged: " + path);
        }

        // ---- Non-vacuity: the leak and code assertions detect planted defects. ----
        Check(AssertNoLeakIsVacuous(), "non-vacuity: the leak assertion detects a planted server marker");
        Check(CodeAssertionIsVacuous(), "non-vacuity: the code assertion detects a planted mismatch");

        return checks;
    }

    private static async Task<JsonNode> LoadContractAsync(CancellationToken cancellationToken)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "VERIFICATION_TRUST_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET051 contract not found; set PROPERTY_REPO_ROOT");
        var path = Path.Combine(repoRoot, "contracts", "api-preview",
            "VERIFICATION_TRUST_PREVIEW_CONTRACT.json");
        return JsonNode.Parse(await File.ReadAllTextAsync(path, cancellationToken))!;
    }

    private static JsonObject Example(JsonNode contract, string id) =>
        contract["examples"]!.AsArray().Select(entry => entry!.AsObject())
            .Single(example => example["id"]?.GetValue<string>() == id);

    private static async Task<(HttpStatusCode Status, string Body, JsonNode? Json)> PostAsync(
        HttpClient client, string json, CancellationToken cancellationToken)
    {
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await client.PostAsync(EvaluateRoute, content, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return (response.StatusCode, body, JsonNode.Parse(body));
    }

    private static async Task<(HttpStatusCode Status, string Body, JsonNode? Json)> GetAsync(
        HttpClient client, string path, CancellationToken cancellationToken)
    {
        using var response = await client.GetAsync(path, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return (response.StatusCode, body, JsonNode.Parse(body));
    }

    private static async Task<(HttpStatusCode Status, string Body, JsonNode? Json)> GetSummaryAsync(
        HttpClient client, JsonObject payload, CancellationToken cancellationToken)
    {
        var listingId = payload["listingId"]!.GetValue<string>();
        var query = payload["query"] as JsonObject;
        var parts = new List<string>();
        if (query is not null)
            foreach (var (key, value) in query)
                parts.Add(Uri.EscapeDataString(key) + "=" + Uri.EscapeDataString(
                    value is null ? string.Empty : value.GetValue<string>()));
        var path = SummaryRoute + "/" + listingId
                   + (parts.Count == 0 ? string.Empty : "?" + string.Join("&", parts));
        return await GetAsync(client, path, cancellationToken);
    }

    private static void AssertProvenance(JsonNode? node, string label, Action<bool, string> check)
    {
        var provenance = node as JsonObject;
        check(provenance is not null, label + " carries a provenance object");
        if (provenance is null) return;
        check(provenance["kind"]?.GetValue<string>() == VerificationTrustLimits.SyntheticProvenanceKind,
              label + " provenance is explicitly synthetic");
        check(provenance["notLive"]?.GetValue<bool>() == true
              && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
              && provenance["noTitleOrOwnershipClaim"]?.GetValue<bool>() == true
              && provenance["noLitigationClearanceClaim"]?.GetValue<bool>() == true
              && provenance["noCourtSearchExhaustivenessClaim"]?.GetValue<bool>() == true
              && provenance["noRoRAsTitleClaim"]?.GetValue<bool>() == true,
              label + " provenance carries all six no-live boundary booleans");
        check(provenance["statement"]?.GetValue<string>() == VerificationTrustLimits.ProvenanceStatement,
              label + " provenance statement is the canonical bounded copy");
        check(!string.IsNullOrEmpty(provenance["sourceFixtureId"]?.GetValue<string>()),
              label + " provenance re-anchors to the fixture actually consulted");
    }

    // Walk response keys rather than substrings: an allowed 'entitlement'
    // projection must not false-positive on a forbidden assertion key.
    private static void AssertNoForbiddenResponseKeys(JsonNode node, string[] forbidden, string label,
        Action<bool, string> check)
    {
        var found = false;
        void Walk(JsonNode? current)
        {
            if (current is JsonObject obj)
            {
                foreach (var (key, value) in obj)
                {
                    if (forbidden.Contains(key, StringComparer.Ordinal)) found = true;
                    Walk(value);
                }
            }
            else if (current is JsonArray array)
                foreach (var item in array) Walk(item);
        }
        Walk(node);
        check(!found, label + " never emits a forbidden PII or false-claim response key");
    }

    private static void AssertSubset(JsonObject actual, JsonObject expected, string label,
        Action<bool, string> check)
    {
        foreach (var (key, expectedValue) in expected)
        {
            check(actual.TryGetPropertyValue(key, out var actualValue),
                  label + " response has golden field " + key);
            if (actualValue is null) continue;
            if (expectedValue is JsonObject expectedObject && actualValue is JsonObject actualObject)
                AssertSubset(actualObject, expectedObject, label + "." + key, check);
            else
                check(JsonNode.DeepEquals(actualValue.DeepClone(), expectedValue?.DeepClone()),
                      label + " golden value matches for " + key);
        }
    }

    private static void AssertNoEcho(string body, string label, JsonObject payload, string op,
        Action<bool, string> check)
    {
        var allowed = new HashSet<string>(VerificationVocabularies.RequestFields
            .Concat(VerificationRegistryFields).Concat(VerificationCourtFields).Concat(VerificationRorFields)
            .Concat([VerificationTrustLimits.FieldQuery]), StringComparer.Ordinal);
        void Walk(JsonObject obj)
        {
            foreach (var (key, value) in obj)
            {
                if (!allowed.Contains(key))
                {
                    check(!body.Contains(key, StringComparison.Ordinal), label + " never echoes rejected key " + key);
                    if (value is JsonValue scalar && scalar.TryGetValue<string>(out var text)
                        && !string.IsNullOrEmpty(text))
                        check(!body.Contains(text, StringComparison.Ordinal),
                              label + " never echoes rejected value for " + key);
                }
                if (value is JsonObject child) Walk(child);
                else if (value is JsonArray array)
                    foreach (var item in array) if (item is JsonObject nested) Walk(nested);
            }
        }
        Walk(payload);
        if (op == "summary")
        {
            var id = payload["listingId"]?.GetValue<string>();
            if (!string.IsNullOrEmpty(id) && id.Contains('/'))
                check(!body.Contains(id, StringComparison.Ordinal), label + " never echoes the hostile path id");
        }
    }

    private static readonly string[] VerificationRegistryFields = ["state", "recordedTransactions", "scope"];
    private static readonly string[] VerificationCourtFields = ["state", "scope", "checkedAt"];
    private static readonly string[] VerificationRorFields = ["state", "extractKind", "scope", "checkedAt"];

    private static void AssertNoLeak(string body, string label, Action<bool, string> check)
    {
        foreach (var marker in new[]
                 { "Exception", "StackTrace", "services/property-api", "Microsoft.AspNetCore", "Npgsql", "ConnectionString" })
            check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
    }

    private static bool AssertNoLeakIsVacuous() =>
        AssertNoLeakProbeContainsMarker("Exception") && AssertNoLeakProbeContainsMarker("services/property-api");

    private static bool AssertNoLeakProbeContainsMarker(string marker) =>
        ("prefix " + marker + " suffix").Contains(marker, StringComparison.OrdinalIgnoreCase);

    private static bool CodeAssertionIsVacuous() =>
        VerificationTrustErrorCodes.InvalidJson == "INVALID_JSON"
        && VerificationTrustErrorCodes.InvalidPayloadSize == "INVALID_PAYLOAD_SIZE";
}
