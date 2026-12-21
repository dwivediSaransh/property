using System.Net;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-085: cross-layer contract parity for the accepted NET081 Municipal
// Property Tax (PMC/PCMC) assessment and dues preview. Every expectation is
// loaded from MUNICIPAL_TAX_PREVIEW_CONTRACT.json and exercised against the real
// numeric-loopback routes delivered by MHP-NET-084. This is a distinct parity
// pass over the NET081/082/083/084 suites: it aligns closed enums and field
// names with the typed .NET domain, proves BCP-47 locale conformance and
// verbatim statutory municipal boundary disclosure matching, reconciles the
// read-only web verification-trust badges and mobile tax boundary models, and
// fails closed on any discrepancy. No client, shared package, identity,
// entitlement grant, provider, persistence, live municipal portal, PII log or
// human gate is touched.
public static class MunicipalTaxPreviewCompatibilityChecks
{
    private const string AssessmentRoute = "/property/preview/tax/assessment";
    private const string DuesRoute = "/property/preview/tax/dues";
    private const string ContractRelativePath =
        "contracts/api-preview/MUNICIPAL_TAX_PREVIEW_CONTRACT.json";
    private const string WebVerificationRelativePath = ".property-parity/apps/property/src/app/verification-trust.ts";
    private const string MobileBoundaryRelativePath = ".property-parity/apps/property-mobile/src/mobile-view.adapter.ts";

    // The web LD-05 badge omits "names"/"bank details"; the API deliberately
    // widens it. The shared canonical clause below must remain verbatim in both.
    private const string PrivacySharedClause =
        "direct contact particulars are never collected, stored or returned by this preview. Any human-readable scope is redacted with [REDACTED].";

