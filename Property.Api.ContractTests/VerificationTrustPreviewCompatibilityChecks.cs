using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Domain;

// MHP-NET-055: whole-wire web/mobile compatibility for the accepted NET051
// verification-trust preview contract. Every expectation is loaded from
// VERIFICATION_TRUST_PREVIEW_CONTRACT.json and exercised against the real
// numeric-loopback POST /property/preview/verification/evaluate and GET
// /property/preview/verification/summary/{listingId} routes delivered by
// MHP-NET-054. This is a distinct compatibility pass over the NET052/053/054
// suites: it compares accepted wire shapes against the web listing-detail.ts
// types and mobile navigation models read-only, carries the seven legal
// boundary disclosures through real responses, rejects forged headers without
// granting a principal, walks every response key for extra private fields, and
// confirms previously accepted neighbouring routes are unchanged. No client,
// shared package, identity, entitlement grant, persistence, provider, external
// network, PII log or human gate is modified.
public static class VerificationTrustPreviewCompatibilityChecks
{
    private const string EvaluateRoute = "/property/preview/verification/evaluate";
    private const string SummaryRoute = "/property/preview/verification/summary";
    private const string ContractRelativePath =
        "contracts/api-preview/VERIFICATION_TRUST_PREVIEW_CONTRACT.json";
    private const string WebListingRelativePath = ".property-parity/apps/property/src/app/listing-detail.ts";
    private const string WebSearchRelativePath = ".property-parity/apps/property/src/app/search-filters.ts";
    private const string MobileNavRelativePath = ".property-parity/apps/property-mobile/src/section-navigation.ts";
    private const string MobileAdapterRelativePath = ".property-parity/apps/property-mobile/src/mobile-view.adapter.ts";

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
            await File.ReadAllTextAsync(Path.Combine(repoRoot, ContractRelativePath), cancellationToken))!.AsObject();

        // ---- Accepted contract identity, boundary and closed vocabulary. ----
        Check(contract["story"]?.GetValue<string>() == VerificationTrustLimits.ContractStory,
              "accepted NET051 verification contract loaded for compatibility checks");
        Check(contract["contract"]?.GetValue<string>() == VerificationTrustLimits.Contract
              && contract["languageNeutral"]?.GetValue<bool>() == true
              && contract["version"]?.GetValue<int>() == 1,
              "contract name, language-neutral declaration and version match the app-owned verification vocabulary");
        var boundary = contract["boundary"]!.AsObject();
        Check(boundary["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false
              && boundary["provenanceOnly"]?.GetValue<bool>() == true,
              "accepted contract keeps the synthetic stateless, provenance-only boundary");
        var provenance = contract["provenance"]!.AsObject();
        Check(provenance["kind"]?.GetValue<string>() == VerificationTrustLimits.SyntheticProvenanceKind
              && provenance["statement"]?.GetValue<string>() == VerificationTrustLimits.ProvenanceStatement
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
              && provenance["noTitleOrOwnershipClaim"]?.GetValue<bool>() == true
              && provenance["noLitigationClearanceClaim"]?.GetValue<bool>() == true
              && provenance["noCourtSearchExhaustivenessClaim"]?.GetValue<bool>() == true
              && provenance["noRoRAsTitleClaim"]?.GetValue<bool>() == true,
              "accepted contract provenance equals the implemented synthetic non-claim set");

        var operations = contract["operations"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        var evaluate = operations.Single(operation => operation["id"]?.GetValue<string>() == "evaluate");
        var summary = operations.Single(operation => operation["id"]?.GetValue<string>() == "summary");
        Check(evaluate["method"]?.GetValue<string>() == HttpMethod.Post.Method
              && evaluate["path"]?.GetValue<string>() == EvaluateRoute
              && summary["method"]?.GetValue<string>() == HttpMethod.Get.Method
              && summary["path"]?.GetValue<string>() == SummaryRoute + "/{listingId}",
              "accepted contract names the exact POST evaluate and GET summary routes");
        Check(summary["allowedQueryParameters"]!.AsArray()
                  .Select(node => node!.GetValue<string>()).ToArray()
                  .SequenceEqual(VerificationVocabularies.SummaryQueryFields),
              "accepted summary query allows only the vocabulary parameter");
        var closedCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(closedCodes.SetEquals(VerificationTrustErrorCodes.All),
              "accepted closed error-code set equals the implemented validator vocabulary");
        var closedEnvelope = contract["constraints"]!["closedEnvelope"]!.AsObject();
        var privateFields = closedEnvelope["forbiddenPrivateFields"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        var mutationFields = closedEnvelope["forbiddenMutationFields"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        var forbiddenResponse = closedEnvelope["forbiddenResponseFields"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(privateFields.SetEquals(VerificationVocabularies.PrivateFields)
              && mutationFields.SetEquals(VerificationVocabularies.MutationFields)
              && privateFields.IsSubsetOf(forbiddenResponse),
              "private/mutation deny-lists match the validator and every private key is response-forbidden");
        Check(!forbiddenResponse.Contains("canViewPaidIntelligence")
              && !forbiddenResponse.Contains("entitlement"),
              "the server-locked entitlement projection is allowed while PII/false-claim keys are not");

        var legal = contract["legalDisclaimers"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        Check(legal.Length == 7
              && legal.Select(node => node["id"]!.GetValue<string>())
                  .SequenceEqual(VerificationVocabularies.LegalDisclaimerIds)
              && legal.All(node => node["jurisdiction"]?.GetValue<string>() == "Maharashtra, India"
                                   && !string.IsNullOrWhiteSpace(node["topic"]?.GetValue<string>())
                                   && !string.IsNullOrWhiteSpace(node["text"]?.GetValue<string>())),
              "seven Maharashtra legal disclaimers are declared in canonical LD-01..LD-07 order");
        Check(legal[0]["text"]!.GetValue<string>().Contains("UNAVAILABLE", StringComparison.Ordinal)
              && legal[0]["text"]!.GetValue<string>().Contains("never", StringComparison.Ordinal)
              && legal[1]["text"]!.GetValue<string>().Contains("does not confirm absence of litigation", StringComparison.Ordinal)
              && legal[2]["text"]!.GetValue<string>().Contains("do not establish ownership", StringComparison.Ordinal)
              && legal[3]["text"]!.GetValue<string>().Contains("independent measures", StringComparison.Ordinal)
              && legal[4]["text"]!.GetValue<string>().Contains("[REDACTED]", StringComparison.Ordinal)
              && legal[5]["text"]!.GetValue<string>().Contains("server session and durable app grants", StringComparison.Ordinal)
              && legal[5]["text"]!.GetValue<string>().Contains("never grant access", StringComparison.Ordinal)
              && legal[6]["text"]!.GetValue<string>().Contains("not legal advice", StringComparison.Ordinal),
              "legal disclosure topics state registry, court, RoR, price, PII, entitlement and no-advice boundaries");

        var canonical = contract["canonicalModel"]!.AsObject();
        var requestKeys = canonical["VerificationEvaluateRequest"]!["required"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(requestKeys.SetEquals(VerificationVocabularies.RequestFields),
              "closed evaluate request equals the five accepted canonical wire keys");
        Check(canonical["VerificationEvaluateRequest"]!["noEntitlementInput"]?
                  .GetValue<string>().Contains("No request field or header", StringComparison.Ordinal) == true,
              "accepted contract excludes entitlement input from the closed request");
        var evaluateSuccess = evaluate["success"]!["requiredKeys"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        var summarySuccess = summary["success"]!["requiredKeys"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(evaluateSuccess.SetEquals([
                  "listingId", "outcome", "registryTransactions", "courtCheck", "rorExtract",
                  "entitlement", "legalDisclaimers", "provenance",
              ])
              && summarySuccess.SetEquals([
                  "listingId", "registryTransactions", "courtCheck", "rorExtract",
                  "legalDisclaimers", "provenance",
              ]),
              "evaluate and summary success envelopes are closed and mutually distinct");
        Check(canonical["VerificationEvaluation"]!["outcome"]!.AsArray()
                  .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal)
                  .SetEquals(VerificationVocabularies.Outcomes),
              "closed outcome set equals PREVIEW_EVALUATED / UNAVAILABLE_COVERAGE");
        var canonicalVocab = contract["vocabularies"]!["canonical"]!.AsObject();
        Check(canonicalVocab["registryCoverage"]!.AsArray()
                  .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal)
                  .SetEquals(VerificationVocabularies.RegistryCoverageStates)
              && canonicalVocab["courtCheck"]!.AsArray()
                  .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal)
                  .SetEquals(VerificationVocabularies.CourtCheckStates)
              && canonicalVocab["rorExtract"]!.AsArray()
                  .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal)
                  .SetEquals(VerificationVocabularies.RorExtractStates)
              && canonicalVocab["entitlement"]!.AsArray()
                  .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal)
                  .SetEquals(VerificationVocabularies.EntitlementStates)
              && canonicalVocab["listingVocabulary"]!.AsArray()
                  .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal)
                  .SetEquals(VerificationVocabularies.ViewVocabularies),
              "all canonical vocabularies equal the implemented .NET constants");
        var session = contract["serverSessionEntitlement"]!.AsObject();
        Check(session["canViewPaidIntelligence"]?.GetValue<bool>() == false
              && session["forcedStateForThisSlice"]?.GetValue<string>() == VerificationTrustLimits.EntitlementServerLocked
              && session["authority"]?.GetValue<string>().Contains("authenticated principal", StringComparison.Ordinal) == true
              && session["headerAliasesNeverGrant"]!.AsArray()
                  .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal)
                  .IsSupersetOf(new[] { "x-app-slug", "x-client-platform", "x-role", "x-entitlement", "authorization" }),
              "server session is the sole entitlement authority and client headers are explicitly non-authoritative");

        // ---- Web listing-detail.ts reconciled against the accepted wire. ----
        var webPath = Path.Combine(repoRoot, WebListingRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var searchPath = Path.Combine(repoRoot, WebSearchRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobileNavPath = Path.Combine(repoRoot, MobileNavRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobileAdapterPath = Path.Combine(repoRoot, MobileAdapterRelativePath.Replace('/', Path.DirectorySeparatorChar));
        foreach (var path in new[] { webPath, searchPath, mobileNavPath, mobileAdapterPath })
            if (!File.Exists(path))
                throw new InvalidOperationException("web/mobile inspection source not found; set PROPERTY_REPO_ROOT: " + path);
        var webSource = await File.ReadAllTextAsync(webPath, cancellationToken);
        var searchSource = await File.ReadAllTextAsync(searchPath, cancellationToken);
        var mobileNav = await File.ReadAllTextAsync(mobileNavPath, cancellationToken);
        var mobileAdapter = await File.ReadAllTextAsync(mobileAdapterPath, cancellationToken);

        string[] Union(string source, string pattern)
        {
            var match = Regex.Match(source, pattern);
            if (!match.Success) return [];
            return match.Groups[1].Value.Split('|')
                .Select(part => part.Trim().Trim('\'', '"', ' '))
                .Where(part => part.Length > 0).ToArray();
        }

        Check(Union(webSource, @"export type RegistryCoverageState\s*=\s*([^;]+);")
                  .ToHashSet(StringComparer.Ordinal).SetEquals(VerificationVocabularies.RegistryCoverageStates),
              "web RegistryCoverageState is the canonical three-state wire vocabulary");
        Check(Union(webSource, @"export type CourtCheckState\s*=\s*([^;]+);")
                  .ToHashSet(StringComparer.Ordinal).SetEquals(VerificationVocabularies.CourtCheckStates),
              "web CourtCheckState is the canonical three-state court vocabulary");
        Check(Union(webSource, @"export type RorExtractState\s*=\s*([^;]+);")
                  .ToHashSet(StringComparer.Ordinal).SetEquals(VerificationVocabularies.RorExtractStates),
              "web RorExtractState is the canonical three-state RoR vocabulary");
        Check(Union(webSource, @"export type IntelligenceEntitlementState\s*=\s*([^;]+);")
                  .ToHashSet(StringComparer.Ordinal).SetEquals(VerificationVocabularies.EntitlementStates),
              "web IntelligenceEntitlementState is the canonical four-state entitlement vocabulary");
        var listingDetail = Regex.Match(webSource, @"export interface ListingDetail\s*\{([^}]+)\}");
        Check(listingDetail.Success
              && new[] { "courtCheck", "rorExtract", "registryTransactions", "askingPrice",
                         "registrationConsideration", "asrGuidance" }
                  .All(name => listingDetail.Groups[1].Value.Contains("readonly " + name, StringComparison.Ordinal)),
              "web ListingDetail carries the three evidence objects and three independent price measures");
        Check(webSource.Contains("export function formatRegistryTransactionSummary(", StringComparison.Ordinal)
              && webSource.Contains("countLabel: 'Unavailable'", StringComparison.Ordinal)
              && webSource.Contains("'0 recorded transactions (covered synthetic period)'", StringComparison.Ordinal)
              && VerificationTrustNotices.CountUnavailable == "Unavailable"
              && VerificationTrustNotices.CountZero == "0 recorded transactions (covered synthetic period)",
              "web registry count labels match the non-coercive canonical labels");
        Check(webSource.Contains(VerificationTrustNotices.RegistryUnavailableNotice, StringComparison.Ordinal)
              && webSource.Contains(VerificationTrustNotices.RegistryZero, StringComparison.Ordinal)
              && webSource.Contains(VerificationTrustNotices.RegistryRecorded, StringComparison.Ordinal),
              "web registry notices are verbatim canonical disclosure copy");
        Check(webSource.Contains(VerificationTrustNotices.CourtNoMatches, StringComparison.Ordinal)
              && webSource.Contains(VerificationTrustNotices.CourtNotAssessed, StringComparison.Ordinal)
              && webSource.Contains(VerificationTrustNotices.CourtUnavailable, StringComparison.Ordinal),
              "web court boundary notices are verbatim canonical disclosure copy");
        Check(webSource.Contains(VerificationTrustNotices.RorMatched, StringComparison.Ordinal)
              && webSource.Contains(VerificationTrustNotices.RorNotAssessed, StringComparison.Ordinal)
              && webSource.Contains(VerificationTrustNotices.RorUnavailable, StringComparison.Ordinal),
              "web RoR boundary notices are verbatim canonical disclosure copy");
        Check(webSource.Contains("export function resolveServerGovernedEntitlement(", StringComparison.Ordinal)
              && webSource.Contains("canViewPaidIntelligence: false", StringComparison.Ordinal)
              && webSource.Contains("status.paidEnabled === false ? 'server-locked'", StringComparison.Ordinal)
              && webSource.Contains(VerificationTrustNotices.Entitlement, StringComparison.Ordinal),
              "web entitlement resolver is server-locked with the verbatim canonical notice");
        Check(webSource.Contains("export function sanitizeResearchScope(", StringComparison.Ordinal)
              && webSource.Contains("[REDACTED]", StringComparison.Ordinal)
              && legal[4]["text"]!.GetValue<string>().Contains("[REDACTED]", StringComparison.Ordinal),
              "web PII redaction agrees with LD-05 privacy disclosure");

        // ---- Mobile navigation models reconciled without widening the wire. ----
        var differences = contract["consumerDifferences"]!.AsArray().Select(node => node!.AsObject())
            .ToDictionary(node => node["field"]!.GetValue<string>(), StringComparer.Ordinal);
        var mobileStates = Union(mobileAdapter, @"export type LocalityCoverageState\s*=\s*([^;]+);")
            .ToHashSet(StringComparer.Ordinal);
        var mobileVocabText = differences["registry coverage state"]["mobile"]!.GetValue<string>();
        var registryReconciliation = differences["registry coverage state"]["reconciliation"]!.GetValue<string>();
        Check(mobileStates.SetEquals([
                  "UNINDEXED_OR_UNAVAILABLE", "COVERED_ZERO_ACTIVITY",
                  "COVERED_WITH_TRANSACTIONS", "COHORT_SUPPRESSED_BELOW_THRESHOLD",
              ])
              && mobileStates.All(state => mobileVocabText.Contains(state, StringComparison.Ordinal))
              && !mobileStates.Overlaps(VerificationVocabularies.RegistryCoverageStates),
              "mobile four-state locality refinement is documented, not accepted as a canonical wire state");
        Check(registryReconciliation.Contains("UNINDEXED_OR_UNAVAILABLE maps to UNAVAILABLE", StringComparison.Ordinal)
              && registryReconciliation.Contains("COVERED_ZERO_ACTIVITY maps to ZERO_RECORDED", StringComparison.Ordinal)
              && registryReconciliation.Contains("COVERED_WITH_TRANSACTIONS maps to RECORDED_COUNT", StringComparison.Ordinal)
              && registryReconciliation.Contains("No covered-zero state is ever mapped from an unavailable coverage", StringComparison.Ordinal),
              "mobile-to-canonical registry mapping preserves unavailable/null and zero distinction");
        Check(mobileAdapter.Contains("'Recorded transactions: Unavailable (not zero)'", StringComparison.Ordinal)
              && differences["unavailable count rendering"]["mobile"]!.GetValue<string>()
                  .Contains("Recorded transactions: Unavailable (not zero)", StringComparison.Ordinal)
              && differences["unavailable count rendering"]["reconciliation"]!.GetValue<string>()
                  .Contains("JSON null", StringComparison.Ordinal)
              && webSource.Contains("countLabel: 'Unavailable'", StringComparison.Ordinal),
              "mobile and web unavailable-count rendering agree on null, never zero");
        Check(mobileNav.Contains("Absence of recorded dispute does not prove absence of active litigation.", StringComparison.Ordinal)
              && differences["court / litigation boundary"]["mobile"]!.GetValue<string>()
                  .Contains("Absence of recorded dispute", StringComparison.Ordinal)
              && legal[1]["text"]!.GetValue<string>().Contains("does not confirm absence of litigation", StringComparison.Ordinal),
              "mobile litigation limitation preserves LD-02 without inventing a court wire field");
        Check(mobileNav.Contains("Revenue records alone do not establish marketable title.", StringComparison.Ordinal)
              && differences["7/12 RoR boundary"]["mobile"]!.GetValue<string>()
                  .Contains("Revenue records alone", StringComparison.Ordinal)
              && legal[2]["text"]!.GetValue<string>().Contains("do not establish ownership", StringComparison.Ordinal),
              "mobile revenue-record limitation preserves LD-03 without inventing an RoR wire field");
        Check(mobileNav.Contains("export type IntelligenceEntitlementStateId", StringComparison.Ordinal)
              && mobileNav.Contains("'server-granted'", StringComparison.Ordinal)
              && differences["entitlement state"]["mobile"]!.GetValue<string>().Contains("server-granted", StringComparison.Ordinal)
              && session["noGrantedState"]!.GetValue<string>().Contains("local simulation", StringComparison.Ordinal),
              "mobile server-granted is local simulation, never accepted as server proof");
        Check(searchSource.Contains("COHORT_PRIVACY_MIN_SAMPLE_N = 10", StringComparison.Ordinal)
              && mobileAdapter.Contains("COHORT_PRIVACY_MIN_SAMPLE_N = 10", StringComparison.Ordinal)
              && differences["cohort privacy threshold"]["reconciliation"]!.GetValue<string>()
                  .Contains("10 recorded", StringComparison.Ordinal),
              "web and mobile share the declared privacy threshold with no emitted median fallback");

        // ---- Contract-driven example helpers and JSON predicates. ----
        var examples = contract["examples"]!.AsArray().Select(node => node!.AsObject())
            .ToDictionary(node => node["id"]!.GetValue<string>(), StringComparer.Ordinal);
        JsonObject Example(string id) => examples[id];
        JsonObject Payload(string id) => Example(id)["payload"]!.AsObject();
        bool IsRequest(string id) => Example(id)["direction"]?.GetValue<string>() == "request";

        // A null golden value asserts presence and explicit null; a null is not
        // a substituted default. Comparison is recursive at every JSON depth.
        bool Subset(JsonNode? actual, JsonNode? expected)
        {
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
            return actual is not null && JsonNode.DeepEquals(actual.DeepClone(), expected.DeepClone());
        }

        bool SameKeys(JsonNode? real, JsonNode? expected) =>
            real is JsonObject ro && expected is JsonObject eo &&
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
                        if (forbiddenResponse.Contains(pair.Key)) found.Add(pair.Key);
                        Walk(pair.Value);
                    }
                else if (current is JsonArray array)
                    foreach (var value in array) Walk(value);
            }
            Walk(node);
            return found.ToArray();
        }

        async Task<(HttpStatusCode Status, JsonObject? Json, string Body)> PostAsync(
            string json, Action<HttpRequestMessage>? decorate = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, EvaluateRoute)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
            decorate?.Invoke(request);
            using var response = await client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            JsonObject? parsed = null;
            try { parsed = JsonNode.Parse(body)?.AsObject(); }
            catch (JsonException) { /* bounded non-JSON failure asserted by the caller */ }
            return (response.StatusCode, parsed, body);
        }

        async Task<(HttpStatusCode Status, JsonObject? Json, string Body)> GetSummaryAsync(
            JsonObject payload, Action<HttpRequestMessage>? decorate = null)
        {
            var id = payload["listingId"]!.GetValue<string>();
            var query = payload["query"] as JsonObject;
            var parts = new List<string>();
            if (query is not null)
                foreach (var (key, value) in query)
                    parts.Add(Uri.EscapeDataString(key) + "=" + Uri.EscapeDataString(
                        value is null ? string.Empty : value.GetValue<string>()));
            var path = SummaryRoute + "/" + id
                       + (parts.Count == 0 ? string.Empty : "?" + string.Join("&", parts));
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            decorate?.Invoke(request);
            using var response = await client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            JsonObject? parsed = null;
            try { parsed = JsonNode.Parse(body)?.AsObject(); }
            catch (JsonException) { /* bounded non-JSON failure asserted by the caller */ }
            return (response.StatusCode, parsed, body);
        }

        async Task<(HttpStatusCode Status, JsonObject? Json, string Body)> GetAsync(string path)
        {
            using var response = await client.GetAsync(path, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            JsonObject? parsed = null;
            try { parsed = JsonNode.Parse(body)?.AsObject(); }
            catch (JsonException) { /* bounded non-JSON failure asserted by the caller */ }
            return (response.StatusCode, parsed, body);
        }

        // ---- Every accepted NET051 request example over the real host. ----
        var outcomes = new Dictionary<string, (HttpStatusCode Status, JsonObject Json, string Body)>(StringComparer.Ordinal);
        foreach (var id in examples.Keys.Where(IsRequest).OrderBy(id => id, StringComparer.Ordinal))
        {
            var example = Example(id);
            var expect = example["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();
            var code = expect["errorCode"]?.GetValue<string>();
            var payload = example["payload"]!.AsObject();
            var op = example["op"]!.GetValue<string>();
            var result = op == "evaluate"
                ? await PostAsync(payload.ToJsonString())
                : await GetSummaryAsync(payload);
            if (result.Json is null) throw new InvalidOperationException(id + " returned a non-JSON body");
            outcomes[id] = (result.Status, result.Json, result.Body);
            AssertNoLeak(result.Body, id, Check);
            var expectedStatus = valid ? HttpStatusCode.OK : code switch
            {
                VerificationTrustErrorCodes.UnknownListingId => HttpStatusCode.NotFound,
                VerificationTrustErrorCodes.EntitlementDenied => HttpStatusCode.Forbidden,
                _ => HttpStatusCode.BadRequest,
            };
            Check(result.Status == expectedStatus, id + " returns the bounded HTTP status for its accepted outcome");
            Check(ForbiddenKeys(result.Json).Length == 0, id + " carries no forbidden private or false-claim response key");
            Check(!result.Json.ContainsKey("boundary"), id + " does not expose an internal transport boundary");
            var nonNull = result.Json.Where(pair => pair.Value is not null)
                .Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
            Check(nonNull.SetEquals(valid ? (op == "evaluate" ? evaluateSuccess : summarySuccess)
                                           : new HashSet<string>(["error"], StringComparer.Ordinal)),
                  id + " exposes exactly the accepted non-null response envelope keys");

            if (!valid)
            {
                var error = result.Json["error"]!.AsObject();
                Check(result.Json.Count == 1 && error.Count == 3,
                      id + " rejected response is only a three-field error envelope");
                Check(error["code"]?.GetValue<string>() == code && closedCodes.Contains(code ?? string.Empty),
                      id + " reports the accepted closed-set code " + code);
                Check(error["clientSafe"]?.GetValue<bool>() == true
                      && error["message"]?.GetValue<string>() == VerificationTrustErrorCodes.ClientMessages[code!],
                      id + " uses the bounded client-safe message without echo");
                foreach (var (key, value) in payload)
                {
                    if (requestKeys.Contains(key) || value is not JsonValue scalar
                        || !scalar.TryGetValue<string>(out var text) || string.IsNullOrEmpty(text))
                        continue;
                    Check(!result.Body.Contains(key, StringComparison.Ordinal)
                          && !result.Body.Contains(text, StringComparison.Ordinal),
                          id + " never echoes rejected " + key + " or its supplied value");
                }
            }
            else
            {
                Check(result.Json["legalDisclaimers"]!.AsArray()
                          .Select(node => node!.GetValue<string>())
                          .SequenceEqual(VerificationVocabularies.LegalDisclaimerIds),
                      id + " carries all seven legal disclaimers in contract order");
                var prov = result.Json["provenance"]!.AsObject();
                Check(prov["kind"]?.GetValue<string>() == VerificationTrustLimits.SyntheticProvenanceKind
                      && prov["notLive"]?.GetValue<bool>() == true
                      && prov["statement"]?.GetValue<string>() == VerificationTrustLimits.ProvenanceStatement
                      && !string.IsNullOrEmpty(prov["sourceFixtureId"]?.GetValue<string>()),
                      id + " carries synthetic provenance re-anchored to the consulted fixture");
                if (example["op"]!.GetValue<string>() == "evaluate")
                    VerifyLegalBoundaries(result.Json, id, Check);
            }
        }

        // ---- Golden response schema compatibility field-for-field. ----
        foreach (var (requestId, goldenId) in new[]
                 {
                     ("eval-req-web-zero", "eval-resp-zero"),
                     ("eval-req-unavailable-with-client-zero", "eval-resp-unavailable-not-zero"),
                     ("summary-req-known", "summary-resp-known"),
                     ("eval-req-unknown-field", "eval-resp-error"),
                 })
        {
            var golden = Payload(goldenId);
            Check(Subset(outcomes[requestId].Json, golden),
                  goldenId + " response JSON contains every accepted NET051 golden field and value");
            Check(SameKeys(outcomes[requestId].Json, golden),
                  goldenId + " response key set equals the accepted golden key set");
        }
        {
            // summary-resp-error is an UNKNOWN_LISTING_ID golden; no request
            // example maps to that code, so drive it with a direct unknown id.
            var unknown = await GetAsync(SummaryRoute + "/does-not-exist");
            Check(unknown.Status == HttpStatusCode.NotFound
                  && Subset(unknown.Json, Payload("summary-resp-error"))
                  && SameKeys(unknown.Json, Payload("summary-resp-error")),
                  "summary-resp-error golden matches the real unknown-listing response");
            AssertNoLeak(unknown.Body, "summary-resp-error", Check);
        }
        {
            // The recorded-count golden has no paired request; send the exact
            // declared evidence it describes through the real endpoint.
            const string declared =
                "{\"listingId\":\"fixture-pune-office-02\",\"vocabulary\":\"web\"," +
                "\"registryCoverage\":{\"state\":\"RECORDED_COUNT\",\"recordedTransactions\":14," +
                "\"scope\":\"Mulshi SRO commercial registry index (synthetic sample)\"}," +
                "\"courtCheck\":{\"state\":\"NotAssessed\",\"scope\":\"Commercial unit synthetic record scope\"}," +
                "\"rorExtract\":{\"state\":\"NotAssessed\",\"extractKind\":\"Pending synthetic revenue extract preview\"," +
                "\"scope\":\"Commercial unit synthetic record scope\"}}";
            var recorded = await PostAsync(declared);
            Check(recorded.Status == HttpStatusCode.OK
                  && Subset(recorded.Json, Payload("eval-resp-recorded-count"))
                  && SameKeys(recorded.Json, Payload("eval-resp-recorded-count")),
                  "eval-resp-recorded-count golden matches the real recorded-count response");
            AssertNoLeak(recorded.Body, "eval-resp-recorded-count", Check);
        }

        // ---- Forged headers cannot widen data or grant a principal. ----
        void Forge(HttpRequestMessage request)
        {
            request.Headers.Add("x-client-platform", "android");
            request.Headers.Add("x-app-slug", "debt-free");
            request.Headers.Add("x-permissions", "property:listing:publish");
            request.Headers.Add("x-device-id", "forged-device");
            request.Headers.Add("x-device-name", "forged-device");
            request.Headers.Add("x-app-version", "9.9.9");
            request.Headers.Add("x-user-id", "admin");
            request.Headers.Add("x-principal", "admin");
            request.Headers.Add("x-role", "property:admin");
            request.Headers.Add("x-entitlement", "granted");
            request.Headers.TryAddWithoutValidation("Authorization", "Bearer forged");
        }
        var acceptedId = "eval-req-web-zero";
        var forged = await PostAsync(Payload(acceptedId).ToJsonString(), Forge);
        Check(forged.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(JsonNode.Parse(forged.Body), JsonNode.Parse(outcomes[acceptedId].Body)),
              "forged principal/app/entitlement headers do not alter a valid evaluation");
        var forgedSummary = await GetSummaryAsync(Payload("summary-req-known"), Forge);
        Check(forgedSummary.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(JsonNode.Parse(forgedSummary.Body), JsonNode.Parse(outcomes["summary-req-known"].Body)),
              "forged headers do not alter a valid summary");
        if (hasPrincipalAsync is not null)
            Check(!await hasPrincipalAsync(),
                  "default access adapter still denies a principal after forged verification headers");
        var forgedReject = await PostAsync(Payload("eval-req-private-fields").ToJsonString(), Forge);
        Check(forgedReject.Status == HttpStatusCode.BadRequest
              && forgedReject.Json?["error"]?["code"]?.GetValue<string>() == VerificationTrustErrorCodes.PrivateFieldsPresent,
              "forged headers cannot bypass private-field rejection");
        using (var research = await client.GetAsync("/property/research", cancellationToken))
            Check(research.StatusCode == HttpStatusCode.NotFound,
                  "no raw research route is exposed under forged or default headers");

        // ---- Extra private field absence: recursive response key walk. ----
        foreach (var (id, result) in outcomes)
            Check(ForbiddenKeys(result.Json).Length == 0, id + " carries no forbidden private field at any depth");
        Check(ForbiddenKeys(forged.Json!).Length == 0, "forged-header response carries no forbidden private field");
        var planted = (JsonObject)outcomes[acceptedId].Json.DeepClone();
        ((JsonObject)planted["provenance"]!)["governmentId"] = "forged-identity";
        Check(ForbiddenKeys(planted).Contains("governmentId", StringComparer.Ordinal),
              "non-vacuity: a private key nested in provenance is detected by the recursive walk");

        // ---- Previously accepted routes remain unchanged and immutable. ----
        foreach (var path in new[] { "/property/foundation", "/property/preview/search",
                                     "/property/preview/localities", "/property/preview/listings/listing-1" })
        {
            var prior = await GetAsync(path);
            Check(prior.Json is not null && prior.Json.Count > 0,
                  "previously accepted route unchanged and JSON: " + path);
        }
        using (var neighbourContent = new StringContent("{}", Encoding.UTF8, "application/json"))
        {
            using var inquiry = await client.PostAsync("/property/preview/inquiries/validate", neighbourContent, cancellationToken);
            Check(inquiry.StatusCode == HttpStatusCode.BadRequest, "previously accepted POST inquiry route unchanged");
        }
        using (var neighbourContent = new StringContent("{}", Encoding.UTF8, "application/json"))
        {
            using var seller = await client.PostAsync("/property/preview/seller-draft/validate", neighbourContent, cancellationToken);
            Check(seller.StatusCode == HttpStatusCode.BadRequest, "previously accepted POST seller-draft route unchanged");
        }
        using (var getRoute = await client.GetAsync(EvaluateRoute, cancellationToken))
            Check(getRoute.StatusCode != HttpStatusCode.OK,
                  "GET is not a successful evaluation on the accepted POST route");
        var repeat = await PostAsync(Payload(acceptedId).ToJsonString());
        Check(repeat.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(JsonNode.Parse(repeat.Body), JsonNode.Parse(outcomes[acceptedId].Body)),
              "an identical repeat request yields an identical stateless evaluation");

        // ---- Non-vacuity: the schema predicates can actually fail. ----
        var tampered = (JsonObject)outcomes[acceptedId].Json.DeepClone();
        tampered["outcome"] = "TAMPERED";
        Check(!Subset(tampered, Payload("eval-resp-zero")),
              "non-vacuity: schema comparison detects a tampered outcome");
        var extra = (JsonObject)outcomes[acceptedId].Json.DeepClone();
        extra["surprisePrivateField"] = true;
        Check(!SameKeys(extra, outcomes[acceptedId].Json),
              "non-vacuity: key comparison detects an added field");

        return checks;
    }

    private static void VerifyLegalBoundaries(JsonObject result, string label, Action<bool, string> check)
    {
        var registry = result["registryTransactions"]!.AsObject();
        var court = result["courtCheck"]!.AsObject();
        var ror = result["rorExtract"]!.AsObject();
        var state = registry["state"]?.GetValue<string>();
        var count = registry["recordedTransactions"];
        if (state == VerificationTrustLimits.RegistryUnavailable)
            check(count is null
                  && registry["countLabel"]?.GetValue<string>() == VerificationTrustNotices.CountUnavailable
                  && registry["notice"]?.GetValue<string>() == VerificationTrustNotices.RegistryUnavailableNotice,
                  label + " unavailable registry coverage stays null with the LD-01 notice");
        else if (state == VerificationTrustLimits.RegistryZeroRecorded)
            check(count is JsonValue zero && zero.TryGetValue<long>(out var value) && value == 0
                  && registry["countLabel"]?.GetValue<string>() == VerificationTrustNotices.CountZero
                  && registry["notice"]?.GetValue<string>() == VerificationTrustNotices.RegistryZero,
                  label + " zero-recorded coverage keeps an explicit zero with the LD-01 notice");
        else
            check(state == VerificationTrustLimits.RegistryRecordedCount
                  && count is JsonValue recorded && recorded.TryGetValue<long>(out var n) && n >= 0
                  && registry["notice"]?.GetValue<string>() == VerificationTrustNotices.RegistryRecorded,
                  label + " recorded count stays a non-negative synthetic sample with the LD-01 notice");
        check(court["boundaryNotice"]?.GetValue<string>() is string courtNotice
              && (courtNotice == VerificationTrustNotices.CourtNoMatches
                  || courtNotice == VerificationTrustNotices.CourtNotAssessed
                  || courtNotice == VerificationTrustNotices.CourtUnavailable),
              label + " court boundaryNotice is canonical LD-02 copy, never litigation clearance");
        check(ror["boundaryNotice"]?.GetValue<string>() is string rorNotice
              && (rorNotice == VerificationTrustNotices.RorMatched
                  || rorNotice == VerificationTrustNotices.RorNotAssessed
                  || rorNotice == VerificationTrustNotices.RorUnavailable),
              label + " RoR boundaryNotice is canonical LD-03 copy, never a title claim");
        if (result["entitlement"] is JsonObject entitlement)
            check(entitlement["state"]?.GetValue<string>() == VerificationTrustLimits.EntitlementServerLocked
                  && entitlement["canViewPaidIntelligence"]?.GetValue<bool>() == false
                  && entitlement["notice"]?.GetValue<string>() == VerificationTrustNotices.Entitlement,
                  label + " paid intelligence stays server-locked with the LD-06 notice");
    }

    private static void AssertNoLeak(string body, string label, Action<bool, string> check)
    {
        foreach (var marker in new[]
                 { "Exception", "StackTrace", "services/property-api", "Microsoft.AspNetCore", "ConnectionString" })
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
               ?? throw new InvalidOperationException("NET051 verification contract not found; set PROPERTY_REPO_ROOT");
    }
}
