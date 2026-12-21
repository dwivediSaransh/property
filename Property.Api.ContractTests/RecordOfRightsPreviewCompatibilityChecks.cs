using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Domain;

// MHP-NET-070: whole-wire web/mobile compatibility for the accepted NET066
// Record of Rights (7-12 Satbara Utara), survey/gat boundary and mutation
// (Ferfar) preview contract. Every expectation is loaded from
// RECORD_OF_RIGHTS_PREVIEW_CONTRACT.json and exercised against the real
// numeric-loopback GET routes delivered by MHP-NET-069. This is a distinct
// compatibility pass over the NET066/067/068/069 suites: it reconciles the
// accepted wire shapes with the web listing RoR verification badges and the
// mobile RoR extract boundary models read-only, proves revenue record metadata
// fidelity, checks non-color indicator labels, rejects forged headers without
// granting a principal, walks every response key for extra private fields, and
// confirms previously accepted neighbouring routes are unchanged. No client,
// shared package, identity, entitlement grant, persistence, provider, external
// network, PII log or human gate is modified.
public static class RecordOfRightsPreviewCompatibilityChecks
{
    private const string ExtractRoute = "/property/preview/ror/extract";
    private const string MutationsRoute = "/property/preview/ror/mutations";
    private const string ContractRelativePath =
        "contracts/api-preview/RECORD_OF_RIGHTS_PREVIEW_CONTRACT.json";
    private const string WebListingRelativePath = ".property-parity/apps/property/src/app/listing-detail.ts";
    private const string MobileAdapterRelativePath = ".property-parity/apps/property-mobile/src/mobile-view.adapter.ts";
    private const string MobileScreenRelativePath =
        ".property-parity/apps/property-mobile/test/ror-extract-boundary.screen.test.ts";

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
        var authoritativeDisclosures = contract["legalBoundaryDisclosures"]!.AsObject();