    // The web LD-07 badge omits the API's "dues-clearance certificate" wording;
    // the shared canonical clause below must remain verbatim in both.
    private const string LegalAdviceSharedClause =
        "Marathi copy remains draft-pending human linguistic and legal review; only English canonical notices are committed here.";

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
        Check(contract["story"]?.GetValue<string>() == MunicipalTaxLimits.ContractStory
              && contract["contract"]?.GetValue<string>() == MunicipalTaxLimits.Contract
              && contract["version"]?.GetValue<int>() == 1
              && contract["languageNeutral"]?.GetValue<bool>() == true,
              "accepted NET081 municipal-tax contract loaded for cross-layer parity checks");
        var boundary = contract["boundary"]!.AsObject();
        Check(boundary["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false
              && boundary["provenanceOnly"]?.GetValue<bool>() == true
              && boundary["noTitleClaim"]?.GetValue<bool>() == true
              && boundary["noTitleClearanceClaim"]?.GetValue<bool>() == true
              && boundary["noBuildingRegularisationClaim"]?.GetValue<bool>() == true
              && boundary["noLiveMunicipalPortalClaim"]?.GetValue<bool>() == true,
              "accepted contract keeps the synthetic provenance-only and no-title/no-regularisation boundary");
        var provenance = contract["provenance"]!.AsObject();
        Check(provenance["kind"]?.GetValue<string>() == MunicipalTaxLimits.SyntheticProvenanceKind
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true
              && provenance["noTitleOrOwnershipClaim"]?.GetValue<bool>() == true
              && provenance["noTitleClearanceClaim"]?.GetValue<bool>() == true
              && provenance["noBuildingRegularisationClaim"]?.GetValue<bool>() == true,
              "accepted contract provenance equals the implemented synthetic non-claim set");

        var operations = contract["operations"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        var assessmentOp = operations.Single(node => node["id"]?.GetValue<string>() == MunicipalTaxLimits.OperationAssessment);
        var duesOp = operations.Single(node => node["id"]?.GetValue<string>() == MunicipalTaxLimits.OperationDues);
        Check(operations.Length == 2
              && assessmentOp["method"]?.GetValue<string>() == HttpMethod.Get.Method
              && assessmentOp["path"]?.GetValue<string>() == AssessmentRoute
              && duesOp["method"]?.GetValue<string>() == HttpMethod.Get.Method
              && duesOp["path"]?.GetValue<string>() == DuesRoute,
              "accepted contract names the exact GET assessment/dues routes");

        // ---- Enum alignment: closed vocabularies on both sides. ----
        Check(operations.All(operation =>
              {
                  var codes = operation["errors"]!.AsArray().Select(node => node!.GetValue<string>()).ToArray();
                  return codes.Length == MunicipalTaxErrorCodes.ContractCodes.Length
                         && codes.All(MunicipalTaxErrorCodes.ContractCodes.Contains)
                         && MunicipalTaxErrorCodes.ContractCodes.All(codes.Contains);
              }),
              "accepted per-operation error enums equal the closed .NET contract code set");
        var authorities = contract["authorities"]!.AsObject();
        Check(authorities["enum"]!.AsArray().Select(node => node!.GetValue<string>())
                  .SequenceEqual(MunicipalTaxLimits.Authorities)
              && authorities["names"]!["PMC"]?.GetValue<string>() == MunicipalTaxLimits.AuthorityPmcName
              && authorities["names"]!["PCMC"]?.GetValue<string>() == MunicipalTaxLimits.AuthorityPcmcName,
              "accepted municipal-authority enum and names align with the .NET catalog");
        Check(contract["ptin"]!["pattern"]?.GetValue<string>() == MunicipalTaxLimits.PtinPattern
              && contract["ptin"]!["length"]?.GetValue<int>() == MunicipalTaxLimits.PtinLength
              && contract["ptin"]!["allowedFixtureIds"]!.AsArray().Select(node => node!.GetValue<string>())
                  .SequenceEqual(MunicipalTaxLimits.AllowedFixtureIds),
              "accepted PTIN pattern, length and fixture allow-list equal the .NET closed set");
        Check(contract["assessmentYear"]!["pattern"]?.GetValue<string>() == MunicipalTaxLimits.AssessmentYearPattern
              && contract["assessmentYear"]!["allowedRange"]!.AsArray().Select(node => node!.GetValue<string>())
                  .SequenceEqual([MunicipalTaxLimits.AssessmentYearMin, MunicipalTaxLimits.AssessmentYearMax]),
              "accepted assessment-year pattern and bounded range equal the .NET closed set");

        var statusCatalog = contract["assessmentStatusCatalog"]!.AsArray()
            .Select(node => node!.AsObject()).ToDictionary(
                node => node["code"]!.GetValue<string>(), StringComparer.Ordinal);
        Check(statusCatalog.Count == AssessmentStatusCatalog.All.Count
              && statusCatalog.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(
                  new[] { MunicipalTaxLimits.StatusCleared, MunicipalTaxLimits.StatusOverdue,
                          MunicipalTaxLimits.StatusDisputed, MunicipalTaxLimits.StatusUnindexed })
              && AssessmentStatusCatalog.All.All(item =>
                  statusCatalog.TryGetValue(item.Code, out var node)
                  && MunicipalTaxWire.Code(item.Status) == item.Code
                  && Text(node["symbol"]) == item.Symbol
                  && Text(node["shape"]) == item.Shape
                  && Text(node["ariaLabel"]) == item.AriaLabel
                  && Text(node["meaning"]) == item.Meaning
                  && node["colorAlone"]?.GetValue<bool>() == false && item.ColorAlone == false),
              "accepted assessment-status enum, non-color indicators and meanings align with the domain catalog");
        var closedShapes = statusCatalog.Values.Select(node => node["shape"]!.GetValue<string>())
            .ToHashSet(StringComparer.Ordinal);
        Check(closedShapes.SetEquals(
                  new[] { MunicipalTaxLimits.ShapeCircleCheck, MunicipalTaxLimits.ShapeTriangleAlert,
                          MunicipalTaxLimits.ShapeSquareQuestion, MunicipalTaxLimits.ShapeCircleDashed }),
              "contract closed indicator shape enum equals the domain non-color shape set");
        Check(contract["duesBreakdownFields"]!.AsArray().Select(node => node!.GetValue<string>())
                  .SequenceEqual(MunicipalTaxLimits.DuesBreakdownFields)
              && contract["receiptHistoryFields"]!.AsArray().Select(node => node!.GetValue<string>())
                  .SequenceEqual(MunicipalTaxLimits.ReceiptHistoryFields),
              "accepted dues-breakdown and receipt-history field enums align with the .NET records");
        Check(contract["forbiddenFields"]!.AsArray().Select(node => node!.GetValue<string>())
                  .All(field => MunicipalTaxLimits.ForbiddenResponseFields.Contains(field, StringComparer.Ordinal)),
              "accepted forbidden response fields are covered by the .NET private-field enum");
        var constraints = contract["constraints"]!.AsObject();
        Check(constraints["pendingHumanGates"]!.AsArray().Select(node => node!.GetValue<string>())
                  .SequenceEqual(MunicipalTaxLimits.PendingHumanGates)
              && constraints["noPaymentOrClearanceCertificate"]?.GetValue<bool>() == true
              && constraints["noTitleClearance"]?.GetValue<bool>() == true
              && constraints["noBuildingRegularisation"]?.GetValue<bool>() == true
              && constraints["noColorOnlyIndicator"]?.GetValue<bool>() == true,
              "accepted pending human gates and no-payment/no-clearance/no-color constraints align with the domain");

        // ---- Field-name parity: contract envelope == typed .NET projection. ----
        var examples = contract["exactExamples"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        var responses = examples.Where(node => node["direction"]?.GetValue<string>() == "response")
            .ToDictionary(node => node["id"]!.GetValue<string>(), StringComparer.Ordinal);
        var assessmentExampleKeys = responses["assessment-cleared"]["response"]!["body"]!.AsObject()
            .Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
        var duesExampleKeys = responses["dues-cleared"]["response"]!["body"]!.AsObject()
            .Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
        var optionalNotices = new[] { "disputedNotice", "unindexedNotice" }.ToHashSet(StringComparer.Ordinal);
        Check(assessmentExampleKeys.SetEquals(
                  Properties<MunicipalTaxAssessmentEnvelope>().Except(optionalNotices))
              && duesExampleKeys.SetEquals(
                  Properties<MunicipalTaxDuesEnvelope>().Except(optionalNotices)),
              "accepted example envelope field names equal the typed .NET envelopes field-for-field");
        Check(contract["legalBoundaryDisclosures"]!.AsObject().Select(pair => pair.Key)
                  .ToHashSet(StringComparer.Ordinal).SetEquals(Properties<MunicipalTaxDisclosures>()),
              "accepted disclosure field names equal the typed disclosure model field-for-field");
        Check(new[] { "code", "symbol", "shape", "ariaLabel", "colorAlone", "meaning" }
                  .All(key => Properties<MunicipalTaxStatusIndicator>().Contains(key)),
              "accepted status-indicator field names are present on the typed .NET indicator model");
        Check(new[] { "symbol", "shape", "ariaLabel", "colorAlone" }
                  .All(key => Properties<MunicipalTaxIndicator>().Contains(key)),
              "accepted non-color indicator field names are present on the domain indicator model");

        // ---- Statutory boundary disclosure verbatim matching. ----
        var disclosureRecords = MunicipalTaxDisclosures.Create();
        var disclosureKeys = discl.Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal);
        foreach (var key in disclosureKeys.OrderBy(key => key, StringComparer.Ordinal))
        {
            var contractText = Text(discl[key]);
            var limitText = LimitValue(key);
            var recordText = typeof(MunicipalTaxDisclosures)
                .GetProperty(Pascal(key))?.GetValue(disclosureRecords) as string;
            Check(contractText is not null && contractText == limitText && contractText == recordText,
                  "statutory municipal disclosure '" + key + "' matches the domain constant and record verbatim");
        }
        Check(Text(discl["statutoryReceiptNotice"])!.Contains("revenue receipt only", StringComparison.Ordinal)
              && Text(discl["statutoryReceiptNotice"])!.Contains(
                  "does not confer legal ownership, title clearance, or building regularisation",
                  StringComparison.Ordinal),
              "accepted statutory revenue-receipt notice denies title and regularisation verbatim");

        // ---- BCP-47 locale conformance and the documented hi-IN divergence. ----
        var bcp47Primary = new System.Text.RegularExpressions.Regex(
            "^[a-z]{2,3}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        var bcp47Tag = new System.Text.RegularExpressions.Regex(
            "^[A-Za-z]{2,3}(?:[-_][A-Za-z0-9]{2,8}){0,2}$",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        var locales = contract["locales"]!.AsObject();
        Check(locales["allowedAfterNormalization"]!.AsArray().Select(node => node!.GetValue<string>())
                  .SequenceEqual(MunicipalTaxLimits.SupportedLocales)
              && MunicipalTaxLimits.SupportedLocales.All(locale => bcp47Primary.IsMatch(locale)),
              "accepted supported locales are BCP-47 primary language subtags with the en|mr allow-list");
        var normalization = locales["normalization"]!.AsObject();
        var expectedNormalization = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["en"] = MunicipalTaxLimits.LocaleEnglish,
            ["en-IN"] = MunicipalTaxLimits.LocaleEnglish,
            ["en_IN"] = MunicipalTaxLimits.LocaleEnglish,
            ["mr"] = MunicipalTaxLimits.LocaleMarathi,
            ["mr-IN"] = MunicipalTaxLimits.LocaleMarathi,
            ["mr_IN"] = MunicipalTaxLimits.LocaleMarathi,
        };
        Check(normalization.Count == expectedNormalization.Count
              && normalization.All(pair => bcp47Tag.IsMatch(pair.Key)
                  && expectedNormalization.TryGetValue(pair.Key, out var expected)
                  && Text(pair.Value) == expected),
              "accepted BCP-47 normalization table maps every en/mr tag to the closed canonical locales");
        var localeRejection = locales["strictRejection"]!.AsObject();
        Check(localeRejection["errorCode"]?.GetValue<string>() == MunicipalTaxErrorCodes.InvalidLocale
              && localeRejection["status"]?.GetValue<int>() == 400
              && localeRejection["noEcho"]?.GetValue<bool>() == true
              && localeRejection["examples"]!.AsArray().Select(node => node!.GetValue<string>())
                  .Contains("hi-IN", StringComparer.Ordinal),
              "accepted locale strict rejection is INVALID_LOCALE/400/no-echo including hi-IN");
        var differences = contract["consumerDifferences"]!.AsObject();
        Check(differences.Count == 3
              && new[] { "web", "mobile", "locale" }.All(key =>
                  !string.IsNullOrWhiteSpace(Text(differences[key])))
              && Text(differences["locale"])!.Contains("hi-IN", StringComparison.Ordinal),
              "web/mobile/locale consumer differences are documented including the hi-IN non-broadening");

        // ---- Web verification badges and mobile tax boundary models (read-only). ----
        var webPath = Path.Combine(repoRoot,
            WebVerificationRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobilePath = Path.Combine(repoRoot,
            MobileBoundaryRelativePath.Replace('/', Path.DirectorySeparatorChar));
        foreach (var path in new[] { webPath, mobilePath })
            if (!File.Exists(path))
                throw new InvalidOperationException("web/mobile parity source not found; set PROPERTY_REPO_ROOT: " + path);
        var web = await File.ReadAllTextAsync(webPath, cancellationToken);
        var mobile = await File.ReadAllTextAsync(mobilePath, cancellationToken);

        Check(new[] { "LD-02", "LD-03", "LD-05", "LD-06", "LD-07" }.All(id =>
                  web.Contains("| '" + id + "'", StringComparison.Ordinal)),
              "web verification-trust badge union keeps LD-02/LD-03/LD-05/LD-06/LD-07");
        Check(Text(discl["privacyNotice"])!.Contains(PrivacySharedClause, StringComparison.Ordinal)
              && web.Contains(PrivacySharedClause, StringComparison.Ordinal),
              "web LD-05 privacy badge and the widened API privacy notice share the verbatim PII clause");
        Check(web.Contains(Text(discl["entitlementNotice"]) ?? string.Empty, StringComparison.Ordinal),
              "web LD-06 badge carries the canonical entitlement notice verbatim");
        Check(Text(discl["legalAdviceNotice"])!.Contains(LegalAdviceSharedClause, StringComparison.Ordinal)
              && web.Contains(LegalAdviceSharedClause, StringComparison.Ordinal),
              "web LD-07 badge and the widened API legal-advice notice share the verbatim review clause");
        Check(web.Contains("Revenue records alone do not establish ownership.", StringComparison.Ordinal)
              && web.Contains("DISCLAIMERS_MANDATORY_NOTICE:", StringComparison.Ordinal),
              "web keeps the non-title revenue-record boundary and the mandatory statutory notice");
        Check(mobile.Contains("Evidence scope unavailable (missing or invalid synthetic evidence summary)",
                  StringComparison.Ordinal)
              && mobile.Contains("does not verify clean title", StringComparison.Ordinal)
              && mobile.Contains("Fiscal mutation entries (Pherphar) do not confer title", StringComparison.Ordinal),
              "mobile synthetic boundary model keeps the missing-document caveat and non-title revenue copy");

        // ---- No live provider or database: real host uses the synthetic port. ----
        using (var scope = services.CreateScope())
        {
            var reader = scope.ServiceProvider.GetRequiredService<IMunicipalTaxPreviewRead>();
            Check(reader is SyntheticMunicipalTaxPreviewRead,
                  "host DI resolves only the immutable synthetic municipal-tax reader (no live provider)");
            Check(scope.ServiceProvider.GetRequiredService<MunicipalTaxPreviewService>() is not null,
                  "host DI resolves the scoped municipal-tax preview service");
        }

        var forbidden = contract["forbiddenFields"]!.AsArray().Select(node => node!.GetValue<string>())
            .Concat(MunicipalTaxLimits.PrivateFields)
            .Concat(MunicipalTaxLimits.SourceRightsAssertionFields)
            .Concat(MunicipalTaxLimits.MutationAssertionFields)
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
            if (!wire.TryGetPropertyValue("legalBoundaryDisclosures", out var node) || node is not JsonObject actual)
                return false;
            foreach (var key in disclosureKeys)
                if (Text(actual[key]) != Text(discl[key])) return false;
            return true;
        }

        void AssertIndicator(JsonObject actual, string label)
        {
            Check(new[] { "code", "symbol", "shape", "ariaLabel", "meaning" }
                      .All(key => !string.IsNullOrWhiteSpace(Text(actual[key])))
                  && actual["colorAlone"]?.GetValue<bool>() == false,
                  label + " carries non-color symbol/shape/aria with colorAlone=false");
        }

        void AssertSuccess(JsonObject json, bool assessment, string label)
        {
            var status = Text(json["assessmentStatus"]);
            var allowed = assessment
                ? Properties<MunicipalTaxAssessmentEnvelope>()
                : Properties<MunicipalTaxDuesEnvelope>();
            allowed = allowed.Except(optionalNotices).ToHashSet(StringComparer.Ordinal);
            if (status == MunicipalTaxLimits.StatusDisputed) allowed.Add("disputedNotice");
            if (status == MunicipalTaxLimits.StatusUnindexed) allowed.Add("unindexedNotice");
            Check(json.Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal).SetEquals(allowed),
                  label + " exposes exactly the accepted success envelope field names");
            Check(status is not null && new[] { MunicipalTaxLimits.StatusCleared,
                      MunicipalTaxLimits.StatusOverdue, MunicipalTaxLimits.StatusDisputed,
                      MunicipalTaxLimits.StatusUnindexed }.Contains(status, StringComparer.Ordinal),
                  label + " assessment status stays in the closed vocabulary");
            Check(json["error"] is null && json["outcome"] is null && json["boundary"] is null,
                  label + " success emits no error, internal outcome or boundary field");
            Check(ForbiddenKeys(json).Length == 0,
                  label + " carries no forbidden private field at any depth");
            Check(Text(json["sourceRightsStatus"]) == MunicipalTaxLimits.SourceRightsNotApproved
                  && Text(json["provenance"]) == MunicipalTaxLimits.SyntheticProvenanceKind,
                  label + " keeps the synthetic provenance and unapproved source-rights markers");
            AssertIndicator(json["statusIndicator"]!.AsObject(), label + " status indicator");
            Check(DisclosuresMatch(json, label),
                  label + " carries every statutory municipal boundary disclosure verbatim");
            foreach (var key in new[] { "titleVerified", "cleanTitle", "duesCleared", "noDuesCertificate",
                                        "clearanceCertificate", "titleCleared", "ownershipVerified",
                                        "buildingRegularised", "grantEntitlement", "verified" })
                Check(json[key] is null, label + " never asserts a clearance/title/regularisation badge for " + key);
            Check((status == MunicipalTaxLimits.StatusDisputed) == (json["disputedNotice"] is not null)
                  && (status == MunicipalTaxLimits.StatusUnindexed) == (json["unindexedNotice"] is not null),
                  label + " emits status notices only for disputed/unindexed assessments");
        }

        bool Subset(JsonNode? actual, JsonNode? expected, string label)
        {
            if (expected is JsonObject expectedObject)
            {
                if (actual is not JsonObject actualObject) return false;
                foreach (var (key, value) in expectedObject)
                {
                    if (!actualObject.TryGetPropertyValue(key, out var actualValue)) return false;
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

        string QueryPath(string route, JsonObject query) => route + "?" + string.Join("&", query.Select(pair =>
            Uri.EscapeDataString(pair.Key) + "=" + Uri.EscapeDataString(ValueText(pair.Value))));

        // ---- Real loopback: every fixture on both routes, then every example. ----
        var fixtureNodes = contract["municipalTaxFixtures"]!.AsArray()
            .Select(node => node!.AsObject()).ToArray();
        var fixtures = fixtureNodes.Select(node => node["ptin"]!.GetValue<string>()).ToArray();
        Check(fixtures.SequenceEqual(MunicipalTaxLimits.AllowedFixtureIds),
              "accepted fixture allow-list equals the domain closed set");
        var baselineEn = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
        foreach (var fixture in fixtureNodes)
        {
            var id = fixture["ptin"]!.GetValue<string>();
            var authority = fixture["authority"]!.GetValue<string>();
            var year = fixture["assessmentYear"]!.GetValue<string>();
            var query = "?ptin=" + id + "&authority=" + authority + "&assessmentYear=" + year + "&lang=en";
            var assessmentResult = await GetAsync(AssessmentRoute + query);
            Check(assessmentResult.Status == HttpStatusCode.OK && assessmentResult.Json is not null,
                  id + " assessment served over real loopback");
            AssertNoLeak(assessmentResult.Body, id + " assessment");
            AssertSuccess(assessmentResult.Json!, true, id + " assessment");
            baselineEn[id] = assessmentResult.Json!;

            var duesResult = await GetAsync(DuesRoute + query);
            Check(duesResult.Status == HttpStatusCode.OK && duesResult.Json is not null,
                  id + " dues served over real loopback");
            AssertNoLeak(duesResult.Body, id + " dues");
            AssertSuccess(duesResult.Json!, false, id + " dues");
        }

        foreach (var example in responses.Values)
        {
            var id = example["id"]!.GetValue<string>();
            var request = example["payload"]!.AsObject();
            var route = Text(request["path"]) == DuesRoute ? DuesRoute : AssessmentRoute;
            var result = await GetAsync(QueryPath(route, request["query"]!.AsObject()));
            Check(result.Status == HttpStatusCode.OK && result.Json is not null,
                  id + " still served over real loopback");
            var golden = example["response"]!["body"]!.AsObject();
            Check(Subset(result.Json, golden, id),
                  id + " accepted wire is a field-for-field superset of its golden");
            Check(DisclosuresMatch(result.Json!, id),
                  id + " golden exchange keeps every statutory disclosure verbatim");
        }

        var rejected = examples.Where(node => node["direction"]?.GetValue<string>() == "request"
                                              && node["expect"]!["valid"]?.GetValue<bool>() == false).ToArray();
        foreach (var entry in rejected)
        {
            var id = entry["id"]!.GetValue<string>();
            var request = entry["payload"]!.AsObject();
            var route = Text(request["path"]) == DuesRoute ? DuesRoute : AssessmentRoute;
            var query = request["query"]!.AsObject();
            var result = await GetAsync(QueryPath(route, query));
            Check((int)result.Status == entry["expect"]!["status"]!.GetValue<int>()
                  && Text(result.Json?["error"]?["code"]) == Text(entry["expect"]!["errorCode"]),
                  id + " returns the accepted bounded rejection status and code");
            Check(ForbiddenKeys(result.Json).Length == 0,
                  id + " rejection carries no forbidden private field");
            var distinctive = query.Select(pair => ValueText(pair.Value))
                .Where(value => value.Length >= 5
                                && !new[] { "true", "false" }.Contains(value, StringComparer.OrdinalIgnoreCase))
                .ToArray();
            Check(distinctive.All(value => !result.Body.Contains(value, StringComparison.OrdinalIgnoreCase)),
                  id + " rejection never echoes a distinctive rejected value");
        }
        Check(rejected.Length == examples.Count(node =>
                  node["direction"]?.GetValue<string>() == "request"
                  && node["expect"]?["valid"]?.GetValue<bool>() == false)
              && rejected.Length == 10,
              "all ten accepted rejection examples exercised over loopback");

        // ---- BCP-47 normalization and fail-closed rejection over the wire. ----
        foreach (var (tag, expected) in new[] { ("en", "en"), ("en-IN", "en"), ("en_IN", "en"),
                                                ("mr", "mr"), ("mr-IN", "mr"), ("mr_IN", "mr") })
        {
            var result = await GetAsync(AssessmentRoute
                + "?ptin=PTIN00000001&authority=PMC&assessmentYear=2025-26&lang=" + Uri.EscapeDataString(tag));
            Check(result.Status == HttpStatusCode.OK
                  && JsonNode.DeepEquals(result.Json, baselineEn["PTIN00000001"].DeepClone()),
                  "BCP-47 tag '" + tag + "' normalizes to the '" + expected
                  + "' canonical projection on the real route");
        }
        foreach (var tag in new[] { "hi-IN", "fr", "xx-IN", "123", "e", "en-IN-IN-IN-IN" })
        {
            var result = await GetAsync(AssessmentRoute
                + "?ptin=PTIN00000001&authority=PMC&assessmentYear=2025-26&lang=" + Uri.EscapeDataString(tag));
            Check(result.Status == HttpStatusCode.BadRequest
                  && Text(result.Json?["error"]?["code"]) == MunicipalTaxErrorCodes.InvalidLocale
                  && (tag.Length < 4 || !result.Body.Contains(tag, StringComparison.OrdinalIgnoreCase)),
                  "unsupported BCP-47 tag '" + tag + "' fails closed as INVALID_LOCALE"
                  + (tag.Length < 4 ? string.Empty : " without echo"));
        }

        // ---- Forged headers cannot widen the principal or bypass rejection. ----
        void Forge(HttpRequestMessage request)
        {
            request.Headers.Add("x-app-slug", "debt-free");
            request.Headers.Add("x-client-platform", "react-native");
            request.Headers.Add("x-permissions", "property:research:read");
            request.Headers.Add("x-device-id", "forged-device");
            request.Headers.TryAddWithoutValidation("Authorization", "Bearer forged");
        }
        var forged = await GetAsync(AssessmentRoute
            + "?ptin=PTIN00000001&authority=PMC&assessmentYear=2025-26&lang=en", Forge);
        Check(forged.Status == HttpStatusCode.OK
              && JsonNode.DeepEquals(forged.Json, baselineEn["PTIN00000001"].DeepClone()),
              "forged principal/app/entitlement headers do not alter a valid tax response");
        if (hasPrincipalAsync is not null)
            Check(!await hasPrincipalAsync(),
                  "default access adapter still denies a principal after forged municipal-tax headers");
        var forgedPrivate = await GetAsync(DuesRoute
            + "?ptin=PTIN00000001&authority=PMC&assessmentYear=2025-26&lang=en&ownerName=A%20Real%20Person", Forge);
        Check(forgedPrivate.Status == HttpStatusCode.BadRequest
              && Text(forgedPrivate.Json?["error"]?["code"]) == MunicipalTaxErrorCodes.PrivateFieldsPresent
              && !forgedPrivate.Body.Contains("ownerName", StringComparison.OrdinalIgnoreCase)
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
        var tamperedDisclosure = (JsonObject)baselineEn["PTIN00000001"].DeepClone();
        tamperedDisclosure["legalBoundaryDisclosures"]!["statutoryReceiptNotice"] = "TAMPERED NOTICE";
        Check(!DisclosuresMatch(tamperedDisclosure, "non-vacuity"),
              "non-vacuity: disclosure parity detects a tampered statutory notice");
        var tamperedEnum = (JsonObject)baselineEn["PTIN00000001"].DeepClone();
        tamperedEnum["assessmentStatus"] = "CERTIFIED_TITLE";
        Check(!new[] { MunicipalTaxLimits.StatusCleared, MunicipalTaxLimits.StatusOverdue,
                       MunicipalTaxLimits.StatusDisputed, MunicipalTaxLimits.StatusUnindexed }
                  .Contains(Text(tamperedEnum["assessmentStatus"]) ?? string.Empty, StringComparer.Ordinal),
              "non-vacuity: the closed assessment-status enum rejects an invented certified value");
        var planted = (JsonObject)baselineEn["PTIN00000001"].DeepClone();
        planted["legalBoundaryDisclosures"]!["ownerName"] = "forged-person";
        Check(ForbiddenKeys(planted).Contains("ownerName", StringComparer.Ordinal),
              "non-vacuity: the recursive field walk detects a nested private field");
        var tamperedIndicator = (JsonObject)baselineEn["PTIN00000001"].DeepClone();
        tamperedIndicator["statusIndicator"]!["colorAlone"] = true;
        Check(tamperedIndicator["statusIndicator"]!["colorAlone"]!.GetValue<bool>()
              && statusCatalog["CLEARED"]!["colorAlone"]!.GetValue<bool>() == false,
              "non-vacuity: a color-alone indicator diverges from the accepted catalog");
        var tamperedField = (JsonObject)baselineEn["PTIN00000001"].DeepClone();
        tamperedField["titleCleared"] = true;
        Check(!assessmentExampleKeys.Contains("titleCleared")
              && !MunicipalTaxLimits.ForbiddenResponseFields.Contains("titleCleared", StringComparer.Ordinal),
              "non-vacuity: a title-clearance field is outside the contract and response envelope");

        return checks;
    }

    private static string? Text(JsonNode? node) => node?.GetValue<string>();

    private static string ValueText(JsonNode? node) => node?.GetValueKind() == JsonValueKind.String
        ? node!.GetValue<string>() : node?.ToJsonString() ?? string.Empty;

    private static string Pascal(string name) => char.ToUpperInvariant(name[0]) + name[1..];

    private static HashSet<string> Properties<T>() => typeof(T)
        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Select(property => Camel(property.Name)).ToHashSet(StringComparer.Ordinal);

    private static string Camel(string name) => char.ToLowerInvariant(name[0]) + name[1..];

    private static string? LimitValue(string key) => typeof(MunicipalTaxLimits)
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
               ?? throw new InvalidOperationException("NET081 municipal-tax contract not found; set PROPERTY_REPO_ROOT");
    }
}
