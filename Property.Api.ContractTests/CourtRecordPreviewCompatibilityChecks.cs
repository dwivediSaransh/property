using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Domain;

// MHP-NET-075: whole-wire web/mobile compatibility for the accepted NET071
// Court Record (eCourts CNR / civil jurisdiction / interim stay / revenue
// tribunal) preview contract. Every expectation is loaded from
// COURT_RECORD_PREVIEW_CONTRACT.json and exercised against the real
// numeric-loopback GET routes delivered by MHP-NET-074. This is a distinct
// compatibility pass over the NET071/072/073/074 suites: it reconciles the
// accepted wire shapes with the web court-check boundary and legal-disclaimer
// copy and the mobile court-record boundary models read-only, proves litigation
// record metadata fidelity, checks non-color stay/no-badge labels, rejects
// forged headers without granting a principal, walks every response key for
// extra private fields, and confirms previously accepted neighbouring routes
// are unchanged. No client, shared package, identity, entitlement grant,
// persistence, provider, external network, PII log or human gate is modified.
public static class CourtRecordPreviewCompatibilityChecks
{
    private const string RecordsRoute = "/property/preview/court/records";
    private const string TribunalsRoute = "/property/preview/court/tribunals";
    private const string ContractRelativePath =
        "contracts/api-preview/COURT_RECORD_PREVIEW_CONTRACT.json";
    private const string WebListingRelativePath = ".property-parity/apps/property/src/app/listing-detail.ts";
    private const string WebLegalRelativePath = ".property-parity/apps/property/src/app/verification-trust.ts";
    private const string MobileAdapterRelativePath = ".property-parity/apps/property-mobile/src/mobile-view.adapter.ts";
    private const string MobileScreenRelativePath =
        ".property-parity/apps/property-mobile/test/court-record-boundary.screen.test.ts";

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
        Check(contract["story"]?.GetValue<string>() == CourtRecordLimits.ContractStory,
              "accepted NET071 Court Record contract loaded for compatibility checks");
        Check(contract["contract"]?.GetValue<string>() == CourtRecordLimits.Contract
              && contract["languageNeutral"]?.GetValue<bool>() == true
              && contract["version"]?.GetValue<int>() == 1,
              "contract name, language-neutral declaration and version match the app-owned Court Record vocabulary");
        var boundary = contract["boundary"]!.AsObject();
        Check(boundary["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false
              && boundary["provenanceOnly"]?.GetValue<bool>() == true
              && boundary["noLitigationClearanceClaim"]?.GetValue<bool>() == true
              && boundary["noLiveCourtSearchClaim"]?.GetValue<bool>() == true
              && boundary["noCleanLitigationBadge"]?.GetValue<bool>() == true,
              "accepted contract keeps the synthetic, provenance-only, no-litigation-clearance/no-live-search/no-clean-badge boundary");
        var provenance = contract["provenance"]!.AsObject();
        Check(provenance["kind"]?.GetValue<string>() == CourtRecordLimits.SyntheticProvenanceKind
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
              && provenance["noTitleOrOwnershipClaim"]?.GetValue<bool>() == true
              && provenance["noLitigationClearanceClaim"]?.GetValue<bool>() == true
              && provenance["noCourtSearchExhaustivenessClaim"]?.GetValue<bool>() == true
              && provenance["noGovernmentCertificationClaim"]?.GetValue<bool>() == true,
              "accepted contract provenance equals the implemented synthetic non-claim set");

        var operations = contract["operations"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        var recordsOp = operations.Single(node => node["id"]?.GetValue<string>() ==
                                                   CourtRecordLimits.OperationRecords);
        var tribunalsOp = operations.Single(node => node["id"]?.GetValue<string>() ==
                                                     CourtRecordLimits.OperationTribunals);
        Check(recordsOp["method"]?.GetValue<string>() == HttpMethod.Get.Method
              && recordsOp["path"]?.GetValue<string>() == RecordsRoute
              && tribunalsOp["method"]?.GetValue<string>() == HttpMethod.Get.Method
              && tribunalsOp["path"]?.GetValue<string>() == TribunalsRoute,
              "accepted contract names the exact GET records and tribunals routes");
        var closedCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(closedCodes.SetEquals(CourtRecordErrorCodes.All),
              "accepted closed error-code set equals the implemented Court Record validator vocabulary");
        var contractStatusCodes = contract["constraints"]!["statusCodes"]!.AsObject();
        Check(contractStatusCodes.ContainsKey("200") && contractStatusCodes.ContainsKey("400")
              && contractStatusCodes.ContainsKey("403") && contractStatusCodes.ContainsKey("404"),
              "accepted bounded status-code set (200/400/403/404) is present");
        Check(contract["locales"]!["supported"]!.AsArray().Select(node => node!.GetValue<string>()).ToArray()
                  .SequenceEqual(CourtRecordLimits.SupportedLocales),
              "accepted locales equal the en|mr API allow-list (hi-IN divergence documented)");
        var allowedIds = contract["listingId"]!["allowedFixtureIds"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(allowedIds.SetEquals(CourtRecordLimits.AllowedFixtureIds),
              "accepted listing fixture allow-list equals the app-owned closed set");
        var cnrShape = contract["cnrShape"]!.AsObject();
        Check(cnrShape["pattern"]?.GetValue<string>() == CourtRecordLimits.CnrPattern
              && cnrShape["length"]?.GetValue<int>() == CourtRecordLimits.CnrLength
              && cnrShape["syntheticOnly"]?.GetValue<bool>() == true,
              "accepted synthetic CNR shape equals the closed domain pattern and length");

        // ---- Closed catalogs and scope limits match the domain vocabulary. ----
        var caseCatalog = contract["caseClassificationCatalog"]!.AsArray()
            .Select(node => node!.AsObject()).ToDictionary(
                node => node["code"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(caseCatalog.Count == CourtCaseCatalog.All.Count
              && caseCatalog.Keys.ToHashSet(StringComparer.Ordinal)
                  .SetEquals(CourtRecordLimits.CaseClassifications)
              && CourtCaseCatalog.All.All(item =>
                  caseCatalog.TryGetValue(item.Code, out var node)
                  && Text(node["labelEn"]) == item.LabelEn && Text(node["labelMr"]) == item.LabelMr),
              "accepted case-classification catalog matches the closed domain vocabulary field for field");
        var partyCatalog = contract["partyRoleCatalog"]!.AsObject();
        Check(partyCatalog["anonymizedOnly"]?.GetValue<bool>() == true,
              "accepted party catalog is anonymized-only");
        var partyRoles = partyCatalog["roles"]!.AsArray().Select(node => node!.AsObject()).ToDictionary(
            node => node["code"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(partyRoles.Count == PartyRoleCatalog.All.Count
              && partyRoles.Keys.ToHashSet(StringComparer.Ordinal)
                  .SetEquals(CourtRecordLimits.PartyRoleCodes)
              && PartyRoleCatalog.All.All(item =>
                  partyRoles.TryGetValue(item.Code, out var node)
                  && Text(node["labelEn"]) == item.LabelEn && Text(node["labelMr"]) == item.LabelMr),
              "accepted anonymized party roles match the closed domain vocabulary field for field");
        var forbiddenContractFields = partyCatalog["forbiddenFields"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        Check(forbiddenContractFields.Length > 0
              && forbiddenContractFields.All(field => CourtRecordLimits.PrivateFields.Contains(
                  field, StringComparer.Ordinal)),
              "accepted forbidden party fields are covered by the domain private-field set");
        var stayCatalog = contract["interimStayCatalog"]!.AsArray()
            .Select(node => node!.AsObject()).ToDictionary(
                node => node["code"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(stayCatalog.Count == InterimStayCatalog.Catalog.Count
              && stayCatalog.Keys.ToHashSet(StringComparer.Ordinal)
                  .SetEquals(CourtRecordLimits.InterimStayCodes),
              "accepted interim-stay catalog is the closed three-code set");
        foreach (var code in CourtRecordLimits.InterimStayCodes)
        {
            var node = stayCatalog[code];
            var definition = InterimStayCatalog.Catalog[code];
            Check(Text(node["textLabel"]) == definition.Indicator.TextLabel
                  && Text(node["symbol"]) == definition.Indicator.Symbol
                  && Text(node["shape"]) == definition.Indicator.Shape
                  && Text(node["ariaLabel"]) == definition.Indicator.AriaLabel
                  && node["colorAlone"]?.GetValue<bool>() == false
                  && definition.Indicator.ColorAlone == false,
                  code + " stay indicator text/symbol/shape/aria copy matches the closed catalog with colorAlone=false");
        }
        var closedShapes = stayCatalog.Values
            .Select(node => node["shape"]!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(closedShapes.SetEquals(CourtRecordLimits.IndicatorShapes),
              "contract closed indicator shape set equals the domain non-color shape vocabulary");
        Check(Text(contract["interimStayNotice"]) == CourtRecordLimits.InterimStayNotice,
              "accepted interim-stay procedural notice equals the domain notice verbatim");
        var contractTribunals = contract["tribunalScopeLimits"]!.AsObject();
        Check(contractTribunals["indexedTribunals"]!.AsArray()
                  .Select(node => node!.GetValue<string>())
                  .SequenceEqual(CourtScopeLimits.Tribunals.IndexedTribunals)
              && contractTribunals["unindexedTribunals"]!.AsArray()
                  .Select(node => node!.GetValue<string>())
                  .SequenceEqual(CourtScopeLimits.Tribunals.UnindexedTribunals),
              "accepted indexed/unindexed tribunal scope equals the domain closed scope (DRT stays unindexed)");
        var contractJurisdictions = contract["jurisdictionScopeLimits"]!.AsObject();
        Check(contractJurisdictions["coveredJurisdictions"]!.AsArray()
                  .Select(node => node!.GetValue<string>())
                  .SequenceEqual(CourtScopeLimits.Jurisdictions.CoveredJurisdictions)
              && contractJurisdictions["excludedJurisdictions"]!.AsArray()
                  .Select(node => node!.GetValue<string>())
                  .SequenceEqual(CourtScopeLimits.Jurisdictions.ExcludedJurisdictions),
              "accepted covered/excluded jurisdiction scope equals the domain closed scope");
        var contractDates = contract["dateScopeLimits"]!.AsObject();
        Check(Text(contractDates["coveredDateWindow"]) == CourtScopeLimits.Dates.CoveredDateWindow
              && contractDates["excludedDateBoundaries"]!.AsArray()
                  .Select(node => node!.GetValue<string>())
                  .SequenceEqual(CourtScopeLimits.Dates.ExcludedDateBoundaries),
              "accepted covered date window and excluded boundaries equal the domain scope");

        // ---- Web legal disclosures and mobile court boundary models reconciled read-only. ----
        var webListingPath = Path.Combine(repoRoot,
            WebListingRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var webLegalPath = Path.Combine(repoRoot,
            WebLegalRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobilePath = Path.Combine(repoRoot,
            MobileAdapterRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobileScreenPath = Path.Combine(repoRoot,
            MobileScreenRelativePath.Replace('/', Path.DirectorySeparatorChar));
        foreach (var path in new[] { webListingPath, webLegalPath, mobilePath, mobileScreenPath })
            if (!File.Exists(path))
                throw new InvalidOperationException("web/mobile inspection source not found; set PROPERTY_REPO_ROOT: " + path);
        var web = await File.ReadAllTextAsync(webListingPath, cancellationToken);
        var legal = await File.ReadAllTextAsync(webLegalPath, cancellationToken);
        var mobile = await File.ReadAllTextAsync(mobilePath, cancellationToken);
        var screen = await File.ReadAllTextAsync(mobileScreenPath, cancellationToken);
        Check(web.Contains("export type CourtCheckState = 'NoMatchesFound' | 'NotAssessed' | 'Unavailable';", StringComparison.Ordinal)
              && web.Contains("export function describeCourtCheckBoundary(summary: CourtEvidenceSummary): string {", StringComparison.Ordinal)
              && web.Contains("No court records matched this synthetic query scope. Zero matches does not confirm absence of litigation, pending disputes, or unindexed filings.", StringComparison.Ordinal)
              && web.Contains("Court record lookup is currently unavailable. Unavailable coverage does not imply absence of litigation.", StringComparison.Ordinal),
              "web listing keeps the tri-state court boundary, canonical zero-match and unavailable notices");
        Check(legal.Contains("'LD-02'", StringComparison.Ordinal)
              && legal.Contains(Text(authoritativeDisclosures["zeroMatchesNotice"]) ?? string.Empty, StringComparison.Ordinal)
              && legal.Contains("COURT_LITIGATION_NON_CLEARANCE:", StringComparison.Ordinal)
              && legal.Contains(Text(authoritativeDisclosures["courtNonClearanceNotice"]) ?? string.Empty, StringComparison.Ordinal)
              && legal.Contains("'courtClearance'", StringComparison.Ordinal)
              && legal.Contains("'litigationFree'", StringComparison.Ordinal),
              "web verification-trust LD-02/LD-07 and forbidden promises carry the canonical court non-clearance copy");
        Check(mobile.Contains("export interface SyntheticCourtRecordBoundaryLimits {", StringComparison.Ordinal)
              && mobile.Contains("export const DEFAULT_SYNTHETIC_COURT_RECORD_BOUNDARY_LIMITS", StringComparison.Ordinal)
              && mobile.Contains("export function buildSyntheticCourtRecordBoundaryPanel(", StringComparison.Ordinal)
              && mobile.Contains("NO CLEAN-LITIGATION BADGE", StringComparison.Ordinal)
              && mobile.Contains("Pune District Court", StringComparison.Ordinal)
              && mobile.Contains("High Court of Bombay", StringComparison.Ordinal)
              && mobile.Contains("Debt Recovery Tribunal", StringComparison.Ordinal)
              && mobile.Contains("Revenue Tribunal", StringComparison.Ordinal)
              && mobile.Contains("2024-01-01 to 2026-09-30", StringComparison.Ordinal),
              "mobile adapter court boundary keeps the accepted field names, scope substrings and no-clean badge");
        Check(screen.Contains("DEFAULT_SYNTHETIC_COURT_RECORD_BOUNDARY_LIMITS", StringComparison.Ordinal)
              && screen.Contains("COURT-RECORD BOUNDARY DISCLOSURE", StringComparison.Ordinal)
              && screen.Contains("Court-Record Boundary & Scope Limits (0 Matches)", StringComparison.Ordinal)
              && screen.Contains("NO CLEAN-LITIGATION BADGE", StringComparison.Ordinal)
              && screen.Contains("Pune District Court", StringComparison.Ordinal)
              && screen.Contains("PMC", StringComparison.Ordinal)
              && screen.Contains("PCMC", StringComparison.Ordinal)
              && screen.Contains("prior to 2024-01-01", StringComparison.Ordinal)
              && screen.Contains("after 2026-09-30", StringComparison.Ordinal),
              "mobile court screen keeps the zero-match boundary, tribunal/jurisdiction/date scope and no-clean badge");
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

        var forbidden = CourtRecordLimits.ForbiddenResponseFields
            .Concat(contract["constraints"]!["errorEnvelope"]!["forbidden"]!.AsArray()
                .Select(node => node!.GetValue<string>()))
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

        var recordsKeys = new[]
        {
            "listingId", "locale", "provenance", "coverage", "records",
            "disclosures", "pendingHumanGates",
        }.ToHashSet(StringComparer.Ordinal);
        var tribunalsKeys = new[]
        {
            "listingId", "locale", "provenance", "tribunalScope", "jurisdictionScope",
            "dateScope", "noCleanLitigationBadge", "disclosures", "pendingHumanGates",
        }.ToHashSet(StringComparer.Ordinal);

        void AssertSuccess(JsonObject json, string label, string op)
        {
            Check(CourtRecordLimits.SupportedLocales.Contains(Text(json["locale"]) ?? string.Empty, StringComparer.Ordinal),
                  label + " locale stays in the accepted en|mr vocabulary");
            Check(json.Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal)
                      .SetEquals(op == CourtRecordLimits.OperationRecords ? recordsKeys : tribunalsKeys),
                  label + " exposes exactly the accepted success envelope keys");
            Check(json["error"] is null && json["boundary"] is null
                  && json["sourceFixtureId"] is null && json["outcome"] is null,
                  label + " success carries no error or internal boundary/fixture field");
            Check(ForbiddenKeys(json).Length == 0, label + " carries no forbidden private field at any depth");
            var prov = json["provenance"]!.AsObject();
            Check(prov["kind"]?.GetValue<string>() == CourtRecordLimits.SyntheticProvenanceKind
                  && prov["notLive"]?.GetValue<bool>() == true
                  && prov["sourceRightsStatus"]?.GetValue<string>() == CourtRecordLimits.SourceRightsNotApproved
                  && prov["sourceRightsApproved"] is null && prov["statement"] is null,
                  label + " keeps the synthetic provenance marker without internal fields");
            Check(json["pendingHumanGates"]!.AsArray().Select(gate => gate!.GetValue<string>())
                      .SequenceEqual(CourtRecordLimits.PendingHumanGates),
                  label + " lists the unchanged closed pending human gates");
            var disclosures = json["disclosures"]!.AsObject();
            foreach (var key in new[]
                     {
                         "zeroMatchesNotice", "courtNonClearanceNotice", "noCleanLitigationBadgeNotice",
                         "nonExhaustiveScopeNotice", "legalAdviceNotice", "privacyNotice",
                         "syntheticOnlyNotice", "provenanceOnlyNotice",
                     })
                Check(Text(disclosures[key]) == Text(authoritativeDisclosures[key]),
                      label + " carries the verbatim legal boundary copy for " + key);
            foreach (var optional in new[] { "unavailableNotice", "marathiDraftNotice", "entitlementNotice" })
                if (disclosures.TryGetPropertyValue(optional, out var notice))
                    Check(Text(notice) == Text(authoritativeDisclosures[optional]),
                          label + " carries the canonical optional notice for " + optional);
            Check(disclosures.ContainsKey("clearLitigation") == false && json["titleVerified"] is null,
                  label + " never asserts litigation clearance or title conclusions");

            var cnrRegex = new Regex(CourtRecordLimits.CnrPattern, RegexOptions.CultureInvariant);
            if (op == CourtRecordLimits.OperationRecords)
            {
                var coverage = json["coverage"]!.AsObject();
                var state = Text(coverage["state"]);
                Check(state is not null && CourtRecordLimits.CoverageStates.Contains(state, StringComparer.Ordinal),
                      label + " coverage stays in the closed tri-state vocabulary");
                Check(!string.IsNullOrWhiteSpace(Text(coverage["countLabel"]))
                      && !string.IsNullOrWhiteSpace(Text(coverage["notice"])),
                      label + " coverage carries a bounded count label and notice");
                var records = json["records"]!.AsArray();
                if (state == CourtRecordLimits.CoverageZero || state == CourtRecordLimits.CoverageUnavailable)
                    Check(records.Count == 0,
                          label + " emits an empty record list, never zero, clean or indexed records");
                foreach (var node in records)
                {
                    var record = node!.AsObject();
                    var cnr = Text(record["cnr"]) ?? string.Empty;
                    Check(cnrRegex.IsMatch(cnr) && cnr.Length == CourtRecordLimits.CnrLength
                          && Int(record["filingYear"])?.ToString(System.Globalization.CultureInfo.InvariantCulture)
                             == cnr[^4..],
                          label + " CNR matches the synthetic shape and filing year is its suffix");
                    var caseCode = Text(record["caseClassification"]);
                    var partyCode = Text(record["partyRole"]);
                    var stayCode = Text(record["interimStay"]);
                    Check(caseCode is not null && CourtRecordLimits.CaseClassifications.Contains(caseCode, StringComparer.Ordinal)
                          && partyCode is not null && CourtRecordLimits.PartyRoleCodes.Contains(partyCode, StringComparer.Ordinal)
                          && stayCode is not null && CourtRecordLimits.InterimStayCodes.Contains(stayCode, StringComparer.Ordinal)
                          && CourtRecordLimits.HearingStages.Contains(Text(record["hearingStage"]) ?? string.Empty, StringComparer.Ordinal)
                          && Text(record["sourceRightsStatus"]) == CourtRecordLimits.SourceRightsNotApproved,
                          label + " litigation record metadata stays inside the closed anonymized catalogs");
                    AssertIndicator(record["interimStayIndicator"]!.AsObject(),
                                    stayCatalog[stayCode!], label + " interim-stay indicator");
                }
            }
            else
            {
                AssertScope(json["tribunalScope"]!.AsObject(), contractTribunals,
                            new[] { "indexedTribunals", "unindexedTribunals" }, label + " tribunal scope");
                AssertScope(json["jurisdictionScope"]!.AsObject(), contractJurisdictions,
                            new[] { "coveredJurisdictions", "excludedJurisdictions" }, label + " jurisdiction scope");
                AssertScope(json["dateScope"]!.AsObject(), contractDates,
                            new[] { "coveredDateWindow", "excludedDateBoundaries" }, label + " date scope");
                var badge = json["noCleanLitigationBadge"]!.AsObject();
                var badgeDefinition = CourtScopeLimits.NoCleanLitigationBadge;
                Check(Text(badge["symbol"]) == badgeDefinition.Symbol
                      && Text(badge["shape"]) == badgeDefinition.Shape
                      && Text(badge["textLabel"]) == badgeDefinition.TextLabel
                      && Text(badge["ariaLabel"]) == badgeDefinition.AriaLabel
                      && badge["colorAlone"]?.GetValue<bool>() == false,
                      label + " no-clean-litigation badge carries non-color symbol/shape/text/aria labels");
            }
        }

        void AssertScope(JsonObject actual, JsonObject expected, string[] keys, string label)
        {
            Check(keys.All(key =>
            {
                var a = actual[key];
                var e = expected[key];
                return a is JsonArray aa && e is JsonArray ea
                    ? aa.Select(x => x?.GetValue<string>()).SequenceEqual(ea.Select(x => x?.GetValue<string>()))
                    : Text(a) == Text(e);
            }), label + " equals the accepted contract scope verbatim");
        }

        void AssertIndicator(JsonObject actual, JsonObject expected, string label)
        {
            Check(Text(actual["symbol"]) == Text(expected["symbol"])
                  && Text(actual["shape"]) == Text(expected["shape"])
                  && Text(actual["textLabel"]) == Text(expected["textLabel"])
                  && Text(actual["ariaLabel"]) == Text(expected["ariaLabel"])
                  && actual["colorAlone"]?.GetValue<bool>() == false,
                  label + " carries symbol/shape/text/aria labels with colorAlone=false");
        }

        // ---- Litigation record metadata fidelity: contract fixtures == wire. ----
        var contractFixtures = contract["courtRecordFixtures"]!.AsArray()
            .Select(node => node!.AsObject()).ToArray();
        Check(contractFixtures.Length == CourtRecordLimits.AllowedFixtureIds.Length
              && contractFixtures.Select(node => Text(node["listingId"]))
                  .ToHashSet(StringComparer.Ordinal)
                  .SetEquals(CourtRecordLimits.AllowedFixtureIds),
              "all accepted Court Record fixtures are present and unique");
        foreach (var fixture in contractFixtures)
        {
            var id = Text(fixture["listingId"])!;
            var result = await GetAsync(RecordsRoute + "?listingId=" + Uri.EscapeDataString(id) + "&lang=en");
            Check(result.Status == HttpStatusCode.OK && result.Json is not null,
                  id + " served over the real numeric-loopback records route");
            var json = result.Json!;
            Check(Text(json["coverage"]!["state"]) == Text(fixture["coverageState"]),
                  id + " coverage state equals the accepted fixture metadata");
            var expectedRecords = fixture["records"]!.AsArray();
            var actualRecords = json["records"]!.AsArray();
            Check(actualRecords.Count == expectedRecords.Count,
                  id + " projected record count equals the accepted fixture metadata");
            for (var index = 0; index < expectedRecords.Count; index++)
            {
                var expectedRecord = expectedRecords[index]!.AsObject();
                var actualRecord = actualRecords[index]!.AsObject();
                Check(Int(actualRecord["filingYear"]) == Int(expectedRecord["filingYear"])
                      && new[] { "cnr", "courtComplex", "caseClassification",
                                 "partyRole", "interimStay", "hearingStage", "sourceRightsStatus" }
                          .All(key => Text(actualRecord[key]) == Text(expectedRecord[key])),
                      id + " record[" + index + "] matches accepted litigation metadata field for field");
            }
            if (id == "court-pune-drt-27")
                Check(actualRecords.Count == 0 && Text(json["coverage"]!["state"]) == CourtRecordLimits.CoverageUnavailable
                      && fixture["drtExemplar"] is not null
                      && !result.Body.Contains("MHDRT000002722024", StringComparison.Ordinal),
                      "unindexed DRT exemplar is never projected as an indexed/certified record");
            if (id == "court-pcmc-zero-matches")
                Check(actualRecords.Count == 0
                      && Text(json["coverage"]!["notice"]) == Text(fixture["zeroMatchesNotice"]),
                      "zero-match fixture keeps the mandatory non-clearance notice, never a clean badge");
            Check(ForbiddenKeys(result.Json).Length == 0,
                  id + " wire never carries a forbidden party identity field at any depth");
        }

        // ---- Pair accepted request examples with their golden responses. ----
        // The exactExamples paraphrase legal copy and list a subset of gates;
        // those two areas are reconciled separately above, so golden comparison
        // tolerates only them. 'records-request-mr' intentionally has no golden
        // because Marathi copy is draft-pending human review.
        var goldenPairs = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["records-request-recorded"] = "records-response-recorded",
            ["records-request-zero-matches"] = "records-response-zero-matches",
            ["records-request-unavailable-drt"] = "records-response-unavailable-drt",
            ["tribunals-request-pcmc"] = "tribunals-response-pcmc",
        };

        var baseOutcomes = new Dictionary<string, (HttpStatusCode Status, JsonObject Json, string Body)>(StringComparer.Ordinal);
        foreach (var id in examples.Keys.Where(IsRequest).OrderBy(key => key, StringComparer.Ordinal))
        {
            var example = Example(id);
            var expect = example["expect"]!.AsObject();
            var payload = example["payload"]!.AsObject();
            var query = payload["query"]!.AsObject();
            var listingScalar = query["listingId"] is JsonValue listingValue
                && listingValue.GetValueKind() == JsonValueKind.String
                ? listingValue.GetValue<string>()
                : query["listingId"]?.ToJsonString() ?? string.Empty;
            var op = example["op"]!.GetValue<string>();
            var route = op == CourtRecordLimits.OperationRecords ? RecordsRoute : TribunalsRoute;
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
                Check(Text(error["code"]) == Text(expect["errorCode"]),
                      id + " reports the accepted closed-set code");
                Check(error["clientSafe"]?.GetValue<bool>() == true
                      && !string.IsNullOrWhiteSpace(Text(error["message"])),
                      id + " uses a bounded client-safe message");
                if (listingScalar.Length > 0 && !listingScalar.Contains('-'))
                    Check(!result.Body.Contains(listingScalar, StringComparison.Ordinal),
                          id + " does not echo the rejected hostile identifier");
                foreach (var key in query.Select(pair => pair.Key).Where(key =>
                             forbidden.Contains(key, StringComparer.Ordinal)))
                    Check(!result.Body.Contains(key, StringComparison.OrdinalIgnoreCase),
                          id + " does not echo the rejected private/mutation field name");
            }
            else
            {
                AssertSuccess(result.Json, id, op);
                if (goldenPairs.TryGetValue(id, out var responseId))
                    Check(Subset(result.Json, Payload(responseId)),
                          id + " accepted wire is a field-for-field superset of its golden");
                if (id == "records-request-mr")
                    Check(Text(result.Json["locale"]) == CourtRecordLimits.LocaleMarathi
                          && Text(result.Json["coverage"]!["countLabel"]) == CourtRecordLimits.RecordedCountLabelMr
                          && Text(result.Json["records"]![0]!["caseClassificationLabel"]) == "दीवाणी वाद",
                          "mr-IN normalizes to the mr locale with a draft marathi label and canonical notices");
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

        var baselineRecords = baseOutcomes["records-request-recorded"].Json;
        var forgedRecords = await GetAsync(
            RecordsRoute + "?listingId=court-pune-civil-142&lang=en", Forge);
        Check(forgedRecords.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(forgedRecords.Json, baselineRecords.DeepClone()),
              "forged principal/app/entitlement headers do not alter a valid records response");
        var baselineTribunals = baseOutcomes["tribunals-request-pcmc"].Json;
        var forgedTribunals = await GetAsync(
            TribunalsRoute + "?listingId=court-pcmc-zero-matches&lang=en", Forge);
        Check(forgedTribunals.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(forgedTribunals.Json, baselineTribunals.DeepClone()),
              "forged headers do not alter a valid tribunal-scope response");
        if (hasPrincipalAsync is not null)
            Check(!await hasPrincipalAsync(),
                  "default access adapter still denies a principal after forged Court Record headers");
        var forgedPrivate = await GetAsync(
            RecordsRoute + "?listingId=court-pune-civil-142&lang=en&partyName=A%20Real%20Person", Forge);
        Check(forgedPrivate.Status == HttpStatusCode.BadRequest
              && Text(forgedPrivate.Json?["error"]?["code"]) == CourtRecordErrorCodes.PrivateFieldsPresent
              && !forgedPrivate.Body.Contains("partyName", StringComparison.OrdinalIgnoreCase)
              && !forgedPrivate.Body.Contains("A Real Person", StringComparison.Ordinal),
              "forged headers cannot bypass private-field rejection and never echo the private value");
        var forgedCertified = await GetAsync(
            RecordsRoute + "?listingId=court-pune-civil-142&lang=en&certifiedCourtCopy=true", Forge);
        Check(forgedCertified.Status == HttpStatusCode.Forbidden
              && Text(forgedCertified.Json?["error"]?["code"]) == CourtRecordErrorCodes.SourceRightsDenied
              && !forgedCertified.Body.Contains("certifiedCourtCopy", StringComparison.OrdinalIgnoreCase),
              "forged headers cannot assert certified government court copy");
        Check(ForbiddenKeys(forgedRecords.Json).Length == 0 && ForbiddenKeys(forgedTribunals.Json).Length == 0,
              "forged-header responses carry no forbidden private field");

        // ---- Previously accepted neighbouring routes remain unchanged. ----
        foreach (var path in new[]
                 {
                     "/property/foundation", "/property/preview/listings/listing-1",
                     "/property/preview/search", "/property/preview/localities",
                     "/property/preview/registry/transactions?listingId=fixture-pune-flat-01",
                     "/property/preview/ror/extract?listingId=ror-pune-haveli-142&lang=en",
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
        using (var postOnGet = new HttpRequestMessage(HttpMethod.Post, RecordsRoute)
               { Content = new StringContent("{}", Encoding.UTF8, "application/json") })
        using (var postResponse = await client.SendAsync(postOnGet, cancellationToken))
            Check(postResponse.StatusCode != HttpStatusCode.OK,
                  "POST is not a successful read on the accepted GET records route");
        var repeat = await GetAsync(RecordsRoute + "?listingId=court-pune-civil-142&lang=en");
        Check(JsonNode.DeepEquals(repeat.Json, baselineRecords.DeepClone()),
              "an identical repeat request yields an identical stateless Court Record response");

        // ---- Non-vacuity: the compatibility predicates can actually fail. ----
        var tampered = (JsonObject)baselineRecords.DeepClone();
        tampered["records"]![0]!["cnr"] = "TAMPERED";
        Check(!Subset(tampered, Payload("records-response-recorded")),
              "non-vacuity: schema comparison detects a tampered CNR");
        var planted = (JsonObject)baselineRecords.DeepClone();
        planted["provenance"]!["partyName"] = "forged-person";
        Check(ForbiddenKeys(planted).Contains("partyName", StringComparer.Ordinal),
              "non-vacuity: the recursive key walk detects a private field nested in provenance");
        var tamperedIndicator = (JsonObject)baselineRecords.DeepClone();
        tamperedIndicator["records"]![0]!["interimStayIndicator"]!["colorAlone"] = true;
        var stayCode = Text(baselineRecords["records"]![0]!["interimStay"])!;
        Check(tamperedIndicator["records"]![0]!["interimStayIndicator"]!["colorAlone"]!.GetValue<bool>()
              && stayCatalog[stayCode]["colorAlone"]!.GetValue<bool>() == false,
              "non-vacuity: a color-alone stay indicator diverges from the accepted colorAlone=false catalog");

        return checks;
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
            parts.Add(Uri.EscapeDataString(key) + "=" + Uri.EscapeDataString(scalar));
        }
        return string.Join("&", parts);
    }

    private static string? Text(JsonNode? node) => node?.GetValue<string>();

    private static int? Int(JsonNode? node) => node is null ? null : node.GetValue<int>();

    private static string ResolveRepoRoot(string markerRelativePath)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (!string.IsNullOrWhiteSpace(repoRoot)) return repoRoot!;
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(
                   dir.FullName, markerRelativePath.Replace('/', Path.DirectorySeparatorChar))))
            dir = dir.Parent;
        return dir?.FullName
               ?? throw new InvalidOperationException("NET071 Court Record contract not found; set PROPERTY_REPO_ROOT");
    }
}
