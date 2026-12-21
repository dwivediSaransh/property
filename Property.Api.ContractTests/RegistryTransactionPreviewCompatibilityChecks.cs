using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Domain;

// MHP-NET-065: whole-wire web/mobile compatibility for the accepted NET061
// registry transaction and encumbrance preview contract. Every expectation is
// loaded from REGISTRY_TRANSACTION_PREVIEW_CONTRACT.json and exercised against
// the real numeric-loopback GET routes delivered by MHP-NET-064. This is a
// distinct compatibility pass over the NET062/063/064 suites: it compares
// accepted wire shapes with the web listing verification badge models and the
// mobile registered-consideration/bottom-sheet summary vocabulary read-only,
// proves SRO deed metadata fidelity, checks non-color indicator labels and
// null-not-zero tri-state fidelity, rejects forged headers without granting a
// principal, walks every response key for extra private fields, and confirms
// previously accepted neighbouring routes are unchanged. No client, shared
// package, identity, entitlement grant, persistence, provider, external
// network, PII log or human gate is modified.
public static class RegistryTransactionPreviewCompatibilityChecks
{
    private const string TransactionsRoute = "/property/preview/registry/transactions";
    private const string EncumbranceRoute = "/property/preview/registry/encumbrance";
    private const string ContractRelativePath =
        "contracts/api-preview/REGISTRY_TRANSACTION_PREVIEW_CONTRACT.json";
    private const string WebListingRelativePath = ".property-parity/apps/property/src/app/listing-detail.ts";
    private const string WebTrustRelativePath = ".property-parity/apps/property/src/app/verification-trust.ts";
    private const string WebLocaleRelativePath = ".property-parity/apps/property/src/app/locale.ts";
    private const string MobileAdapterRelativePath = ".property-parity/apps/property-mobile/src/mobile-view.adapter.ts";

    private static string SourceSlice(string source, string startMarker, string endMarker)
    {
        var start = source.IndexOf(startMarker, StringComparison.Ordinal);
        if (start < 0) return "";
        var end = source.IndexOf(endMarker, start + startMarker.Length, StringComparison.Ordinal);
        return end < 0 ? "" : source[start..end];
    }

