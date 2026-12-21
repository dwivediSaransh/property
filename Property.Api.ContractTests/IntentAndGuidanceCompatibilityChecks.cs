using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Domain;

// MHP-NET-035: web/mobile JSON compatibility checks for the accepted NET-031
// buyer-intent and locality-guidance contract. Every expectation is loaded from
// INTENT_AND_GUIDANCE_PREVIEW_CONTRACT.json and exercised against the real
// numeric-loopback HTTP endpoints for /property/preview/localities and
// /property/preview/intent/evaluate. This is a distinct compatibility pass over
// the NET-033/034 endpoint suites: it compares whole wire shapes, null
// preservation and field sets against the accepted contract examples and adds
// forged-header, private-field and unchanged-route boundary proofs. No client,
// shared package, identity, persistence, provider, live source or human gate is
// modified or waived.
public static class IntentAndGuidanceCompatibilityChecks
{
    private const string LocalitiesRoute = "/property/preview/localities";
    private const string DetailRoute = "/property/preview/localities/";
    private const string IntentRoute = "/property/preview/intent/evaluate";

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

        var contract = await LoadContractAsync(cancellationToken);
        Check(contract["story"]?.GetValue<string>() == "MHP-NET-031",
              "accepted NET031 intent/guidance contract loaded for compatibility checks");
        var consumers = contract["boundary"]!["downstreamConsumers"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        Check(consumers.Any(value => value.StartsWith("MHP-NET-035", StringComparison.Ordinal)),
              "NET031 contract registers MHP-NET-035 as a downstream compatibility consumer");

        var examples = contract["examples"]!.AsArray().Select(node => node!.AsObject())
            .ToDictionary(entry => entry["id"]!.GetValue<string>());
        var constraints = contract["constraints"]!.AsObject();
        var units = contract["units"]!.AsObject();
        var locale = constraints["locale"]!.AsObject();
        var cohort = constraints["cohortPrivacy"]!.AsObject();
        var payloadRules = constraints["payload"]!.AsObject();
        var redaction = contract["redaction"]!.AsObject();
        var defaultLocale = locale["default"]!.GetValue<string>();
        var marathiStatus = locale["marathiCatalogStatus"]!.GetValue<string>();
        var redacted = redaction["marker"]!.GetValue<string>();
        var currency = units["currency"]!.GetValue<string>();
        var sampleNUnit = units["sampleNUnit"]!.GetValue<string>();
        var medianUnit = units["medianUnit"]!.GetValue<string>();
        var suppressedState = cohort["suppressedState"]!.GetValue<string>();
        var unavailableState = cohort["unavailableState"]!.GetValue<string>();
        var minSampleN = cohort["minSampleN"]!.GetValue<int>();
        var maxBytes = payloadRules["maxBytes"]!.GetValue<int>();
        var provenanceKind = contract["provenance"]!["kind"]!.GetValue<string>();
        var unknownCode = constraints["identifier"]!["unknownLocalityIdOutcome"]!.GetValue<string>();
        var hostileCode = constraints["identifier"]!["hostileLocalityIdOutcome"]!.GetValue<string>();
        var forbidden = redaction["forbiddenRequestFields"]!.AsObject()
            .SelectMany(pair => pair.Value!.AsArray().Select(node => node!.GetValue<string>()))
            .ToHashSet(StringComparer.Ordinal);

        // Response-side privacy is narrower: the accepted contract deliberately
        // publishes boundary.contactConsentCollected=false even though the same
        // name is forbidden on the request. Derive response-private names from
        // every accepted response example so the key walk cannot false-positive.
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
        var responsePrivate = forbidden.Where(key => !responseKeys.Contains(key))
            .ToHashSet(StringComparer.Ordinal);

        JsonObject Example(string id) => examples[id];
        static JsonObject Payload(JsonObject example) => example["payload"]!.AsObject();
        static string? Str(JsonObject obj, string key) =>
            obj[key] is JsonValue value && value.GetValueKind() == JsonValueKind.String
                ? value.GetValue<string>() : null;

        // Recursive JSON schema compatibility: identical key sets and value kinds
        // at every object (so an extra private field is a failure), null preserved,
        // numeric/bool scalars equal. Free-text presentation strings (guidance
        // reasons, client-safe messages) must be strings; their critical wording
        // is asserted separately from the accepted examples below.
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
                // Arrays are schema templates, not fixed payloads: an accepted
                // example may show one evidence-limitation string while the host
                // emits two, so compare each real element against any accepted
                // element. Explicit item-count and value assertions stand apart.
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

        async Task<(HttpStatusCode Status, JsonObject Json, string Body)> GetAsync(
            string path, Action<HttpRequestMessage>? decorate = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            decorate?.Invoke(request);
            using var response = await client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var json = JsonNode.Parse(body)?.AsObject()
                       ?? throw new InvalidOperationException("non-JSON response: " + path);
            return (response.StatusCode, json, body);
        }

        async Task<(HttpStatusCode Status, JsonObject? Json, string Body)> PostAsync(
            string json, Action<HttpRequestMessage>? decorate = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, IntentRoute)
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

        // ---- GET /property/preview/localities: exact accepted wire shape. ----
        var listExample = Payload(Example("localities-resp"));
        var list = await GetAsync(LocalitiesRoute);
        Check(list.Status == HttpStatusCode.OK, "default localities list succeeds over real loopback HTTP");
        Check(Compatible(list.Json, listExample),
              "localities list JSON schema is compatible with the accepted localities-resp example (field for field)");
        Check(SameKeys(list.Json, listExample),
              "localities list exposes exactly the accepted field set (no extra private field)");
        var listProv = list.Json["provenance"]!.AsObject();
        Check(Str(listProv, "kind") == provenanceKind
              && listProv["notLive"]?.GetValue<bool>() == true
              && listProv["noSourceRightsClaim"]?.GetValue<bool>() == true
              && listProv["noPersistence"]?.GetValue<bool>() == true
              && listProv["noContactCollection"]?.GetValue<bool>() == true,
              "localities list carries the accepted synthetic provenance boundary");
        Check(Str(list.Json, "currency") == currency
              && Str(list.Json["units"]!.AsObject(), "money") == "INTEGER_RUPEES"
              && Str(list.Json["units"]!.AsObject(), "sampleN") == sampleNUnit
              && Str(list.Json, "vocabulary") == "web",
              "localities list declares the accepted INR units and web vocabulary");
        var listLocale = list.Json["localeResolution"]!.AsObject();
        var defaultReqExpect = Example("localities-req-default")["expect"]!.AsObject();
        Check(Str(listLocale, "resolved") == Str(defaultReqExpect, "resolvedLocale")
              && listLocale["didFallback"]?.GetValue<bool>()
                 == defaultReqExpect["didFallback"]?.GetValue<bool>()
              && Str(listLocale, "catalogReviewStatus") != marathiStatus
              && IsExplicitNull(listLocale, "fallbackReason")
              && string.IsNullOrEmpty(Str(listLocale, "requested")),
              "localities list locale resolution matches the accepted default-en request example with a null fallback reason");

        var items = list.Json["items"]!.AsArray();
        var expectedItems = listExample["items"]!.AsArray();
        Check(items.Count == expectedItems.Count, "localities list item count matches the accepted example");
        for (var i = 0; i < expectedItems.Count; i++)
        {
            var item = items[i]!.AsObject();
            var expectedItem = expectedItems[i]!.AsObject();
            var id = Str(item, "id")!;
            Check(Compatible(item, expectedItem) && SameKeys(item, expectedItem),
                  "locality item " + id + " matches the accepted schema with no extra field");
            Check(Str(item, "coverage") == Str(expectedItem, "coverage"),
                  "locality item " + id + " preserves the accepted coverage value");
            var guidance = item["marketGuidance"]!.AsObject();
            var expectedGuidance = expectedItem["marketGuidance"]!.AsObject();
            Check(Str(guidance, "state") == Str(expectedGuidance, "state")
                  && guidance["sampleN"]?.GetValue<int>() == expectedGuidance["sampleN"]?.GetValue<int>()
                  && IsExplicitNull(guidance, "medianInr")
                  && Str(guidance, "unit") == medianUnit,
                  "locality item " + id + " preserves accepted state/sampleN with an explicit null median");
        }
        var pune = items.Select(node => node!.AsObject()).Single(item => Str(item, "id") == "pune");
        var puneSampleN = pune["marketGuidance"]!["sampleN"]!.GetValue<int>();
        Check(Str(pune["marketGuidance"]!.AsObject(), "state") == suppressedState
              && puneSampleN < minSampleN,
              "sampleN<10 cohort is SUPPRESSED in the real localities list");
        Check(!HasZeroNumber(list.Json) && ForbiddenKeys(list.Json).Length == 0,
              "localities list has no numeric zero and no forbidden private key");

        // ---- EN/MR locale fallback compatibility on the same real route. ----
        var mrList = await GetAsync(LocalitiesRoute + "?lang=mr");
        Check(mrList.Status == HttpStatusCode.OK
              && Str(mrList.Json["localeResolution"]!.AsObject(), "resolved") == "mr"
              && mrList.Json["localeResolution"]!["didFallback"]?.GetValue<bool>() == false
              && Str(mrList.Json["localeResolution"]!.AsObject(), "catalogReviewStatus") == marathiStatus,
              "mr locale resolves without fallback and keeps the accepted draft catalog status");
        Check(mrList.Json["items"]!.AsArray().First()!["marketGuidance"]!["sampleN"]?.GetValue<int>()
              == puneSampleN,
              "locale selection never changes the numeric cohort value");
        var hostileLang = Str(Payload(Example("intent-req-hostile-locale-fallback")), "lang")!;
        var fallbackList = await GetAsync(
            LocalitiesRoute + "?lang=" + Uri.EscapeDataString(hostileLang));
        Check(fallbackList.Status == HttpStatusCode.OK
              && Str(fallbackList.Json["localeResolution"]!.AsObject(), "resolved") == defaultLocale
              && fallbackList.Json["localeResolution"]!["didFallback"]?.GetValue<bool>() == true
              && Str(fallbackList.Json["localeResolution"]!.AsObject(), "requested") == redacted
              && (Str(fallbackList.Json["localeResolution"]!.AsObject(), "fallbackReason")?.Length ?? 0) > 0,
              "hostile lang on localities falls back to en with a redacted tag and bounded reason");
        Check(!fallbackList.Body.Contains(hostileLang, StringComparison.Ordinal),
              "hostile lang is never echoed into the localities response");
        var acceptedFallbackLocale = Payload(Example("intent-resp-locale-fallback"))["localeResolution"]!.AsObject();
        var expectedFallbackList = (JsonObject)listExample.DeepClone();
        expectedFallbackList["localeResolution"] = acceptedFallbackLocale.DeepClone();
        Check(Compatible(fallbackList.Json, expectedFallbackList),
              "hostile-lang fallback response stays schema-compatible with the accepted locale-fallback example");

        // ---- GET /property/preview/localities/{id}: suppressed + unavailable. ----
        var detailExample = Payload(Example("locality-detail-resp-suppressed"));
        var detail = await GetAsync(DetailRoute + "pune");
        Check(detail.Status == HttpStatusCode.OK
              && Compatible(detail.Json, detailExample) && SameKeys(detail.Json, detailExample),
              "pune detail JSON schema is compatible with the accepted suppressed detail example");
        var locality = detail.Json["locality"]!.AsObject();
        var expectedLocality = detailExample["locality"]!.AsObject();
        Check(Str(locality, "id") == Str(expectedLocality, "id")
              && Str(locality, "label") == Str(expectedLocality, "label")
              && Str(locality, "coverage") == Str(expectedLocality, "coverage"),
              "pune detail identity and coverage match the accepted example");
        var detailGuidance = locality["marketGuidance"]!.AsObject();
        Check(Str(detailGuidance, "state") == suppressedState
              && detailGuidance["sampleN"]?.GetValue<int>() == puneSampleN
              && IsExplicitNull(detailGuidance, "medianInr")
              && Str(detailGuidance, "unit") == medianUnit,
              "sampleN<10 detail is SUPPRESSED with an explicitly null median");
        foreach (var moneyState in new[]
                 { "askingPriceState", "registeredConsiderationState", "asrGuidanceState" })
            Check(Str(locality, moneyState) == unavailableState,
                  "pune detail " + moneyState + " is independently UNAVAILABLE");
        Check(locality["evidenceLimitations"]!.AsArray().Count > 0
              && !HasZeroNumber(detail.Json) && ForbiddenKeys(detail.Json).Length == 0,
              "pune detail states bounded limitations with no zero and no private field");

        var absentExample = Payload(Example("locality-detail-resp-unavailable"));
        var absent = await GetAsync(DetailRoute + "pcmc");
        Check(absent.Status == HttpStatusCode.OK && Compatible(absent.Json, absentExample),
              "pcmc detail JSON schema is compatible with the accepted unavailable detail example");
        var absentGuidance = absent.Json["locality"]!["marketGuidance"]!.AsObject();
        Check(Str(absentGuidance, "state") == unavailableState
              && IsExplicitNull(absentGuidance, "sampleN")
              && IsExplicitNull(absentGuidance, "medianInr")
              && !HasZeroNumber(absent.Json),
              "absent cohort is UNAVAILABLE with null sampleN/median, never zero");
        var unknownId = Str(Payload(Example("locality-detail-req-unknown")), "id")!;
        var unknown = await GetAsync(DetailRoute + unknownId);
        Check(unknown.Status == HttpStatusCode.NotFound
              && Str(unknown.Json["error"]!.AsObject(), "code") == unknownCode
              && unknown.Json["error"]!["clientSafe"]?.GetValue<bool>() == true
              && !unknown.Body.Contains("Pune", StringComparison.Ordinal),
              "unknown well-formed locality id yields the accepted client-safe 404 without fixture fallback");
        var hostileId = Str(Payload(Example("locality-detail-req-hostile")), "id")!;
        var hostile = await GetAsync(DetailRoute + "%3Cscript%3E");
        Check(hostile.Status == HttpStatusCode.BadRequest
              && Str(hostile.Json["error"]!.AsObject(), "code") == hostileCode
              && !hostile.Body.Contains(hostileId, StringComparison.Ordinal),
              "hostile locality id yields the accepted client-safe 400 without echoing the raw value");

        // ---- POST /property/preview/intent/evaluate: exact accepted wire shape. ----
        var validReq = Payload(Example("intent-req-valid-buy"));
        var validRespExample = Payload(Example("intent-resp-valid"));
        var valid = await PostAsync(validReq.ToJsonString());
        Check(valid.Status == HttpStatusCode.OK
              && Compatible(valid.Json!, validRespExample) && SameKeys(valid.Json, validRespExample),
              "valid intent response JSON schema is compatible with the accepted intent-resp-valid example");
        var validEval = valid.Json!["evaluation"]!.AsObject();
        var expectedEval = validRespExample["evaluation"]!.AsObject();
        Check(validEval["budgetRange"]!["min"]?.GetValue<long>()
                  == validReq["budgetMin"]!.GetValue<long>()
              && validEval["budgetRange"]!["max"]?.GetValue<long>()
                  == validReq["budgetMax"]!.GetValue<long>()
              && Str(validEval, "budgetState") == Str(expectedEval, "budgetState")
              && Str(validEval, "budgetUnit") == units["budgetUnit"]!.GetValue<string>(),
              "valid budget range preserves the stated INR bounds with the accepted state and unit");
        Check(Str(validEval, "matchingState") == unavailableState
              && IsExplicitNull(validEval, "availableListingsCount")
              && Str(validEval, "localityCoverage") == Str(expectedEval, "localityCoverage"),
              "live matching is UNAVAILABLE with an explicit null count, never zero");
        var validGuidance = validEval["priceGuidance"]!.AsObject();
        Check(Str(validGuidance, "state") == suppressedState
              && validGuidance["sampleN"]?.GetValue<int>() == puneSampleN
              && IsExplicitNull(validGuidance, "medianInr")
              && Str(validGuidance, "unit") == medianUnit,
              "intent price guidance suppresses the sampleN<10 median with an explicit null");
        foreach (var stateField in new[]
                 { "askingPriceState", "registeredConsiderationState", "asrGuidanceState", "affordabilityState" })
            Check(Str(validEval, stateField) == unavailableState,
                  "intent " + stateField + " is independently UNAVAILABLE");
        var boundary = valid.Json!["boundary"]!.AsObject();
        var expectedBoundary = validRespExample["boundary"]!.AsObject();
        Check(Str(boundary, "mode") == Str(expectedBoundary, "mode")
              && Str(boundary, "persistenceState") == Str(expectedBoundary, "persistenceState"),
              "intent boundary declares the accepted synthetic-guest-local in-memory-only mode");
        foreach (var flag in new[]
                 {
                     "savedSearchPersisted", "contactConsentCollected", "contactRequired",
                     "documentRequired", "storageWritesAllowed", "paidEnabled",
                 })
            Check(boundary[flag]?.GetValue<bool>() == false
                  && expectedBoundary[flag]?.GetValue<bool>() == false,
                  "intent boundary flag " + flag + " stays false per the accepted example");
        Check(!HasZeroNumber(valid.Json!) && ForbiddenKeys(valid.Json).Length == 0,
              "valid intent body has no numeric zero and no forbidden private key");

        var missingReq = Payload(Example("intent-req-valid-rent-missing-budget"));
        var missingExpectation = Payload(Example("intent-resp-missing-budget"));
        var missing = await PostAsync(missingReq.ToJsonString());
        Check(missing.Status == HttpStatusCode.OK
              && Compatible(missing.Json!, missingExpectation),
              "missing-budget response JSON schema is compatible with the accepted missing-budget example");
        var missingEval = missing.Json!["evaluation"]!.AsObject();
        Check(IsExplicitNull(missingEval["budgetRange"]!.AsObject(), "min")
              && IsExplicitNull(missingEval["budgetRange"]!.AsObject(), "max")
              && Str(missingEval, "budgetState")
                 == Str(missingExpectation["evaluation"]!.AsObject(), "budgetState")
              && Str(missingEval, "affordabilityState") == unavailableState
              && !HasZeroNumber(missing.Json),
              "missing budget stays a valid null range with no affordability inference and no zero");

        var hostileIntent = await PostAsync(hostileLangReqJson().ToJsonString());
        Check(hostileIntent.Status == HttpStatusCode.OK
              && Compatible(hostileIntent.Json!, Payload(Example("intent-resp-locale-fallback"))),
              "hostile-lang intent response JSON schema is compatible with the accepted fallback example");
        var fallbackLocale = hostileIntent.Json!["localeResolution"]!.AsObject();
        var expectedFallbackLocale = Payload(Example("intent-resp-locale-fallback"))["localeResolution"]!.AsObject();
        Check(Str(fallbackLocale, "resolved") == defaultLocale
              && fallbackLocale["didFallback"]?.GetValue<bool>() == true
              && Str(fallbackLocale, "requested") == redacted
              && Str(fallbackLocale, "fallbackReason") == Str(expectedFallbackLocale, "fallbackReason")
              && !hostileIntent.Body.Contains(hostileLang, StringComparison.Ordinal),
              "hostile lang falls back to en with the accepted reason and no raw tag echo");
        var mrIntentReq = validReq.DeepClone().AsObject();
        mrIntentReq["lang"] = "mr";
        var mrIntent = await PostAsync(mrIntentReq.ToJsonString());
        Check(mrIntent.Status == HttpStatusCode.OK
              && Str(mrIntent.Json!["localeResolution"]!.AsObject(), "resolved") == "mr"
              && mrIntent.Json!["localeResolution"]!["didFallback"]?.GetValue<bool>() == false
              && Str(mrIntent.Json!["localeResolution"]!.AsObject(), "catalogReviewStatus") == marathiStatus,
              "mr intent resolves without fallback and keeps the draft catalog status");

        // ---- Every accepted negative request example: bounded, schema-safe 400. ----
        var errorShape = Payload(Example("intent-resp-invalid"));
        JsonObject? lastNegativeError = null;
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
            var example = Example(id);
            var request = Payload(example);
            var expectedCode = example["expect"]!["errorCode"]!.GetValue<string>();
            var rejected = await PostAsync(request.ToJsonString());
            lastNegativeError = rejected.Json;
            Check(rejected.Status == HttpStatusCode.BadRequest
                  && Str(rejected.Json!["error"]!.AsObject(), "code") == expectedCode
                  && rejected.Json!["error"]!["clientSafe"]?.GetValue<bool>() == true,
                  id + " returns the accepted client-safe 400 code " + expectedCode);
            Check(Compatible(rejected.Json!, errorShape)
                  && Str(rejected.Json!["provenance"]!.AsObject(), "kind") == provenanceKind
                  && !rejected.Json!.ContainsKey("evaluation"),
                  id + " error envelope is schema-compatible with synthetic provenance and no evaluation");
            foreach (var pair in request)
            {
                if (IntentAndGuidanceVocabularies.RequestFields.Contains(pair.Key, StringComparer.Ordinal))
                    continue;
                if (pair.Value is JsonValue scalar && scalar.GetValueKind() == JsonValueKind.String
                    && scalar.GetValue<string>() is { Length: > 0 } text)
                    Check(!rejected.Body.Contains(text, StringComparison.Ordinal),
                          id + " does not echo the rejected " + pair.Key + " value");
            }
        }
        var malformed = await PostAsync("{ \"intentKind\": \"buy\", ");
        Check(malformed.Status == HttpStatusCode.BadRequest
              && Str(malformed.Json!["error"]!.AsObject(), "code")
                 == payloadRules["malformedJsonOutcome"]!.GetValue<string>(),
              "malformed JSON uses the accepted INVALID_JSON outcome");
        var oversized = "{\"intentKind\":\"buy\",\"localityId\":\"pune\",\"lang\":\""
                        + new string('a', maxBytes + 64) + "\"}";
        var oversizedResult = await PostAsync(oversized);
        Check(oversizedResult.Status == HttpStatusCode.BadRequest
              && Str(oversizedResult.Json!["error"]!.AsObject(), "code")
                 == payloadRules["oversizedOutcome"]!.GetValue<string>(),
              "oversized payload uses the accepted INVALID_PAYLOAD_SIZE outcome");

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
        foreach (var (path, baseline) in new[]
                 {
                     (LocalitiesRoute, (JsonNode?)list.Json),
                     (DetailRoute + "pune", (JsonNode?)detail.Json),
                 })
        {
            var forged = await GetAsync(path, Forge);
            Check(forged.Status == HttpStatusCode.OK && JsonNode.DeepEquals(forged.Json, baseline),
                  "forged principal/app headers do not alter " + path);
            if (hasPrincipalAsync is not null)
                Check(!await hasPrincipalAsync(),
                      "default access adapter still denies a principal after forged headers on " + path);
        }
        var forgedIntent = await PostAsync(validReq.ToJsonString(), Forge);
        Check(forgedIntent.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(forgedIntent.Json, valid.Json),
              "forged principal/app headers do not alter intent evaluation");
        if (hasPrincipalAsync is not null)
            Check(!await hasPrincipalAsync(), "default access adapter denies a principal after forged intent headers");
        using (var research = await client.GetAsync("/property/research", cancellationToken))
            Check(research.StatusCode == HttpStatusCode.NotFound,
                  "no raw research route is exposed under forged or default headers");

