using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-079: focused checks for GET /property/preview/maharera/projects and
// GET /property/preview/maharera/promoters against the SAME numeric loopback
// host as the accepted Property contract suite. Every route, query, code,
// status, fixture and legal copy is read from the accepted NET076 contract and
// driven through the real app/service/adapter. No live MahaRERA portal,
// identity, provider, persistence, PII log or client cutover is involved: no
// request value is stored, logged or echoed.
public static class MahaReraEndpointChecks
{
    private const string ProjectsRoute = "/property/preview/maharera/projects";
    private const string PromotersRoute = "/property/preview/maharera/promoters";
    private const string ContractName = "property-maharera-preview";
    private const string ContractStory = "MHP-NET-076";
    private const string RegisteredId = "P52100000001";
    private const string DelayedId = "P52100000002";
    private const string PendingExtensionId = "P52100000003";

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
        Check(contract["contract"]?.GetValue<string>() == ContractName
              && contract["story"]?.GetValue<string>() == ContractStory
              && contract["version"]?.GetValue<int>() == 1,
              "accepted NET076 MahaRERA contract loaded for HTTP checks");

        var operations = contract["operations"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var projectsOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_MAHARERA_PROJECTS");
        var promotersOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_MAHARERA_PROMOTERS");
        Check(projectsOperation["method"]?.GetValue<string>() == "GET"
              && projectsOperation["path"]?.GetValue<string>() == ProjectsRoute
              && promotersOperation["method"]?.GetValue<string>() == "GET"
              && promotersOperation["path"]?.GetValue<string>() == PromotersRoute,
              "accepted contract names both exact MahaRERA GET routes");

        var closedCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(code => code!.GetValue<string>()).ToArray();
        Check(closedCodes.SequenceEqual(MahaReraErrorCodes.All),
              "accepted closed error codes equal the .NET validator code set");
        var forbidden = contract["constraints"]!["errorEnvelope"]!["forbidden"]!.AsArray()
            .Select(field => field!.GetValue<string>()).ToArray();
        var privateFields = contract["promoterEntityCatalog"]!["forbiddenFields"]!.AsArray()
            .Select(field => field!.GetValue<string>()).ToArray();
        Check(privateFields.All(field => MahaReraLimits.PrivateFields.Contains(
                  field, StringComparer.Ordinal)),
              "accepted promoter forbidden fields are covered by the .NET closed private set");
        var fixtures = contract["registrationNumber"]!["allowedFixtureIds"]!.AsArray()
            .Select(id => id!.GetValue<string>()).ToArray();
        Check(fixtures.SequenceEqual(MahaReraLimits.AllowedFixtureIds),
              "accepted fixture allow-list matches the .NET boundary");
        var locales = contract["locales"]!["supported"]!.AsArray()
            .Select(locale => locale!.GetValue<string>()).ToArray();
        Check(locales.SequenceEqual(MahaReraLimits.SupportedLocales),
              "accepted supported locales equal the en|mr API allow-list");
        var statusCodes = contract["constraints"]!["statusCodes"]!.AsObject();
        Check(statusCodes["200"] is not null && statusCodes["400"] is not null
              && statusCodes["403"] is not null && statusCodes["404"] is not null,
              "accepted contract fixes the bounded 200/400/403/404 statuses");
        var legal = contract["legalBoundaryDisclosures"]!.AsObject();
        var gates = contract["constraints"]!["pendingHumanGates"]!.AsArray()
            .Select(gate => gate!.GetValue<string>()).ToArray();
        var registrationPattern = contract["registrationNumber"]!["pattern"]!.GetValue<string>();
        var registrationCatalog = contract["registrationStatusCatalog"]!.AsArray()
            .Select(item => item!.AsObject())
            .ToDictionary(item => item["code"]!.GetValue<string>(), StringComparer.Ordinal);
        var certificateCatalog = contract["certificateStatusCatalog"]!.AsArray()
            .Select(item => item!.AsObject())
            .ToDictionary(item => item["code"]!.GetValue<string>(), StringComparer.Ordinal);
        var complianceCatalog = contract["projectComplianceIndicators"]!.AsArray()
            .Select(item => item!.AsObject())
            .ToDictionary(item => item["code"]!.GetValue<string>(), StringComparer.Ordinal);

        // ---- Actual host DI wiring: app-owned service + immutable reader. ----
        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<MahaReraPreviewService>();
            Check(service is not null, "host DI resolves the scoped MahaRERA preview service");
            var reader = scope.ServiceProvider.GetRequiredService<IMahaReraPreviewRead>();
            Check(reader is SyntheticMahaReraPreviewRead,
                  "host DI resolves the app-owned immutable synthetic MahaRERA reader");
            Check(ReferenceEquals(service,
                      scope.ServiceProvider.GetRequiredService<MahaReraPreviewService>()),
                  "MahaRERA service resolves consistently within a scope");
            Check(ReferenceEquals(reader,
                      scope.ServiceProvider.GetRequiredService<IMahaReraPreviewRead>()),
                  "immutable MahaRERA reader resolves consistently within a scope");
        }
        using (var other = services.CreateScope())
        {
            var otherService = other.ServiceProvider.GetRequiredService<MahaReraPreviewService>();
            Check(!ReferenceEquals(otherService,
                      services.CreateScope().ServiceProvider.GetRequiredService<MahaReraPreviewService>()),
                  "MahaRERA service is scoped, not shared mutable state");
            Check(ReferenceEquals(
                      services.CreateScope().ServiceProvider.GetRequiredService<IMahaReraPreviewRead>(),
                      other.ServiceProvider.GetRequiredService<IMahaReraPreviewRead>()),
                  "immutable fixture reader is shared across scopes");
        }

