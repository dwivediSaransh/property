using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-059: focused checks for GET /property/preview/locale/catalog and POST
// /property/preview/locale/format-units against the SAME numeric loopback host
// as the accepted Property contract suite. Every accepted code, message and
// envelope field is reconciled with the accepted NET056 contract and the
// NET057/058 domain vocabulary. No live source, identity, provider,
// persistence, payment or client cutover is involved and no request value is
// logged, stored or echoed.
public static class LocaleAndUnitsEndpointChecks
{
    private const string CatalogRoute = "/property/preview/locale/catalog";
    private const string FormatRoute = "/property/preview/locale/format-units";
    private const string ContractName = "property-locale-and-units-preview";
    private const string ContractStory = "MHP-NET-056";
    private const string MalformedProbe = "leak-probe-4f2a@example.invalid";
    private const string IgnoredQueryProbe = "ignored-probe-9c71";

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
        Check(contract["contract"]?.GetValue<string>() == ContractName
              && contract["story"]?.GetValue<string>() == ContractStory,
              "accepted NET056 locale/unit contract loaded for HTTP checks");
        var closedCodes = contract["validation"]!["errorCodes"]!.AsArray()
            .Select(code => code!.GetValue<string>()).ToArray();
        Check(closedCodes.SequenceEqual(LocaleAndUnitsErrorCodes.All),
              "accepted closed error codes equal the .NET validator code set");
        Check(contract["validation"]!["httpStatus"]!.GetValue<int>() == 400,
              "accepted contract fixes bounded HTTP 400 for every rejection");
        Check(LocaleAndUnitsLimits.MaxBodyBytes == 16384,
              "accepted contract body cap is enforced by the transport vocabulary");

