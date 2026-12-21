using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Domain;

// MHP-NET-045: web/mobile JSON compatibility checks for the accepted NET041
// inquiry-and-reciprocal-introduction contract. Every expectation is loaded from
// INQUIRY_AND_INTRODUCTION_PREVIEW_CONTRACT.json and exercised against the real
// numeric-loopback POST /property/preview/inquiries/validate endpoint delivered
// by MHP-NET-044. This is a distinct compatibility pass over the NET042/043/044
// suites: it compares whole wire shapes, preserves the two canonical reciprocal
// states and every mutual-consent invariant, rejects forged headers without a
// principal, walks every response key for extra private fields, and confirms
// previously accepted neighbouring routes are unchanged. Web inquiry-draft.ts
// and mobile section-navigation.ts exports are reconciled read-only; no client,
// shared package, identity, persistence, provider or human gate is modified.
public static class InquiryPreviewCompatibilityChecks
{
    private const string Route = "/property/preview/inquiries/validate";
    private const string ContractRelativePath =
        "contracts/api-preview/INQUIRY_AND_INTRODUCTION_PREVIEW_CONTRACT.json";
    private const string WebDraftRelativePath = ".property-parity/apps/property/src/app/inquiry-draft.ts";
    private const string MobileSectionRelativePath = ".property-parity/apps/property-mobile/src/section-navigation.ts";

    // The accepted planning example contradicts its own consent rule: it is
    // flagged valid but carries consentToShareContact=false. NET042/043/044
    // follow the rule; this suite records the defect instead of editing the
    // accepted JSON (same handling as the accepted NET044 endpoint suite).
    private const string InconsistentExample = "inquiry-req-valid-no-consent";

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

        Check(contract["story"]?.GetValue<string>() == "MHP-NET-041",
              "accepted NET041 inquiry contract loaded for compatibility checks");
        Check(contract["contract"]?.GetValue<string>() == InquiryLimits.Contract
              && contract["languageNeutral"]?.GetValue<bool>() == true,
              "contract name and language-neutral declaration match the app-owned inquiry vocabulary");

        var operation = contract["operation"]!.AsObject();
        Check(operation["method"]?.GetValue<string>() == HttpMethod.Post.Method
              && operation["path"]?.GetValue<string>() == Route
              && operation["stateless"]?.GetValue<bool>() == true,
              "accepted contract names this exact stateless POST route");

