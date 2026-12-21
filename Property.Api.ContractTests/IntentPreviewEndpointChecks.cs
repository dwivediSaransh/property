using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-034: focused checks for POST /property/preview/intent/evaluate against
// the SAME numeric loopback host used by the accepted contract suite. Every
// expected code/state is read from the accepted NET-031 contract; no live source,
// provider, identity, persistence or client is involved.
public static class IntentPreviewEndpointChecks
{
    private const string Route = "/property/preview/intent/evaluate";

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
        Check(contract["story"]?.GetValue<string>() == "MHP-NET-031",
              "accepted NET031 intent contract loaded for HTTP checks");
        var cohort = contract["constraints"]!["cohortPrivacy"]!;
        var localeRules = contract["constraints"]!["locale"]!;
        var payloadRules = contract["constraints"]!["payload"]!;
        var units = contract["units"]!;
        var suppressedState = cohort["suppressedState"]!.GetValue<string>();
        var unavailableState = cohort["unavailableState"]!.GetValue<string>();
        var defaultLocale = localeRules["default"]!.GetValue<string>();
        var marathiStatus = localeRules["marathiCatalogStatus"]!.GetValue<string>();
        var redacted = contract["redaction"]!["marker"]!.GetValue<string>();
        var maxBytes = payloadRules["maxBytes"]!.GetValue<int>();
        var currency = units["currency"]!.GetValue<string>();
        var medianUnit = units["medianUnit"]!.GetValue<string>();
        var sampleNUnit = units["sampleNUnit"]!.GetValue<string>();

        var validReq = Example(contract, "intent-req-valid-buy")["payload"]!.AsObject();
        var missingBudgetReq = Example(contract, "intent-req-valid-rent-missing-budget")["payload"]!.AsObject();
        var hostileLangReq = Example(contract, "intent-req-hostile-locale-fallback")["payload"]!.AsObject();
        var validResp = Example(contract, "intent-resp-valid")["payload"]!.AsObject();
        var expectedValid = validResp["evaluation"]!.AsObject();
        var expectedBoundary = validResp["boundary"]!.AsObject();

