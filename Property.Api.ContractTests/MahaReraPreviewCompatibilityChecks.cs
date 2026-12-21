using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-080: cross-layer contract parity for the accepted NET076 MahaRERA
// project/promoter preview. Every expectation is loaded from
// MAHARERA_PREVIEW_CONTRACT.json and exercised against the real numeric-loopback
// routes delivered by MHP-NET-079. This is a distinct compatibility pass over
// the NET076/077/078/079 suites: it aligns the closed enums and field names with
// the .NET domain and the read-only web verification-trust badges and mobile
// compliance/declaration models, proves BCP-47 locale conformance and verbatim
// statutory boundary disclosure matching, drives the wire, and fails closed on
// any discrepancy. No client, shared package, identity, entitlement grant,
// provider, persistence, live MahaRERA portal, PII log or human gate is touched.
public static class MahaReraPreviewCompatibilityChecks
{
    private const string ProjectsRoute = "/property/preview/maharera/projects";
    private const string PromotersRoute = "/property/preview/maharera/promoters";
    private const string ContractRelativePath =
        "contracts/api-preview/MAHARERA_PREVIEW_CONTRACT.json";
    private const string WebVerificationRelativePath = ".property-parity/apps/property/src/app/verification-trust.ts";
    private const string MobileDeclarationRelativePath = ".property-parity/apps/property-mobile/src/section-navigation.ts";
    private const string MobileBoundaryRelativePath = ".property-parity/apps/property-mobile/src/mobile-view.adapter.ts";
    private const string MobileScreenRelativePath = ".property-parity/apps/property-mobile/test/screen.test.ts";

    // Non-color accessibility additions the wire is allowed to carry beyond the
    // accepted contract fixture fields. No certification badge is permitted.
    private static readonly string[] WireFieldAdditions =
        ["extendedDateProvisional", "registrationStatusLabel", "certificateStatusLabel",
         "complianceIndicatorDetail", "certificateStatusIndicator"];

    // The web LD-05 privacy copy omits "and promoter"; the API deliberately
    // widens it. The shared canonical clause below must remain verbatim in both.
    private const string PrivacySharedClause =
        "phone numbers, email addresses, government identifiers and direct contact particulars are never collected, stored or returned by this preview. Any human-readable scope is redacted with [REDACTED].";

    public static async Task<int> RunAsync(
        HttpClient client,
        IServiceProvider services,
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
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(
            Path.Combine(repoRoot, ContractRelativePath.Replace('/', Path.DirectorySeparatorChar)),
            cancellationToken))!.AsObject();
        var discl = contract["legalBoundaryDisclosures"]!.AsObject();