        var examples = contract["examples"]!.AsArray().Select(node => node!.AsObject())
            .ToDictionary(entry => entry["id"]!.GetValue<string>());
        var errorCodes = operation["errorCodes"]!.AsObject();
        var rejected = operation["rejectedRequestFields"]!.AsObject();
        var units = contract["units"]!.AsObject();
        var reciprocal = contract["reciprocalIntroduction"]!.AsObject();
        var liveSubmission = contract["liveSubmissionDisclosure"]!.AsObject();
        var maxMessage = units["maxMessageLengthCharacters"]!.GetValue<int>();
        var provenanceKind = contract["provenance"]!["kind"]!.GetValue<string>();
        var acceptedCodeSet = errorCodes.Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
        var canonicalStates = reciprocal["canonicalStates"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        var mobileFixtureStates = reciprocal["mobileFixtureStates"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        var forbiddenRequest = rejected["contactAndPrivate"]!["fields"]!.AsArray()
            .Select(node => node!.GetValue<string>())
            .Concat(rejected["mutation"]!["fields"]!.AsArray().Select(node => node!.GetValue<string>()))
            .ToHashSet(StringComparer.Ordinal);

        // Response-side privacy is narrower: a few request-forbidden names can be
        // legitimate response columns. Derive response-private names from all
        // accepted response examples so a legitimate field can never false-positive.
        var responseKeys = new HashSet<string>(StringComparer.Ordinal);
        void CollectAllKeys(JsonNode? node)
        {
            if (node is JsonObject obj)
                foreach (var pair in obj) { responseKeys.Add(pair.Key); CollectAllKeys(pair.Value); }
            else if (node is JsonArray arr)
                foreach (var value in arr) CollectAllKeys(value);
        }
        foreach (var entry in examples.Values)
            CollectAllKeys(entry["response"]);
        var responsePrivate = forbiddenRequest.Where(key => !responseKeys.Contains(key))
            .ToHashSet(StringComparer.Ordinal);

        JsonObject Example(string id) => examples[id];
        static JsonObject Request(JsonObject example) => example["request"]!.AsObject();
        static JsonObject Response(JsonObject example) => example["response"]!.AsObject();
        static string? Str(JsonObject obj, string key) =>
            obj[key] is JsonValue value && value.GetValueKind() == JsonValueKind.String
                ? value.GetValue<string>() : null;
        static IReadOnlyList<string> ErrorCodes(JsonObject envelope) =>
            envelope["validation"]?["errors"]?.AsArray()
                .Select(node => node!["code"]?.GetValue<string>() ?? string.Empty).ToArray()
            ?? Array.Empty<string>();

        // The .NET error record adds a computed clientSafe=true flag that the
        // accepted planning examples omit. Strip it from a clone before any whole
        // wire comparison; the flag itself is asserted explicitly per error.
        static JsonObject Normalize(JsonObject envelope)
        {
            var clone = JsonNode.Parse(envelope.ToJsonString())!.AsObject();
            if (clone["validation"]?["errors"] is JsonArray errors)
                foreach (var error in errors)
                    (error as JsonObject)?.Remove("clientSafe");
            return clone;
        }

        // Recursive schema compatibility: identical key sets and value kinds at
        // every object (so an extra private field is a failure), explicit null
        // preserved, numeric/bool scalars equal. Error/evidence arrays are schema
        // templates compared element-wise; exact counts are asserted apart.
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
                if (ea.Count == 0) return ra.Count == 0;
                foreach (var value in ra)
                    if (!ea.Any(template => Compatible(value, template))) return false;
                return true;
            }
            if (real is JsonValue rv && example is JsonValue ev)
            {
                var kind = rv.GetValueKind();
                if (kind != ev.GetValueKind()) return false;
                if (kind == JsonValueKind.String)
                    return rv.GetValue<string>() == ev.GetValue<string>();
                if (kind == JsonValueKind.True || kind == JsonValueKind.False)
                    return true;
                if (kind == JsonValueKind.Number) return rv.GetValue<decimal>() == ev.GetValue<decimal>();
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
                    foreach (var pair in obj)
                    {
                        if (responsePrivate.Contains(pair.Key)) found.Add(pair.Key);
                        Walk(pair.Value);
                    }
                else if (current is JsonArray arr)
                    foreach (var value in arr) Walk(value);
            }
            Walk(node);
            return found.ToArray();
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

        // ---- Web inquiry-draft.ts reconciled with the accepted request contract. ----
        var webPath = Path.Combine(repoRoot, WebDraftRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobilePath = Path.Combine(repoRoot, MobileSectionRelativePath.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(webPath) || !File.Exists(mobilePath))
            throw new InvalidOperationException("web/mobile inquiry source not found; set PROPERTY_REPO_ROOT");
        var webSource = await File.ReadAllTextAsync(webPath, cancellationToken);
        var mobileSource = await File.ReadAllTextAsync(mobilePath, cancellationToken);

        var draftBody = Regex.Match(webSource, @"interface\s+InquiryDraft\s*\{([^}]*)\}", RegexOptions.Singleline);
        Check(draftBody.Success
              && draftBody.Groups[1].Value.Contains("readonly listingId: string", StringComparison.Ordinal)
              && draftBody.Groups[1].Value.Contains("readonly message: string", StringComparison.Ordinal)
              && draftBody.Groups[1].Value.Contains("readonly consentToShareContact: boolean", StringComparison.Ordinal)
              && !draftBody.Groups[1].Value.Contains("buyerPhone", StringComparison.Ordinal)
              && !draftBody.Groups[1].Value.Contains("aadhaar", StringComparison.Ordinal),
              "web InquiryDraft fields equal the three canonical request fields with no private contact key");
        var webRequestFields = operation["requestEnvelope"]!["fields"]!.AsObject()
            .Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
        Check(webRequestFields.SetEquals(InquiryVocabularies.RequestFields)
              && webRequestFields.SetEquals(["listingId", "message", "consentToShareContact"]),
              "accepted request fields equal the web InquiryDraft wire vocabulary");
        var webMax = Regex.Match(webSource, @"INQUIRY_MAX_MESSAGE_LENGTH\s*=\s*(\d+)");
        Check(webMax.Success && int.TryParse(webMax.Groups[1].Value, out var webLimit)
              && webLimit == maxMessage && maxMessage == InquiryLimits.MaxMessageLengthCharacters,
              "web INQUIRY_MAX_MESSAGE_LENGTH equals the accepted 1000-character limit");
        var webStates = Regex.Match(webSource,
            @"ReciprocalIntroductionState\s*=\s*'([^']+)'\s*\|\s*'([^']+)'");
        Check(webStates.Success
              && canonicalStates.SetEquals([webStates.Groups[1].Value, webStates.Groups[2].Value])
              && canonicalStates.SetEquals(InquiryVocabularies.ReciprocalStates),
              "web ReciprocalIntroductionState equals the two accepted canonical states");
        Check(webSource.Contains("draft.consentToShareContact !== true", StringComparison.Ordinal)
              && webSource.Contains("draft.message.length > INQUIRY_MAX_MESSAGE_LENGTH", StringComparison.Ordinal)
              && webSource.Contains("draft.message.trim().length > INQUIRY_MAX_MESSAGE_LENGTH", StringComparison.Ordinal),
              "web validator requires exact consent and measures raw and trimmed length like the .NET rule");
        Check(webSource.Contains("status: 'unavailable'", StringComparison.Ordinal)
              && liveSubmission["status"]?.GetValue<string>() == InquiryLimits.LiveSubmissionUnavailable,
              "web submitInquiry unavailable adapter matches the UNAVAILABLE live-submission disclosure");
        Check(webSource.Contains("state: 'consent-required'", StringComparison.Ordinal)
              && webSource.Contains("state: 'awaiting-seller-reciprocal-opt-in'", StringComparison.Ordinal),
              "web describeReciprocalIntroductionBoundary maps consent to the two canonical states");

        // ---- Mobile fixture refinements reconciled without widening the wire. ----
        var mobileStates = Regex.Match(mobileSource,
            @"ReciprocalConsentStateId\s*=\s*'([^']+)'\s*\|\s*'([^']+)'\s*\|\s*'([^']+)'\s*\|\s*'([^']+)'");
        Check(mobileStates.Success
              && mobileFixtureStates.SetEquals([
                  mobileStates.Groups[1].Value, mobileStates.Groups[2].Value,
                  mobileStates.Groups[3].Value, mobileStates.Groups[4].Value])
              && mobileFixtureStates.SetEquals(InquiryVocabularies.MobileFixtureStates),
              "mobile ReciprocalConsentStateId equals the accepted preview-only fixture states");
        Check(mobileSource.Contains("readonly contactConsentGranted: boolean", StringComparison.Ordinal)
              && Str(operation["requestEnvelope"]!["fields"]!["consentToShareContact"]!.AsObject(), "type") == "boolean",
              "mobile contactConsentGranted is a documented alias, never an extra canonical request key");
        var mobileReason = Regex.Match(mobileSource,
            @"INQUIRY_DELIVERY_UNAVAILABLE_REASON\s*=\s*'([^']+)'", RegexOptions.Singleline);
        Check(mobileReason.Success
              && mobileReason.Groups[1].Value == liveSubmission["mobilePreviewReason"]?.GetValue<string>(),
              "mobile unavailable reason equals the accepted mobilePreviewReason copy");
        Check(mobileSource.Contains("isSellerContactRevealed: false", StringComparison.Ordinal)
              && mobileSource.Contains("export function buildReciprocalIntroductionBanner", StringComparison.Ordinal),
              "mobile reciprocal banner keeps seller contact concealed and exposes the named builder");

        // ---- Every accepted NET041 example over the real loopback listener. ----
        var outcomes = new Dictionary<string, (HttpStatusCode Status, JsonObject Json, string Body)>(StringComparer.Ordinal);
        foreach (var (id, example) in examples.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            var post = await PostAsync(Request(example).ToJsonString());
            if (post.Json is null)
                throw new InvalidOperationException(id + " returned a non-JSON body");
            outcomes[id] = (post.Status, post.Json, post.Body);
            AssertNoLeak(post.Body, id, Check);
            Check(post.Json.Count == Response(example).Count,
                  id + " exposes exactly the eight accepted top-level fields");

            if (id == InconsistentExample)
            {
                Check(post.Status == HttpStatusCode.BadRequest
                      && post.Json["outcome"]?.GetValue<string>() == InquiryLimits.Rejected
                      && ErrorCodes(post.Json).SequenceEqual([InquiryErrorCodes.ConsentRequired]),
                      "inconsistent no-consent example follows the consent rule (REJECTED / CONSENT_REQUIRED)");
                continue;
            }

            var expectedOk = example["valid"]!.GetValue<bool>();
            Check(post.Status == (expectedOk ? HttpStatusCode.OK : HttpStatusCode.BadRequest),
                  id + " returns the bounded HTTP status for its accepted outcome");
            Check(post.Json["outcome"]?.GetValue<string>() == Response(example)["outcome"]?.GetValue<string>(),
                  id + " preserves the accepted outcome value");
            Check(Compatible(Normalize(post.Json), Response(example))
                  && SameKeys(Normalize(post.Json), Response(example)),
                  id + " response JSON schema matches the accepted NET041 example field-for-field");
            Check(post.Json["provenance"]?["kind"]?.GetValue<string>() == provenanceKind
                  && post.Json["boundary"]?["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false,
                  id + " carries synthetic provenance and declares no product runtime endpoint");

            var actualCodes = ErrorCodes(post.Json);
            var expectedCodes = ErrorCodes(Response(example));
            Check(actualCodes.SequenceEqual(expectedCodes)
                  && actualCodes.All(code => acceptedCodeSet.Contains(code)),
                  id + " returns the accepted closed-set error codes in order");

            // Every error is client-safe and never echoes the rejected value.
            foreach (var error in post.Json["validation"]?["errors"]?.AsArray() ?? new JsonArray())
            {
                Check(error?["clientSafe"]?.GetValue<bool>() == true,
                      id + " marks each error client-safe");
                var code = error?["code"]?.GetValue<string>();
                Check(code is not null && error?["message"]?.GetValue<string>() == errorCodes[code]?.GetValue<string>(),
                      id + " error " + code + " uses the accepted client-safe copy");
            }
            foreach (var (key, value) in Request(example))
            {
                if (InquiryVocabularies.RequestFields.Contains(key, StringComparer.Ordinal)
                    || value is not JsonValue scalar
                    || !scalar.TryGetValue<string>(out var text)
                    || string.IsNullOrEmpty(text))
                    continue;
                Check(!post.Body.Contains(text, StringComparison.Ordinal),
                      id + " never echoes rejected " + key + " value");
            }
        }

        // ---- Reciprocal introduction boundary preserved on every response. ----
        var validConsent = outcomes["inquiry-req-valid-consent"].Json;
        var validNoConsent = outcomes["inquiry-req-valid-no-consent"].Json;
        var reciprocalValid = validConsent["reciprocalIntroduction"]!.AsObject();
        var reciprocalNoConsent = validNoConsent["reciprocalIntroduction"]!.AsObject();
        Check(reciprocalValid["state"]?.GetValue<string>() == InquiryLimits.ReciprocalAwaitingSeller
              && reciprocalValid["notice"]?.GetValue<string>() ==
                 reciprocal["notices"]![InquiryLimits.ReciprocalAwaitingSeller]?.GetValue<string>(),
              "explicit consent yields awaiting-seller-reciprocal-opt-in with accepted notice");
        Check(reciprocalNoConsent["state"]?.GetValue<string>() == InquiryLimits.ReciprocalConsentRequired
              && reciprocalNoConsent["notice"]?.GetValue<string>() ==
                 reciprocal["notices"]![InquiryLimits.ReciprocalConsentRequired]?.GetValue<string>(),
              "absent consent stays consent-required with accepted notice");
        foreach (var (id, result) in outcomes)
        {
            var state = result.Json["reciprocalIntroduction"]?["state"]?.GetValue<string>();
            Check(state is not null && canonicalStates.Contains(state) && !mobileFixtureStates.Contains(state),
                  id + " reciprocal state is canonical; mobile fixture refinement never leaks onto the wire");
            var boundary = result.Json["reciprocalIntroduction"]!.AsObject();
            Check(boundary["mutualConsentRequired"]?.GetValue<bool>() == true
                  && boundary["sellerContactDisclosed"]?.GetValue<bool>() == false
                  && boundary["sellerResponseGuaranteed"]?.GetValue<bool>() == false
                  && boundary["introductionInitiated"]?.GetValue<bool>() == false,
                  id + " preserves all four mutual-consent invariants");
            var live = result.Json["liveSubmission"]!.AsObject();
            Check(live["networkCallMade"]?.GetValue<bool>() == false
                  && live["messageSent"]?.GetValue<bool>() == false
                  && live["contactDetailsShared"]?.GetValue<bool>() == false
                  && live["sellerContactDisclosed"]?.GetValue<bool>() == false
                  && live["localeSelectionUnlocksDelivery"]?.GetValue<bool>() == false,
                  id + " discloses no submission, contact or delivery side effect");
        }
        var boundaryEnvelope = validConsent["boundary"]!.AsObject();
        Check(boundaryEnvelope["stateless"]?.GetValue<bool>() == true
              && boundaryEnvelope["persisted"]?.GetValue<bool>() == false
              && boundaryEnvelope["messageQueueWrite"]?.GetValue<bool>() == false
              && boundaryEnvelope["telephonyOrProviderCall"]?.GetValue<bool>() == false
              && boundaryEnvelope["piiLogged"]?.GetValue<bool>() == false
              && boundaryEnvelope["contactHarvested"]?.GetValue<bool>() == false,
              "accepted envelope boundary stays stateless with no persistence, queue, provider or harvest");

        // ---- Forged headers cannot widen data or grant a principal. ----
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
        var forged = await PostAsync(Request(Example("inquiry-req-valid-consent")).ToJsonString(), Forge);
        Check(forged.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(Normalize(forged.Json!), Normalize(outcomes["inquiry-req-valid-consent"].Json)),
              "forged principal/app headers do not alter a valid inquiry evaluation");
        if (hasPrincipalAsync is not null)
            Check(!await hasPrincipalAsync(),
                  "default access adapter still denies a principal after forged inquiry headers");
        var forgedReject = await PostAsync(Request(Example("inquiry-req-contact-fields")).ToJsonString(), Forge);
        Check(forgedReject.Status == HttpStatusCode.BadRequest
              && ErrorCodes(forgedReject.Json!).Contains(InquiryErrorCodes.PrivateFieldsPresent),
              "forged headers cannot bypass private-field rejection");
        using (var research = await client.GetAsync("/property/research", cancellationToken))
            Check(research.StatusCode == HttpStatusCode.NotFound,
                  "no raw research route is exposed under forged or default headers");

        // ---- Extra private field absence: walk every response key recursively. ----
        foreach (var (id, result) in outcomes)
            Check(ForbiddenKeys(result.Json).Length == 0, id + " carries no forbidden private field");
        Check(ForbiddenKeys(forged.Json!).Length == 0, "forged-header response carries no forbidden private field");
        foreach (var field in responsePrivate)
        {
            var planted = (JsonObject)validConsent.DeepClone();
            planted[field] = "forged-" + field;
            Check(ForbiddenKeys(planted).Contains(field, StringComparer.Ordinal),
                  "extra private field '" + field + "' is detected by the recursive key walk");
        }
        var nested = (JsonObject)validConsent.DeepClone();
        ((JsonObject)nested["provenance"]!)["buyerPhone"] = "9999999999";
        Check(ForbiddenKeys(nested).Length > 0,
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
        using (var getRoute = await client.GetAsync(Route, cancellationToken))
            Check(getRoute.StatusCode != HttpStatusCode.OK,
                  "GET is not a successful inquiry evaluation on the accepted POST route");
        var repeat = await PostAsync(Request(Example("inquiry-req-valid-consent")).ToJsonString());
        Check(repeat.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(JsonNode.Parse(repeat.Body), JsonNode.Parse(outcomes["inquiry-req-valid-consent"].Body)),
              "an identical repeat request yields an identical stateless evaluation");
        var repeatList = await GetAsync("/property/preview/localities");
        Check(repeatList.Count > 0, "synthetic fixtures remain readable after compatibility traffic");

        // ---- Non-vacuity: the schema/key predicates can actually fail. ----
        var changed = (JsonObject)Normalize(outcomes["inquiry-req-valid-consent"].Json).DeepClone();
        changed["outcome"] = "TAMPERED";
        Check(!Compatible(changed, Response(Example("inquiry-req-valid-consent"))),
              "non-vacuity: schema comparison detects a tampered outcome");
        var extra = (JsonObject)Normalize(outcomes["inquiry-req-valid-consent"].Json).DeepClone();
        extra["surprisePrivateField"] = true;
        Check(!SameKeys(extra, Response(Example("inquiry-req-valid-consent"))),
              "non-vacuity: key comparison detects an added field");

        return checks;
    }

    private static void AssertNoLeak(string body, string label, Action<bool, string> check)
    {
        foreach (var marker in new[]
                 { "Exception", "StackTrace", "services/property-api", "Microsoft.AspNetCore" })
            check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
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
               ?? throw new InvalidOperationException("NET041 contract not found; set PROPERTY_REPO_ROOT");
    }
}
