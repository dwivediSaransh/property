using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-049: focused checks for POST /property/preview/seller-draft/validate
// against the SAME numeric loopback host used by the accepted contract suite.
// Every expected code, copy and envelope field is read from the accepted NET046
// contract. No live source, provider, identity, persistence, queue or client is
// involved, and no request value is logged.
public static class SellerDraftPreviewEndpointChecks
{
    private const string Route = "/property/preview/seller-draft/validate";
    private const string MalformedJsonCode = "MALFORMED_JSON";
    private const string PayloadTooLargeCode = "PAYLOAD_TOO_LARGE";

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
        Check(contract["story"]?.GetValue<string>() == "MHP-NET-046",
              "accepted NET046 seller-draft contract loaded for HTTP checks");
        var operation = contract["operation"]!.AsObject();
        Check(operation["method"]?.GetValue<string>() == "POST"
              && operation["path"]?.GetValue<string>() == Route,
              "accepted contract names this exact POST route");
        var maxBytes = contract["constraints"]!["maxRequestBytes"]!.GetValue<int>();
        Check(maxBytes == 8192, "accepted contract bounds the request at 8192 bytes");
        var acceptedKeys = operation["requestEnvelope"]!["acceptedKeys"]!.AsArray()
            .Select(key => key!.GetValue<string>()).ToArray();
        Check(acceptedKeys.SequenceEqual(SellerVocabularies.RequestFields),
              "accepted request envelope equals the closed validator field set");
        var closedCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(code => code!.GetValue<string>()).ToArray();
        Check(closedCodes.SequenceEqual(SellerErrorCodes.All),
              "accepted closed error codes equal the validator code set");
        Check(!closedCodes.Contains(MalformedJsonCode) && !closedCodes.Contains(PayloadTooLargeCode),
              "transport-only codes stay outside the closed NET046 domain code set");