    private static bool MatchesSource(string source, string pattern) =>
        Regex.IsMatch(source, pattern, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    private static string CatalogText(string source, string key)
    {
        var entries = Regex.Matches(source, Regex.Escape(key) + """\s*:\s*'([^'\r\n]+)'""",
            RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
        return entries.Count == 1 ? entries[0].Groups[1].Value.Trim() : "";
    }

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

        // ---- Accepted contract identity and unchanged provenance boundary. ----
        Check(contract["story"]?.GetValue<string>() == RegistryTransactionLimits.ContractStory,
              "accepted NET061 registry contract loaded for compatibility checks");
        Check(contract["contract"]?.GetValue<string>() == RegistryTransactionLimits.Contract
              && contract["languageNeutral"]?.GetValue<bool>() == true
              && contract["version"]?.GetValue<int>() == 1,
              "contract name, language-neutral declaration and version match the app-owned registry vocabulary");
        var boundary = contract["boundary"]!.AsObject();
        Check(boundary["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false
              && boundary["provenanceOnly"]?.GetValue<bool>() == true
              && boundary["noTitleGuarantee"]?.GetValue<bool>() == true,
              "accepted contract keeps the synthetic, provenance-only, no-title-guarantee boundary");
        var provenance = contract["provenance"]!.AsObject();
        Check(provenance["kind"]?.GetValue<string>() == RegistryTransactionLimits.SyntheticProvenanceKind
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
              && provenance["noTitleOrOwnershipClaim"]?.GetValue<bool>() == true
              && provenance["noGovernmentCertificationClaim"]?.GetValue<bool>() == true,
              "accepted contract provenance equals the implemented synthetic non-claim set");

        var operations = contract["operations"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        var transactionsOp = operations.Single(node => node["id"]?.GetValue<string>() ==
                                                       RegistryTransactionLimits.OperationTransactions);
        var encumbranceOp = operations.Single(node => node["id"]?.GetValue<string>() ==
                                                      RegistryTransactionLimits.OperationEncumbrance);
        Check(transactionsOp["method"]?.GetValue<string>() == HttpMethod.Get.Method
              && transactionsOp["path"]?.GetValue<string>() == TransactionsRoute
              && encumbranceOp["method"]?.GetValue<string>() == HttpMethod.Get.Method
              && encumbranceOp["path"]?.GetValue<string>() == EncumbranceRoute,
              "accepted contract names the exact GET transactions and encumbrance routes");
        var closedCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(closedCodes.SetEquals(RegistryTransactionErrorCodes.All),
              "accepted closed error-code set equals the implemented validator vocabulary");
        Check(contract["locales"]!["supported"]!.AsArray().Select(node => node!.GetValue<string>()).ToArray()
                  .SequenceEqual(RegistryTransactionLimits.SupportedLocales),
              "accepted locales equal the en|mr API allow-list");

        // ---- SRO deed metadata fidelity (contract fixtures == domain fixtures). ----
        var contractSros = contract["sroFixtures"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        Check(contractSros.Length == SroFixtures.All.Count
              && contractSros.All(node =>
              {
                  var code = node["sroCode"]?.GetValue<string>();
                  var fixture = SroFixtures.ByCode(code);
                  return fixture is not null
                         && node["sroOfficeName"]?.GetValue<string>() == fixture.SroOfficeName
                         && node["district"]?.GetValue<string>() == fixture.District
                         && node["taluka"]?.GetValue<string>() == fixture.Taluka
                         && node["state"]?.GetValue<string>() == fixture.State
                         && node["book"]?.GetValue<string>() == fixture.Book
                         && node["jurisdictionNotice"]?.GetValue<string>() == fixture.JurisdictionNotice
                         && node["sourceRightsStatus"]?.GetValue<string>() == fixture.SourceRightsStatus;
              }),
              "all three accepted SRO jurisdiction fixtures match the app-owned deed metadata field for field");
        Check(contractSros.All(node => node["sourceRightsStatus"]?.GetValue<string>() ==
                                       RegistryTransactionLimits.SourceRightsNotApproved),
              "every SRO fixture remains source-rights NOT_APPROVED");

        // ---- Non-color indicator label fidelity against the closed catalog. ----
        var statusCatalog = contract["encumbranceStatusCatalog"]!.AsArray()
            .Select(node => node!.AsObject()).ToDictionary(
                node => node["status"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(statusCatalog.Count == RegistryTransactionLimits.EncumbranceStatuses.Length
              && statusCatalog.Keys.ToHashSet(StringComparer.Ordinal)
                  .SetEquals(RegistryTransactionLimits.EncumbranceStatuses),
              "accepted indicator catalog is the closed four-status set");
        foreach (var status in RegistryTransactionLimits.EncumbranceStatuses)
        {
            var node = statusCatalog[status];
            var definition = EncumbranceIndicators.Catalog[status];
            Check(node["symbol"]?.GetValue<string>() == definition.Indicator.Symbol
                  && node["shape"]?.GetValue<string>() == definition.Indicator.Shape
                  && node["textLabel"]?.GetValue<string>() == definition.Indicator.TextLabel
                  && node["ariaLabel"]?.GetValue<string>() == definition.Indicator.AriaLabel
                  && node["colorAlone"]?.GetValue<bool>() == false
                  && node["explanation"]?.GetValue<string>() == definition.Explanation,
                  status + " indicator symbol/shape/text/aria copy matches the closed catalog with colorAlone=false");
        }
        var nonColor = contract["nonColorAccessibility"]!.AsObject();
        Check(nonColor["closedStatusSet"]!.AsArray().Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal)
                  .SetEquals(RegistryTransactionLimits.EncumbranceStatuses)
              && nonColor["closedShapeSet"]!.AsArray().Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal)
                  .SetEquals(RegistryTransactionLimits.IndicatorShapes),
              "contract closed status and shape sets equal the indicator domain vocabulary");

        // ---- Web verification badges and mobile summary models reconciled read-only. ----
        var webListingPath = Path.Combine(repoRoot, WebListingRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var webTrustPath = Path.Combine(repoRoot, WebTrustRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var webLocalePath = Path.Combine(repoRoot, WebLocaleRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobilePath = Path.Combine(repoRoot, MobileAdapterRelativePath.Replace('/', Path.DirectorySeparatorChar));
        foreach (var path in new[] { webListingPath, webTrustPath, webLocalePath, mobilePath })
            if (!File.Exists(path))
                throw new InvalidOperationException("web/mobile inspection source not found; set PROPERTY_REPO_ROOT: " + path);
        var webListing = await File.ReadAllTextAsync(webListingPath, cancellationToken);
        var webTrust = await File.ReadAllTextAsync(webTrustPath, cancellationToken);
        var webLocale = await File.ReadAllTextAsync(webLocalePath, cancellationToken);
        var mobile = await File.ReadAllTextAsync(mobilePath, cancellationToken);
        Check(webListing.Contains("export type RegistryCoverageState = 'UNAVAILABLE' | 'ZERO_RECORDED' | 'RECORDED_COUNT';", StringComparison.Ordinal)
              && webListing.Contains("export function formatRegistryTransactionSummary(", StringComparison.Ordinal)
              && webListing.Contains("registrationConsideration: number | null;", StringComparison.Ordinal)
              && webListing.Contains("data-registry-transaction-indicator", StringComparison.Ordinal),
              "web listing badge keeps the tri-state coverage, null consideration and non-color indicator hook");
        // Check the bounded source path rather than its historical uppercase presentation copy.
        var registrySummary = SourceSlice(webListing, "export function formatRegistryTransactionSummary(", "export type CourtCheckState");
        var unavailableSummary = SourceSlice(registrySummary, "summary.state === 'UNAVAILABLE'", "summary.state === 'ZERO_RECORDED'");
        var registryBadge = SourceSlice(webTrust, "export function formatVerificationRegistryBadge(", "export interface VerificationCourtSummaryView");
        var unavailableBadge = SourceSlice(registryBadge, "} else {", "return Object.freeze({");
        var english = SourceSlice(webLocale, "export const ENGLISH_DISCOVERY_MESSAGES", "export const DRAFT_MARATHI_DISCOVERY_MESSAGES");
        var marathiStart = webLocale.IndexOf("export const DRAFT_MARATHI_DISCOVERY_MESSAGES", StringComparison.Ordinal);
        var marathi = marathiStart < 0 ? "" : webLocale[marathiStart..];
        const string unavailableKey = "'verification.registryUnavailable'";
        var englishLabel = CatalogText(english, unavailableKey);
        var marathiLabel = CatalogText(marathi, unavailableKey);
        Check(englishLabel.Length > 0
              && marathiLabel.Length > 0
              && !string.Equals(englishLabel, marathiLabel, StringComparison.Ordinal)
              && marathiLabel.Any(ch => ch is >= '\u0900' and <= '\u097F'),
              "web unavailable registry label is defined independently in the English and Marathi catalogs");
        Check(unavailableSummary.Contains("state: 'UNAVAILABLE'", StringComparison.Ordinal)
              && CatalogText(unavailableSummary, "countLabel") == englishLabel
              && unavailableSummary.Contains("never shown as 0 recorded transactions", StringComparison.Ordinal)
              && registryBadge.Contains("formatRegistryTransactionSummary(summary)", StringComparison.Ordinal)
              && registryBadge.Contains("regView.state === 'UNAVAILABLE'", StringComparison.Ordinal)
              && registryBadge.Contains("state: regView.state", StringComparison.Ordinal)
              && registryBadge.Contains("notice: regView.notice", StringComparison.Ordinal)
              && MatchesSource(unavailableBadge, """recordedTransactions\s*=\s*null\s*;[\s\S]*?if\s*\(activeLocale\s*===\s*'mr'\)\s*\{\s*countLabel\s*=\s*getDiscoveryMessage\(\s*'verification\.registryUnavailable'\s*,\s*activeLocale\s*,"""),
              "web unavailable registry coverage keeps a null count, the never-zero notice and the localized label");
        Check(webListing.Contains("""[attr.aria-label]="verificationCard().statusBadgeAriaLabel" """.TrimEnd(), StringComparison.Ordinal)
              && webListing.Contains("""[attr.data-registry-transaction-indicator]="verificationCard().registryBadge.state" """.TrimEnd(), StringComparison.Ordinal)
              && webListing.Contains("""[attr.data-registry-count]="verificationCard().registryBadge.recordedTransactions" """.TrimEnd(), StringComparison.Ordinal)
              && webListing.Contains("{{ verificationCard().registryBadge.countLabel }}", StringComparison.Ordinal)
              && webListing.Contains("{{ verificationCard().registryBadge.notice }}", StringComparison.Ordinal),
              "web template renders the accessible trust label and exposed registry state, nullable count, label and notice without color-only communication");
        Check(mobile.Contains("Pune Sub-Registrar synthetic lookup slot (offline/unavailable fixture)", StringComparison.Ordinal)
              && mobile.Contains("Public registry inspection under Registration Act 1908 s.57 does not authorize contact harvesting.", StringComparison.Ordinal)
              && mobile.Contains("Independent title deeds and Sub-Registrar registered index search remain mandatory.", StringComparison.Ordinal),
              "mobile registry bottom-sheet summary keeps the lawful-inspection and mandatory-title-search notices");
        Check(mobile.Contains("Unavailable (not zero)", StringComparison.Ordinal)
              && mobile.Contains("REGISTERED_CONSIDERATION", StringComparison.Ordinal)
              && mobile.Contains("Advertised prices and registered consideration remain separate.", StringComparison.Ordinal),
              "mobile registered consideration stays purpose-separated and unavailable is never zero");
        var differences = contract["consumerDifferences"]!.AsArray().Select(node => node!.AsObject())
            .ToDictionary(node => node["field"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(differences.Count == 4
              && new[] { "unsupported lang", "registry coverage", "encumbrance indicators", "Index II deed data" }
                  .All(field => differences.TryGetValue(field, out var entry)
                                && !string.IsNullOrWhiteSpace(entry["web"]?.GetValue<string>())
                                && !string.IsNullOrWhiteSpace(entry["mobile"]?.GetValue<string>())
                                && !string.IsNullOrWhiteSpace(entry["reconciliation"]?.GetValue<string>())),
              "four web/mobile consumer differences are documented with reconciliation");

        // ---- Contract example helpers and recursive JSON predicates. ----
        var examples = contract["exactExamples"]!.AsArray().Select(node => node!.AsObject())
            .ToDictionary(node => node["id"]!.GetValue<string>(), StringComparer.Ordinal);
        JsonObject Example(string id) => examples[id];
        JsonObject Payload(string id) => Example(id)["payload"]!.AsObject();

        // Two exactExample disclosure strings abbreviate the authoritative legal
        // copy. Normalize them from legalBoundaryDisclosures so the golden-subset
        // assertion still holds while AssertSuccess checks the verbatim copy.
        var authoritativeDisclosures = contract["legalBoundaryDisclosures"]!.AsObject();
        JsonObject Golden(string id)
        {
            var clone = (JsonObject)Payload(id).DeepClone();
            var disclosures = clone["disclosures"]?.AsObject();
            if (disclosures is not null)
            {
                disclosures["noTitleGuarantee"] = authoritativeDisclosures["noTitleGuarantee"]!.DeepClone();
                disclosures["syntheticOnlyNotice"] = authoritativeDisclosures["syntheticOnlyNotice"]!.DeepClone();
            }
            return clone;
        }
        bool IsRequest(string id) => Example(id)["direction"]?.GetValue<string>() == "request";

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

        var forbidden = RegistryTransactionLimits.ForbiddenResponseFields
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

        var transactionsKeys = new[]
        {
            "listingId", "locale", "provenance", "coverage", "sroJurisdiction",
            "transactions", "disclosures", "pendingHumanGates",
        }.ToHashSet(StringComparer.Ordinal);
        var encumbranceKeys = new[]
        {
            "listingId", "locale", "provenance", "encumbrance", "ecCertificate",
            "considerationAmounts", "reviewStatus", "disclosures", "pendingHumanGates",
        }.ToHashSet(StringComparer.Ordinal);

        // Assertions shared by every successful wire response.
        void AssertSuccess(JsonObject json, string label, bool encumbrance)
        {
            Check(json.Where(pair => pair.Value is not null).Select(pair => pair.Key)
                      .ToHashSet(StringComparer.Ordinal).SetEquals(encumbrance ? encumbranceKeys : transactionsKeys),
                  label + " exposes exactly the accepted non-null response envelope keys");
            Check(ForbiddenKeys(json).Length == 0, label + " carries no forbidden private field at any depth");
            var provenance = json["provenance"]!.AsObject();
            Check(provenance["kind"]?.GetValue<string>() == RegistryTransactionLimits.SyntheticProvenanceKind
                  && provenance["notLive"]?.GetValue<bool>() == true
                  && provenance["sourceRightsApproved"]?.GetValue<bool>() == false,
                  label + " keeps the synthetic provenance marker");
            Check(json["pendingHumanGates"]!.AsArray().Select(node => node!.GetValue<string>())
                      .SequenceEqual(RegistryTransactionLimits.PendingHumanGates),
                  label + " lists the unchanged pending human gates");
            var disclosures = json["disclosures"]!.AsObject();
            Check(disclosures["maharashtraIgrESearchNotice"]?.GetValue<string>() == RegistryTransactionLimits.IgrNotice
                  && disclosures["noTitleGuarantee"]?.GetValue<string>() == RegistryTransactionLimits.NoTitleGuarantee
                  && disclosures["noResultIsNotNoEncumbrance"]?.GetValue<string>() ==
                     RegistryTransactionLimits.NoResultIsNotNoEncumbrance
                  && disclosures["syntheticOnlyNotice"]?.GetValue<string>() == RegistryTransactionLimits.SyntheticOnlyNotice,
                  label + " carries the verbatim legal boundary disclosures");
            Check(!disclosures.ContainsKey("clearTitle") && !json.ContainsKey("titleVerified"),
                  label + " never asserts title or litigation conclusions");

            void AssertSro(JsonNode? sro)
            {
                if (sro is null) return;
                var obj = sro.AsObject();
                var fixture = SroFixtures.ByCode(obj["sroCode"]?.GetValue<string>());
                Check(fixture is not null
                      && obj["sroOfficeName"]?.GetValue<string>() == fixture!.SroOfficeName
                      && obj["district"]?.GetValue<string>() == fixture.District
                      && obj["taluka"]?.GetValue<string>() == fixture.Taluka
                      && obj["state"]?.GetValue<string>() == fixture.State
                      && obj["book"]?.GetValue<string>() == fixture.Book
                      && obj["jurisdictionNotice"]?.GetValue<string>() == fixture.JurisdictionNotice
                      && obj["sourceRightsStatus"]?.GetValue<string>() == fixture.SourceRightsStatus,
                      label + " SRO jurisdiction matches the accepted deed metadata fixture");
            }

            void AssertAmount(JsonObject amount)
            {
                var availability = amount["availability"]?.GetValue<string>();
                Check(amount["currency"]?.GetValue<string>() == RegistryTransactionLimits.ConsiderationCurrency
                      && amount["purpose"]?.GetValue<string>() == RegistryTransactionLimits.ConsiderationPurpose,
                      label + " keeps consideration in the separate INR registered-purpose envelope");
                if (availability != RegistryTransactionLimits.ConsiderationDisclosed)
                    Check(amount["amount"] is null,
                          label + " missing/suppressed consideration is null, never zero");
            }

            if (!encumbrance)
            {
                var coverage = json["coverage"]!.AsObject();
                var state = coverage["state"]?.GetValue<string>();
                var recorded = coverage["recordedTransactions"]?.GetValue<int>();
                Check(RegistryTransactionLimits.CoverageStates.Contains(state ?? string.Empty, StringComparer.Ordinal),
                      label + " coverage state is in the closed tri-state vocabulary");
                if (state == RegistryTransactionLimits.CoverageUnavailable)
                    Check(recorded is null && coverage["countLabel"]?.GetValue<string>() ==
                          RegistryTransactionLimits.UnavailableCountLabel,
                          label + " unavailable coverage keeps a null count and Unavailable label");
                if (state == RegistryTransactionLimits.CoverageZero)
                    Check(recorded == 0 && coverage["countLabel"]?.GetValue<string>() ==
                          RegistryTransactionLimits.ZeroCountLabel,
                          label + " zero recorded is distinct from unavailable with the covered-window label");
                AssertSro(json["sroJurisdiction"]);
                foreach (var deed in json["transactions"]!.AsArray())
                {
                    var d = deed!.AsObject();
                    AssertAmount(d["consideration"]!.AsObject());
                    Check(RegistryTransactionLimits.DeedTypes.Contains(d["deedType"]?.GetValue<string>() ?? string.Empty, StringComparer.Ordinal)
                          && RegistryTransactionLimits.SupportedLocales.Contains(json["locale"]?.GetValue<string>() ?? string.Empty, StringComparer.Ordinal),
                          label + " deed type and locale stay in the closed vocabularies");
                    foreach (var party in d["parties"]!.AsArray())
                        Check(RegistryTransactionLimits.PartyRoles.Contains(party!["role"]?.GetValue<string>() ?? string.Empty, StringComparer.Ordinal)
                              && (party["displayName"]?.GetValue<string>() ?? string.Empty).Contains("redacted", StringComparison.OrdinalIgnoreCase),
                              label + " party is a redacted role label, never an identity");
                }
            }
            else
            {
                var enc = json["encumbrance"]!.AsObject();
                var status = enc["status"]?.GetValue<string>()!;
                var definition = EncumbranceIndicators.Catalog[status];
                var indicator = enc["indicator"]!.AsObject();
                Check(RegistryTransactionLimits.EncumbranceStatuses.Contains(status, StringComparer.Ordinal)
                      && indicator["symbol"]?.GetValue<string>() == definition.Indicator.Symbol
                      && indicator["shape"]?.GetValue<string>() == definition.Indicator.Shape
                      && indicator["textLabel"]?.GetValue<string>() == definition.Indicator.TextLabel
                      && indicator["ariaLabel"]?.GetValue<string>() == definition.Indicator.AriaLabel
                      && indicator["colorAlone"]?.GetValue<bool>() == false,
                      label + " status exposes non-color symbol, shape, text and aria labels");
                Check(!new[] { "clear title", "verified ownership", "no litigation", "title guaranteed" }
                          .Any(phrase => indicator["ariaLabel"]!.GetValue<string>()
                              .Contains(phrase, StringComparison.OrdinalIgnoreCase)),
                      label + " aria label never asserts a title or litigation conclusion");
                Check(enc["explanation"]?.GetValue<string>() == definition.Explanation,
                      label + " explanation matches the closed catalog without inferring discharge");
                var certificate = json["ecCertificate"]!.AsObject();
                Check(RegistryTransactionLimits.EcCoverages.Contains(certificate["coverage"]?.GetValue<string>() ?? string.Empty, StringComparer.Ordinal),
                      label + " EC coverage is in the closed vocabulary");
                AssertSro(certificate["sroJurisdiction"]);
                foreach (var amount in json["considerationAmounts"]!.AsArray())
                    AssertAmount(amount!.AsObject());
            }
        }

        // ---- Pair accepted request examples with their golden responses. ----
        var responseByKey = examples.Values
            .Where(node => node["direction"]?.GetValue<string>() == "response"
                           && node["expect"]!["valid"]!.GetValue<bool>()
                           && node["payload"]!["listingId"] is not null)
            .ToDictionary(
                node => node["op"]!.GetValue<string>() + "|" + node["payload"]!["listingId"]!.GetValue<string>(),
                node => Golden(node["id"]!.GetValue<string>()), StringComparer.Ordinal);

        var baseOutcomes = new Dictionary<string, (HttpStatusCode Status, JsonObject Json, string Body)>(StringComparer.Ordinal);
        foreach (var id in examples.Keys.Where(IsRequest).OrderBy(key => key, StringComparer.Ordinal))
        {
            var example = Example(id);
            var expect = example["expect"]!.AsObject();
            var payload = example["payload"]!.AsObject();
            var query = payload["query"]!.AsObject();
            var listingId = query["listingId"]?.GetValue<string>() ?? string.Empty;
            var lang = query["lang"]?.GetValue<string>();
            var op = example["op"]!.GetValue<string>();
            var path = (op == RegistryTransactionLimits.OperationTransactions ? TransactionsRoute : EncumbranceRoute)
                       + "?listingId=" + Uri.EscapeDataString(listingId)
                       + (lang is null ? string.Empty : "&lang=" + Uri.EscapeDataString(lang));
            var result = await GetAsync(path);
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
                Check(error["code"]?.GetValue<string>() == expect["errorCode"]?.GetValue<string>(),
                      id + " reports the accepted closed-set code");
                Check(error["clientSafe"]?.GetValue<bool>() == true
                      && !string.IsNullOrWhiteSpace(error["message"]?.GetValue<string>()),
                      id + " uses a bounded client-safe message");
                if (listingId.Length > 0 && !listingId.Contains('-'))
                    Check(!result.Body.Contains(listingId, StringComparison.Ordinal),
                          id + " does not echo the rejected hostile identifier");
            }
            else
            {
                AssertSuccess(result.Json, id, op == RegistryTransactionLimits.OperationEncumbrance);
                var key = op + "|" + listingId;
                Check(responseByKey.TryGetValue(key, out var golden), id + " has an accepted paired golden response");
                Check(Subset(result.Json, golden), id + " accepted wire is a field-for-field superset of the golden");
                Check(SameKeys(result.Json, golden) || op == RegistryTransactionLimits.OperationEncumbrance,
                      id + " transactions golden key set is exact");
            }
        }

        // Unpaired unavailable goldens are still driven through the real host.
        foreach (var (op, route, goldenId) in new[]
        {
            (RegistryTransactionLimits.OperationTransactions, TransactionsRoute, "transactions-response-unavailable"),
            (RegistryTransactionLimits.OperationEncumbrance, EncumbranceRoute, "encumbrance-response-unavailable"),
        })
        {
            var golden = Golden(goldenId);
            var result = await GetAsync(route + "?listingId=listing-2");
            if (result.Json is null) throw new InvalidOperationException(goldenId + " returned a non-JSON body");
            AssertNoLeak(result.Body, goldenId);
            Check(result.Status == HttpStatusCode.OK, goldenId + " unavailable listing served over real loopback");
            AssertSuccess(result.Json, goldenId, op == RegistryTransactionLimits.OperationEncumbrance);
            Check(Subset(result.Json, golden), goldenId + " accepted unavailable wire is a superset of the golden");
            var coverageUnavailable = result.Json["coverage"];
            if (coverageUnavailable is not null)
                Check(coverageUnavailable["recordedTransactions"] is null,
                      goldenId + " missing registry coverage is null, never zero");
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

        var baselineRecorded = baseOutcomes["transactions-request-recorded"].Json;
        var forgedRecorded = await GetAsync(TransactionsRoute + "?listingId=fixture-pune-flat-01&lang=en", Forge);
        Check(forgedRecorded.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(forgedRecorded.Json, baselineRecorded.DeepClone()),
              "forged principal/app/entitlement headers do not alter a valid transactions response");
        var forgedEncumbrance = await GetAsync(EncumbranceRoute + "?listingId=fixture-pune-flat-01&lang=mr-IN", Forge);
        var baselineEncumbrance = baseOutcomes["encumbrance-request-active"].Json;
        Check(forgedEncumbrance.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(forgedEncumbrance.Json, baselineEncumbrance.DeepClone()),
              "forged headers do not alter a valid encumbrance response");
        if (hasPrincipalAsync is not null)
            Check(!await hasPrincipalAsync(),
                  "default access adapter still denies a principal after forged registry headers");
        var forgedPrivate = await GetAsync(TransactionsRoute + "?listingId=listing-1&aadhaarNumber=forged-id", Forge);
        Check(forgedPrivate.Status == HttpStatusCode.BadRequest
              && forgedPrivate.Json!["error"]?["code"]?.GetValue<string>() == RegistryTransactionErrorCodes.PrivateFieldsPresent
              && !forgedPrivate.Body.Contains("aadhaarNumber", StringComparison.Ordinal)
              && !forgedPrivate.Body.Contains("forged-id", StringComparison.Ordinal),
              "forged headers cannot bypass private-field rejection and never echo the private value");
        Check(ForbiddenKeys(forgedRecorded.Json).Length == 0 && ForbiddenKeys(forgedEncumbrance.Json).Length == 0,
              "forged-header responses carry no forbidden private field");

        // ---- Previously accepted neighbouring routes remain unchanged. ----
        foreach (var path in new[] { "/property/foundation", "/property/preview/listings/listing-1",
                                     "/property/preview/search", "/property/preview/localities" })
        {
            var response = await GetAsync(path);
            var body = response.Body;
            JsonObject? parsed = null;
            try { parsed = JsonNode.Parse(body)?.AsObject(); }
            catch (JsonException) { /* asserted below */ }
            Check(parsed is not null && parsed.Count > 0, "previously accepted route unchanged and JSON: " + path);
            AssertNoLeak(body, path);
        }
        foreach (var neighbour in new[] { "/property/preview/inquiries/validate",
                                          "/property/preview/seller-draft/validate" })
        {
            using var content = new StringContent("{}", Encoding.UTF8, "application/json");
            using var neighbourResponse = await client.PostAsync(neighbour, content, cancellationToken);
            Check(neighbourResponse.StatusCode == HttpStatusCode.BadRequest,
                  "previously accepted POST route unchanged: " + neighbour);
        }
        using (var postOnGet = new HttpRequestMessage(HttpMethod.Post, TransactionsRoute)
               { Content = new StringContent("{}", Encoding.UTF8, "application/json") })
        using (var postResponse = await client.SendAsync(postOnGet, cancellationToken))
            Check(postResponse.StatusCode != HttpStatusCode.OK,
                  "POST is not a successful read on the accepted GET transactions route");
        using (var getOnEncumbrance = await client.GetAsync(EncumbranceRoute + "?listingId=listing-2", cancellationToken))
            Check(getOnEncumbrance.StatusCode == HttpStatusCode.OK
                  && !string.IsNullOrWhiteSpace(await getOnEncumbrance.Content.ReadAsStringAsync(cancellationToken)),
                  "encumbrance route remains live alongside the unchanged neighbours");
        var repeat = await GetAsync(TransactionsRoute + "?listingId=fixture-pune-flat-01&lang=en");
        Check(JsonNode.DeepEquals(repeat.Json, baselineRecorded.DeepClone()),
              "an identical repeat request yields an identical stateless registry response");

        // ---- Non-vacuity: the compatibility predicates can actually fail. ----
        var tampered = (JsonObject)baselineRecorded.DeepClone();
        tampered["coverage"]!["countLabel"] = "TAMPERED";
        Check(!Subset(tampered, responseByKey["GET_REGISTRY_TRANSACTIONS|fixture-pune-flat-01"]),
              "non-vacuity: schema comparison detects a tampered count label");
        var planted = (JsonObject)baselineRecorded.DeepClone();
        planted["provenance"]!["clearTitle"] = true;
        Check(ForbiddenKeys(planted).Contains("clearTitle", StringComparer.Ordinal),
              "non-vacuity: the recursive key walk detects a private field nested in provenance");
        var tamperedIndicator = (JsonObject)baselineEncumbrance.DeepClone();
        tamperedIndicator["encumbrance"]!["indicator"]!["colorAlone"] = true;
        Check(!Subset(tamperedIndicator, responseByKey["GET_ENCUMBRANCE_CERTIFICATE|fixture-pune-flat-01"]),
              "non-vacuity: schema comparison detects a color-alone indicator");

        return checks;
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
               ?? throw new InvalidOperationException("NET061 registry contract not found; set PROPERTY_REPO_ROOT");
    }
}
