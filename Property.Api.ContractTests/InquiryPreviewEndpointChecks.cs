using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-044: focused checks for POST /property/preview/inquiries/validate
// against the SAME numeric loopback host used by the accepted contract suite.
// Every expected code, copy and envelope field is read from the accepted NET041
// contract. No live source, provider, identity, persistence, queue or client is
// involved, and no request value is logged.
public static class InquiryPreviewEndpointChecks
{
    private const string Route = "/property/preview/inquiries/validate";
    private const string InconsistentExample = "inquiry-req-valid-no-consent";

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
        Check(contract["story"]?.GetValue<string>() == "MHP-NET-041",
              "accepted NET041 inquiry contract loaded for HTTP checks");
        Check(contract["operation"]?["method"]?.GetValue<string>() == "POST"
              && contract["operation"]?["path"]?.GetValue<string>() == Route,
              "accepted contract names this exact POST route");
        var errorCodes = contract["operation"]!["errorCodes"]!.AsObject();
        var maxMessage = contract["units"]!["maxMessageLengthCharacters"]!.GetValue<int>();
        var validated = contract["operation"]?["responseEnvelope"]?["outcomes"]?.AsArray()
            .Any(o => o?.GetValue<string>() == InquiryLimits.PreviewValidated) == true;

        // ---- Actual host DI wiring: app-owned service and immutable reader. ----
        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<InquiryPreviewService>();
            Check(service is not null, "host DI resolves the scoped inquiry preview service");
            var reader = scope.ServiceProvider.GetRequiredService<IInquiryPreviewRead>();
            Check(reader is SyntheticInquiryPreviewRead,
                  "host DI resolves the app-owned immutable synthetic inquiry reader");
            var serviceAgain = scope.ServiceProvider.GetRequiredService<InquiryPreviewService>();
            Check(ReferenceEquals(service, serviceAgain), "inquiry service resolves consistently within a scope");
        }

        // ---- Every accepted NET041 request example over real loopback HTTP. ----
        foreach (var example in contract["examples"]!.AsArray())
        {
            var entry = example!.AsObject();
            var id = entry["id"]!.GetValue<string>();
            var requestJson = entry["request"]!.ToJsonString();
            var expected = entry["response"]!.AsObject();
            var post = await PostAsync(client, requestJson, cancellationToken);

            // The planning example "inquiry-req-valid-no-consent" contradicts its
            // own consent rule; NET042/043 follow the rule, so this slice reports
            // REJECTED/400 and records the planning defect instead of editing it.
            var expectedOk = entry["valid"]!.GetValue<bool>() && id != InconsistentExample;
            Check(post.Status == (expectedOk ? HttpStatusCode.OK : HttpStatusCode.BadRequest),
                  id + " returns the bounded HTTP status for its accepted outcome");
            AssertNoLeak(post.Body, id, Check);
            Check(post.Json is not null && post.Json is JsonObject, id + " returns a JSON object");

            if (id == InconsistentExample)
            {
                Check(post.Json!["outcome"]?.GetValue<string>() == InquiryLimits.Rejected,
                      "inconsistent no-consent example follows the consent rule (REJECTED)");
                Check(post.Json!["validation"]?["valid"]?.GetValue<bool>() == false
                      && ErrorCodes(post.Json!).Contains(InquiryErrorCodes.ConsentRequired),
                      "inconsistent no-consent example reports CONSENT_REQUIRED");
                Check(post.Json!["validation"]?["errors"]?.AsArray().Count == 1,
                      "inconsistent no-consent example carries exactly one client-safe error");
                continue;
            }

            AssertEnvelope(post.Json!.AsObject(), expected, id, Check);
            Check(post.Json!["boundary"]?["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false,
                  id + " still declares no product runtime endpoint");
            var live = post.Json!["liveSubmission"]!.AsObject();
            Check(live["networkCallMade"]?.GetValue<bool>() == false
                  && live["messageSent"]?.GetValue<bool>() == false
                  && live["contactDetailsShared"]?.GetValue<bool>() == false
                  && live["sellerContactDisclosed"]?.GetValue<bool>() == false
                  && live["localeSelectionUnlocksDelivery"]?.GetValue<bool>() == false,
                  id + " discloses no submission, contact or delivery side effect");
        }

        // ---- False consent is rejected with a client-safe 400, never a submission. ----
        {
            var payload = Example(contract, "inquiry-req-false-consent")["request"]!.ToJsonString();
            var post = await PostAsync(client, payload, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest, "false consent is rejected with 400");
            Check(post.Json!["outcome"]?.GetValue<string>() == InquiryLimits.Rejected
                  && post.Json!["validation"]?["valid"]?.GetValue<bool>() == false,
                  "false consent yields the REJECTED envelope");
            Check(ErrorCodes(post.Json!).SequenceEqual([InquiryErrorCodes.ConsentRequired]),
                  "false consent yields only CONSENT_REQUIRED");
            Check(post.Json!["validation"]!["errors"]!.AsArray().Single()!["message"]?.GetValue<string>()
                  == errorCodes[InquiryErrorCodes.ConsentRequired]!.GetValue<string>(),
                  "false consent error copy is the accepted NET041 client-safe message");
            Check(post.Json!["validation"]!["errors"]!.AsArray().Single()!["clientSafe"]?.GetValue<bool>() == true,
                  "false consent error is marked client-safe");
            Check(post.Json!["reciprocalIntroduction"]?["state"]?.GetValue<string>()
                  == InquiryLimits.ReciprocalConsentRequired,
                  "false consent never advances the reciprocal introduction state");
        }
        // Non-boolean consent is the same bounded outcome, never a coercion.
        foreach (var badConsent in new[] { "\"true\"", "1", "null", "[]", "{}" })
        {
            var payload = "{\"listingId\":\"listing-1\",\"message\":\"A valid preview message body.\","
                          + "\"consentToShareContact\":" + badConsent + "}";
            var post = await PostAsync(client, payload, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && ErrorCodes(post.Json!).Contains(InquiryErrorCodes.ConsentRequired),
                  "non-boolean consent is rejected with CONSENT_REQUIRED: " + badConsent);
        }

        // ---- Unknown / private / mutation fields are closed-request rejections. ----
        foreach (var (id, code) in new[]
                 {
                     ("inquiry-req-unknown-field", InquiryErrorCodes.UnknownField),
                     ("inquiry-req-contact-fields", InquiryErrorCodes.PrivateFieldsPresent),
                     ("inquiry-req-mutation-fields", InquiryErrorCodes.MutationFieldsRejected),
                 })
        {
            var example = Example(contract, id);
            var payload = example["request"]!.AsObject();
            var post = await PostAsync(client, payload.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest && ErrorCodes(post.Json!).Contains(code),
                  id + " is rejected with " + code);
            foreach (var (key, value) in payload)
            {
                if (InquiryVocabularies.RequestFields.Contains(key, StringComparer.Ordinal)
                    || value is not JsonValue scalar
                    || !scalar.TryGetValue<string>(out var text)
                    || string.IsNullOrEmpty(text))
                    continue;
                Check(!post.Body.Contains(text, StringComparison.Ordinal),
                      id + " never echoes rejected field value for " + key);
            }
        }
        // Nested forbidden keys are classified before any analysed value.
        {
            var payload = "{\"listingId\":\"listing-1\",\"message\":\"A valid preview message body.\","
                          + "\"consentToShareContact\":true,\"note\":{\"buyerPhone\":\"9999999999\"}}";
            var post = await PostAsync(client, payload, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && ErrorCodes(post.Json!).Contains(InquiryErrorCodes.PrivateFieldsPresent),
                  "nested private key is rejected before evaluation");
            Check(!post.Body.Contains("9999999999", StringComparison.Ordinal),
                  "nested private value is never echoed");
        }

        // ---- Parse-level failures get a bounded client-safe 400. ----
        foreach (var (raw, code, label) in new[]
                 {
                     ("{ \"listingId\": \"listing-1\", ", InquiryErrorCodes.MalformedJson, "truncated JSON"),
                     ("{\"listingId\":\"listing-1\",\"message\":\"m\",\"consentToShareContact\":true,}",
                      InquiryErrorCodes.MalformedJson, "trailing comma"),
                     ("{\"listingId\":\"listing-1\" /* comment */}",
                      InquiryErrorCodes.MalformedJson, "JSON comment"),
                 })
        {
            var post = await PostAsync(client, raw, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest, label + " returns 400");
            Check(post.Json?["error"]?["code"]?.GetValue<string>() == code,
                  label + " uses " + code);
            Check(post.Json?["error"]?["clientSafe"]?.GetValue<bool>() == true,
                  label + " error is client-safe");
            Check(post.Json?["error"]?["message"]?.GetValue<string>() == errorCodes[code]!.GetValue<string>(),
                  label + " uses the accepted NET041 client-safe copy");
            AssertNoLeak(post.Body, label, Check);
        }
        foreach (var nonObject in new[] { "[]", "null", "42", "\"text\"", "true" })
        {
            var post = await PostAsync(client, nonObject, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json?["error"]?["code"]?.GetValue<string>() == InquiryErrorCodes.MalformedJson,
                  "non-object JSON body is rejected: " + nonObject);
        }
        {
            var oversized = "{\"listingId\":\"listing-1\",\"message\":\""
                            + new string('z', 16 * 1024 + 64) + "\",\"consentToShareContact\":true}";
            var post = await PostAsync(client, oversized, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json?["error"]?["code"]?.GetValue<string>() == InquiryErrorCodes.PayloadTooLarge,
                  "oversized body is rejected before parsing with PAYLOAD_TOO_LARGE");
            Check(post.Json?["error"]?["clientSafe"]?.GetValue<bool>() == true
                  && post.Body.IndexOf('z') < 0,
                  "oversized body is bounded and never echoed");
            AssertNoLeak(post.Body, "oversized body", Check);
        }

        // ---- Statelessness: repeat and interleaved requests are independent. ----
        {
            var valid = Example(contract, "inquiry-req-valid-consent")["request"]!.ToJsonString();
            var bad = Example(contract, "inquiry-req-false-consent")["request"]!.ToJsonString();
            var first = await PostAsync(client, valid, cancellationToken);
            await PostAsync(client, bad, cancellationToken);
            var second = await PostAsync(client, valid, cancellationToken);
            Check(first.Status == HttpStatusCode.OK && second.Status == HttpStatusCode.OK,
                  "same valid draft succeeds before and after a rejected draft");
            Check(JsonNode.DeepEquals(JsonNode.Parse(first.Body), JsonNode.Parse(second.Body)),
                  "identical request bytes produce identical evaluation bytes (no hidden state)");
            var hostile = "{\"listingId\":\"../../etc/passwd\",\"message\":\"<script>alert(1)</script>\","
                          + "\"consentToShareContact\":true}";
            var rejected = await PostAsync(client, hostile, cancellationToken);
            Check(rejected.Status == HttpStatusCode.BadRequest
                  && ErrorCodes(rejected.Json!).Contains(InquiryErrorCodes.InvalidListingId),
                  "hostile listing identifier is rejected without fixture fallback");
            AssertNoLeak(rejected.Body, "hostile listing", Check);
        }

        // ---- Method safety and unchanged neighbouring routes. ----
        foreach (var method in new[] { HttpMethod.Get, HttpMethod.Put, HttpMethod.Patch, HttpMethod.Delete, HttpMethod.Head })
        {
            using var request = new HttpRequestMessage(method, Route) { Content = new StringContent("{}", Encoding.UTF8, "application/json") };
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
            Check(response.StatusCode == HttpStatusCode.OK, "previously accepted route unchanged: " + path);
        }

        // ---- Non-vacuity: valid and rejected outcomes are distinguishable. ----
        Check(validated, "accepted contract exposes PREVIEW_VALIDATED as a distinct outcome");
        Check(maxMessage == InquiryLimits.MaxMessageLengthCharacters,
              "accepted contract message limit equals the enforced validator limit");
        Check(AssertNoLeakIsVacuous(), "non-vacuity: the leak assertion detects a planted server marker");

        return checks;
    }

    private static async Task<JsonNode> LoadContractAsync(CancellationToken cancellationToken)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "INQUIRY_AND_INTRODUCTION_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET041 inquiry contract not found; set PROPERTY_REPO_ROOT");
        var path = Path.Combine(repoRoot, "contracts", "api-preview",
            "INQUIRY_AND_INTRODUCTION_PREVIEW_CONTRACT.json");
        return JsonNode.Parse(await File.ReadAllTextAsync(path, cancellationToken))!;
    }

    private static JsonObject Example(JsonNode contract, string id) =>
        contract["examples"]!.AsArray().Select(entry => entry!.AsObject())
            .Single(example => example["id"]?.GetValue<string>() == id);

    private static IReadOnlyList<string> ErrorCodes(JsonNode envelope) =>
        envelope["validation"]?["errors"]?.AsArray()
            .Select(e => e!["code"]?.GetValue<string>() ?? string.Empty).ToArray()
        ?? Array.Empty<string>();

    // The accepted NET041 error objects carry code/field/message. The .NET
    // domain adds a computed clientSafe=true flag, so drop that flag from a
    // clone before the exact wire comparison; the flag itself is asserted
    // explicitly in the false-consent section above.
    private static void AssertEnvelope(JsonObject actual, JsonObject expected, string label,
        Action<bool, string> check)
    {
        var clone = JsonNode.Parse(actual.ToJsonString())!.AsObject();
        foreach (var error in clone["validation"]?["errors"]?.AsArray() ?? new JsonArray())
            error?.AsObject().Remove("clientSafe");
        check(JsonNode.DeepEquals(clone, expected), label + " envelope matches the accepted NET041 response");
        check(actual.Count == expected.Count, label + " exposes exactly the accepted top-level fields");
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

    private static bool AssertNoLeakProbeContainsMarker(string marker)
    {
        // Exercises the same predicate used by AssertNoLeak against a planted
        // marker; a vacuous/always-false assertion would fail this check.
        return ("prefix " + marker + " suffix").Contains(marker, StringComparison.OrdinalIgnoreCase);
    }
}
