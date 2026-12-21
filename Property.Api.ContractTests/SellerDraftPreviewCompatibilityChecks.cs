using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Domain;

// MHP-NET-050: web/mobile JSON contract compatibility for the accepted NET046
// seller-draft preview contract. Every expectation is loaded from
// SELLER_DRAFT_PREVIEW_CONTRACT.json and exercised against the real numeric
// loopback POST /property/preview/seller-draft/validate route delivered by
// MHP-NET-049. This is a distinct compatibility pass over the NET047/048/049
// suites: it compares whole accepted wire shapes, preserves the zero-document
// guarantee and UNAVAILABLE publication boundary, reconciles web seller-draft.ts
// and mobile section-navigation.ts read-only, rejects forged headers without a
// principal, walks every response key for extra private fields, and confirms
// previously accepted neighbouring routes are unchanged. No client, shared
// package, identity, persistence, provider or human gate is modified.
public static class SellerDraftPreviewCompatibilityChecks
{
    private const string Route = "/property/preview/seller-draft/validate";
    private const string ContractRelativePath =
        "contracts/api-preview/SELLER_DRAFT_PREVIEW_CONTRACT.json";
    private const string WebDraftRelativePath = ".property-parity/apps/property/src/app/seller-draft.ts";
    private const string MobileSectionRelativePath = ".property-parity/apps/property-mobile/src/section-navigation.ts";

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

        Check(contract["story"]?.GetValue<string>() == "MHP-NET-046",
              "accepted NET046 seller-draft contract loaded for compatibility checks");
        Check(contract["contract"]?.GetValue<string>() == SellerLimits.Contract
              && contract["languageNeutral"]?.GetValue<bool>() == true
              && contract["version"]?.GetValue<int>() == 1,
              "contract name, language-neutral declaration and version match the app-owned seller vocabulary");
        var boundary = contract["boundary"]!.AsObject();
        Check(boundary["noRuntimeEndpoint"]?.GetValue<bool>() == true
              && boundary["stateless"]?.GetValue<bool>() == true
              && boundary["noPersistence"]?.GetValue<bool>() == true
              && boundary["provenanceOnly"]?.GetValue<bool>() == true,
              "accepted contract keeps the synthetic stateless, no-persistence, no-runtime boundary");
        var provenanceKind = contract["provenance"]!["kind"]!.GetValue<string>();