        // ---- Every accepted NET076 request example over real loopback HTTP. ----
        var examples = contract["exactExamples"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var requestExamples = examples.Where(item => item["direction"]?.GetValue<string>() == "request").ToArray();
        int accepted = 0, rejected = 0;
        foreach (var entry in requestExamples)
        {
            var id = entry["id"]!.GetValue<string>();
            var op = entry["op"]!.GetValue<string>();
            var route = op == "GET_MAHARERA_PROJECTS" ? ProjectsRoute : PromotersRoute;
            var queryObject = entry["payload"]!["query"]!.AsObject();
            var queryString = BuildQuery(queryObject);
            var headers = entry["payload"]!["headers"] as JsonObject;
            var expect = entry["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();
            var (status, contentType, body, json) = await GetAsync(client, route, queryString, headers, cancellationToken);

            var expectedStatus = valid ? HttpStatusCode.OK
                : (HttpStatusCode)expect["status"]!.GetValue<int>();
            Check(status == expectedStatus, id + " returns the bounded HTTP status for its accepted outcome");
            // The accepted criterion fixes the media type for every JSON body,
            // success and bounded failure alike.
            Check(contentType is not null
                  && contentType.MediaType == "application/json"
                  && string.Equals(contentType.CharSet?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase),
                  id + " serves Content-Type application/json; charset=utf-8");
            AssertNoLeak(body, id, Check);
            Check(json is JsonObject, id + " returns a JSON object");

            if (valid)
            {
                accepted++;
                AssertSuccessWire(json!.AsObject(), op, id, legal, gates, registrationPattern,
                                  registrationCatalog, certificateCatalog, complianceCatalog,
                                  privateFields, forbidden, Check);
            }
            else
            {
                rejected++;
                AssertError(json, expect["errorCode"]!.GetValue<string>(), id, Check);
                if (expect["noEcho"]!.GetValue<bool>())
                    foreach (var value in queryObject.Select(pair => Scalar(pair.Value)))
                        if (value.Length >= 6)
                            Check(!body.Contains(value, StringComparison.Ordinal),
                                  id + " never echoes a rejected query value");
            }
        }
        Check(accepted == 5 && rejected == 7 && requestExamples.Length == 12,
              "all twelve NET076 request examples exercised over real HTTP (5 accepted, 7 rejected)");

        // ---- Every accepted response example matched as a subset of the wire. ----
        foreach (var (requestId, responseId) in new[]
                 {
                     ("projects-request-registered", "projects-response-registered"),
                     ("projects-request-delayed", "projects-response-delayed"),
                     ("projects-request-pending-extension", "projects-response-pending-extension"),
                     ("promoters-request-registered", "promoters-response-registered"),
                     ("projects-request-mr", "projects-response-mr"),
                 })
        {
            var request = examples.Single(entry => entry["id"]?.GetValue<string>() == requestId);
            var route = request["op"]!.GetValue<string>() == "GET_MAHARERA_PROJECTS" ? ProjectsRoute : PromotersRoute;
            var queryString = BuildQuery(request["payload"]!["query"]!.AsObject());
            var (_, _, body, json) = await GetAsync(client, route, queryString,
                request["payload"]!["headers"] as JsonObject, cancellationToken);
            AssertNoLeak(body, responseId, Check);
            var golden = examples.Single(entry => entry["id"]?.GetValue<string>() == responseId)["payload"]!.AsObject();
            AssertGoldenSubset(json!.AsObject(), golden, responseId, Check);
        }

        // ---- Exact bounded values behind the goldens, verified on the wire. ----
        {
            var (_, _, _, json) = await GetAsync(client, ProjectsRoute,
                "registrationNumber=" + RegisteredId, null, cancellationToken);
            var project = json!["projects"]!.AsArray().Single()!.AsObject();
            Check(json["registrationNumber"]!.GetValue<string>() == RegisteredId
                  && json["locale"]!.GetValue<string>() == MahaReraLimits.LocaleEnglish
                  && json["coverage"]!["state"]!.GetValue<string>() == MahaReraLimits.CoverageRecorded
                  && project["registrationStatus"]!.GetValue<string>() == MahaReraLimits.StatusRegistered
                  && project["district"]!.GetValue<string>() == "Pune"
                  && project["sanctionedBuildingCount"]!.GetValue<int>() == 4
                  && project["proposedCompletionDate"]!.GetValue<string>() == "2026-06-30"
                  && project["extendedCompletionDate"] is null
                  && project["certificateStatus"]!.GetValue<string>() == MahaReraLimits.CertificateRegistrationIssued
                  && project["sourceRightsStatus"]!.GetValue<string>() == MahaReraLimits.SourceRightsNotApproved
                  && project["extensionApplicationFiled"]!.GetValue<bool>() == false
                  && project["complianceIndicator"]!.GetValue<string>() == MahaReraLimits.ComplianceRegistrationInDate,
                  "registered fixture projects exactly one fidelity-checked Pune project");
            Check(project["registrationStatusLabel"] is null && project["certificateStatusLabel"] is null
                  && project["extendedDateProvisional"] is null,
                  "English registered project carries no Marathi-only label or provisional marker");
            AssertIndicator(project["complianceIndicatorDetail"] as JsonObject,
                complianceCatalog[MahaReraLimits.ComplianceRegistrationInDate],
                "registered compliance indicator", Check);
            AssertIndicator(project["certificateStatusIndicator"] as JsonObject,
                certificateCatalog[MahaReraLimits.CertificateRegistrationIssued],
                "registered certificate indicator", Check);
            Check(json["provenance"]!.AsObject().Count == 3
                  && json["provenance"]!["kind"]!.GetValue<string>() == MahaReraLimits.SyntheticProvenanceKind
                  && json["provenance"]!["notLive"]!.GetValue<bool>() == true
                  && json["provenance"]!["sourceRightsStatus"]!.GetValue<string>() == MahaReraLimits.SourceRightsNotApproved,
                  "provenance carries only kind/notLive/sourceRightsStatus with no internal statement");
            AssertStatutoryNotices(json["disclosures"]!.AsObject(), legal, Check);
        }
        {
            var (_, _, _, json) = await GetAsync(client, ProjectsRoute,
                "registrationNumber=" + DelayedId, null, cancellationToken);
            var project = json!["projects"]!.AsArray().Single()!.AsObject();
            Check(project["registrationStatus"]!.GetValue<string>() == MahaReraLimits.StatusDelayed
                  && project["district"]!.GetValue<string>() == "Pune (PCMC)"
                  && project["proposedCompletionDate"]!.GetValue<string>() == "2025-12-31"
                  && project["extendedCompletionDate"] is null
                  && project["certificateStatus"]!.GetValue<string>() == MahaReraLimits.CertificateCompletionPending
                  && project["complianceIndicator"]!.GetValue<string>() == MahaReraLimits.ComplianceCompletionElapsed
                  && project["extendedDateProvisional"] is null,
                  "delayed fixture keeps the elapsed proposed date with no fabricated extension");
        }
        {
            var (_, _, _, json) = await GetAsync(client, ProjectsRoute,
                "registrationNumber=" + PendingExtensionId, null, cancellationToken);
            var project = json!["projects"]!.AsArray().Single()!.AsObject();
            Check(project["registrationStatus"]!.GetValue<string>() == MahaReraLimits.StatusPendingExtension
                  && project["extensionApplicationFiled"]!.GetValue<bool>() == true
                  && project["extendedCompletionDate"]!.GetValue<string>() == "2027-03-31"
                  && project["extendedDateProvisional"]!.GetValue<bool>() == true
                  && project["complianceIndicator"]!.GetValue<string>() == MahaReraLimits.ComplianceExtensionReview,
                  "pending-extension fixture marks the extended date provisional, never granted");
            AssertIndicator(project["complianceIndicatorDetail"] as JsonObject,
                complianceCatalog[MahaReraLimits.ComplianceExtensionReview],
                "pending-extension compliance indicator", Check);
        }
        {
            var (_, _, _, json) = await GetAsync(client, ProjectsRoute,
                "registrationNumber=" + RegisteredId + "&lang=mr-IN", null, cancellationToken);
            var project = json!["projects"]!.AsArray().Single()!.AsObject();
            Check(json["locale"]!.GetValue<string>() == MahaReraLimits.LocaleMarathi
                  && json["coverage"]!["countLabel"]!.GetValue<string>() == MahaReraLimits.RecordedCountLabelMr
                  && project["registrationStatusLabel"]!.GetValue<string>() == "नोंदणीकृत"
                  && project["certificateStatusLabel"]!.GetValue<string>() == "नोंदणी प्रमाणपत्र जारी",
                  "mr-IN normalizes to mr and emits the localized labels with canonical notices");
            Check(json["disclosures"]!["reraNonCertificationNotice"]!.GetValue<string>()
                  == MahaReraLimits.ReraNonCertificationNotice
                  && json["disclosures"]!["marathiDraftNotice"]!.GetValue<string>() == MahaReraLimits.MarathiDraftNotice,
                  "mr response keeps the canonical English statutory notices and the Marathi draft notice");
        }
        {
            var (_, _, body, json) = await GetAsync(client, PromotersRoute,
                "registrationNumber=" + RegisteredId, null, cancellationToken);
            var promoter = json!["promoters"]!.AsArray().Single()!.AsObject();
            Check(promoter["promoterEntity"]!.GetValue<string>() == MahaReraLimits.PromoterBuilder
                  && promoter["declarationSummary"]!.GetValue<string>()
                      == "Self-declared developer, builder, or marketing promoter"
                  && promoter["legalLimitation"]!.GetValue<string>()
                      == "Developer representation declaration does not certify project sanctions, statutory RERA registration, or unencumbered title."
                  && promoter["registrationNumber"]!.GetValue<string>() == RegisteredId,
                  "promoter keeps the verbatim anonymized self-declaration and legal limitation");
            AssertNoForbiddenKeys(json, privateFields.Concat(forbidden).Distinct(StringComparer.Ordinal).ToArray(),
                                  "promoters response", Check);
            foreach (var personal in new[] { "aadhaar", "pan", "phone", "email", "directorName", "certificatePdf" })
                Check(!body.Contains("\"" + personal + "\"", StringComparison.OrdinalIgnoreCase),
                      "promoters response never carries " + personal);
        }
        {
            var (_, _, _, json) = await GetAsync(client, PromotersRoute,
                "registrationNumber=" + DelayedId, null, cancellationToken);
            Check(json!["coverage"]!["state"]!.GetValue<string>() == MahaReraLimits.CoverageUnavailable
                  && json["promoters"]!.AsArray().Count == 0,
                  "absent promoter fixture fails closed to UNAVAILABLE with an empty promoters[]");
        }
        {
            // Client-supplied headers and role selection never widen the preview.
            var forged = new JsonObject
            {
                ["x-app-slug"] = "property",
                ["x-client-platform"] = "web",
                ["x-role"] = "admin",
                ["x-grant-entitlement"] = "true",
            };
            var (_, _, _, json) = await GetAsync(client, ProjectsRoute,
                "registrationNumber=" + RegisteredId, forged, cancellationToken);
            Check(json!["projects"]!.AsArray().Count == 1
                  && json["coverage"]!["state"]!.GetValue<string>() == MahaReraLimits.CoverageRecorded
                  && json.AsObject().Count == 7,
                  "forged client headers do not widen or reshape the bounded preview envelope");
        }
        {
            // Neighbouring accepted routes remain unchanged by the new wiring.
            using var response = await client.GetAsync("/property/foundation", cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK, "/property/foundation still serves its contract");
            var (_, _, _, court) = await GetAsync(client, "/property/preview/court/records",
                "listingId=court-pune-civil-142", null, cancellationToken);
            Check(court is JsonObject && court!["records"]!.AsArray().Count == 1,
                  "neighbouring Court Record route remains wired after MahaRERA registration");
        }

        return checks;
    }

    // Success wire: registration id, locale, provenance, coverage and both
    // bounded preview arrays; every disclosure and gate comes from the closed
    // domain catalogue, never from caller input.
    private static void AssertSuccessWire(JsonObject actual, string op, string label,
        JsonObject legal, string[] gates, string registrationPattern,
        Dictionary<string, JsonObject> registrationCatalog,
        Dictionary<string, JsonObject> certificateCatalog,
        Dictionary<string, JsonObject> complianceCatalog,
        string[] privateFields, string[] forbidden, Action<bool, string> check)
    {
        var isProjects = op == "GET_MAHARERA_PROJECTS";
        var arrayKey = isProjects ? "projects" : "promoters";
        var registration = actual["registrationNumber"]?.GetValue<string>();
        check(registration is not null && System.Text.RegularExpressions.Regex.IsMatch(registration, registrationPattern)
              && registration.Length == MahaReraLimits.RegistrationNumberLength,
              label + " echoes only a validated P521 registration number");
        check(actual["locale"]?.GetValue<string>() is "en" or "mr",
              label + " emits a normalized supported locale");
        var provenance = actual["provenance"] as JsonObject;
        check(provenance is not null && provenance.Count == 3
              && provenance["kind"]?.GetValue<string>() == MahaReraLimits.SyntheticProvenanceKind
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["sourceRightsStatus"]?.GetValue<string>() == MahaReraLimits.SourceRightsNotApproved,
              label + " emits bounded synthetic provenance with no internal statement");
        var coverage = actual["coverage"] as JsonObject;
        check(coverage is not null && coverage.Count == 3
              && MahaReraLimits.CoverageStates.Contains(coverage["state"]?.GetValue<string>(), StringComparer.Ordinal)
              && coverage["countLabel"] is not null && coverage["notice"] is not null,
              label + " emits a closed coverage object");
        var items = actual[arrayKey] as JsonArray;
        check(items is not null && items.Count >= 0, label + " carries a bounded " + arrayKey + " array");
        if (items is not null)
            foreach (var item in items)
            {
                if (item is not JsonObject entry) continue;
                check(entry["sourceRightsStatus"]?.GetValue<string>() == MahaReraLimits.SourceRightsNotApproved,
                      label + " entry keeps sourceRightsStatus NOT_APPROVED");
                if (isProjects)
                {
                    var status = entry["registrationStatus"]?.GetValue<string>();
                    check(status is not null && registrationCatalog.ContainsKey(status),
                          label + " entry uses a closed registration status");
                    var cert = entry["certificateStatus"]?.GetValue<string>();
                    check(cert is not null && certificateCatalog.ContainsKey(cert),
                          label + " entry uses a closed certificate status");
                    var compliance = entry["complianceIndicator"]?.GetValue<string>();
                    check(compliance is not null && complianceCatalog.ContainsKey(compliance),
                          label + " entry uses a closed compliance indicator");
                    check(entry["sanctionedBuildingCount"]?.GetValue<int>() is >= 0,
                          label + " entry keeps a bounded non-negative building count");
                    AssertIndicator(entry["complianceIndicatorDetail"] as JsonObject,
                        complianceCatalog[compliance!], label + " compliance indicator", check);
                    AssertIndicator(entry["certificateStatusIndicator"] as JsonObject,
                        certificateCatalog[cert!], label + " certificate indicator", check);
                }
                else
                {
                    check(entry["promoterEntity"]?.GetValue<string>() is
                              MahaReraLimits.PromoterBuilder or MahaReraLimits.PromoterUnavailable,
                          label + " promoter uses a closed anonymized entity code");
                    check(entry.Count == 6, label + " promoter exposes only the six contract fields");
                }
            }
        AssertStatutoryNotices(actual["disclosures"] as JsonObject, legal, check);
        var emittedGates = (actual["pendingHumanGates"] as JsonArray)?
            .Select(gate => gate?.GetValue<string>()).ToArray() ?? [];
        foreach (var gate in gates)
            check(emittedGates.Contains(gate, StringComparer.Ordinal),
                  label + " keeps the pending gate " + gate);
        AssertNoForbiddenKeys(actual, privateFields.Concat(forbidden).Distinct(StringComparer.Ordinal).ToArray(),
                              label, check);
    }

    private static void AssertStatutoryNotices(JsonObject? actual, JsonObject legal, Action<bool, string> check)
    {
        check(actual is not null, "response carries the statutory disclosure object");
        if (actual is null) return;
        foreach (var (key, value) in legal)
        {
            // legalBoundaryDisclosures carries a boolean 'alwaysPresent'
            // discriminator; only the verbatim string notices belong on the wire.
            if (value?.GetValueKind() != JsonValueKind.String) continue;
            if (actual.TryGetPropertyValue(key, out var emitted))
                check(string.Equals(emitted?.GetValue<string>(), value?.GetValue<string>(), StringComparison.Ordinal),
                      "disclosure " + key + " is verbatim from the accepted contract");
            else
                check(false, "disclosure " + key + " is present on the wire");
        }
    }

    private static void AssertIndicator(JsonObject? actual, JsonObject expected, string label,
        Action<bool, string> check)
    {
        check(actual is not null
              && actual["symbol"]?.GetValue<string>() == expected["symbol"]?.GetValue<string>()
              && actual["shape"]?.GetValue<string>() == expected["shape"]?.GetValue<string>()
              && actual["ariaLabel"]?.GetValue<string>() == expected["ariaLabel"]?.GetValue<string>()
              && actual["colorAlone"]?.GetValue<bool>() == false,
              label + " carries symbol/shape/text/aria with colorAlone=false");
    }

    private static void AssertError(JsonNode? json, string expectedCode, string label,
        Action<bool, string> check)
    {
        var error = json?["error"] as JsonObject;
        check(error is not null, label + " carries a bounded error object");
        if (error is null) return;
        check(json!.AsObject().Count == 1 && error.Count == 3,
              label + " exposes only code, message and clientSafe");
        check(error["code"]?.GetValue<string>() == expectedCode,
              label + " reports the accepted code " + expectedCode);
        check(error["message"]?.GetValue<string>() == MahaReraErrorCodes.ClientMessages[expectedCode],
              label + " uses the accepted bounded client-safe message");
        check(error["clientSafe"]?.GetValue<bool>() == true,
              label + " error is marked client-safe");
        check(error["field"] is null && error["echoedInput"] is null && error["registrationNumberEcho"] is null,
              label + " error never exposes the rejected field or input");
    }

    // The contract exactExamples abbreviate legal disclosures and gate lists;
    // the authoritative copy lives in legalBoundaryDisclosures / constraints.
    // Subset matching keeps the wire free to emit the full canonical set.
    private static void AssertGoldenSubset(JsonObject actual, JsonObject expected, string label,
        Action<bool, string> check)
    {
        foreach (var (key, expectedValue) in expected)
        {
            if (!actual.TryGetPropertyValue(key, out var actualValue))
            {
                check(false, label + " response has golden field " + key);
                continue;
            }
            check(true, label + " response has golden field " + key);
            if (expectedValue is JsonObject expectedObject && actualValue is JsonObject actualObject)
            {
                AssertGoldenSubset(actualObject, expectedObject, label + "." + key, check);
                continue;
            }
            if (expectedValue is JsonArray expectedArray && actualValue is JsonArray actualArray)
            {
                if (key == "pendingHumanGates")
                {
                    var actualGates = actualArray.Select(item => item?.GetValue<string>()).ToArray();
                    foreach (var gate in expectedArray.Select(item => item?.GetValue<string>()))
                        check(gate is not null && actualGates.Contains(gate, StringComparer.Ordinal),
                              label + " golden gate " + gate + " is present");
                    continue;
                }
                check(actualArray.Count == expectedArray.Count, label + "." + key + " golden array length");
                for (var index = 0; index < Math.Min(actualArray.Count, expectedArray.Count); index++)
                {
                    if (actualArray[index] is JsonObject actualItem && expectedArray[index] is JsonObject expectedItem)
                        AssertGoldenSubset(actualItem, expectedItem, label + "." + key + "[" + index + "]", check);
                    else
                        check(JsonNode.DeepEquals(actualArray[index]?.DeepClone(), expectedArray[index]?.DeepClone()),
                              label + "." + key + "[" + index + "] golden value");
                }
                continue;
            }
            check(JsonNode.DeepEquals(actualValue?.DeepClone(), expectedValue?.DeepClone()),
                  label + " golden value matches for " + key);
        }
    }

    private static void AssertNoForbiddenKeys(JsonNode? node, string[] forbidden,
        string label, Action<bool, string> check)
    {
        if (node is JsonObject obj)
        {
            foreach (var (key, value) in obj)
            {
                check(!forbidden.Contains(key, StringComparer.OrdinalIgnoreCase),
                      label + " has no forbidden field " + key);
                AssertNoForbiddenKeys(value, forbidden, label + "." + key, check);
            }
        }
        else if (node is JsonArray array)
        {
            var index = 0;
            foreach (var item in array)
                AssertNoForbiddenKeys(item, forbidden, label + "[" + index++ + "]", check);
        }
    }

    private static void AssertNoLeak(string body, string label, Action<bool, string> check)
    {
        foreach (var marker in new[]
                 { "Exception", "StackTrace", "services/property-api", "Microsoft.AspNetCore",
                   "connectionString", "credential" })
            check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
    }

    private static async Task<JsonObject> LoadContractAsync(CancellationToken cancellationToken)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "MAHARERA_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET076 contract not found; set PROPERTY_REPO_ROOT");
        return JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(repoRoot, "contracts", "api-preview", "MAHARERA_PREVIEW_CONTRACT.json"), cancellationToken))!.AsObject();
    }

    private static string BuildQuery(JsonObject query)
    {
        var parts = new List<string>();
        foreach (var (key, value) in query)
        {
            var kind = value?.GetValueKind();
            var scalar = kind switch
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

    private static string Scalar(JsonNode? value) => value?.GetValueKind() switch
    {
        JsonValueKind.String => value.GetValue<string>(),
        JsonValueKind.True => "true",
        JsonValueKind.False => "false",
        JsonValueKind.Null or null => string.Empty,
        _ => value!.ToJsonString(),
    };

    private static async Task<(HttpStatusCode Status, System.Net.Http.Headers.MediaTypeHeaderValue? ContentType,
        string Body, JsonNode? Json)> GetAsync(
        HttpClient client, string route, string query, JsonObject? headers, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, route + (query.Length == 0 ? "" : "?" + query));
        if (headers is not null)
            foreach (var (key, value) in headers)
                request.Headers.TryAddWithoutValidation(key, value?.GetValue<string>() ?? string.Empty);
        using var response = await client.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        var json = string.IsNullOrWhiteSpace(body) ? null : JsonNode.Parse(body);
        return (response.StatusCode, response.Content.Headers.ContentType, body, json);
    }
}