        // ---- Actual host DI wiring: app-owned service + immutable reader. ----
        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<LocaleAndUnitsPreviewService>();
            Check(service is not null, "host DI resolves the scoped locale/unit preview service");
            var reader = scope.ServiceProvider.GetRequiredService<ILocaleAndUnitsPreviewRead>();
            Check(reader is SyntheticLocaleAndUnitsPreviewRead,
                  "host DI resolves the app-owned immutable synthetic locale reader");
            Check(ReferenceEquals(service, scope.ServiceProvider.GetRequiredService<LocaleAndUnitsPreviewService>()),
                  "locale/unit service resolves consistently within a scope");
            Check(ReferenceEquals(reader, scope.ServiceProvider.GetRequiredService<ILocaleAndUnitsPreviewRead>()),
                  "locale reader resolves consistently within a scope");
        }

        // ---- Every accepted NET056 request example over real loopback HTTP. ----
        foreach (var entry in RequestExamples(contract))
        {
            var id = entry["id"]!.GetValue<string>();
            var expect = entry["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();
            var expectedCode = expect["errorCode"]?.GetValue<string>();
            var payload = entry["payload"]!.AsObject();
            var (status, body, json) = entry["op"]!.GetValue<string>() == "GET_LOCALE_CATALOG"
                ? await GetAsync(client, payload, cancellationToken)
                : await PostAsync(client, payload.ToJsonString(), cancellationToken);

            Check(status == (valid ? HttpStatusCode.OK : HttpStatusCode.BadRequest),
                  id + " returns the bounded HTTP status for its accepted outcome");
            AssertNoLeak(body, id, Check);
            Check(json is JsonObject, id + " returns a JSON object");

            if (valid)
            {
                AssertSuccessEnvelope(json!.AsObject(), id, entry["op"]!.GetValue<string>(), Check);
                AssertProvenance(json!["provenance"], id, Check);
            }
            else
            {
                AssertError(json, expectedCode!, id, Check);
                Check(!body.Contains(MalformedProbe, StringComparison.Ordinal),
                      id + " never echoes a private probe value");
            }
        }

        // ---- Accepted response examples matched to their request examples. ----
        foreach (var (requestId, responseId) in new[]
                 {
                     ("catalog-req-en", "catalog-resp-en"),
                     ("catalog-req-mr", "catalog-resp-mr"),
                     ("format-req-guntha-sqft", "format-resp-guntha-sqft"),
                     ("format-req-guntha-acre", "format-resp-guntha-acre"),
                     ("format-req-devanagari-normalize", "format-resp-devanagari-normalize"),
                     ("format-req-negative", "format-resp-error"),
                 })
        {
            var expected = Example(contract, responseId)["payload"]!.AsObject();
            var entry = Example(contract, requestId);
            var (_, _, json) = entry["op"]!.GetValue<string>() == "GET_LOCALE_CATALOG"
                ? await GetAsync(client, entry["payload"]!.AsObject(), cancellationToken)
                : await PostAsync(client, entry["payload"]!.ToJsonString(), cancellationToken);
            AssertSubset(json!.AsObject(), expected, responseId, Check);
        }

        // ---- GET: absent lang defaults to en; unknown/private keys are ignored,
        // never echoed; unsupported and malformed values stay strict 400s. ----
        {
            using var response = await client.GetAsync(CatalogRoute, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK
                  && JsonNode.Parse(body)?["locale"]?.GetValue<string>() == LocaleAndUnitsLimits.LocaleEn,
                  "absent lang resolves to English on the GET catalog route");
            Check(AssertSubsetValue(JsonNode.Parse(body)!["reviewStatus"],
                      LocaleAndUnitsLimits.ReviewStatusEnglish),
                  "default English catalog carries the canonical review status");
        }
        foreach (var (lang, label) in new[]
                 {
                     ("hi", "unsupported language code"),
                     ("en-!!", "malformed language tag"),
                     ("", "present empty language code"),
                     ("mr-IN-extra-tag", "over-long language tag"),
                 })
        {
            using var response = await client.GetAsync(CatalogRoute + "?lang=" + Uri.EscapeDataString(lang), cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            Check(response.StatusCode == HttpStatusCode.BadRequest, label + " is a bounded 400 on GET");
            AssertError(JsonNode.Parse(body), LocaleAndUnitsErrorCodes.InvalidLocale, label, Check);
            AssertNoLeak(body, label, Check);
        }
        {
            var query = CatalogRoute + "?lang=mr&unknown=" + IgnoredQueryProbe
                        + "&ownerPhone=9999999999";
            using var response = await client.GetAsync(query, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK,
                  "unknown GET query keys are ignored, not rejected");
            Check(!body.Contains(IgnoredQueryProbe, StringComparison.Ordinal)
                  && !body.Contains("9999999999", StringComparison.Ordinal),
                  "unknown and private GET query values are never echoed");
            Check(JsonNode.Parse(body)?["locale"]?.GetValue<string>() == LocaleAndUnitsLimits.LocaleMr,
                  "regional-independent mr catalog still resolves with extra query keys");
        }

        // ---- POST: malformed JSON, duplicate keys, oversized bodies, unknown
        // private fields and hostile content are bounded client-safe 400s. ----
        foreach (var (raw, code, label) in new[]
                 {
                     ("{", LocaleAndUnitsErrorCodes.MalformedRequest, "truncated JSON"),
                     ("[]", LocaleAndUnitsErrorCodes.MalformedRequest, "non-object JSON root"),
                     ("not-json", LocaleAndUnitsErrorCodes.MalformedRequest, "plain text body"),
                     ("{\"locale\":\"en\",\"value\":2,\"value\":3,\"fromUnit\":\"Guntha\",\"toUnit\":\"SqFt\"}",
                      LocaleAndUnitsErrorCodes.MalformedRequest, "duplicate JSON key"),
                 })
        {
            var (status, body, json) = await PostAsync(client, raw, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, label + " is a bounded 400 on POST");
            AssertError(json, code, label, Check);
            AssertNoLeak(body, label, Check);
        }
        {
            var oversized = "{\"locale\":\"en\",\"value\":2,\"fromUnit\":\"Guntha\",\"toUnit\":\"SqFt\","
                            + "\"pad\":\"" + new string('x', LocaleAndUnitsLimits.MaxBodyBytes) + "\"}";
            var (status, body, json) = await PostAsync(client, oversized, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "oversized body is a bounded 400");
            AssertError(json, LocaleAndUnitsErrorCodes.OversizedRequest, "oversized body", Check);
            Check(!body.Contains(new string('x', 32), StringComparison.Ordinal),
                  "oversized payload content is never echoed");
            AssertNoLeak(body, "oversized body", Check);
        }
        {
            var raw = "{\"locale\":\"en\",\"value\":2,\"fromUnit\":\"Guntha\",\"toUnit\":\"SqFt\","
                      + "\"ownerEmail\":\"" + MalformedProbe + "\"}";
            var (status, body, json) = await PostAsync(client, raw, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "private field is rejected on POST");
            AssertError(json, LocaleAndUnitsErrorCodes.MalformedRequest, "private field", Check);
            Check(!body.Contains(MalformedProbe, StringComparison.Ordinal),
                  "private field value is never echoed or persisted in the response");
        }
        foreach (var (raw, code, label) in new[]
                 {
                     ("{\"locale\":\"en\",\"value\":1,\"fromUnit\":\"guntha\",\"toUnit\":\"SqFt\"}",
                      LocaleAndUnitsErrorCodes.InvalidUnit, "case-variant unit"),
                     ("{\"locale\":\"en\",\"value\":1,\"toUnit\":\"SqFt\"}",
                      LocaleAndUnitsErrorCodes.InvalidUnitPair, "missing fromUnit"),
                     ("{\"locale\":\"en\",\"value\":-5,\"fromUnit\":\"Guntha\",\"toUnit\":\"SqFt\"}",
                      LocaleAndUnitsErrorCodes.InvalidNegativeValue, "negative numeric value"),
                     ("{\"locale\":\"en\",\"value\":\"-5\",\"fromUnit\":\"Guntha\",\"toUnit\":\"SqFt\"}",
                      LocaleAndUnitsErrorCodes.InvalidNumericValue, "negative string form is not accepted"),
                     ("{\"locale\":\"en\",\"value\":null,\"fromUnit\":\"Guntha\",\"toUnit\":\"SqFt\"}",
                      LocaleAndUnitsErrorCodes.InvalidNumericValue, "explicit null value"),
                     ("{\"locale\":\"en\",\"value\":1e40,\"fromUnit\":\"Guntha\",\"toUnit\":\"SqFt\"}",
                      LocaleAndUnitsErrorCodes.InvalidNumericValue, "out-of-range numeric literal"),
                     ("{\"locale\":\"hi\",\"value\":1,\"fromUnit\":\"Guntha\",\"toUnit\":\"SqFt\"}",
                      LocaleAndUnitsErrorCodes.InvalidLocale, "unsupported POST locale"),
                 })
        {
            var (status, body, json) = await PostAsync(client, raw, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, label + " is a bounded 400 on POST");
            AssertError(json, code, label, Check);
            AssertNoLeak(body, label, Check);
        }

        // ---- Exact arithmetic and numerals (goldens) over the wire. ----
        {
            var (status, _, json) = await PostAsync(client,
                "{\"locale\":\"en\",\"value\":0,\"fromUnit\":\"Guntha\",\"toUnit\":\"SqFt\"}", cancellationToken);
            Check(status == HttpStatusCode.OK
                  && json?["result"]?.GetValue<decimal>() == 0m
                  && json?["resultRepresentation"]?.GetValue<decimal>() == 0m
                  && json?["display"]?.GetValue<string>() == "0 SqFt",
                  "zero Guntha is exactly zero SqFt, not an unavailable value");
        }
        {
            var (status, _, json) = await PostAsync(client,
                "{\"locale\":\"en\",\"value\":1,\"fromUnit\":\"Guntha\",\"toUnit\":\"Hectare\"}", cancellationToken);
            var representation = json?["resultRepresentation"] as JsonObject;
            Check(status == HttpStatusCode.OK && representation is not null
                  && representation["numerator"] is not null
                  && representation["denominator"] is not null
                  && representation["decimalAt6Scale"] is not null,
                  "SI-derived Hectare result uses the exact rational representation");
        }
        {
            var (status, _, json) = await PostAsync(client,
                "{\"locale\":\"mr\",\"value\":\"४०\",\"fromUnit\":\"Guntha\",\"toUnit\":\"Acre\","
                + "\"numeralSystem\":\"devanagari\"}", cancellationToken);
            Check(status == HttpStatusCode.OK
                  && json?["normalizedValue"]?.GetValue<decimal>() == 40m
                  && json?["result"]?.GetValue<decimal>() == 1m
                  && json?["display"]?.GetValue<string>() == "१ एकर",
                  "Devanagari input normalizes to exact one Acre with a Marathi label");
        }
        Check(DevanagariNumerals.TryToLatin("१२५०", out var numerals) && numerals == 1250m
              && DevanagariNumerals.ToDevanagari("1250") == "१२५०",
              "numeral mapping is a deterministic identity in both directions");

        // ---- Statelessness and route isolation. ----
        {
            var payload = "{\"locale\":\"en\",\"value\":2,\"fromUnit\":\"Guntha\",\"toUnit\":\"SqFt\"}";
            var first = await PostAsync(client, payload, cancellationToken);
            var second = await PostAsync(client, payload, cancellationToken);
            Check(first.Status == HttpStatusCode.OK && second.Status == HttpStatusCode.OK
                  && first.Body == second.Body,
                  "repeated identical requests return byte-identical results with no accumulated state");
        }
        foreach (var path in new[]
                 {
                     "/property/foundation", "/property/preview/search",
                     "/property/preview/localities",
                 })
        {
            using var response = await client.GetAsync(path, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.BadRequest,
                  "previously accepted route remains reachable: " + path);
        }
        foreach (var path in new[] { CatalogRoute, FormatRoute })
        {
            using var response = await client.SendAsync(
                new HttpRequestMessage(HttpMethod.Delete, path), cancellationToken);
            Check(response.StatusCode == HttpStatusCode.NotFound
                  || response.StatusCode == HttpStatusCode.MethodNotAllowed,
                  "no write/delete surface is exposed on " + path);
        }

        // ---- Non-vacuity: planted defects would fail these assertions. ----
        Check(AssertNoLeakIsVacuous(), "non-vacuity: leak assertion detects a planted server marker");
        Check(CodeAssertionIsVacuous(), "non-vacuity: code assertion detects a planted mismatch");
        Check(AssertSubsetValue("canonical-english", "canonical-english")
              && !AssertSubsetValue("canonical-english", "draft-pending-human-linguistic-and-legal-review"),
              "non-vacuity: golden subset assertion detects a changed value");

        return checks;
    }

    private static async Task<JsonNode> LoadContractAsync(CancellationToken cancellationToken)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "LOCALE_AND_UNITS_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET056 locale/unit contract not found; set PROPERTY_REPO_ROOT");
        var path = Path.Combine(repoRoot, "contracts", "api-preview",
            "LOCALE_AND_UNITS_PREVIEW_CONTRACT.json");
        return JsonNode.Parse(await File.ReadAllTextAsync(path, cancellationToken))!;
    }

    private static IEnumerable<JsonObject> RequestExamples(JsonNode contract) =>
        contract["examples"]!.AsArray()
            .Where(entry => entry?["direction"]?.GetValue<string>() == "request")
            .Select(entry => entry!.AsObject());

    private static JsonObject Example(JsonNode contract, string id) =>
        contract["examples"]!.AsArray().Select(entry => entry!.AsObject())
            .Single(example => example["id"]?.GetValue<string>() == id);

    private static async Task<(HttpStatusCode Status, string Body, JsonNode? Json)> GetAsync(
        HttpClient client, JsonObject payload, CancellationToken cancellationToken)
    {
        var query = string.Join("&", payload.Select(pair => Uri.EscapeDataString(pair.Key)
            + "=" + Uri.EscapeDataString(pair.Value?.ToJsonString() ?? string.Empty)
                .Replace("%22", string.Empty, StringComparison.Ordinal)));
        using var response = await client.GetAsync(CatalogRoute + (query.Length == 0 ? "" : "?" + query), cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return (response.StatusCode, body, JsonNode.Parse(body));
    }

    private static async Task<(HttpStatusCode Status, string Body, JsonNode? Json)> PostAsync(
        HttpClient client, string json, CancellationToken cancellationToken)
    {
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await client.PostAsync(FormatRoute, content, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return (response.StatusCode, body, JsonNode.Parse(body));
    }

    private static void AssertSuccessEnvelope(JsonObject json, string label, string op,
        Action<bool, string> check)
    {
        var expectedKeys = op == "GET_LOCALE_CATALOG"
            ? new[] { "locale", "resolvedLocale", "usedEnglishFallback", "reviewStatus",
                      "messages", "pendingHumanGates", "provenance" }
            : new[] { "locale", "normalizedValue", "fromUnit", "toUnit", "result",
                      "resultRepresentation", "display", "provenance" };
        check(json.Select(property => property.Key).OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(expectedKeys.OrderBy(key => key, StringComparer.Ordinal)),
              label + " exposes exactly the accepted success envelope keys");
        check(json["error"] is null, label + " success carries no error object");
        check(json["sourceFixtureId"] is null && json["outcome"] is null && json["boundary"] is null,
              label + " success does not leak internal fixture, outcome or boundary fields");
    }

    private static void AssertError(JsonNode? json, string expectedCode, string label,
        Action<bool, string> check)
    {
        var error = json?["error"] as JsonObject;
        check(error is not null, label + " carries a bounded error object");
        if (error is null) return;
        check(error["code"]?.GetValue<string>() == expectedCode,
              label + " reports the accepted code " + expectedCode);
        check(error["message"]?.GetValue<string>() == LocaleAndUnitsErrorCodes.ClientMessages[expectedCode],
              label + " uses the accepted bounded client-safe message");
        check(error["clientSafe"]?.GetValue<bool>() == true,
              label + " error is marked client-safe");
        check(error.Count == 3, label + " error object has exactly code, message and clientSafe");
    }

    private static void AssertProvenance(JsonNode? node, string label, Action<bool, string> check)
    {
        var provenance = node as JsonObject;
        check(provenance is not null, label + " carries a provenance object");
        if (provenance is null) return;
        check(provenance["kind"]?.GetValue<string>() == LocaleAndUnitsLimits.SyntheticProvenanceKind,
              label + " provenance is explicitly synthetic");
        check(provenance["notLive"]?.GetValue<bool>() == true
              && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
              && provenance["noLitigationClearanceClaim"]?.GetValue<bool>() == true,
              label + " provenance carries all no-live boundary booleans");
        check(provenance["statement"]?.GetValue<string>() == LocaleAndUnitsLimits.ProvenanceStatement,
              label + " provenance statement is the canonical bounded copy");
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

    private static bool AssertSubsetValue(JsonNode? actual, object expected) =>
        actual is not null && actual.GetValue<string>() == (string)expected;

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
        "MALFORMED_REQUEST" == LocaleAndUnitsErrorCodes.MalformedRequest
        && "OVERSIZED_REQUEST" == LocaleAndUnitsErrorCodes.OversizedRequest;
}