        // ---- Actual host DI wiring: app-owned service, no source adapter. ----
        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IntentPreviewService>();
            Check(service is not null, "host DI resolves the scoped stateless intent preview service");
            var reader = scope.ServiceProvider.GetRequiredService<ILocalityGuidanceRead>();
            Check(reader is SyntheticLocalityGuidanceRead,
                  "intent service shares the app-owned immutable synthetic locality reader");
        }

        // ---- Valid bounded buy intent: full accepted wire shape. ----
        JsonObject ok;
        {
            var post = await PostAsync(client, validReq.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.OK, "valid buy intent succeeds over numeric loopback");
            ok = post.Json!;
            AssertNoLeak(post.Body, "valid buy", Check);
        }
        Check(!ok.ContainsKey("error"), "successful evaluation carries no error envelope");
        var provenance = ok["provenance"]!.AsObject();
        Check(provenance["kind"]?.GetValue<string>() == "SYNTHETIC_LOCAL_PREVIEW",
              "provenance kind is explicitly synthetic");
        Check(provenance["notLive"]?.GetValue<bool>() == true
              && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
              && provenance["noPersistence"]?.GetValue<bool>() == true
              && provenance["noContactCollection"]?.GetValue<bool>() == true,
              "provenance denies live source, rights, persistence and contact collection");
        Check(provenance["sourceFixtureIds"]?.AsArray().Single()!.GetValue<string>()
              == validReq["localityId"]!.GetValue<string>(),
              "provenance fixture id is scoped to the requested approved locality");
        Check(ok["currency"]?.GetValue<string>() == currency, "response currency is the contract INR value");
        Check(ok["units"]?["money"]?.GetValue<string>() == "INTEGER_RUPEES"
              && ok["units"]?["sampleN"]?.GetValue<string>() == sampleNUnit,
              "response declares explicit integer-rupee and sampleN units");

        var locale = ok["localeResolution"]!.AsObject();
        Check(locale["requested"]?.GetValue<string>() == validReq["lang"]!.GetValue<string>()
              && locale["resolved"]?.GetValue<string>() == defaultLocale
              && locale["didFallback"]?.GetValue<bool>() == false
              && locale["catalogReviewStatus"]?.GetValue<string>()
                 == validResp["localeResolution"]!["catalogReviewStatus"]!.GetValue<string>(),
              "en locale resolution matches the accepted response example");
        Check(IsExplicitNull(locale, "fallbackReason"),
              "unfallbacked locale emits an explicit null fallback reason");

        var evaluation = ok["evaluation"]!.AsObject();
        Check(evaluation["intentKind"]?.GetValue<string>() == validReq["intentKind"]!.GetValue<string>(),
              "evaluation echoes only the validated intent kind");
        Check(evaluation["budgetState"]?.GetValue<string>() == expectedValid["budgetState"]!.GetValue<string>(),
              "budget state is the accepted valid vocabulary value");
        var budgetRange = evaluation["budgetRange"]!.AsObject();
        Check(budgetRange["min"]?.GetValue<long>() == validReq["budgetMin"]!.GetValue<long>()
              && budgetRange["max"]?.GetValue<long>() == validReq["budgetMax"]!.GetValue<long>(),
              "budget range preserves the guest-stated INR bounds without inference");
        Check(evaluation["budgetUnit"]?.GetValue<string>() == units["budgetUnit"]!.GetValue<string>(),
              "budget unit is explicitly INR_RUPEES");
        Check(evaluation["matchingState"]?.GetValue<string>() == unavailableState
              && IsExplicitNull(evaluation, "availableListingsCount"),
              "live matching is UNAVAILABLE with a null listing count, never zero");
        Check(evaluation["localityCoverage"]?.GetValue<string>()
              == expectedValid["localityCoverage"]!.GetValue<string>(),
              "locality coverage is the accepted unavailable reference");
        var guidance = evaluation["priceGuidance"]!.AsObject();
        var expectedGuidance = expectedValid["priceGuidance"]!.AsObject();
        Check(guidance["state"]?.GetValue<string>() == expectedGuidance["state"]!.GetValue<string>()
              && guidance["sampleN"]?.GetValue<int>() == expectedGuidance["sampleN"]!.GetValue<int>()
              && guidance["sampleN"]!.GetValue<int>() < cohort["minSampleN"]!.GetValue<int>(),
              "below-threshold cohort is SUPPRESSED with the accepted sample size");
        Check(IsExplicitNull(guidance, "medianInr") && guidance["unit"]?.GetValue<string>() == medianUnit,
              "price guidance median is explicitly null with the declared unit");
        Check(guidance["reason"]?.GetValue<string>() is { Length: > 0 },
              "price guidance carries a bounded client-safe reason");
        foreach (var stateField in new[]
                 { "askingPriceState", "registeredConsiderationState", "asrGuidanceState", "affordabilityState" })
        {
            Check(evaluation[stateField]?.GetValue<string>() == unavailableState,
                  stateField + " is independently UNAVAILABLE");
        }

        var boundary = ok["boundary"]!.AsObject();
        Check(boundary["mode"]?.GetValue<string>() == expectedBoundary["mode"]!.GetValue<string>()
              && boundary["persistenceState"]?.GetValue<string>()
                 == expectedBoundary["persistenceState"]!.GetValue<string>(),
              "boundary declares synthetic-guest-local in-memory-only handling");
        foreach (var flag in new[]
                 {
                     "savedSearchPersisted", "contactConsentCollected", "contactRequired",
                     "documentRequired", "storageWritesAllowed", "paidEnabled",
                 })
        {
            Check(boundary[flag]?.GetValue<bool>() == expectedBoundary[flag]!.GetValue<bool>(),
                  "boundary " + flag + " stays false per the accepted example");
        }
        Check(!HasZeroNumber(ok), "valid success body contains no numeric zero money or cohort value");
        Check((guidance as JsonNode) is not null && !guidance.ContainsKey("median"),
              "no undisclosed alternate median field is emitted");

        // ---- Missing budget stays missing; no affordability inference. ----
        JsonObject absent;
        {
            var post = await PostAsync(client, missingBudgetReq.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.OK, "omitted budget intent succeeds");
            absent = post.Json!;
        }
        var absentEval = absent["evaluation"]!.AsObject();
        Check(absentEval["budgetState"]?.GetValue<string>()
              == Example(contract, "intent-resp-missing-budget")["payload"]!["evaluation"]!["budgetState"]!.GetValue<string>(),
              "missing budget state is preserved, never coerced to zero");
        Check(IsExplicitNull(absentEval["budgetRange"]!.AsObject(), "min")
              && IsExplicitNull(absentEval["budgetRange"]!.AsObject(), "max"),
              "missing budget range is {min:null,max:null}");
        Check(absentEval["priceGuidance"]!["state"]?.GetValue<string>() == unavailableState
              && IsExplicitNull(absentEval["priceGuidance"]!.AsObject(), "sampleN"),
              "absent cohort for pcmc is UNAVAILABLE with a null sampleN");
        Check(absentEval["affordabilityState"]?.GetValue<string>() == unavailableState,
              "missing budget yields no affordability result");
        Check(!HasZeroNumber(absent), "missing-budget body contains no numeric zero");

        // ---- Hostile lang degrades safely; Marathi keeps its draft status. ----
        var hostileLang = hostileLangReq["lang"]!.GetValue<string>();
        JsonObject fallback;
        {
            var post = await PostAsync(client, hostileLangReq.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.OK, "hostile lang does not fail evaluation");
            fallback = post.Json!;
            Check(!post.Body.Contains(hostileLang, StringComparison.Ordinal),
                  "hostile lang value is not echoed into the response");
        }
        var fallbackLocale = fallback["localeResolution"]!.AsObject();
        Check(fallbackLocale["resolved"]?.GetValue<string>() == defaultLocale
              && fallbackLocale["didFallback"]?.GetValue<bool>() == true,
              "hostile lang falls back to en with an explicit fallback flag");
        Check(fallbackLocale["requested"]?.GetValue<string>() == redacted
              && fallbackLocale["fallbackReason"]?.GetValue<string>() is { Length: > 0 },
              "hostile requested tag is redacted and a bounded reason is returned");
        Check(fallback["evaluation"]!["priceGuidance"]!["sampleN"]?.GetValue<int>()
              == expectedGuidance["sampleN"]!.GetValue<int>(),
              "locale fallback never changes numeric cohort values");

        var mrReq = validReq.DeepClone().AsObject();
        mrReq["lang"] = "mr";
        {
            var post = await PostAsync(client, mrReq.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.OK, "mr intent request succeeds");
            var mr = post.Json!;
            Check(mr["localeResolution"]!["resolved"]?.GetValue<string>() == "mr"
                  && mr["localeResolution"]!["didFallback"]?.GetValue<bool>() == false,
                  "mr resolves without fallback");
            Check(mr["localeResolution"]!["catalogReviewStatus"]?.GetValue<string>() == marathiStatus,
                  "mr retains the draft-pending catalog review status");
        }

        // ---- Every contract negative request example yields a bounded 400. ----
        var negativeIds = new[]
        {
            "intent-req-zero-budget", "intent-req-zero-max-budget", "intent-req-reversed-budget",
            "intent-req-negative-budget", "intent-req-overflow-budget", "intent-req-non-finite-budget",
            "intent-req-unknown-locality", "intent-req-unknown-intent-kind",
            "intent-req-contact-fields-rejected", "intent-req-consent-field-rejected",
            "intent-req-document-fields-rejected", "intent-req-extra-field-rejected",
        };
        foreach (var id in negativeIds)
        {
            var example = Example(contract, id);
            var payload = example["payload"]!.AsObject();
            var expectedCode = example["expect"]!["errorCode"]!.GetValue<string>();
            var post = await PostAsync(client, payload.ToJsonString(), cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest, id + " returns a bounded 400");
            Check(post.Json is not null && post.Json["error"]?["code"]?.GetValue<string>() == expectedCode,
                  id + " uses the accepted contract error code " + expectedCode);
            Check(post.Json?["error"]?["clientSafe"]?.GetValue<bool>() == true,
                  id + " error is marked client-safe");
            Check(post.Json?["provenance"]?["kind"]?.GetValue<string>() == "SYNTHETIC_LOCAL_PREVIEW"
                  && !post.Json.ContainsKey("evaluation"),
                  id + " error carries synthetic provenance and no evaluation");
            AssertNoLeak(post.Body, id, Check);
            AssertValuesAbsent(post.Body, payload, Check, id);
        }

        // ---- Parse-level rejection before any value is evaluated. ----
        var malformed = "{ \"intentKind\": \"buy\", ";
        {
            var post = await PostAsync(client, malformed, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest, "malformed JSON returns 400");
            Check(post.Json?["error"]?["code"]?.GetValue<string>()
                  == payloadRules["malformedJsonOutcome"]!.GetValue<string>(),
                  "malformed JSON uses the accepted INVALID_JSON code");
        }
        foreach (var nonObject in new[] { "[]", "null", "42", "\"text\"" })
        {
            var post = await PostAsync(client, nonObject, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json?["error"]?["code"]?.GetValue<string>()
                     == payloadRules["nonObjectOutcome"]!.GetValue<string>(),
                  "non-object JSON is rejected: " + nonObject);
        }
        var oversized = "{\"intentKind\":\"buy\",\"localityId\":\"pune\",\"lang\":\""
                        + new string('a', maxBytes + 64) + "\"}";
        {
            var post = await PostAsync(client, oversized, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest, "oversized body returns 400");
            Check(post.Json?["error"]?["code"]?.GetValue<string>()
                  == payloadRules["oversizedOutcome"]!.GetValue<string>(),
                  "oversized body uses the accepted INVALID_PAYLOAD_SIZE code");
            AssertNoLeak(post.Body, "oversized body", Check);
        }

        // ---- Recursive forbidden-key walking, including nested objects. ----
        var nestedPrivate = "{\"intentKind\":\"buy\",\"localityId\":\"pune\",\"budgetMin\":null,"
                            + "\"budgetMax\":null,\"lang\":\"en\",\"note\":{\"ownerPhone\":\"9999999999\"}}";
        {
            var post = await PostAsync(client, nestedPrivate, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json?["error"]?["code"]?.GetValue<string>()
                     == IntentAndGuidanceErrorCodes.PrivateFieldsPresent,
                  "a forbidden key nested in an otherwise allowed object is rejected before evaluation");
            Check(!post.Body.Contains("9999999999", StringComparison.Ordinal),
                  "nested forbidden value is never echoed");
        }
        var nestedInAllowed = "{\"intentKind\":\"buy\",\"localityId\":{\"ownerEmail\":\"a@b.invalid\"},"
                              + "\"budgetMin\":null,\"budgetMax\":null,\"lang\":\"en\"}";
        {
            var post = await PostAsync(client, nestedInAllowed, cancellationToken);
            Check(post.Status == HttpStatusCode.BadRequest
                  && post.Json?["error"]?["code"]?.GetValue<string>()
                     == IntentAndGuidanceErrorCodes.PrivateFieldsPresent,
                  "a forbidden key nested inside an allowed field is rejected");
        }

        // ---- Method safety and unchanged neighbouring routes. ----
        foreach (var method in new[] { HttpMethod.Get, HttpMethod.Put, HttpMethod.Delete, HttpMethod.Patch })
        {
            using var request = new HttpRequestMessage(method, Route);
            using var response = await client.SendAsync(request, cancellationToken);
            Check(response.StatusCode != HttpStatusCode.OK,
                  method.Method + " " + Route + " is not a successful intent evaluation");
        }
        foreach (var path in new[]
                 { "/property/foundation", "/property/preview/search", "/property/preview/localities",
                   "/property/preview/listings/listing-1" })
        {
            using var response = await client.GetAsync(path, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK, "previously accepted route unchanged: " + path);
        }

        // ---- Service-level proof the cohort reference comes from the port. ----
        var u = unavailableState;
        var stub = new IntentPreviewService(new IntentStubLocalityRead(
            new LocalityGuidanceRow("pune", "Pune", cohort["minSampleN"]!.GetValue<int>() + 2, u, u, u)));
        using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(validReq.ToJsonString())))
        {
            var stubResult = await stub.EvaluateAsync(stream, cancellationToken);
            Check(stubResult.Error is null && stubResult.Response is not null,
                  "service evaluates a stubbed cohort through the app-owned port");
            var stubGuidance = stubResult.Response!.Evaluation.PriceGuidance;
            Check(stubGuidance.State == unavailableState
                  && stubGuidance.SampleN == cohort["minSampleN"]!.GetValue<int>() + 2
                  && stubGuidance.MedianInr is null,
                  "at-threshold cohort is UNAVAILABLE with a null median, sourced from the port");
            Check((stubGuidance with { MedianInr = 1 }).MedianInr is not null,
                  "non-vacuity: a leaked median is distinguishable from the emitted null");
        }
        using (var cancelled = new CancellationTokenSource())
        {
            cancelled.Cancel();
            try
            {
                await stub.EvaluateAsync(new MemoryStream(Encoding.UTF8.GetBytes(validReq.ToJsonString())),
                    cancelled.Token);
                throw new InvalidOperationException("intent service ignored a pre-cancelled token");
            }
            catch (OperationCanceledException)
            {
                Check(true, "intent service honors a pre-cancelled token");
            }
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "INTENT_AND_GUIDANCE_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET031 contract not found; set PROPERTY_REPO_ROOT");
        var path = Path.Combine(repoRoot, "contracts", "api-preview",
            "INTENT_AND_GUIDANCE_PREVIEW_CONTRACT.json");
        return JsonNode.Parse(await File.ReadAllTextAsync(path, cancellationToken))!;
    }

    private static JsonObject Example(JsonNode contract, string id) =>
        contract["examples"]!.AsArray().Select(entry => entry!.AsObject())
            .Single(example => example["id"]?.GetValue<string>() == id);

    private static bool IsExplicitNull(JsonObject obj, string key) =>
        obj.ContainsKey(key) && obj[key] is null;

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
            if (IntentAndGuidanceVocabularies.RequestFields.Contains(pair.Key, StringComparer.Ordinal)) continue;
            // Only string values are meaningful echo checks: a boolean true would
            // false-positive against the legitimate clientSafe:true error flag.
            if (pair.Value is JsonValue scalar && scalar.TryGetValue<string>(out var text)
                && !string.IsNullOrEmpty(text))
                check(!body.Contains(text, StringComparison.Ordinal), label + " does not echo " + pair.Key);
        }
    }
}

// Test-only reader for cohort-boundary proofs; no production registration.
internal sealed class IntentStubLocalityRead : ILocalityGuidanceRead
{
    private readonly LocalityGuidanceRow[] rows;

    public IntentStubLocalityRead(params LocalityGuidanceRow[] rows) => this.rows = rows;

    public ValueTask<IReadOnlyList<LocalityGuidanceRow>> ListAsync(CancellationToken cancellationToken) =>
        ValueTask.FromResult<IReadOnlyList<LocalityGuidanceRow>>(rows);

    public ValueTask<LocalityGuidanceRow?> GetAsync(string id, CancellationToken cancellationToken) =>
        ValueTask.FromResult(rows.FirstOrDefault(row =>
            string.Equals(row.Id, id, StringComparison.Ordinal)));
}