        // ---- Accepted contract identity and unchanged provenance boundary. ----
        Check(contract["story"]?.GetValue<string>() == RecordOfRightsLimits.ContractStory,
              "accepted NET066 RoR contract loaded for compatibility checks");
        Check(contract["contract"]?.GetValue<string>() == RecordOfRightsLimits.Contract
              && contract["languageNeutral"]?.GetValue<bool>() == true
              && contract["version"]?.GetValue<int>() == 1,
              "contract name, language-neutral declaration and version match the app-owned RoR vocabulary");
        var boundary = contract["boundary"]!.AsObject();
        Check(boundary["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false
              && boundary["provenanceOnly"]?.GetValue<bool>() == true
              && boundary["noTitleGuarantee"]?.GetValue<bool>() == true
              && boundary["noLiveRevenueOfficeClaim"]?.GetValue<bool>() == true,
              "accepted contract keeps the synthetic, provenance-only, no-title/no-live-office boundary");
        var provenance = contract["provenance"]!.AsObject();
        Check(provenance["kind"]?.GetValue<string>() == RecordOfRightsLimits.SyntheticProvenanceKind
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
              && provenance["noTitleOrOwnershipClaim"]?.GetValue<bool>() == true
              && provenance["noSurveyVerificationClaim"]?.GetValue<bool>() == true
              && provenance["noGovernmentCertificationClaim"]?.GetValue<bool>() == true,
              "accepted contract provenance equals the implemented synthetic non-claim set");

        var operations = contract["operations"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        var extractOp = operations.Single(node => node["id"]?.GetValue<string>() ==
                                                    RecordOfRightsLimits.OperationExtract);
        var mutationsOp = operations.Single(node => node["id"]?.GetValue<string>() ==
                                                      RecordOfRightsLimits.OperationMutations);
        Check(extractOp["method"]?.GetValue<string>() == HttpMethod.Get.Method
              && extractOp["path"]?.GetValue<string>() == ExtractRoute
              && mutationsOp["method"]?.GetValue<string>() == HttpMethod.Get.Method
              && mutationsOp["path"]?.GetValue<string>() == MutationsRoute,
              "accepted contract names the exact GET extract and mutations routes");
        var closedCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(closedCodes.SetEquals(RecordOfRightsErrorCodes.All),
              "accepted closed error-code set equals the implemented RoR validator vocabulary");
        var contractStatusCodes = contract["constraints"]!["statusCodes"]!.AsObject();
        Check(contractStatusCodes.ContainsKey("200") && contractStatusCodes.ContainsKey("400")
              && contractStatusCodes.ContainsKey("403") && contractStatusCodes.ContainsKey("404"),
              "accepted bounded status-code set (200/400/403/404) is present");
        Check(contract["locales"]!["supported"]!.AsArray().Select(node => node!.GetValue<string>()).ToArray()
                  .SequenceEqual(RecordOfRightsLimits.SupportedLocales),
              "accepted locales equal the en|mr API allow-list");
        var allowedIds = contract["listingId"]!["allowedFixtureIds"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(allowedIds.SetEquals(RecordOfRightsLimits.AllowedFixtureIds),
              "accepted listing fixture allow-list equals the app-owned closed set");

        // ---- Revenue record metadata fidelity (contract fixtures == domain fixtures). ----
        var contractFixtures = contract["rorFixtures"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        Check(contractFixtures.Length == RorFixtures.All.Count,
              "all accepted RoR revenue fixtures are present in the domain catalogue");
        Check(contractFixtures.All(node =>
              {
                  var fixture = RorFixtures.ByListingId(Text(node["listingId"]));
                  return fixture is not null && FixtureMatches(node, fixture);
              }),
              "every accepted revenue fixture matches domain metadata field for field (gat/hissa/area/assessment/mutation)");
        Check(contractFixtures.All(node => Text(node["sourceRightsStatus"]) ==
                                           RecordOfRightsLimits.SourceRightsNotApproved),
              "every revenue fixture remains source-rights NOT_APPROVED");
        var areaConversions = contract["areaUnits"]!["exactIntegerConversions"]!.AsObject();
        Check(areaConversions["Guntha_to_SqFt"]?.GetValue<int>() == RecordOfRightsLimits.SqFtPerGuntha
              && areaConversions["Acre_to_Guntha"]?.GetValue<int>() == RecordOfRightsLimits.GunthaPerAcre
              && areaConversions["Acre_to_SqFt"]?.GetValue<int>() == RecordOfRightsLimits.SqFtPerAcre,
              "accepted integer land-area conversions equal the shared unit constants");

        // ---- Anonymized occupant vocabulary fidelity. ----
        var contractRoles = contract["occupantRolesCatalog"]!["roles"]!.AsArray()
            .Select(node => node!.AsObject()).ToDictionary(
                node => node["code"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(contractRoles.Count == OccupantRolesCatalog.All.Count
              && contractRoles.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(RecordOfRightsLimits.OccupantRoles)
              && OccupantRolesCatalog.All.All(role =>
                  contractRoles.TryGetValue(role.Code, out var node)
                  && Text(node["en"]) == role.En && Text(node["mr"]) == role.Mr
                  && Text(node["transferRestriction"]) == role.TransferRestriction),
              "accepted anonymized occupant roles match the closed domain vocabulary field for field");
        var forbiddenContractFields = contract["occupantRolesCatalog"]!["forbiddenFields"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        Check(forbiddenContractFields.Length > 0
              && forbiddenContractFields.All(field => RecordOfRightsLimits.PrivateFields.Contains(
                  field, StringComparer.Ordinal)),
              "accepted forbidden occupant fields are covered by the domain private-field set");
        Check(contractFixtures.All(node => !forbiddenContractFields.Any(field =>
                  node.ContainsKey(field))),
              "no accepted revenue fixture carries a forbidden occupant identity field");

        // ---- Non-color indicator label fidelity against the closed catalog. ----
        var statusCatalog = contract["mutationStatusCatalog"]!.AsArray()
            .Select(node => node!.AsObject()).ToDictionary(
                node => node["code"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(statusCatalog.Count == MutationStatusCatalog.Catalog.Count
              && statusCatalog.Keys.ToHashSet(StringComparer.Ordinal)
                  .SetEquals(RecordOfRightsLimits.MutationStatuses),
              "accepted indicator catalog is the closed four-status set");
        foreach (var status in RecordOfRightsLimits.MutationStatuses)
        {
            var node = statusCatalog[status];
            var definition = MutationStatusCatalog.Catalog[status];
            Check(Text(node["symbol"]) == definition.Indicator.Symbol
                  && Text(node["shape"]) == definition.Indicator.Shape
                  && Text(node["textLabel"]) == definition.Indicator.TextLabel
                  && node["colorAlone"]?.GetValue<bool>() == false
                  && Text(node["meaning"]) == definition.Meaning
                  && definition.Indicator.ColorAlone == false,
                  status + " indicator symbol/shape/text copy matches the closed catalog with colorAlone=false");
            var enLabel = node["label"]?["en"]?.GetValue<string>();
            var mrLabel = node["label"]?["mr"]?.GetValue<string>();
            Check(enLabel == definition.En && mrLabel == definition.Mr,
                  status + " localized en/mr labels match the domain status catalog");
        }
        var closedShapes = statusCatalog.Values
            .Select(node => node["shape"]!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(closedShapes.SetEquals(RecordOfRightsLimits.IndicatorShapes),
              "contract closed indicator shape set equals the domain non-color shape vocabulary");

        // ---- Web verification badges and mobile RoR models reconciled read-only. ----
        var webListingPath = Path.Combine(repoRoot,
            WebListingRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobilePath = Path.Combine(repoRoot,
            MobileAdapterRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobileScreenPath = Path.Combine(repoRoot,
            MobileScreenRelativePath.Replace('/', Path.DirectorySeparatorChar));
        foreach (var path in new[] { webListingPath, mobilePath, mobileScreenPath })
            if (!File.Exists(path))
                throw new InvalidOperationException("web/mobile inspection source not found; set PROPERTY_REPO_ROOT: " + path);
        var web = await File.ReadAllTextAsync(webListingPath, cancellationToken);
        var mobile = await File.ReadAllTextAsync(mobilePath, cancellationToken);
        var screen = await File.ReadAllTextAsync(mobileScreenPath, cancellationToken);
        Check(web.Contains("export type RorExtractState = 'ExtractMatched' | 'NotAssessed' | 'Unavailable';", StringComparison.Ordinal)
              && web.Contains("export function describeRorExtractBoundary(summary: RorExtractSummary): string {", StringComparison.Ordinal)
              && web.Contains("Unavailable revenue records do not establish ownership or title status.", StringComparison.Ordinal)
              && web.Contains("Synthetic 7/12 / Property Card revenue extract preview", StringComparison.Ordinal)
              && web.Contains("rorExtractLabel", StringComparison.Ordinal),
              "web listing RoR badge keeps the tri-state boundary, canonical extractKind and no-title copy");
        Check(mobile.Contains("export interface SyntheticRorExtractInput {", StringComparison.Ordinal)
              && mobile.Contains("SYNTHETIC_ROR_PRESET_INPUTS", StringComparison.Ordinal)
              && mobile.Contains("surveyGatNumber", StringComparison.Ordinal)
              && mobile.Contains("mutationEntryNumber", StringComparison.Ordinal)
              && mobile.Contains("potKharabaUncultivable", StringComparison.Ordinal)
              && mobile.Contains("revenueAssessmentDescription", StringComparison.Ordinal)
              && mobile.Contains("occupantClass", StringComparison.Ordinal)
              && mobile.Contains("extractDateStatus", StringComparison.Ordinal),
              "mobile adapter RoR extract input keeps the accepted field names and tri-state extract date status");
        Check(mobile.Contains("Agricultural assessment: Rs. 140/yr (Land Revenue)", StringComparison.Ordinal)
              && mobile.Contains("0.10 Hectare Pot-Kharaba (Class A)", StringComparison.Ordinal)
              && mobile.Contains("Non-agricultural assessment pending", StringComparison.Ordinal)
              && mobile.Contains("0.25 Hectare Pot-Kharaba (Class B)", StringComparison.Ordinal),
              "mobile RoR preset values match the accepted revenue fixture assessment/pot-kharaba copy");
        Check(screen.Contains("RoR / 7-12 mutation entries record fiscal revenue liability only, NEVER clean or marketable legal title.", StringComparison.Ordinal)
              && screen.Contains("Missing or unverified extract dates fail closed to Unavailable and are never verified as of today.", StringComparison.Ordinal)
              && screen.Contains("Mutation Entry No. 4812", StringComparison.Ordinal)
              && screen.Contains("Objection registered under MLRC s.150", StringComparison.Ordinal)
              && screen.Contains("No digitized mutation entry available", StringComparison.Ordinal)
              && screen.Contains("Unavailable / Unverified (Missing extract date)", StringComparison.Ordinal),
              "mobile RoR screen keeps the no-clean-title, missing-date fail-closed and objection boundary copy");
        var differences = contract["consumerDifferences"]!.AsObject();
        Check(differences.Count == 3
              && new[] { "web", "mobile", "locale" }.All(key =>
                  !string.IsNullOrWhiteSpace(Text(differences[key]))),
              "web/mobile/locale consumer differences are documented with reconciliation");

        // ---- Contract example helpers and recursive JSON predicates. ----
        var examples = contract["exactExamples"]!.AsArray().Select(node => node!.AsObject())
            .ToDictionary(node => node["id"]!.GetValue<string>(), StringComparer.Ordinal);
        JsonObject Example(string id) => examples[id];
        JsonObject Payload(string id) => Example(id)["payload"]!.AsObject();
        bool IsRequest(string id) => Example(id)["direction"]?.GetValue<string>() == "request";

        // The exactExamples paraphrase legal disclosures and list a subset of
        // pendingHumanGates. Canonical values are asserted separately from the
        // authoritative legalBoundaryDisclosures/constraints on every success
        // response, so golden comparison tolerates only those two known areas.
        bool Subset(JsonNode? actual, JsonNode? expected, bool inDisclosures = false)
        {
            if (expected is null) return actual is null;
            if (expected is JsonObject expectedObject)
            {
                if (actual is not JsonObject actualObject) return false;
                foreach (var pair in expectedObject)
                {
                    if (!actualObject.TryGetPropertyValue(pair.Key, out var value)) return false;
                    if (pair.Key == "pendingHumanGates"
                        && pair.Value is JsonArray expectedGates && value is JsonArray actualGates)
                    {
                        var present = actualGates.Select(gate => gate?.GetValue<string>())
                            .ToHashSet(StringComparer.Ordinal);
                        if (!expectedGates.All(gate => present.Contains(gate?.GetValue<string>()))) return false;
                        continue;
                    }
                    if (!Subset(value, pair.Value, inDisclosures || pair.Key == "disclosures")) return false;
                }
                return true;
            }
            if (expected is JsonArray expectedArray)
            {
                if (actual is not JsonArray actualArray) return false;
                return expectedArray.Count == actualArray.Count
                       && expectedArray.Zip(actualArray).All(pair => Subset(pair.Second, pair.First, inDisclosures));
            }
            if (inDisclosures) return true;
            return actual is not null && JsonNode.DeepEquals(actual.DeepClone(), expected.DeepClone());
        }

        var forbidden = RecordOfRightsLimits.ForbiddenResponseFields
            .ToHashSet(StringComparer.Ordinal);
        string[] ForbiddenKeys(JsonNode? node)
        {
            var found = new SortedSet<string>(StringComparer.Ordinal);
            void Walk(JsonNode? current)
            {
                if (current is JsonObject obj)
                    foreach (var pair in obj)
                    {
                        if (forbidden.Contains(pair.Key)) found.Add(pair.Key);
                        Walk(pair.Value);
                    }
                else if (current is JsonArray array)
                    foreach (var value in array) Walk(value);
            }
            Walk(node);
            return found.ToArray();
        }

        void AssertNoLeak(string body, string label)
        {
            foreach (var marker in new[] { "Exception", "StackTrace", "services/property-api",
                                           "Microsoft.AspNetCore", "ConnectionString" })
                Check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
        }

        async Task<(HttpStatusCode Status, JsonObject? Json, string Body)> GetAsync(
            string path, Action<HttpRequestMessage>? decorate = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            decorate?.Invoke(request);
            using var response = await client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            JsonObject? parsed = null;
            try { parsed = JsonNode.Parse(body)?.AsObject(); }
            catch (JsonException) { /* bounded non-JSON failure asserted by the caller */ }
            return (response.StatusCode, parsed, body);
        }

        var extractKeys = new[]
        {
            "listingId", "locale", "provenance", "extract", "mutations",
            "disclosures", "pendingHumanGates",
        }.ToHashSet(StringComparer.Ordinal);
        var mutationsKeys = new[]
        {
            "listingId", "locale", "provenance", "coverage", "mutationEntries",
            "disclosures", "pendingHumanGates",
        }.ToHashSet(StringComparer.Ordinal);

        void AssertSuccess(JsonObject json, string label, string op)
        {
            Check(RecordOfRightsLimits.SupportedLocales.Contains(Text(json["locale"]) ?? string.Empty, StringComparer.Ordinal),
                  label + " locale stays in the accepted en|mr vocabulary");
            Check(json.Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal)
                      .SetEquals(op == RecordOfRightsLimits.OperationExtract ? extractKeys : mutationsKeys),
                  label + " exposes exactly the accepted success envelope keys");
            Check(json["error"] is null && json["boundary"] is null
                  && json["sourceFixtureId"] is null && json["outcome"] is null,
                  label + " success carries no error or internal boundary/fixture field");
            Check(ForbiddenKeys(json).Length == 0, label + " carries no forbidden private field at any depth");
            var prov = json["provenance"]!.AsObject();
            Check(prov["kind"]?.GetValue<string>() == RecordOfRightsLimits.SyntheticProvenanceKind
                  && prov["notLive"]?.GetValue<bool>() == true
                  && prov["sourceRightsStatus"]?.GetValue<string>() == RecordOfRightsLimits.SourceRightsNotApproved
                  && prov["sourceRightsApproved"] is null,
                  label + " keeps the synthetic provenance marker without the internal boolean");
            Check(json["pendingHumanGates"]!.AsArray().Select(gate => gate!.GetValue<string>())
                      .SequenceEqual(RecordOfRightsLimits.PendingHumanGates),
                  label + " lists the unchanged closed pending human gates");
            var disclosures = json["disclosures"]!.AsObject();
            foreach (var key in new[]
                     {
                         "maharashtraLandRevenueCodeNotice", "fiscalLiabilityNotice", "noCleanTitleGuarantee",
                         "surveyBoundaryNotice", "anonymizationNotice", "syntheticOnlyNotice", "provenanceOnlyNotice",
                     })
                Check(Text(disclosures[key]) == Text(authoritativeDisclosures[key]),
                      label + " carries the verbatim legal boundary copy for " + key);
            if (disclosures.TryGetPropertyValue("unavailableNotice", out var unavailable))
                Check(Text(unavailable) == Text(authoritativeDisclosures["unavailableNotice"]),
                      label + " carries the canonical unavailable notice when present");
            Check(!disclosures.ContainsKey("clearTitle") && !json.ContainsKey("titleVerified"),
                  label + " never asserts title or certification conclusions");

            if (op == RecordOfRightsLimits.OperationExtract)
            {
                var extract = json["extract"]!.AsObject();
                var state = Text(extract["state"]);
                Check(state == RecordOfRightsLimits.ExtractAvailable
                      || state == RecordOfRightsLimits.ExtractUnavailable,
                      label + " extract state is in the closed AVAILABLE|UNAVAILABLE vocabulary");
                Check(Text(extract["extractDateStatus"]) == state,
                      label + " extractDateStatus agrees with the extract state");
                if (state == RecordOfRightsLimits.ExtractUnavailable)
                    Check(extract["extractDate"] is null,
                          label + " unavailable extract keeps a null date, never today or zero");
                var area = extract["cultivableArea"]!.AsObject();
                var guntha = Int(area["guntha"]);
                if (guntha is null)
                    Check(area["sqFt"] is null && area["acreNumerator"] is null && area["acreDenominator"] is null,
                          label + " missing cultivable area keeps all derived fields null, never a false zero");
                else
                    Check(Long(area["sqFt"]) == (long)guntha.Value * RecordOfRightsLimits.SqFtPerGuntha
                          && Int(area["acreNumerator"]) == guntha.Value
                          && Int(area["acreDenominator"]) == RecordOfRightsLimits.GunthaPerAcre
                          && Text(area["unitSource"]) == RecordOfRightsLimits.AreaUnitSource,
                          label + " cultivable area conversions are exact with a single unit source");
                var role = Text(extract["occupantRole"]);
                Check(role is not null && RecordOfRightsLimits.OccupantRoles.Contains(role, StringComparer.Ordinal)
                      && !string.IsNullOrWhiteSpace(Text(extract["occupantRoleLabel"]))
                      && OccupantRolesCatalog.ByCode(role) is not null,
                      label + " occupant is a closed anonymized role code with a localized label");
                foreach (var mutation in json["mutations"]!.AsArray())
                    AssertIndicator(mutation!.AsObject(), label);
            }
            else
            {
                var coverage = json["coverage"]!.AsObject();
                var state = Text(coverage["state"]);
                Check(state == RecordOfRightsLimits.CoverageRecorded
                      || state == RecordOfRightsLimits.CoverageZero
                      || state == RecordOfRightsLimits.CoverageUnavailable,
                      label + " coverage stays in the closed tri-state vocabulary");
                var entries = json["mutationEntries"];
                if (state == RecordOfRightsLimits.CoverageUnavailable)
                    Check(entries is null,
                          label + " unavailable coverage emits null mutationEntries, never verified-empty");
                else if (entries is JsonArray entryArray)
                    foreach (var entry in entryArray)
                        AssertIndicator(entry!.AsObject(), label);
            }
        }

        void AssertIndicator(JsonObject entry, string label)
        {
            var status = Text(entry["status"]);
            Check(status is not null && RecordOfRightsLimits.MutationStatuses.Contains(status, StringComparer.Ordinal),
                  label + " mutation status stays in the closed catalog");
            if (status is null) return;
            var definition = MutationStatusCatalog.Catalog[status];
            var indicator = entry["nonColorIndicator"]!.AsObject();
            Check(Text(indicator["symbol"]) == definition.Indicator.Symbol
                  && Text(indicator["shape"]) == definition.Indicator.Shape
                  && Text(indicator["textLabel"]) == definition.Indicator.TextLabel
                  && Text(indicator["ariaLabel"]) == definition.Indicator.AriaLabel
                  && indicator["colorAlone"]?.GetValue<bool>() == false,
                  label + " mutation indicator exposes non-color symbol/shape/text/aria labels");
            Check(status != RecordOfRightsLimits.MutationPencilObjection
                  || !string.IsNullOrWhiteSpace(Text(entry["objectionNotice"])),
                  label + " a pencil objection carries its non-certification notice");
            Check(status == RecordOfRightsLimits.MutationCertified
                  || !new[] { "clear title", "verified ownership", "no litigation" }
                      .Any(phrase => (Text(indicator["ariaLabel"]) ?? string.Empty)
                          .Contains(phrase, StringComparison.OrdinalIgnoreCase)),
                  label + " a non-certified entry never asserts title or litigation conclusions");
        }

        // ---- Pair accepted request examples with their golden responses. ----
        // The exactExamples pair only three requests with a golden response;
        // extract-request-mr intentionally has none because marathi copy is
        // draft-pending human review and differs from the english golden.
        var goldenPairs = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["extract-request-available"] = "extract-response-available",
            ["mutations-request-dispute"] = "mutations-response-dispute",
            ["extract-request-unavailable"] = "extract-response-unavailable",
        };

        var baseOutcomes = new Dictionary<string, (HttpStatusCode Status, JsonObject Json, string Body)>(StringComparer.Ordinal);
        foreach (var id in examples.Keys.Where(IsRequest).OrderBy(key => key, StringComparer.Ordinal))
        {
            var example = Example(id);
            var expect = example["expect"]!.AsObject();
            var payload = example["payload"]!.AsObject();
            var query = payload["query"]!.AsObject();
            var listingId = Text(query["listingId"]) ?? string.Empty;
            var op = example["op"]!.GetValue<string>();
            var route = op == RecordOfRightsLimits.OperationExtract ? ExtractRoute : MutationsRoute;
            var path = route + "?" + BuildQuery(query);
            var result = await GetAsync(path, request =>
            {
                if (payload["headers"] is JsonObject headers)
                    foreach (var header in headers)
                        request.Headers.TryAddWithoutValidation(header.Key, Text(header.Value) ?? string.Empty);
            });
            if (result.Json is null) throw new InvalidOperationException(id + " returned a non-JSON body");
            baseOutcomes[id] = (result.Status, result.Json, result.Body);
            AssertNoLeak(result.Body, id);

            var valid = expect["valid"]!.GetValue<bool>();
            var expectedStatus = (int)(expect["status"]?.GetValue<int>() ?? (valid ? 200 : 400));
            Check((int)result.Status == expectedStatus, id + " returns the accepted bounded HTTP status");
            Check(ForbiddenKeys(result.Json).Length == 0, id + " carries no forbidden private field at any depth");

            if (!valid)
            {
                var error = result.Json["error"]!.AsObject();
                Check(result.Json.Count == 1 && error.Count == 3,
                      id + " rejected response is only a three-field error envelope");
                Check(Text(error["code"]) == Text(expect["code"]),
                      id + " reports the accepted closed-set code");
                Check(error["clientSafe"]?.GetValue<bool>() == true
                      && !string.IsNullOrWhiteSpace(Text(error["message"])),
                      id + " uses a bounded client-safe message");
                if (listingId.Length > 0 && !listingId.Contains('-'))
                    Check(!result.Body.Contains(listingId, StringComparison.Ordinal),
                          id + " does not echo the rejected hostile identifier");
            }
            else
            {
                AssertSuccess(result.Json, id, op);
                if (goldenPairs.TryGetValue(id, out var responseId))
                    Check(Subset(result.Json, Payload(responseId)),
                          id + " accepted wire is a field-for-field superset of its golden");
                if (id == "extract-request-mr")
                    Check(Text(result.Json["locale"]) == RecordOfRightsLimits.LocaleMarathi
                          && Text(result.Json["extract"]!["occupantRoleLabel"]) ==
                             "भोगवटदार वर्ग-१",
                          "mr-IN normalizes to the mr locale with a draft marathi occupant label");
            }
        }

        // ---- Forged headers cannot alter the contract or grant a principal. ----
        void Forge(HttpRequestMessage request)
        {
            request.Headers.Add("x-app-slug", "debt-free");
            request.Headers.Add("x-client-platform", "react-native");
            request.Headers.Add("x-permissions", "property:research:read");
            request.Headers.Add("x-device-id", "forged-device");
            request.Headers.TryAddWithoutValidation("Authorization", "Bearer forged");
        }

        var baselineExtract = baseOutcomes["extract-request-available"].Json;
        var forgedExtract = await GetAsync(
            ExtractRoute + "?listingId=ror-pune-haveli-142&lang=en", Forge);
        Check(forgedExtract.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(forgedExtract.Json, baselineExtract.DeepClone()),
              "forged principal/app/entitlement headers do not alter a valid extract response");
        var baselineMutations = baseOutcomes["mutations-request-dispute"].Json;
        var forgedMutations = await GetAsync(
            MutationsRoute + "?listingId=ror-pune-maval-205&lang=mr-IN&includeHistory=true", Forge);
        Check(forgedMutations.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(forgedMutations.Json, baselineMutations.DeepClone()),
              "forged headers do not alter a valid mutation-register response");
        if (hasPrincipalAsync is not null)
            Check(!await hasPrincipalAsync(),
                  "default access adapter still denies a principal after forged RoR headers");
        var forgedPrivate = await GetAsync(
            ExtractRoute + "?listingId=ror-pune-haveli-142&lang=en&occupantAadhaar=forged-id", Forge);
        Check(forgedPrivate.Status == HttpStatusCode.BadRequest
              && Text(forgedPrivate.Json?["error"]?["code"]) == RecordOfRightsErrorCodes.PrivateFieldsPresent
              && !forgedPrivate.Body.Contains("occupantAadhaar", StringComparison.Ordinal)
              && !forgedPrivate.Body.Contains("forged-id", StringComparison.Ordinal),
              "forged headers cannot bypass private-field rejection and never echo the private value");
        Check(ForbiddenKeys(forgedExtract.Json).Length == 0 && ForbiddenKeys(forgedMutations.Json).Length == 0,
              "forged-header responses carry no forbidden private field");

        // ---- Previously accepted neighbouring routes remain unchanged. ----
        foreach (var path in new[]
                 {
                     "/property/foundation", "/property/preview/listings/listing-1",
                     "/property/preview/search", "/property/preview/localities",
                     "/property/preview/registry/transactions?listingId=fixture-pune-flat-01",
                     "/property/preview/locale/catalog",
                 })
        {
            var response = await GetAsync(path);
            var parsed = response.Body.Length == 0 ? null : JsonNode.Parse(response.Body)?.AsObject();
            Check(response.Status == HttpStatusCode.OK && parsed is not null && parsed.Count > 0,
                  "previously accepted route unchanged and JSON: " + path);
            AssertNoLeak(response.Body, path);
        }
        foreach (var neighbour in new[]
                 { "/property/preview/inquiries/validate", "/property/preview/seller-draft/validate" })
        {
            using var content = new StringContent("{}", Encoding.UTF8, "application/json");
            using var neighbourResponse = await client.PostAsync(neighbour, content, cancellationToken);
            Check(neighbourResponse.StatusCode == HttpStatusCode.BadRequest,
                  "previously accepted POST route unchanged: " + neighbour);
        }
        using (var postOnGet = new HttpRequestMessage(HttpMethod.Post, ExtractRoute)
               { Content = new StringContent("{}", Encoding.UTF8, "application/json") })
        using (var postResponse = await client.SendAsync(postOnGet, cancellationToken))
            Check(postResponse.StatusCode != HttpStatusCode.OK,
                  "POST is not a successful read on the accepted GET extract route");
        var repeat = await GetAsync(ExtractRoute + "?listingId=ror-pune-haveli-142&lang=en");
        Check(JsonNode.DeepEquals(repeat.Json, baselineExtract.DeepClone()),
              "an identical repeat request yields an identical stateless RoR response");

        // ---- Non-vacuity: the compatibility predicates can actually fail. ----
        var tampered = (JsonObject)baselineExtract.DeepClone();
        tampered["extract"]!["surveyGatNumber"] = "TAMPERED";
        Check(!Subset(tampered, Payload("extract-response-available")),
              "non-vacuity: schema comparison detects a tampered survey/gat number");
        var planted = (JsonObject)baselineExtract.DeepClone();
        planted["provenance"]!["identityNumber"] = "forged-identity";
        Check(ForbiddenKeys(planted).Contains("identityNumber", StringComparer.Ordinal),
              "non-vacuity: the recursive key walk detects a private field nested in provenance");
        var tamperedIndicator = (JsonObject)baselineMutations.DeepClone();
        tamperedIndicator["mutationEntries"]![0]!["nonColorIndicator"]!["colorAlone"] = true;
        Check(!Subset(tamperedIndicator, Payload("mutations-response-dispute")),
              "non-vacuity: schema comparison detects a color-alone indicator");

        return checks;
    }

    private static bool FixtureMatches(JsonObject node, RorFixture fixture)
    {
        var area = node["cultivableArea"]!.AsObject();
        var entries = node["mutationEntries"]!.AsArray();
        if (Text(node["district"]) != fixture.District
            || Text(node["village"]) != fixture.Village
            || Text(node["taluka"]) != fixture.Taluka
            || Text(node["surveyGatNumber"]) != fixture.SurveyGatNumber
            || Text(node["hissaNumber"]) != fixture.HissaNumber
            || Int(area["guntha"]) != fixture.Guntha
            || Long(area["sqFt"]) != fixture.SqFt
            || Int(area["acreNumerator"]) != fixture.AcreNumerator
            || Int(area["acreDenominator"]) != fixture.AcreDenominator
            || Text(area["potKharaba"]) != fixture.PotKharaba
            || Text(node["occupantRole"]) != fixture.OccupantRole
            || Long(node["aakarAssessmentInr"]) != fixture.AakarAssessmentInr
            || Text(node["aakarPeriod"]) != fixture.AakarPeriod
            || Text(node["aakarDescription"]) != fixture.AakarDescription
            || Text(node["extractDate"]) != fixture.ExtractDate
            || Text(node["extractState"]) != fixture.ExtractState
            || Text(node["extractDateNotice"]) != fixture.ExtractDateNotice
            || entries.Count != fixture.MutationEntries.Count) return false;
        for (var index = 0; index < entries.Count; index++)
        {
            var entry = entries[index]!.AsObject();
            var source = fixture.MutationEntries[index];
            if (Text(entry["entryNumber"]) != source.EntryNumber
                || Text(entry["status"]) != source.Status
                || Text(entry["summary"]) != source.Summary) return false;
        }
        return true;
    }

    private static string BuildQuery(JsonObject query)
    {
        var parts = new List<string>();
        foreach (var (key, value) in query)
        {
            var kind = value?.GetValueKind();
            string scalar = kind switch
            {
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                JsonValueKind.String => value!.GetValue<string>(),
                JsonValueKind.Null or null => string.Empty,
                _ => value!.ToJsonString(),
            };
            if (string.Equals(key, RecordOfRightsLimits.FieldIncludeHistory, StringComparison.Ordinal)
                && kind == JsonValueKind.String)
                scalar = "\"" + scalar + "\"";
            parts.Add(Uri.EscapeDataString(key) + "=" + Uri.EscapeDataString(scalar));
        }
        return string.Join("&", parts);
    }

    private static string? Text(JsonNode? node) => node?.GetValue<string>();

    private static int? Int(JsonNode? node) => node is null ? null : node.GetValue<int>();

    private static long? Long(JsonNode? node) => node is null ? null : node.GetValue<long>();

    private static string ResolveRepoRoot(string markerRelativePath)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (!string.IsNullOrWhiteSpace(repoRoot)) return repoRoot!;
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(
                   dir.FullName, markerRelativePath.Replace('/', Path.DirectorySeparatorChar))))
            dir = dir.Parent;
        return dir?.FullName
               ?? throw new InvalidOperationException("NET066 RoR contract not found; set PROPERTY_REPO_ROOT");
    }
}