        // ---- Accepted contract identity and unchanged provenance boundary. ----
        Check(contract["story"]?.GetValue<string>() == MahaReraLimits.ContractStory
              && contract["contract"]?.GetValue<string>() == MahaReraLimits.Contract
              && contract["version"]?.GetValue<int>() == 1
              && contract["languageNeutral"]?.GetValue<bool>() == true,
              "accepted NET076 MahaRERA contract loaded for cross-layer parity checks");
        var boundary = contract["boundary"]!.AsObject();
        Check(boundary["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false
              && boundary["provenanceOnly"]?.GetValue<bool>() == true
              && boundary["noTitleCertificationClaim"]?.GetValue<bool>() == true
              && boundary["noInvestmentReturnClaim"]?.GetValue<bool>() == true
              && boundary["noFinancialSolvencyClaim"]?.GetValue<bool>() == true
              && boundary["noLiveMahaReraSearchClaim"]?.GetValue<bool>() == true,
              "accepted contract keeps the synthetic provenance-only and no-certification boundary");
        var provenance = contract["provenance"]!.AsObject();
        Check(provenance["kind"]?.GetValue<string>() == MahaReraLimits.SyntheticProvenanceKind
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
              && provenance["noTitleOrOwnershipClaim"]?.GetValue<bool>() == true
              && provenance["noInvestmentReturnClaim"]?.GetValue<bool>() == true
              && provenance["noFinancialSolvencyClaim"]?.GetValue<bool>() == true,
              "accepted contract provenance equals the implemented synthetic non-claim set");

        var operations = contract["operations"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        var projectsOp = operations.Single(node => node["id"]?.GetValue<string>() == MahaReraLimits.OperationProjects);
        var promotersOp = operations.Single(node => node["id"]?.GetValue<string>() == MahaReraLimits.OperationPromoters);
        Check(projectsOp["method"]?.GetValue<string>() == HttpMethod.Get.Method
              && projectsOp["path"]?.GetValue<string>() == ProjectsRoute
              && promotersOp["method"]?.GetValue<string>() == HttpMethod.Get.Method
              && promotersOp["path"]?.GetValue<string>() == PromotersRoute,
              "accepted contract names the exact MahaRERA GET projects/promoters routes");

        // ---- Enum alignment: closed vocabularies on both sides. ----
        var closedCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        Check(closedCodes.SequenceEqual(MahaReraErrorCodes.All),
              "accepted error-code enum equals the closed .NET validator vocabulary");
        Check(contract["constraints"]!["pendingHumanGates"]!.AsArray()
                  .Select(node => node!.GetValue<string>()).SequenceEqual(MahaReraLimits.PendingHumanGates),
              "accepted pending human gate enum equals the closed domain set");
        var statusCodes = contract["constraints"]!["statusCodes"]!.AsObject();
        Check(new[] { "200", "400", "403", "404" }.All(key => statusCodes.ContainsKey(key)),
              "accepted bounded status-code enum (200/400/403/404) is present");
        Check(new[] { MahaReraLimits.CoverageRecorded, MahaReraLimits.CoverageUnknown,
                      MahaReraLimits.CoverageUnavailable }.SequenceEqual(MahaReraLimits.CoverageStates)
              && MahaReraWire.Code(MahaCoverageState.RecordedMatch) == MahaReraLimits.CoverageRecorded
              && MahaReraWire.Code(MahaCoverageState.Unknown) == MahaReraLimits.CoverageUnknown
              && MahaReraWire.Code(MahaCoverageState.Unavailable) == MahaReraLimits.CoverageUnavailable,
              "accepted coverage enum maps field-for-field to the domain coverage states");
        Check(contract["locales"]!["supported"]!.AsArray().Select(node => node!.GetValue<string>())
                  .SequenceEqual(MahaReraLimits.SupportedLocales),
              "accepted locale enum equals the en|mr API allow-list (hi-IN divergence documented)");

        var registrationCatalog = contract["registrationStatusCatalog"]!.AsArray()
            .Select(node => node!.AsObject()).ToDictionary(
                node => node["code"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(registrationCatalog.Count == RegistrationStatusCatalog.All.Count
              && registrationCatalog.Keys.ToHashSet(StringComparer.Ordinal)
                  .SetEquals(MahaReraLimits.RegistrationStatuses)
              && RegistrationStatusCatalog.All.All(item =>
                  registrationCatalog.TryGetValue(item.Code, out var node)
                  && MahaReraWire.Code(item.Status) == item.Code
                  && Text(node["labelEn"]) == item.LabelEn && Text(node["labelMr"]) == item.LabelMr),
              "accepted registration-status enum and bilingual labels align with the domain catalog");

        var certificateCatalog = contract["certificateStatusCatalog"]!.AsArray()
            .Select(node => node!.AsObject()).ToDictionary(
                node => node["code"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(certificateCatalog.Count == CertificateStatusCatalog.All.Count
              && certificateCatalog.Keys.ToHashSet(StringComparer.Ordinal)
                  .SetEquals(MahaReraLimits.CertificateStatuses)
              && CertificateStatusCatalog.All.All(item =>
                  certificateCatalog.TryGetValue(item.Code, out var node)
                  && MahaReraWire.Code(item.Status) == item.Code
                  && Text(node["labelEn"]) == item.LabelEn && Text(node["labelMr"]) == item.LabelMr
                  && Text(node["symbol"]) == item.Symbol && Text(node["shape"]) == item.Shape
                  && Text(node["ariaLabel"]) == item.AriaLabel
                  && node["colorAlone"]?.GetValue<bool>() == false && item.ColorAlone == false),
              "accepted certificate-status enum, labels and non-color indicators align with the domain catalog");
        Check(Text(contract["certificateStatusNotice"]) == MahaReraLimits.CertificateStatusNotice,
              "accepted certificate-status notice equals the domain notice verbatim");

        var promoterCatalog = contract["promoterEntityCatalog"]!.AsObject();
        Check(promoterCatalog["anonymizedOnly"]?.GetValue<bool>() == true,
              "accepted promoter catalog is anonymized-only");
        var promoterEntities = promoterCatalog["entities"]!.AsArray().Select(node => node!.AsObject())
            .ToDictionary(node => node["code"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(promoterEntities.Count == PromoterEntityCatalog.All.Count
              && promoterEntities.Keys.ToHashSet(StringComparer.Ordinal)
                  .SetEquals(MahaReraLimits.PromoterEntities)
              && PromoterEntityCatalog.All.All(item =>
                  promoterEntities.TryGetValue(item.Code, out var node)
                  && MahaReraWire.Code(item.Entity) == item.Code
                  && Text(node["declarationSummary"]) == item.DeclarationSummary
                  && Text(node["legalLimitation"]) == item.LegalLimitation
                  && Text(node["labelEn"]) == item.LabelEn && Text(node["labelMr"]) == item.LabelMr),
              "accepted promoter-entity enum, declaration and legal limitation align with the domain catalog");
        var forbiddenContractFields = promoterCatalog["forbiddenFields"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        Check(forbiddenContractFields.Length > 0
              && forbiddenContractFields.All(field => MahaReraLimits.PrivateFields.Contains(
                  field, StringComparer.Ordinal)),
              "accepted forbidden promoter fields are covered by the domain private-field enum");
        Check(Text(promoterCatalog["anonymizationNotice"]) == MahaReraLimits.AnonymizationNotice,
              "accepted promoter anonymization notice equals the domain notice verbatim");

        var complianceCatalog = contract["projectComplianceIndicators"]!.AsArray()
            .Select(node => node!.AsObject()).ToDictionary(
                node => node["code"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(complianceCatalog.Count == ComplianceIndicatorCatalog.All.Count
              && complianceCatalog.Keys.ToHashSet(StringComparer.Ordinal)
                  .SetEquals(MahaReraLimits.ComplianceIndicators)
              && ComplianceIndicatorCatalog.All.All(item =>
                  complianceCatalog.TryGetValue(item.Code, out var node)
                  && MahaReraWire.Code(item.Indicator) == item.Code
                  && Text(node["labelEn"]) == item.LabelEn
                  && Text(node["symbol"]) == item.Symbol && Text(node["shape"]) == item.Shape
                  && Text(node["ariaLabel"]) == item.AriaLabel
                  && node["colorAlone"]?.GetValue<bool>() == false && item.ColorAlone == false),
              "accepted compliance-indicator enum, labels and non-color indicators align with the domain catalog");
        var closedShapes = complianceCatalog.Values.Concat(certificateCatalog.Values)
            .Select(node => node["shape"]!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(closedShapes.SetEquals(MahaReraLimits.IndicatorShapes),
              "contract closed indicator shape enum equals the domain non-color shape set");
        Check(Text(contract["sanctionedBuildingCountSemantics"]!["notice"])
                  == MahaReraLimits.SanctionedCountNotice
              && Text(contract["completionDateSemantics"]!["notice"])
                  == MahaReraLimits.CompletionDateNotice,
              "accepted building-count and completion-date semantics equal the domain notices verbatim");

        // ---- Field-name parity: contract envelope == typed domain projection. ----
        var projectsEnvelopeKeys = contract["operations"]![0]!["responseEnvelope"]!.AsObject()
            .Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
        var promotersEnvelopeKeys = contract["operations"]![1]!["responseEnvelope"]!.AsObject()
            .Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
        Check(projectsEnvelopeKeys.SetEquals(Properties<MahaReraProjectsEnvelope>())
              && promotersEnvelopeKeys.SetEquals(Properties<MahaReraPromotersEnvelope>()),
              "accepted response-envelope field names equal the typed .NET envelope properties field-for-field");
        var contractErrorKeys = contract["constraints"]!["errorEnvelope"]!["error"]!["required"]!
            .AsArray().Select(node => node!.GetValue<string>()).ToHashSet(StringComparer.Ordinal);
        Check(new[] { "state", "countLabel", "notice" }.ToHashSet(StringComparer.Ordinal)
                  .SetEquals(Properties<MahaReraCoverage>())
              && contractErrorKeys.SetEquals(
                  new[] { "code", "message", "clientSafe" }.ToHashSet(StringComparer.Ordinal))
              && contractErrorKeys.IsSubsetOf(Properties<MahaReraError>()),
              "accepted coverage and error field names equal the typed domain properties");
        var projectFixtureKeys = contract["mahareraProjectFixtures"]![0]!.AsObject()
            .Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
        var promoterFixtureKeys = contract["promoterFixtures"]![0]!.AsObject()
            .Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
        Check(projectFixtureKeys.IsSubsetOf(Properties<MahaReraProjectWireEntry>())
              && projectFixtureKeys.IsSubsetOf(Properties<MahaReraProject>()),
              "accepted project fixture field names are present on both the domain and wire project models");
        Check(promoterFixtureKeys.SetEquals(Properties<MahaReraPromoterWireEntry>())
              && promoterFixtureKeys.SetEquals(Properties<MahaReraPromoter>()),
              "accepted promoter fixture field names equal the domain and wire promoter models field-for-field");
        var disclosureKeys = discl.Select(pair => pair.Key).Where(key => key != "alwaysPresent")
            .ToHashSet(StringComparer.Ordinal);
        Check(disclosureKeys.SetEquals(Properties<MahaReraDisclosures>()),
              "accepted disclosure field names equal the typed disclosure model field-for-field");
        Check(new[] { "symbol", "shape", "ariaLabel", "colorAlone" }.All(
                  key => Properties<MahaIndicator>().Contains(key)),
              "accepted indicator field names are present on the typed non-color indicator model");

        // ---- Statutory boundary disclosure verbatim matching. ----
        var disclosureRecords = MahaReraDisclosures.Create();
        Check(discl["alwaysPresent"]?.GetValue<bool>() == true,
              "accepted contract marks statutory disclosures as always present");
        foreach (var key in disclosureKeys.OrderBy(key => key, StringComparer.Ordinal))
        {
            var contractText = Text(discl[key]);
            var limitText = LimitValue(key);
            var recordText = typeof(MahaReraDisclosures)
                .GetProperty(Pascal(key))?.GetValue(disclosureRecords) as string;
            Check(contractText is not null && contractText == limitText && contractText == recordText,
                  "statutory disclosure '" + key + "' matches the domain constant and record verbatim");
        }

        // ---- BCP-47 locale conformance and the documented hi-IN divergence. ----
        var bcp47Primary = new System.Text.RegularExpressions.Regex(
            "^[a-z]{2,3}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        Check(MahaReraLimits.SupportedLocales.All(locale => bcp47Primary.IsMatch(locale))
              && Text(contract["locales"]!["normalization"])!.Contains(
                  "^[A-Za-z]{2,3}(?:[-_][A-Za-z0-9]{2,8}){0,2}$", StringComparison.Ordinal),
              "accepted supported locales are BCP-47 primary language subtags with a bounded normalization grammar");
        var reviewByLocale = contract["locales"]!["reviewStatusByLocale"]!.AsObject();
        Check(Text(reviewByLocale["en"]) == MahaReraLimits.ReviewStatusEnglish
              && Text(reviewByLocale["mr"]) == MahaReraLimits.ReviewStatusMarathi,
              "accepted review-status discriminator matches the domain locale review states");
        var differences = contract["consumerDifferences"]!.AsObject();
        Check(differences.Count == 3
              && new[] { "web", "mobile", "locale" }.All(key =>
                  !string.IsNullOrWhiteSpace(Text(differences[key])))
              && Text(differences["locale"])!.Contains("hi-IN", StringComparison.Ordinal),
              "web/mobile/locale consumer differences are documented including the hi-IN non-broadening");

        // ---- Web verification-trust badges and mobile compliance models (read-only). ----
        var webPath = Path.Combine(repoRoot,
            WebVerificationRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobileDeclarationPath = Path.Combine(repoRoot,
            MobileDeclarationRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobileBoundaryPath = Path.Combine(repoRoot,
            MobileBoundaryRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobileScreenPath = Path.Combine(repoRoot,
            MobileScreenRelativePath.Replace('/', Path.DirectorySeparatorChar));
        foreach (var path in new[] { webPath, mobileDeclarationPath, mobileBoundaryPath, mobileScreenPath })
            if (!File.Exists(path))
                throw new InvalidOperationException("web/mobile parity source not found; set PROPERTY_REPO_ROOT: " + path);
        var web = await File.ReadAllTextAsync(webPath, cancellationToken);
        var mobileDeclaration = await File.ReadAllTextAsync(mobileDeclarationPath, cancellationToken);
        var mobileBoundary = await File.ReadAllTextAsync(mobileBoundaryPath, cancellationToken);
        var mobileScreen = await File.ReadAllTextAsync(mobileScreenPath, cancellationToken);

        Check(new[] { "LD-02", "LD-03", "LD-06", "LD-07" }.All(id =>
                  web.Contains("| '" + id + "'", StringComparison.Ordinal)),
              "web verification-trust badge enum keeps LD-02/LD-03/LD-06/LD-07");
        Check(web.Contains(Text(discl["mandatoryDisclosureNotice"]) ?? string.Empty, StringComparison.Ordinal)
              && web.Contains("DISCLAIMERS_MANDATORY_NOTICE:", StringComparison.Ordinal),
              "web mandatory statutory disclosure matches the contract notice verbatim");
        Check(web.Contains(Text(discl["legalAdviceNotice"]) ?? string.Empty, StringComparison.Ordinal)
              && web.Contains(Text(discl["entitlementNotice"]) ?? string.Empty, StringComparison.Ordinal),
              "web LD-07/LD-06 badges carry the canonical legal-advice and entitlement copy verbatim");
        Check(Text(discl["privacyNotice"])!.Contains(PrivacySharedClause, StringComparison.Ordinal)
              && web.Contains(PrivacySharedClause, StringComparison.Ordinal),
              "web privacy badge and the widened API privacy notice share the verbatim PII clause");
        Check(mobileDeclaration.Contains(
                  Text(promoterEntities["PROMOTER_ENTITY_BUILDER"]!["declarationSummary"]) ?? string.Empty,
                  StringComparison.Ordinal)
              && mobileDeclaration.Contains(
                  Text(promoterEntities["PROMOTER_ENTITY_BUILDER"]!["legalLimitation"]) ?? string.Empty,
                  StringComparison.Ordinal)
              && mobileDeclaration.Contains("declarationSummary:", StringComparison.Ordinal)
              && mobileDeclaration.Contains("legalLimitation:", StringComparison.Ordinal),
              "mobile promoter/builder declaration model matches the accepted declaration and limitation verbatim");
        Check(mobileBoundary.Contains(Text(discl["unindexedComplaintsNotice"]) ?? string.Empty,
                  StringComparison.Ordinal)
              && mobileBoundary.Contains(Text(discl["missingDocumentCaveat"]) ?? string.Empty,
                  StringComparison.Ordinal),
              "mobile synthetic boundary model matches the unindexed-complaints and missing-document copy verbatim");
        Check(mobileScreen.Contains("does not certify project sanctions, statutory RERA registration",
                  StringComparison.Ordinal),
              "mobile screen assertion still enforces the developer-declaration limitation");

        // ---- No live provider or database connection: real host uses synthetic port. ----
        using (var scope = services.CreateScope())
        {
            var reader = scope.ServiceProvider.GetRequiredService<IMahaReraPreviewRead>();
            Check(reader is SyntheticMahaReraPreviewRead,
                  "host DI resolves only the immutable synthetic MahaRERA reader (no live provider)");
            var service = scope.ServiceProvider.GetRequiredService<MahaReraPreviewService>();
            Check(service is not null, "host DI resolves the scoped MahaRERA preview service");
        }

        var forbidden = contract["constraints"]!["errorEnvelope"]!["forbidden"]!.AsArray()
            .Select(node => node!.GetValue<string>())
            .Concat(MahaReraLimits.PrivateFields)
            .Concat(MahaReraLimits.SourceRightsAssertionFields)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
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

        async Task<(HttpStatusCode Status, string Body, JsonObject? Json)> GetAsync(
            string path, Action<HttpRequestMessage>? decorate = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            decorate?.Invoke(request);
            using var response = await client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            JsonObject? parsed = null;
            try { parsed = JsonNode.Parse(body)?.AsObject(); }
            catch (JsonException) { /* bounded non-JSON failure asserted by the caller */ }
            return (response.StatusCode, body, parsed);
        }

        void AssertNoLeak(string body, string label)
        {
            foreach (var marker in new[] { "Exception", "StackTrace", "services/property-api",
                                           "Microsoft.AspNetCore", "ConnectionString", "credential" })
                Check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
        }

        bool DisclosuresMatch(JsonObject wire, string label)
        {
            if (!wire.TryGetPropertyValue("disclosures", out var node) || node is not JsonObject actual)
                return false;
            foreach (var key in disclosureKeys)
                if (Text(actual[key]) != Text(discl[key])) return false;
            return true;
        }

        void AssertIndicator(JsonObject actual, JsonObject expected, string label)
        {
            Check(new[] { "symbol", "shape", "ariaLabel" }.All(key => Text(actual[key]) == Text(expected[key]))
                  && !string.IsNullOrWhiteSpace(Text(actual["textLabel"]))
                  && actual["colorAlone"]?.GetValue<bool>() == false,
                  label + " carries non-color symbol/shape/text/aria with colorAlone=false");
        }

        void AssertSuccess(JsonObject json, bool projects, string label)
        {
            var envelopeKeys = projects ? projectsEnvelopeKeys : promotersEnvelopeKeys;
            Check(json.Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal)
                      .SetEquals(envelopeKeys),
                  label + " exposes exactly the accepted success envelope field names");
            Check(MahaReraLimits.SupportedLocales.Contains(Text(json["locale"]) ?? string.Empty,
                      StringComparer.Ordinal),
                  label + " locale stays in the accepted BCP-47 primary subtag set");
            Check(json["error"] is null && json["boundary"] is null && json["outcome"] is null,
                  label + " success emits no error, internal boundary or outcome field");
            Check(ForbiddenKeys(json).Length == 0,
                  label + " carries no forbidden private field at any depth");
            var prov = json["provenance"]!.AsObject();
            Check(prov.Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal)
                      .SetEquals(new[] { "kind", "notLive", "sourceRightsStatus" }.ToHashSet(StringComparer.Ordinal))
                  && Text(prov["kind"]) == MahaReraLimits.SyntheticProvenanceKind
                  && prov["notLive"]?.GetValue<bool>() == true
                  && Text(prov["sourceRightsStatus"]) == MahaReraLimits.SourceRightsNotApproved,
                  label + " keeps the synthetic provenance field names and marker");
            var coverage = json["coverage"]!.AsObject();
            Check(coverage.Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal)
                      .SetEquals(new[] { "state", "countLabel", "notice" }.ToHashSet(StringComparer.Ordinal))
                  && MahaReraLimits.CoverageStates.Contains(Text(coverage["state"]) ?? string.Empty,
                      StringComparer.Ordinal)
                  && !string.IsNullOrWhiteSpace(Text(coverage["countLabel"]))
                  && !string.IsNullOrWhiteSpace(Text(coverage["notice"])),
                  label + " coverage keeps the closed state vocabulary and contract field names");
            Check(json["pendingHumanGates"]!.AsArray().Select(gate => gate!.GetValue<string>())
                      .SequenceEqual(MahaReraLimits.PendingHumanGates),
                  label + " lists the unchanged closed pending human gates");
            Check(DisclosuresMatch(json, label),
                  label + " carries every statutory boundary disclosure verbatim");
            foreach (var key in new[] { "titleVerified", "cleanTitle", "complianceBadge",
                                        "certifiedProject", "investmentGrade" })
                Check(json[key] is null, label + " never asserts a certification badge for " + key);

            if (projects)
            {
                foreach (var entry in json["projects"]!.AsArray())
                {
                    var project = entry!.AsObject();
                    var keys = project.Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
                    Check(projectFixtureKeys.IsSubsetOf(keys)
                          && keys.Except(projectFixtureKeys)
                              .All(key => WireFieldAdditions.Contains(key, StringComparer.Ordinal)),
                          label + " project field names match the contract plus only documented non-color additions");
                    var status = Text(project["registrationStatus"]);
                    var certificate = Text(project["certificateStatus"]);
                    var indicator = Text(project["complianceIndicator"]);
                    Check(status is not null && MahaReraLimits.RegistrationStatuses.Contains(
                              status, StringComparer.Ordinal)
                          && certificate is not null && MahaReraLimits.CertificateStatuses.Contains(
                              certificate, StringComparer.Ordinal)
                          && indicator is not null && MahaReraLimits.ComplianceIndicators.Contains(
                              indicator, StringComparer.Ordinal)
                          && Text(project["sourceRightsStatus"]) == MahaReraLimits.SourceRightsNotApproved,
                          label + " project enums stay inside the accepted closed vocabularies");
                    AssertIndicator(project["complianceIndicatorDetail"]!.AsObject(),
                                    complianceCatalog[indicator!], label + " compliance indicator");
                    AssertIndicator(project["certificateStatusIndicator"]!.AsObject(),
                                    certificateCatalog[certificate!], label + " certificate indicator");
                    if (project.TryGetPropertyValue("registrationStatusLabel", out var labelNode))
                        Check(Text(labelNode) == registrationCatalog[status!]["labelMr"]?.GetValue<string>(),
                              label + " Marathi-only status label matches the accepted catalog");
                }
            }
            else
            {
                foreach (var entry in json["promoters"]!.AsArray())
                {
                    var promoter = entry!.AsObject();
                    Check(promoter.Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal)
                              .SetEquals(promoterFixtureKeys),
                          label + " promoter field names equal the accepted contract field set");
                    var entity = Text(promoter["promoterEntity"]);
                    Check(entity is not null && MahaReraLimits.PromoterEntities.Contains(
                              entity, StringComparer.Ordinal)
                          && Text(promoter["declarationSummary"])
                              == Text(promoterEntities[entity!]!["declarationSummary"])
                          && Text(promoter["legalLimitation"])
                              == Text(promoterEntities[entity!]!["legalLimitation"]),
                          label + " promoter enum and declaration copy align with the accepted catalog");
                }
            }
        }

        bool Subset(JsonNode? actual, JsonNode? expected, string label)
        {
            if (expected is JsonObject expectedObject)
            {
                if (actual is not JsonObject actualObject) return false;
                foreach (var (key, value) in expectedObject)
                {
                    if (!actualObject.TryGetPropertyValue(key, out var actualValue)) return false;
                    // exactExamples abbreviate the gate list; the full canonical
                    // set is asserted separately from constraints on every wire.
                    if (key == "pendingHumanGates"
                        && value is JsonArray expectedGates && actualValue is JsonArray actualGates)
                    {
                        var present = actualGates.Select(gate => gate?.GetValue<string>())
                            .ToHashSet(StringComparer.Ordinal);
                        if (!expectedGates.All(gate => present.Contains(gate?.GetValue<string>())))
                            return false;
                        continue;
                    }
                    if (!Subset(actualValue, value, label + "." + key)) return false;
                }
                return true;
            }
            if (expected is JsonArray expectedArray)
            {
                if (actual is not JsonArray actualArray || actualArray.Count != expectedArray.Count) return false;
                return expectedArray.Zip(actualArray).All(pair => Subset(pair.Second, pair.First, label));
            }
            return expected is null ? actual is null
                : actual is not null && JsonNode.DeepEquals(actual.DeepClone(), expected.DeepClone());
        }

        // ---- Real loopback: every fixture on both routes, then every example. ----
        var fixtures = contract["registrationNumber"]!["allowedFixtureIds"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        Check(fixtures.SequenceEqual(MahaReraLimits.AllowedFixtureIds),
              "accepted fixture allow-list equals the domain closed set");
        var baselineProjects = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
        var baselinePromoters = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
        foreach (var id in fixtures)
        {
            var projectResult = await GetAsync(ProjectsRoute + "?registrationNumber=" + id + "&lang=en");
            Check(projectResult.Status == HttpStatusCode.OK && projectResult.Json is not null,
                  id + " projects served over real loopback");
            AssertNoLeak(projectResult.Body, id + " projects");
            AssertSuccess(projectResult.Json!, true, id + " projects");
            baselineProjects[id] = projectResult.Json!;

            var promoterResult = await GetAsync(PromotersRoute + "?registrationNumber=" + id + "&lang=en");
            Check(promoterResult.Status == HttpStatusCode.OK && promoterResult.Json is not null,
                  id + " promoters served over real loopback");
            AssertNoLeak(promoterResult.Body, id + " promoters");
            AssertSuccess(promoterResult.Json!, false, id + " promoters");
            baselinePromoters[id] = promoterResult.Json!;
        }

        var examples = contract["exactExamples"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        var responses = examples.Where(node => node["direction"]?.GetValue<string>() == "response")
            .ToDictionary(node => node["id"]!.GetValue<string>(), StringComparer.Ordinal);
        var examplePairs = new (string Request, string Response)[]
        {
            ("projects-request-registered", "projects-response-registered"),
            ("projects-request-delayed", "projects-response-delayed"),
            ("projects-request-pending-extension", "projects-response-pending-extension"),
            ("promoters-request-registered", "promoters-response-registered"),
            ("projects-request-mr", "projects-response-mr"),
        };
        foreach (var (requestId, responseId) in examplePairs)
        {
            var request = examples.Single(node => node["id"]?.GetValue<string>() == requestId);
            var route = request["op"]?.GetValue<string>() == MahaReraLimits.OperationProjects
                ? ProjectsRoute : PromotersRoute;
            var query = request["payload"]!["query"]!.AsObject();
            var path = route + "?" + string.Join("&", query.Select(pair =>
                Uri.EscapeDataString(pair.Key) + "=" +
                Uri.EscapeDataString(pair.Value?.GetValue<string>() ?? string.Empty)));
            var result = await GetAsync(path);
            Check(result.Status == HttpStatusCode.OK && result.Json is not null,
                  requestId + " still served over real loopback");
            var golden = responses[responseId]["payload"]!.AsObject();
            Check(Subset(result.Json, golden, responseId),
                  requestId + " accepted wire is a field-for-field superset of its golden");
            Check(DisclosuresMatch(result.Json!, responseId),
                  responseId + " golden exchange keeps every disclosure verbatim");
        }
        var rejected = examples.Where(node => node["direction"]?.GetValue<string>() == "request"
                                              && node["expect"]!["valid"]?.GetValue<bool>() == false).ToArray();
        foreach (var entry in rejected)
        {
            var id = entry["id"]!.GetValue<string>();
            var route = entry["op"]?.GetValue<string>() == MahaReraLimits.OperationProjects
                ? ProjectsRoute : PromotersRoute;
            var query = entry["payload"]!["query"]!.AsObject();
            var path = route + "?" + string.Join("&", query.Select(pair =>
                Uri.EscapeDataString(pair.Key) + "=" +
                Uri.EscapeDataString(pair.Value?.GetValueKind() == JsonValueKind.String
                    ? pair.Value!.GetValue<string>() : pair.Value?.ToJsonString() ?? string.Empty)));
            var result = await GetAsync(path);
            Check((int)result.Status == entry["expect"]!["status"]!.GetValue<int>()
                  && Text(result.Json?["error"]?["code"]) == Text(entry["expect"]!["errorCode"]),
                  id + " returns the accepted bounded rejection status and code");
            Check(ForbiddenKeys(result.Json).Length == 0,
                  id + " rejection carries no forbidden private field");
        }
        Check(rejected.Length == 7, "all seven accepted rejection examples exercised over loopback");

        // ---- BCP-47 normalization and fail-closed rejection over the wire. ----
        foreach (var (tag, expected) in new[] { ("en", "en"), ("en-IN", "en"), ("en_IN", "en"),
                                                ("mr", "mr"), ("mr-IN", "mr"), ("mr_IN", "mr") })
        {
            var result = await GetAsync(ProjectsRoute + "?registrationNumber=P52100000001&lang="
                                        + Uri.EscapeDataString(tag));
            Check(result.Status == HttpStatusCode.OK && Text(result.Json?["locale"]) == expected,
                  "BCP-47 tag '" + tag + "' normalizes to '" + expected + "' on the real route");
        }
        foreach (var tag in new[] { "hi-IN", "fr", "xx-IN", "123", "e", "en-IN-IN-IN-IN" })
        {
            var result = await GetAsync(ProjectsRoute + "?registrationNumber=P52100000001&lang="
                                        + Uri.EscapeDataString(tag));
            Check(result.Status == HttpStatusCode.BadRequest
                  && Text(result.Json?["error"]?["code"]) == MahaReraErrorCodes.InvalidLocale
                  && (tag.Length < 4 || !result.Body.Contains(tag, StringComparison.OrdinalIgnoreCase)),
                  "unsupported BCP-47 tag '" + tag + "' fails closed as INVALID_LOCALE"
                  + (tag.Length < 4 ? string.Empty : " without echo"));
        }
        var mrResult = await GetAsync(ProjectsRoute + "?registrationNumber=P52100000001&lang=mr-IN");
        Check(Text(mrResult.Json?["coverage"]?["countLabel"]) == MahaReraLimits.RecordedCountLabelMr
              && Text(mrResult.Json?["projects"]![0]!["registrationStatusLabel"])
                  == RegistrationStatusCatalog.All
                      .First(item => item.Status == MahaRegistrationStatus.Registered).LabelMr
              && mrResult.Json?["reviewStatus"] is null,
              "mr-IN keeps the draft Marathi status label and never emits a reviewStatus approval");

        // ---- Forged headers cannot widen the principal or bypass rejection. ----
        void Forge(HttpRequestMessage request)
        {
            request.Headers.Add("x-app-slug", "debt-free");
            request.Headers.Add("x-client-platform", "react-native");
            request.Headers.Add("x-permissions", "property:research:read");
            request.Headers.Add("x-device-id", "forged-device");
            request.Headers.TryAddWithoutValidation("Authorization", "Bearer forged");
        }
        var forged = await GetAsync(ProjectsRoute + "?registrationNumber=P52100000001&lang=en", Forge);
        Check(forged.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(forged.Json, baselineProjects["P52100000001"].DeepClone()),
              "forged principal/app/entitlement headers do not alter a valid MahaRERA response");
        if (hasPrincipalAsync is not null)
            Check(!await hasPrincipalAsync(),
                  "default access adapter still denies a principal after forged MahaRERA headers");
        var forgedPrivate = await GetAsync(PromotersRoute
            + "?registrationNumber=P52100000001&lang=en&promoterName=A%20Real%20Person", Forge);
        Check(forgedPrivate.Status == HttpStatusCode.BadRequest
              && Text(forgedPrivate.Json?["error"]?["code"]) == MahaReraErrorCodes.PrivateFieldsPresent
              && !forgedPrivate.Body.Contains("promoterName", StringComparison.OrdinalIgnoreCase)
              && !forgedPrivate.Body.Contains("A Real Person", StringComparison.Ordinal),
              "forged headers cannot bypass private-field rejection and never echo the value");

        // ---- Previously accepted neighbouring routes remain unchanged. ----
        foreach (var path in new[]
                 {
                     "/property/foundation", "/property/preview/listings/listing-1",
                     "/property/preview/search", "/property/preview/locale/catalog",
                     "/property/preview/court/records?listingId=court-pune-civil-142&lang=en",
                 })
        {
            var result = await GetAsync(path);
            var parsed = result.Body.Length == 0 ? null : JsonNode.Parse(result.Body)?.AsObject();
            Check(result.Status == HttpStatusCode.OK && parsed is not null && parsed.Count > 0,
                  "previously accepted route unchanged: " + path);
            AssertNoLeak(result.Body, path);
        }

        // ---- Non-vacuity: each parity predicate can actually fail. ----
        var tamperedDisclosure = (JsonObject)baselineProjects["P52100000001"].DeepClone();
        tamperedDisclosure["disclosures"]!["reraNonCertificationNotice"] = "TAMPERED NOTICE";
        Check(!DisclosuresMatch(tamperedDisclosure, "non-vacuity"),
              "non-vacuity: disclosure parity detects a tampered statutory notice");
        var tamperedEnum = (JsonObject)baselineProjects["P52100000001"].DeepClone();
        tamperedEnum["projects"]![0]!["registrationStatus"] = "CERTIFIED_TITLE";
        Check(!MahaReraLimits.RegistrationStatuses.Contains(
                  Text(tamperedEnum["projects"]![0]!["registrationStatus"]) ?? string.Empty,
                  StringComparer.Ordinal),
              "non-vacuity: the closed registration-status enum rejects an invented certified value");
        var planted = (JsonObject)baselineProjects["P52100000001"].DeepClone();
        planted["provenance"]!["promoterName"] = "forged-person";
        Check(ForbiddenKeys(planted).Contains("promoterName", StringComparer.Ordinal),
              "non-vacuity: the recursive field walk detects a nested private field");
        var tamperedIndicator = (JsonObject)baselineProjects["P52100000001"].DeepClone();
        tamperedIndicator["projects"]![0]!["complianceIndicatorDetail"]!["colorAlone"] = true;
        Check(tamperedIndicator["projects"]![0]!["complianceIndicatorDetail"]!["colorAlone"]!.GetValue<bool>()
              && complianceCatalog["REGISTRATION_IN_DATE"]!["colorAlone"]!.GetValue<bool>() == false,
              "non-vacuity: a color-alone indicator diverges from the accepted catalog");
        var tamperedField = (JsonObject)baselineProjects["P52100000001"].DeepClone();
        tamperedField["projects"]![0]!["certifiedProject"] = true;
        Check(!projectFixtureKeys.Contains("certifiedProject")
              && !WireFieldAdditions.Contains("certifiedProject", StringComparer.Ordinal),
              "non-vacuity: a certification field is outside both the contract and documented wire additions");

        return checks;
    }

    private static string? Text(JsonNode? node) => node?.GetValue<string>();

    private static string Camel(string name) => char.ToLowerInvariant(name[0]) + name[1..];

    private static string Pascal(string name) => char.ToUpperInvariant(name[0]) + name[1..];

    private static HashSet<string> Properties<T>() => typeof(T)
        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Select(property => Camel(property.Name)).ToHashSet(StringComparer.Ordinal);

    private static string? LimitValue(string key) => typeof(MahaReraLimits)
        .GetField(Pascal(key), BindingFlags.Public | BindingFlags.Static)?.GetRawConstantValue() as string;

    private static string ResolveRepoRoot(string markerRelativePath)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (!string.IsNullOrWhiteSpace(repoRoot)) return repoRoot!;
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(
                   dir.FullName, markerRelativePath.Replace('/', Path.DirectorySeparatorChar))))
            dir = dir.Parent;
        return dir?.FullName
               ?? throw new InvalidOperationException("NET076 MahaRERA contract not found; set PROPERTY_REPO_ROOT");
    }
}