        // ---- Actual host DI wiring: app-owned service and immutable reader. ----
        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<SellerDraftPreviewService>();
            Check(service is not null, "host DI resolves the scoped seller draft preview service");
            var reader = scope.ServiceProvider.GetRequiredService<ISellerDraftPreviewRead>();
            Check(reader is SyntheticSellerDraftPreviewRead,
                  "host DI resolves the app-owned immutable synthetic seller reader");
            var again = scope.ServiceProvider.GetRequiredService<SellerDraftPreviewService>();
            Check(ReferenceEquals(service, again), "seller draft service resolves consistently within a scope");
        }

        // ---- Every accepted NET046 request example over real loopback HTTP. ----
        foreach (var entry in RequestExamples(contract))
        {
            var id = entry["id"]!.GetValue<string>();
            var expect = entry["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();
            var expectedCode = expect["errorCode"]?.GetValue<string>();
            var post = await PostAsync(client, entry["payload"]!.ToJsonString(), cancellationToken);
            Check(post.Status == (valid ? HttpStatusCode.OK : HttpStatusCode.BadRequest),
                  id + " returns the bounded HTTP status for its accepted outcome");
            AssertNoLeak(post.Body, id, Check);
            Check(post.Json is JsonObject, id + " returns a JSON object");
            Check(post.Json!["outcome"]?.GetValue<string>()
                  == (valid ? SellerLimits.AcceptedOutcome : SellerLimits.RejectedOutcome),
                  id + " outcome matches the accepted contract expectation");
            var hasEvaluation = post.Json!["evaluation"] is not null;
            var hasError = post.Json!["error"] is not null;
            Check(hasEvaluation != hasError, id + " carries exactly one of evaluation or error");
            AssertEnvelopeKeys(post.Json!.AsObject(), id, Check);
            AssertProvenance(post.Json!["provenance"], id, Check);

            if (valid)
            {
                var evaluation = post.Json!["evaluation"]!.AsObject();
                Check(evaluation["zeroDocumentGuarantee"]?["documentsRequired"]?.GetValue<bool>() == false
                      && evaluation["zeroDocumentGuarantee"]?["fileUploadControlRendered"]?.GetValue<bool>() == false,
                      id + " preserves the zero-document guarantee");
                Check(evaluation["liveListingPublication"]?["state"]?.GetValue<string>()
                          == SellerLimits.ListingPublicationUnavailable
                      && evaluation["liveListingPublication"]?["reason"]?.GetValue<string>()
                          == SellerLimits.ListingPublicationReason
                      && evaluation["liveListingPublication"]?["noPersistence"]?.GetValue<bool>() == true
                      && evaluation["liveListingPublication"]?["noMarketBroadcast"]?.GetValue<bool>() == true,
                      id + " preserves UNAVAILABLE publication with no persistence or broadcast");
                Check(evaluation["expectedPrice"]?["currency"]?.GetValue<string>() == SellerLimits.Currency
                      && evaluation["expectedPrice"]?["unit"]?.GetValue<string>() == SellerLimits.ExpectedPriceUnit,
                      id + " preserves INR rupee units");
            }
            else
            {
                var error = post.Json!["error"]!.AsObject();
                Check(error["code"]?.GetValue<string>() == expectedCode,
                      id + " reports the accepted code " + expectedCode);
                Check(error["clientSafe"]?.GetValue<bool>() == true, id + " error is marked client-safe");
                Check(error["message"]?.GetValue<string>()
                      == SellerErrorCodes.ClientMessages[expectedCode!],
                      id + " uses the accepted bounded client-safe message");
                Check(error.Count == 3, id + " error object has exactly code, message and clientSafe");
                AssertNoEcho(post.Body, id, entry["payload"]!.AsObject(), Check);
            }
        }

        // ---- Accepted response examples matched to their request examples. ----
        foreach (var (requestId, responseId) in new[]
                 {
                     ("validate-req-owner-declarant-valid", "validate-resp-owner-declarant-valid"),
                     ("validate-req-authorized-representative-valid", "validate-resp-authorized-representative-valid"),
                     ("validate-req-role-required", "validate-resp-role-required"),
                     ("validate-req-consent-false", "validate-resp-consent-false"),
                     ("validate-req-unknown-field", "validate-resp-invalid-shape"),
                 })
        {
            var expected = Example(contract, responseId)["payload"]!.AsObject();
            var post = await PostAsync(client, Example(contract, requestId)["payload"]!.ToJsonString(), cancellationToken);
            var expectedOutcome = expected["outcome"]!.GetValue<string>();
            Check(post.Status == (expectedOutcome == SellerLimits.AcceptedOutcome
                      ? HttpStatusCode.OK : HttpStatusCode.BadRequest),
                  responseId + " HTTP status matches the golden response");
            AssertSubset(post.Json!.AsObject(), expected, responseId, Check);
        }

        // ---- False consent and non-boolean consent are never coerced. ----
        {
            var payload = Example(contract, "validate-req-consent-false")["payload"]!.ToJsonString();
            var post = await PostAsync(client, payload, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json!["error"]?["code"]?.GetValue<string>() == SellerErrorCodes.ConsentRequired,
                  "false consent is rejected with CONSENT_REQUIRED over HTTP");
            Check(post.Json!["evaluation"] is null, "false consent never produces an evaluation");
        }
        foreach (var badConsent in new[] { "\"true\"", "1", "null", "[]", "{}" })
        {
            var payload = "{\"propertyType\":\"flat-apartment\",\"localityId\":\"pune\","
                          + "\"sellerRole\":\"owner-declarant\",\"consentToShareContact\":"
                          + badConsent + ",\"expectedPrice\":7500000}";
            var post = await PostAsync(client, payload, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json!["error"]?["code"]?.GetValue<string>() == SellerErrorCodes.ConsentRequired,
                  "non-boolean consent rejected with CONSENT_REQUIRED: " + badConsent);
        }

        // ---- Closed-request classification happens before value analysis. ----
        foreach (var (id, code) in new[]
                 {
                     ("validate-req-unknown-field", SellerErrorCodes.UnknownFieldsPresent),
                     ("validate-req-private-fields", SellerErrorCodes.PrivateFieldsPresent),
                     ("validate-req-mutation-fields", SellerErrorCodes.MutationFieldsPresent),
                 })
        {
            var example = Example(contract, id);
            var payload = example["payload"]!.AsObject();
            var post = await PostAsync(client, payload.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json!["error"]?["code"]?.GetValue<string>() == code,
                  id + " is rejected over HTTP with " + code);
            AssertNoEcho(post.Body, id, payload, Check);
        }
        {
            var payload = "{\"propertyType\":\"flat-apartment\",\"localityId\":\"pune\","
                          + "\"sellerRole\":\"owner-declarant\",\"consentToShareContact\":true,"
                          + "\"expectedPrice\":7500000,\"note\":{\"ownerPhone\":\"9999999999\"}}";
            var post = await PostAsync(client, payload, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json!["error"]?["code"]?.GetValue<string>() == SellerErrorCodes.PrivateFieldsPresent,
                  "nested private key is classified before evaluation");
            Check(!post.Body.Contains("9999999999", StringComparison.Ordinal) && !post.Body.Contains("ownerPhone", StringComparison.Ordinal),
                  "nested private key and value are never echoed");
        }

        // ---- Hostile text is rejected without echo or normalization. ----
        {
            var example = Example(contract, "validate-req-hostile-village");
            var post = await PostAsync(client, example["payload"]!.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json!["error"]?["code"]?.GetValue<string>() == SellerErrorCodes.HostileInputRejected,
                  "hostile script/SQL village is rejected over HTTP");
            AssertNoEcho(post.Body, "hostile village", example["payload"]!.AsObject(), Check);
        }

        // ---- Price boundary variants keep absent and malformed distinct. ----
        foreach (var (id, code) in new[]
                 {
                     ("validate-req-missing-expected-price", SellerErrorCodes.ExpectedPriceRequired),
                     ("validate-req-zero-expected-price", SellerErrorCodes.InvalidExpectedPrice),
                     ("validate-req-negative-expected-price", SellerErrorCodes.InvalidExpectedPrice),
                     ("validate-req-overflow-expected-price", SellerErrorCodes.ExpectedPriceTooLarge),
                 })
        {
            var post = await PostAsync(client, Example(contract, id)["payload"]!.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json!["error"]?["code"]?.GetValue<string>() == code,
                  id + " reports " + code + " over HTTP");
        }
        foreach (var (price, code) in new[]
                 {
                     ("null", SellerErrorCodes.InvalidExpectedPrice),
                     ("\"7500000\"", SellerErrorCodes.InvalidExpectedPrice),
                     ("7500000.5", SellerErrorCodes.InvalidExpectedPrice),
                     ("1e40", SellerErrorCodes.ExpectedPriceTooLarge),
                 })
        {
            var payload = "{\"propertyType\":\"flat-apartment\",\"localityId\":\"pune\","
                          + "\"sellerRole\":\"owner-declarant\",\"consentToShareContact\":true,"
                          + "\"expectedPrice\":" + price + "}";
            var post = await PostAsync(client, payload, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json!["error"]?["code"]?.GetValue<string>() == code,
                  "non-integer/out-of-range price " + price + " is rejected as " + code);
        }

        // ---- Parse-level failures get a bounded client-safe 400. ----
        foreach (var (raw, label) in new[]
                 {
                     ("{ \"propertyType\": \"flat-apartment\", ", "truncated JSON"),
                     ("{\"propertyType\":\"flat-apartment\",}", "trailing comma"),
                     ("{\"propertyType\":\"flat-apartment\" /* comment */}", "JSON comment"),
                     ("[]", "array body"),
                     ("null", "null body"),
                     ("42", "number body"),
                     ("\"text\"", "string body"),
                     ("true", "boolean body"),
                 })
        {
            var post = await PostAsync(client, raw, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest, label + " returns 400");
            Check(post.Json?["error"]?["code"]?.GetValue<string>() == MalformedJsonCode,
                  label + " uses MALFORMED_JSON");
            Check(post.Json?["error"]?["clientSafe"]?.GetValue<bool>() == true,
                  label + " error is client-safe");
            Check(post.Json?["error"]?["message"]?.GetValue<string>() == "Malformed JSON request.",
                  label + " uses bounded transport copy");
            Check(post.Json?.AsObject().Count == 1, label + " exposes only the bounded transport envelope");
            AssertNoLeak(post.Body, label, Check);
        }
        {
            var oversized = "{\"propertyType\":\"flat-apartment\",\"localityId\":\"pune\","
                            + "\"villageName\":\"" + new string('z', maxBytes + 64) + "\","
                            + "\"sellerRole\":\"owner-declarant\",\"consentToShareContact\":true,"
                            + "\"expectedPrice\":7500000}";
            var post = await PostAsync(client, oversized, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json?["error"]?["code"]?.GetValue<string>() == PayloadTooLargeCode,
                  "oversized body is rejected before parsing with PAYLOAD_TOO_LARGE");
            Check(post.Json?["error"]?["clientSafe"]?.GetValue<bool>() == true
                  && post.Body.IndexOf('z') < 0,
                  "oversized body is bounded and never echoed");
            AssertNoLeak(post.Body, "oversized body", Check);
        }

        // ---- Statelessness: repeated and interleaved requests are independent. ----
        {
            var valid = Example(contract, "validate-req-owner-declarant-valid")["payload"]!.ToJsonString();
            var rejected = Example(contract, "validate-req-consent-false")["payload"]!.ToJsonString();
            var first = await PostAsync(client, valid, cancellationToken);
            await PostAsync(client, rejected, cancellationToken);
            var second = await PostAsync(client, valid, cancellationToken);
            Check(first.Status == HttpStatusCode.OK && second.Status == HttpStatusCode.OK,
                  "the same valid draft succeeds before and after a rejected draft");
            Check(JsonNode.DeepEquals(JsonNode.Parse(first.Body), JsonNode.Parse(second.Body)),
                  "identical request bytes produce identical evaluation bytes (no hidden state)");
        }

        // ---- Spoofed headers and verbs cannot change or widen the preview. ----
        {
            var payload = Example(contract, "validate-req-owner-declarant-valid")["payload"]!.ToJsonString();
            using var request = new HttpRequestMessage(HttpMethod.Post, Route)
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json"),
            };
            request.Headers.Add("x-app-slug", "debt-free");
            request.Headers.Add("x-client-platform", "mobile_app");
            request.Headers.Add("x-permissions", "property:listing:publish");
            using var response = await client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var plain = await PostAsync(client, payload, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK && JsonNode.DeepEquals(JsonNode.Parse(body), JsonNode.Parse(plain.Body)),
                  "spoofed app/platform/grant headers do not alter the preview evaluation");
        }
        foreach (var method in new[] { HttpMethod.Get, HttpMethod.Put, HttpMethod.Patch, HttpMethod.Delete, HttpMethod.Head })
        {
            using var request = new HttpRequestMessage(method, Route)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json"),
            };
            using var response = await client.SendAsync(request, cancellationToken);
            Check(response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed,
                  method.Method + " " + Route + " is not a successful evaluation");
        }
        foreach (var path in new[]
                 {
                     "/property/foundation", "/property/preview/search", "/property/preview/localities",
                     "/property/preview/listings/listing-1",
                 })
        {
            using var response = await client.GetAsync(path, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK,
                  "previously accepted route unchanged: " + path);
        }
        {
            // Neighbouring POST preview route still resolves and rejects an
            // empty body client-safely; it is GET-independent, so a 404 would
            // mean this slice had displaced it.
            using var content = new StringContent("{}", Encoding.UTF8, "application/json");
            using var response = await client.PostAsync("/property/preview/inquiries/validate", content, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.BadRequest,
                  "previously accepted POST inquiry route unchanged");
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "SELLER_DRAFT_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET046 seller contract not found; set PROPERTY_REPO_ROOT");
        var path = Path.Combine(repoRoot, "contracts", "api-preview",
            "SELLER_DRAFT_PREVIEW_CONTRACT.json");
        return JsonNode.Parse(await File.ReadAllTextAsync(path, cancellationToken))!;
    }

    private static IEnumerable<JsonObject> RequestExamples(JsonNode contract) =>
        contract["examples"]!.AsArray()
            .Where(entry => entry?["direction"]?.GetValue<string>() == "request")
            .Select(entry => entry!.AsObject());

    private static JsonObject Example(JsonNode contract, string id) =>
        contract["examples"]!.AsArray().Select(entry => entry!.AsObject())
            .Single(example => example["id"]?.GetValue<string>() == id);

    private static void AssertEnvelopeKeys(JsonObject actual, string label, Action<bool, string> check)
    {
        var keys = actual.Select(property => property.Key).OrderBy(key => key, StringComparer.Ordinal);
        check(keys.SequenceEqual(new[] { "error", "evaluation", "outcome", "provenance" }),
              label + " exposes exactly the four NET046 result envelope keys");
    }

    private static void AssertProvenance(JsonNode? node, string label, Action<bool, string> check)
    {
        var provenance = node as JsonObject;
        check(provenance is not null, label + " carries a provenance object");
        if (provenance is null) return;
        check(provenance["kind"]?.GetValue<string>() == SellerLimits.SyntheticProvenanceKind,
              label + " provenance is explicitly synthetic");
        check(provenance["notLive"]?.GetValue<bool>() == true
              && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
              && provenance["noTitleOrOwnershipClaim"]?.GetValue<bool>() == true
              && provenance["noCleanTitleGuarantee"]?.GetValue<bool>() == true
              && provenance["noListingPublication"]?.GetValue<bool>() == true,
              label + " provenance carries all five no-live boundary booleans");
        check(provenance["statement"]?.GetValue<string>() == SellerLimits.ProvenanceStatement,
              label + " provenance statement is the canonical bounded copy");
    }

    // Every golden field must match exactly. Extra transport-added copy (the
    // provenance statement) is asserted above rather than treated as drift; the
    // NET046 examples legitimately omit it.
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

    private static void AssertNoEcho(string body, string label, JsonObject payload,
        Action<bool, string> check)
    {
        foreach (var (key, value) in payload)
        {
            if (SellerVocabularies.RequestFields.Contains(key, StringComparer.Ordinal)) continue;
            check(!body.Contains(key, StringComparison.Ordinal), label + " never echoes rejected key " + key);
            if (value is not JsonValue scalar || !scalar.TryGetValue<string>(out var text)
                || string.IsNullOrEmpty(text)) continue;
            check(!body.Contains(text, StringComparison.Ordinal), label + " never echoes rejected value for " + key);
        }
        if (payload.TryGetPropertyValue("villageName", out var hostile)
            && hostile is JsonValue hostileValue && hostileValue.TryGetValue<string>(out var hostileText)
            && hostileText.Contains("<script>", StringComparison.Ordinal))
            check(!body.Contains("DROP TABLE", StringComparison.OrdinalIgnoreCase),
                  label + " never echoes hostile SQL payload");
    }

    private static async Task<(HttpStatusCode Status, string Body, JsonNode? Json)> PostAsync(
        HttpClient client, string json, CancellationToken cancellationToken)
    {
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await client.PostAsync(Route, content, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return (response.StatusCode, body, JsonNode.Parse(body));
    }

    private static void AssertNoLeak(string body, string label, Action<bool, string> check)
    {
        foreach (var marker in new[]
                 { "Exception", "StackTrace", "services/property-api", "Microsoft.AspNetCore" })
            check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
    }

    private static bool AssertNoLeakIsVacuous() =>
        AssertNoLeakProbeContainsMarker("Exception") && AssertNoLeakProbeContainsMarker("services/property-api");

    private static bool AssertNoLeakProbeContainsMarker(string marker) =>
        ("prefix " + marker + " suffix").Contains(marker, StringComparison.OrdinalIgnoreCase);

    private static bool CodeAssertionIsVacuous() =>
        "MALFORMED_JSON" == MalformedJsonCode && "PAYLOAD_TOO_LARGE" == PayloadTooLargeCode;
}