        // ---- Extra private field absence: walk every response key recursively. ----
        foreach (var (label, body) in new[]
                 {
                     ("localities list", (JsonNode?)list.Json),
                     ("locality detail", (JsonNode?)detail.Json),
                     ("intent success", (JsonNode?)valid.Json),
                     ("intent error", (JsonNode?)lastNegativeError),
                 })
            Check(ForbiddenKeys(body).Length == 0, label + " carries no forbidden private field");
        foreach (var field in responsePrivate)
        {
            var forgedBody = (JsonObject)detail.Json.DeepClone();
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
                     "/property/foundation", "/property/preview/search",
                     "/property/preview/listings/listing-1",
                 })
        {
            var prior = await GetAsync(path);
            Check(prior.Status == HttpStatusCode.OK, "previously accepted route unchanged: " + path);
        }
        using (var getIntent = await client.GetAsync(IntentRoute, cancellationToken))
            Check(getIntent.StatusCode != HttpStatusCode.OK,
                  "GET is not a successful intent evaluation on the accepted POST route");
        var repeatedList = await GetAsync(LocalitiesRoute);
        Check(JsonNode.DeepEquals(repeatedList.Json, list.Json),
              "synthetic locality fixtures remain immutable after compatibility and forged-header traffic");

        return checks;

        // Build the accepted hostile-lang request from its own contract example.
        JsonObject hostileLangReqJson()
        {
            var req = Payload(Example("intent-req-hostile-locale-fallback")).DeepClone().AsObject();
            req["lang"] = hostileLang;
            return req;
        }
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
}