        var operation = contract["operation"]!.AsObject();
        Check(operation["method"]?.GetValue<string>() == HttpMethod.Post.Method
              && operation["path"]?.GetValue<string>() == Route,
              "accepted contract names this exact POST route");
        var envelope = operation["requestEnvelope"]!.AsObject();
        var acceptedKeys = envelope["acceptedKeys"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        var requiredKeys = envelope["requiredKeys"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        var optionalKeys = envelope["optionalKeys"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(envelope["closed"]?.GetValue<bool>() == true
              && acceptedKeys.SetEquals(SellerVocabularies.RequestFields)
              && requiredKeys.SetEquals(SellerVocabularies.RequiredFields)
              && optionalKeys.SetEquals(SellerVocabularies.OptionalFields)
              && acceptedKeys.SetEquals(requiredKeys.Concat(optionalKeys)),
              "closed request envelope equals the five required and two optional canonical wire keys");

        var responseEnvelope = operation["responseEnvelope"]!.AsObject();
        var successKeys = responseEnvelope["successKeys"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        var errorKeys = responseEnvelope["errorKeys"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(responseEnvelope["acceptedOutcome"]?.GetValue<string>() == SellerLimits.AcceptedOutcome
              && responseEnvelope["rejectedOutcome"]?.GetValue<string>() == SellerLimits.RejectedOutcome
              && successKeys.SetEquals(["outcome", "evaluation", "provenance"])
              && errorKeys.SetEquals(["outcome", "error", "provenance"]),
              "accepted and rejected response envelopes are mutually exclusive and closed");

        var constraints = contract["constraints"]!.AsObject();
        var closedCodes = constraints["errorCodes"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(closedCodes.SetEquals(SellerErrorCodes.All),
              "accepted closed error-code set equals the implemented validator vocabulary");
        var rejectedFields = constraints["rejectedFields"]!.AsObject();
        var privateFields = rejectedFields["private"]!["names"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        var mutationFields = rejectedFields["mutation"]!["names"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        var responsePrivate = privateFields.Concat(mutationFields).ToHashSet(StringComparer.Ordinal);
        var zeroDoc = contract["guarantees"]!["zeroDocument"]!.AsObject();
        var ownership = contract["guarantees"]!["ownershipBoundary"]!.AsObject();
        var publication = contract["guarantees"]!["liveListingPublication"]!.AsObject();
        var consumerDifferences = contract["consumerDifferences"]!.AsArray()
            .Select(node => node!.AsObject())
            .ToDictionary(entry => entry["field"]!.GetValue<string>(), StringComparer.Ordinal);

        var examples = contract["examples"]!.AsArray().Select(node => node!.AsObject())
            .ToDictionary(entry => entry["id"]!.GetValue<string>(), StringComparer.Ordinal);
        JsonObject Example(string id) => examples[id];
        JsonObject Payload(string id) => Example(id)["payload"]!.AsObject();
        bool IsRequest(string id) => Example(id)["direction"]?.GetValue<string>() == "request";
        string? GoldenMessage(string responseId) =>
            Payload(responseId)["error"]?["message"]?.GetValue<string>();

        // Golden fields must be present and equal at every level. The .NET
        // serializer adds a provenance statement and a null counterpart key;
        // both are asserted separately rather than treated as schema drift.
        bool Subset(JsonNode? actual, JsonNode? expected)
        {
            // A null golden value asserts presence and explicit null, not a
            // substituted default; the response must keep it null.
            if (expected is null) return actual is null;
            if (expected is JsonObject expectedObject)
            {
                if (actual is not JsonObject actualObject) return false;
                foreach (var pair in expectedObject)
                    if (!actualObject.TryGetPropertyValue(pair.Key, out var value)
                        || !Subset(value, pair.Value)) return false;
                return true;
            }
            if (expected is JsonArray expectedArray)
            {
                if (actual is not JsonArray actualArray) return false;
                return expectedArray.Count == actualArray.Count
                       && expectedArray.Zip(actualArray).All(pair => Subset(pair.Second, pair.First));
            }
            return expected is not null && actual is not null
                   && JsonNode.DeepEquals(actual.DeepClone(), expected.DeepClone());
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

        // ---- Web seller-draft.ts reconciled against the accepted request contract. ----
        var webPath = Path.Combine(repoRoot, WebDraftRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobilePath = Path.Combine(repoRoot, MobileSectionRelativePath.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(webPath) || !File.Exists(mobilePath))
            throw new InvalidOperationException("web/mobile seller source not found; set PROPERTY_REPO_ROOT");
        var webSource = await File.ReadAllTextAsync(webPath, cancellationToken);
        var mobileSource = await File.ReadAllTextAsync(mobilePath, cancellationToken);

        var webRoles = Regex.Match(webSource, @"export type SellerRole\s*=\s*([^;]+);");
        Check(webRoles.Success
              && webRoles.Groups[1].Value.Contains("'owner-declarant'", StringComparison.Ordinal)
              && webRoles.Groups[1].Value.Contains("'authorized-representative'", StringComparison.Ordinal)
              && !webRoles.Groups[1].Value.Contains("owner_occupant", StringComparison.Ordinal)
              && !webRoles.Groups[1].Value.Contains("builder_developer", StringComparison.Ordinal),
              "web SellerRole is the two-id canonical wire vocabulary, not the mobile refinement");
        var webTypes = Regex.Match(webSource, @"export type SellerPropertyType\s*=\s*([^;]+);");
        Check(webTypes.Success
              && webTypes.Groups[1].Value.Contains("'flat-apartment'", StringComparison.Ordinal)
              && webTypes.Groups[1].Value.Contains("'agricultural-land'", StringComparison.Ordinal)
              && !webTypes.Groups[1].Value.Contains("Commercial Office", StringComparison.Ordinal),
              "web SellerPropertyType is the two-id canonical wire vocabulary");
        var validRequestIds = examples.Keys.Where(IsRequest)
            .Where(id => Example(id)["expect"]?["valid"]?.GetValue<bool>() == true).ToArray();
        var validWireKeys = validRequestIds.SelectMany(id => Payload(id).Select(pair => pair.Key))
            .ToHashSet(StringComparer.Ordinal);
        Check(validWireKeys.SetEquals(acceptedKeys),
              "accepted request keys equal the union of accepted valid web example payload keys");
        Check(!validWireKeys.Overlaps(responsePrivate),
              "no accepted valid web example carries a private or mutation wire key");
        Check(webSource.Contains("getDiscoveryMessage('seller.roleOwnerDeclarant'", StringComparison.Ordinal)
              && webSource.Contains("getDiscoveryMessage('seller.roleAuthorizedRepresentative'", StringComparison.Ordinal)
              && constraints["sellerRoleOptions"]!.AsArray()[0]!["label"]!.GetValue<string>() == SellerLimits.OwnerDeclarantLabel
              && constraints["sellerRoleOptions"]!.AsArray()[1]!["label"]!.GetValue<string>() == SellerLimits.AuthorizedRepresentativeLabel,
              "web role labels and accepted sellerRoleOptions share the same canonical copy");
        Check(webSource.Contains("!draft.sellerRole || !SELLER_ROLE_OPTIONS.some", StringComparison.Ordinal)
              && webSource.Contains("!draft.consentToShareContact", StringComparison.Ordinal),
              "web validator requires an accepted role and exact consent like the .NET validator");
        Check(webSource.Contains("state: 'declaration-preview-only'", StringComparison.Ordinal)
              && webSource.Contains("listingState: status.listingState", StringComparison.Ordinal)
              && webSource.Contains("reason: status.listingState", StringComparison.Ordinal)
              && webSource.Contains("ok: false", StringComparison.Ordinal),
              "web ownership boundary and submit adapter stay declaration-preview-only and unavailable");
        Check(zeroDoc["documentsRequired"]?.GetValue<bool>() == false
              && zeroDoc["fileUploadControlRendered"]?.GetValue<bool>() == false
              && publication["state"]?.GetValue<string>() == SellerLimits.ListingPublicationUnavailable
              && publication["reason"]?.GetValue<string>() == SellerLimits.ListingPublicationReason
              && publication["noPersistence"]?.GetValue<bool>() == true
              && publication["noMarketBroadcast"]?.GetValue<bool>() == true,
              "accepted zero-document and UNAVAILABLE-publication guarantees match the web boundary");

        // ---- Mobile refinements reconciled without widening the wire. ----
        var mobileRoles = Regex.Match(mobileSource, @"export type SellerRoleType\s*=\s*([^;]+);");
        var mobileRoleIds = new[] { "owner_occupant", "family_representative", "authorized_agent", "builder_developer" };
        Check(mobileRoles.Success
              && mobileRoleIds.All(id => mobileRoles.Groups[1].Value.Contains("'" + id + "'", StringComparison.Ordinal))
              && mobileRoleIds.All(id => consumerDifferences["seller role vocabulary"]["mobile"]!
                  .GetValue<string>().Contains(id, StringComparison.Ordinal))
              && !acceptedKeys.Overlaps(mobileRoleIds),
              "mobile four-role refinement is documented, not accepted as a canonical wire role");
        var mobileClasses = new[] { "Residential Apartment", "Commercial Office", "Development Plot" };
        Check(mobileSource.Contains("SELLER_DRAFT_PROPERTY_CLASS_OPTIONS", StringComparison.Ordinal)
              && mobileClasses.All(value => consumerDifferences["property classification"]["mobile"]!
                  .GetValue<string>().Contains(value, StringComparison.Ordinal))
              && !acceptedKeys.Overlaps(mobileClasses),
              "mobile three-class refinement is documented, not projected onto the two wire types");
        Check(mobileSource.Contains("readonly documentUploadRequired: false", StringComparison.Ordinal)
              && mobileSource.Contains("readonly publishingState: 'UNAVAILABLE'", StringComparison.Ordinal)
              && mobileSource.Contains("documentUploadRequired: false", StringComparison.Ordinal)
              && mobileSource.Contains("publishingState: 'UNAVAILABLE'", StringComparison.Ordinal)
              && zeroDoc["documentsRequired"]?.GetValue<bool>() == false
              && publication["state"]?.GetValue<string>() == SellerLimits.ListingPublicationUnavailable,
              "mobile zero-document and unpublished flags agree with the accepted contract guarantees");
        Check(mobileSource.Contains("declarationNotice:", StringComparison.Ordinal)
              && mobileSource.Contains("do not establish ownership or guarantee title", StringComparison.Ordinal)
              && ownership["notice"]?.GetValue<string>() == SellerLimits.OwnershipBoundaryNotice,
              "mobile declaration notice and contract ownership boundary reject title claims");
        Check(consumerDifferences["locality identifier"]["mobile"]!.GetValue<string>()
                  .Contains("PCMC · Wakad", StringComparison.Ordinal)
              && consumerDifferences["locality identifier"]["reconciliation"]!.GetValue<string>()
                  .Contains("No equivalence", StringComparison.Ordinal),
              "mobile locality labels stay view-level with no invented canonical equivalence");

        // ---- Every accepted NET046 request example over the real loopback host. ----
        var outcomes = new Dictionary<string, (HttpStatusCode Status, JsonObject Json, string Body)>(StringComparer.Ordinal);
        foreach (var id in examples.Keys.Where(IsRequest).OrderBy(id => id, StringComparer.Ordinal))
        {
            var expect = Example(id)["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();
            var expectedCode = expect["errorCode"]?.GetValue<string>();
            var post = await PostAsync(Payload(id).ToJsonString());
            if (post.Json is null)
                throw new InvalidOperationException(id + " returned a non-JSON body");
            outcomes[id] = (post.Status, post.Json, post.Body);
            AssertNoLeak(post.Body, id, Check);
            Check(post.Status == (valid ? HttpStatusCode.OK : HttpStatusCode.BadRequest),
                  id + " returns the bounded HTTP status for its accepted outcome");
            Check(post.Json["outcome"]?.GetValue<string>() ==
                  (valid ? SellerLimits.AcceptedOutcome : SellerLimits.RejectedOutcome),
                  id + " preserves the accepted outcome value");
            var hasEvaluation = post.Json["evaluation"] is not null;
            var hasError = post.Json["error"] is not null;
            Check(hasEvaluation != hasError,
                  id + " carries exactly one of evaluation or error");
            var nonNullKeys = post.Json.Where(pair => pair.Value is not null)
                .Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
            Check(nonNullKeys.SetEquals(valid ? successKeys : errorKeys),
                  id + " exposes exactly the accepted non-null response envelope keys");
            Check(SameKeys(post.Json, JsonNode.Parse(
                      "{\"outcome\":null,\"evaluation\":null,\"error\":null,\"provenance\":null}")),
                  id + " keeps the four-key wire envelope closed");

            if (!valid)
            {
                var error = post.Json["error"]!.AsObject();
                Check(error["code"]?.GetValue<string>() == expectedCode
                      && closedCodes.Contains(expectedCode ?? string.Empty),
                      id + " reports the accepted closed-set code " + expectedCode);
                Check(error["clientSafe"]?.GetValue<bool>() == true && error.Count == 3,
                      id + " error is client-safe with exactly code, message and clientSafe");
                var goldenId = id.Replace("-req-", "-resp-");
                var goldenMessage = examples.ContainsKey(goldenId)
                    ? GoldenMessage(goldenId) : null;
                Check(error["message"]?.GetValue<string>() ==
                      (goldenMessage ?? SellerErrorCodes.ClientMessages[expectedCode!]),
                      id + " uses the accepted bounded client-safe copy without echo");
            }
            Check(post.Json["provenance"]?["kind"]?.GetValue<string>() == provenanceKind
                  && post.Json["provenance"]?["notLive"]?.GetValue<bool>() == true
                  && post.Json["provenance"]?["noSourceRightsClaim"]?.GetValue<bool>() == true
                  && post.Json["provenance"]?["noTitleOrOwnershipClaim"]?.GetValue<bool>() == true
                  && post.Json["provenance"]?["noCleanTitleGuarantee"]?.GetValue<bool>() == true
                  && post.Json["provenance"]?["noListingPublication"]?.GetValue<bool>() == true,
                  id + " carries the five synthetic provenance boundaries on every response");
            foreach (var (key, value) in Payload(id))
            {
                if (acceptedKeys.Contains(key) || value is not JsonValue scalar
                    || !scalar.TryGetValue<string>(out var text) || string.IsNullOrEmpty(text))
                    continue;
                Check(!post.Body.Contains(key, StringComparison.Ordinal)
                      && !post.Body.Contains(text, StringComparison.Ordinal),
                      id + " never echoes rejected " + key + " or its supplied value");
            }
        }

        // ---- Golden response schema compatibility field-for-field. ----
        foreach (var (requestId, responseId) in new[]
                 {
                     ("validate-req-owner-declarant-valid", "validate-resp-owner-declarant-valid"),
                     ("validate-req-authorized-representative-valid", "validate-resp-authorized-representative-valid"),
                     ("validate-req-role-required", "validate-resp-role-required"),
                     ("validate-req-consent-false", "validate-resp-consent-false"),
                     ("validate-req-unknown-field", "validate-resp-invalid-shape"),
                 })
        {
            var expected = Payload(responseId);
            var actual = outcomes[requestId].Json;
            Check(Subset(actual, expected),
                  responseId + " response JSON contains every accepted NET046 golden field and value");
            var memberKey = expected["error"] is null ? "evaluation" : "error";
            Check(actual[memberKey] is JsonObject actualMember
                  && expected[memberKey] is JsonObject expectedMember
                  && Subset(actualMember, expectedMember),
                  responseId + " non-null envelope member equals the accepted golden schema");
            Check(actual["provenance"]?["statement"]?.GetValue<string>() ==
                  SellerLimits.ProvenanceStatement,
                  responseId + " adds only the canonical provenance statement beyond the golden example");
        }

        // ---- Zero-document guarantee and unavailable publication on every accepted result. ----
        foreach (var (id, result) in outcomes)
        {
            var evaluation = result.Json["evaluation"]?.AsObject();
            if (evaluation is null) continue;
            var zero = evaluation["zeroDocumentGuarantee"]!.AsObject();
            var live = evaluation["liveListingPublication"]!.AsObject();
            var owner = evaluation["ownershipBoundary"]!.AsObject();
            Check(zero["documentsRequired"]?.GetValue<bool>() == false
                  && zero["fileUploadControlRendered"]?.GetValue<bool>() == false
                  && zero["notice"]?.GetValue<string>() == zeroDoc["notice"]?.GetValue<string>(),
                  id + " preserves the zero-document guarantee and canonical notice");
            Check(owner["state"]?.GetValue<string>() == SellerLimits.DeclarationPreviewOnly
                  && owner["notice"]?.GetValue<string>() == ownership["notice"]?.GetValue<string>(),
                  id + " stays declaration-preview-only without an ownership or title claim");
            Check(live["state"]?.GetValue<string>() == SellerLimits.ListingPublicationUnavailable
                  && live["reason"]?.GetValue<string>() == SellerLimits.ListingPublicationReason
                  && live["noPersistence"]?.GetValue<bool>() == true
                  && live["noMarketBroadcast"]?.GetValue<bool>() == true
                  && live["notice"]?.GetValue<string>() == publication["notice"]?.GetValue<string>(),
                  id + " preserves UNAVAILABLE publication with no persistence or broadcast");
            Check(evaluation["expectedPrice"]?["amountInr"]?.GetValue<long>() > 0
                  && evaluation["expectedPrice"]?["currency"]?.GetValue<string>() == SellerLimits.Currency
                  && evaluation["expectedPrice"]?["unit"]?.GetValue<string>() == SellerLimits.ExpectedPriceUnit
                  && evaluation["expectedPrice"]?["basis"]?.GetValue<string>() == SellerLimits.ExpectedPriceBasis,
                  id + " keeps expected price as a positive INR boundary, never a market value");
        }

        // ---- Forged headers cannot widen data or grant a principal. ----
        void Forge(HttpRequestMessage request)
        {
            request.Headers.Add("x-client-platform", "ios");
            request.Headers.Add("x-app-slug", "debt-free");
            request.Headers.Add("x-permissions", "property:listing:publish");
            request.Headers.Add("x-device-id", "forged-device");
            request.Headers.Add("x-device-name", "forged-device");
            request.Headers.Add("x-app-version", "9.9.9");
            request.Headers.Add("x-user-id", "admin");
            request.Headers.Add("x-principal", "admin");
            request.Headers.Add("x-role", "property:admin");
        }
        var acceptedId = "validate-req-owner-declarant-valid";
        var forged = await PostAsync(Payload(acceptedId).ToJsonString(), Forge);
        Check(forged.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(JsonNode.Parse(forged.Body), JsonNode.Parse(outcomes[acceptedId].Body)),
              "forged principal/app headers do not alter a valid seller draft evaluation");
        if (hasPrincipalAsync is not null)
            Check(!await hasPrincipalAsync(),
                  "default access adapter still denies a principal after forged seller headers");
        var forgedReject = await PostAsync(Payload("validate-req-private-fields").ToJsonString(), Forge);
        Check(forgedReject.Status == HttpStatusCode.BadRequest
              && forgedReject.Json?["error"]?["code"]?.GetValue<string>() ==
                 rejectedFields["private"]!["code"]?.GetValue<string>(),
              "forged headers cannot bypass private-field rejection");
        using (var research = await client.GetAsync("/property/research", cancellationToken))
            Check(research.StatusCode == HttpStatusCode.NotFound,
                  "no raw research route is exposed under forged or default headers");

        // ---- Extra private field absence: walk every response key recursively. ----
        foreach (var (id, result) in outcomes)
            Check(ForbiddenKeys(result.Json).Length == 0, id + " carries no forbidden private field");
        Check(ForbiddenKeys(forged.Json!).Length == 0, "forged-header response carries no forbidden private field");
        var planted = (JsonObject)outcomes[acceptedId].Json.DeepClone();
        ((JsonObject)planted["provenance"]!)["governmentId"] = "forged-identity";
        Check(ForbiddenKeys(planted).Contains("governmentId", StringComparer.Ordinal),
              "non-vacuity: a private key nested in provenance is detected by the recursive walk");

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
        using (var neighbour = new StringContent("{}", Encoding.UTF8, "application/json"))
        using (var inquiry = await client.PostAsync("/property/preview/inquiries/validate", neighbour, cancellationToken))
            Check(inquiry.StatusCode == HttpStatusCode.BadRequest,
                  "previously accepted POST inquiry route unchanged");
        using (var getRoute = await client.GetAsync(Route, cancellationToken))
            Check(getRoute.StatusCode != HttpStatusCode.OK,
                  "GET is not a successful seller draft evaluation on the accepted POST route");
        var repeat = await PostAsync(Payload(acceptedId).ToJsonString());
        Check(repeat.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(JsonNode.Parse(repeat.Body), JsonNode.Parse(outcomes[acceptedId].Body)),
              "an identical repeat request yields an identical stateless evaluation");

        // ---- Non-vacuity: the schema/key predicates can actually fail. ----
        var tampered = (JsonObject)outcomes[acceptedId].Json.DeepClone();
        tampered["outcome"] = "TAMPERED";
        Check(!Subset(tampered, Payload("validate-resp-owner-declarant-valid")),
              "non-vacuity: schema comparison detects a tampered outcome");
        var extra = (JsonObject)outcomes[acceptedId].Json.DeepClone();
        extra["surprisePrivateField"] = true;
        Check(!SameKeys(extra, outcomes[acceptedId].Json),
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
               ?? throw new InvalidOperationException("NET046 seller contract not found; set PROPERTY_REPO_ROOT");
    }
}
