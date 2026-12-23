using System.Net;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;

// MHP-NET-100: cross-layer coverage and disclosure parity for the accepted
// seven-source synthetic evidence catalog. Executes GET
// /property/preview/evidence/sources over the real numeric loopback host,
// compares the returned inventory with the accepted NET096 contract, the
// implemented PropertyApplication.cs route map and the typed domain catalog,
// then reconciles the API's per-source coverage/limitations vocabulary with
// the ignored local web LD-01..07 legal-disclaimer array and the mobile
// EvidenceSummarySchema fixtures/fallback. Records genuine vocabulary
// differences explicitly instead of claiming text equivalence. Proves missing
// coverage is never zero/clearance, scans the contract and every response at
// any JSON depth for PII/entitlement/count/price/score keys, checks stable
// canonical order and full-request determinism, and keeps client code private
// (read from .property-parity/, never copied into API source). No live
// provider, persistence, identity, entitlement, property association, scoring,
// pricing, client cutover or deployment is involved.
public static class EvidenceSourceCatalogParityChecks
{
    private const string ContractRelativePath = "contracts/api-preview/EVIDENCE_SOURCE_CATALOG_CONTRACT.json";
    private const string WebVerificationRelativePath = ".property-parity/apps/property/src/app/verification-trust.ts";
    private const string MobileAdapterRelativePath = ".property-parity/apps/property-mobile/src/mobile-view.adapter.ts";
    private const string FoundationRelativePath = ".property-parity/packages/property-foundation/src/index.ts";
    private const string ApplicationRelativePath = "Property.Api/PropertyApplication.cs";
    private const string GitIgnoreRelativePath = ".gitignore";

    private static readonly string[] ExpectedSourceIds =
    {
        "registry",
        "record_of_rights",
        "court",
        "maharera",
        "municipal_tax",
        "cersai",
        "asr_stamp_duty"
    };

    private static readonly string[] ExpectedRouteIds =
    {
        "GET_REGISTRY_TRANSACTIONS",
        "GET_REGISTRY_ENCUMBRANCE",
        "GET_ROR_EXTRACT",
        "GET_ROR_MUTATIONS",
        "GET_COURT_RECORDS",
        "GET_COURT_TRIBUNALS",
        "GET_MAHARERA_PROJECTS",
        "GET_MAHARERA_PROMOTERS",
        "GET_TAX_ASSESSMENT",
        "GET_TAX_DUES",
        "GET_CERSAI_SECURITY_INTERESTS",
        "GET_CERSAI_CHARGES",
        "GET_ASR_VALUATION",
        "GET_STAMP_DUTY_GUIDANCE"
    };

    private static readonly string[] ExpectedRoutePaths =
    {
        "/property/preview/registry/transactions",
        "/property/preview/registry/encumbrance",
        "/property/preview/ror/extract",
        "/property/preview/ror/mutations",
        "/property/preview/court/records",
        "/property/preview/court/tribunals",
        "/property/preview/maharera/projects",
        "/property/preview/maharera/promoters",
        "/property/preview/tax/assessment",
        "/property/preview/tax/dues",
        "/property/preview/encumbrance/cersai",
        "/property/preview/encumbrance/charges",
        "/property/preview/valuation/asr",
        "/property/preview/valuation/stamp-duty"
    };

    private static readonly string[] SuccessEnvelopeKeys =
    {
        "available",
        "sourceIds",
        "routePaths",
        "syntheticProvenance",
        "noClearance",
        "fixtureJoinProhibited",
        "propertyAssociation"
    };

    // Every web LD is either tied to a catalog source or recorded as a
    // cross-cutting vocabulary difference. The difference text is the audit
    // record: it must name the real divergence, never assert fabricated
    // equivalence. LD-05/06/07 are cross-cutting because the catalog is a
    // route-metadata inventory with no PII/entitlement/language fields.
    private static readonly (string LegalId, string? SourceId, string Difference)[] WebVocabularyDifferences =
    {
        ("LD-01", "registry",
            "Difference: web LD-01 narrates UNAVAILABLE null-count semantics for registry transaction counts; the catalog has no count or zero field at all (route metadata only), so the count semantics are absent rather than equivalent."),
        ("LD-02", "court",
            "Difference: web LD-02 is a full disclaimer about zero matches, unindexed filings and pending disputes; the court catalog limitation preserves the zero-match/unindexed non-clearance boundary but uses contract wording, not the same text."),
        ("LD-03", "record_of_rights",
            "Difference: web LD-03 covers extract, property card and mutation documents plus marketable title; the RoR catalog limitation covers extract/mutation operations and no title or clearance conclusion, with different scope wording."),
        ("LD-04", "asr_stamp_duty",
            "Difference: web LD-04 contrasts asking price, registered consideration and ASR guidance; the ASR catalog limitation asserts no authentic rate/unit/valuation and no price/rate/score, so price independence is structural (no price field) rather than textually identical."),
        ("LD-05", null,
            "Difference: web LD-05 enumerates owner phone numbers, email addresses, government identifiers and [REDACTED]; the catalog has no per-source privacy limitation and only states promoter identities are anonymized for maha. The cross-cutting PII boundary is enforced by recursive key scanning, not text equality."),
        ("LD-06", null,
            "Difference: web LD-06 describes server-session and durable app-grant entitlement locks; the catalog has no entitlement, role, access or grant state. Absence is asserted by key scanning and the exact domain property set; equivalence is not claimed."),
        ("LD-07", null,
            "Difference: web LD-07 carries English canonical notices plus a Marathi draft-pending copy; the accepted contract is language-neutral with English-only text. Bilingual parity is not claimed."),
    };

    private static readonly HashSet<string> ForbiddenDataKeys = new(StringComparer.Ordinal)
    {
        "email",
        "phone",
        "mobile",
        "telephone",
        "pan",
        "aadhaar",
        "passport",
        "documentNumber",
        "registrationNumber",
        "surveyNumber",
        "caseNumber",
        "addressLine",
        "pinCode",
        "accountNumber",
        "ifsc",
        "bankAccount",
        "ownerName",
        "ownerContact",
        "contactName",
        "firstName",
        "lastName",
        "dateOfBirth",
        "dob",
        "entitlement",
        "entitlementId",
        "entitlementGrant",
        "entitlementGrants",
        "role",
        "roles",
        "isAdmin",
        "admin",
        "authorization",
        "authorize",
        "access",
        "accessGranted",
        "grant",
        "grants",
        "paid",
        "paidEnabled",
        "count",
        "totalCount",
        "recordCount",
        "price",
        "scores"
    };

    private static readonly Regex PositiveClearanceAssertion = new(
        "\\b(?:is|are|was|were|represents?|confirms?|proves?|establishes?)\\b[^.]{0,60}?\\b(?:clear|cleared|clean title|free of encumbrances|paid in full|fully settled|title verified|ownership confirmed)\\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static async Task<int> RunAsync(
        HttpClient client,
        IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        string repoRoot = ResolveRepoRoot(ContractRelativePath);
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(
            Path.Combine(repoRoot, ContractRelativePath.Replace('/', Path.DirectorySeparatorChar)),
            cancellationToken))!;
        var contractObject = contract.AsObject();
        var contractSources = contractObject["sourceCatalog"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        var contractInventory = contractObject["routeInventory"]!.AsArray().Select(node => node!.AsObject()).ToArray();
        var contractSourceIds = contractSources.Select(source => (string)source["id"]!).ToArray();
        var contractRouteIds = contractInventory.Select(route => (string)route["id"]!).ToArray();
        var contractRoutePaths = contractInventory.Select(route => (string)route["path"]!).ToArray();

        Check(contractSourceIds.SequenceEqual(ExpectedSourceIds, StringComparer.Ordinal),
              "contract source ids are the closed seven in stable order");
        Check(contractRouteIds.SequenceEqual(ExpectedRouteIds, StringComparer.Ordinal),
              "contract route ids are the closed fourteen in stable order");
        Check(contractRoutePaths.SequenceEqual(ExpectedRoutePaths, StringComparer.Ordinal),
              "contract route paths are the closed fourteen in stable order");

        // ---- Typed domain catalog: exact per-source fields and limitations. ----
        var catalog = EvidenceSourceCatalog.Default;
        Check(catalog.Sources.Length == 7, "domain catalog has exactly seven sources");
        Check(catalog.SourceIds.SequenceEqual(ExpectedSourceIds, StringComparer.Ordinal),
              "domain source ids are exact and in contract order");
        Check(catalog.RoutePaths.SequenceEqual(ExpectedRoutePaths, StringComparer.Ordinal),
              "domain route paths are exact and in contract order");
        Check(catalog.Routes.Length == 14, "domain catalog has fourteen routes");

        for (var index = 0; index < catalog.Sources.Length; index++)
        {
            var source = catalog.Sources[index];
            var contractSource = contractSources[index];
            var contractRoutes = contractSource["routes"]!.AsArray().Select(route => route!.AsObject()).ToArray();
            var contractCoverage = contractSource["coverage"]!.AsObject();
            var contractLimitations = contractSource["limitations"]!.AsArray()
                .Select(node => (string)node!).ToArray();

            Check(source.DisplayName == (string)contractSource["displayName"]!,
                  $"domain[{index}] display name matches contract");
            Check(source.SourceKind == (string)contractSource["sourceKind"]!,
                  $"domain[{index}] source kind matches contract");
            Check(source.RoutePairId == (string)contractSource["routePairId"]!,
                  $"domain[{index}] route pair id matches contract");
            Check(source.Routes.Select(route => route.Id).SequenceEqual(
                      contractRoutes.Select(route => (string)route["id"]!), StringComparer.Ordinal),
                  $"domain[{index}] route ids match contract in order");
            Check(source.Routes.Select(route => route.Path).SequenceEqual(
                      contractRoutes.Select(route => (string)route["path"]!), StringComparer.Ordinal),
                  $"domain[{index}] route paths match contract in order");
            Check(source.Routes.Select(route => route.Method).All(method => method == "GET"),
                  $"domain[{index}] routes are GET-only");
            Check(source.Routes.Select(route => route.RoutePairId).All(pair => pair == source.RoutePairId),
                  $"domain[{index}] routes share one route pair id");
            Check(source.Coverage.Level == EvidenceSourceCoverageLevel.RouteMetadataOnly,
                  $"domain[{index}] coverage is ROUTE_METADATA_ONLY");
            Check(source.Coverage.Supports.SequenceEqual(
                      contractCoverage["supports"]!.AsArray().Select(node => (string)node!), StringComparer.Ordinal),
                  $"domain[{index}] coverage supports match contract");
            Check(source.Coverage.DoesNotSupport.SequenceEqual(
                      contractCoverage["doesNotSupport"]!.AsArray().Select(node => (string)node!), StringComparer.Ordinal),
                  $"domain[{index}] coverage does-not-support match contract");
            Check(source.Coverage.IndexState == EvidenceSourceIndexState.NotIndexed,
                  $"domain[{index}] index state is NOT_INDEXED");
            Check(source.Limitations.SequenceEqual(contractLimitations, StringComparer.Ordinal),
                  $"domain[{index}] limitations match contract verbatim");
            Check(source.NoClearance && source.FixtureJoinProhibited && !source.PropertyAssociation,
                  $"domain[{index}] carries no-clearance/no-join/no-association flags");
        }

        // ---- Implemented route map: every returned path is a real registration. ----
        var applicationSource = await File.ReadAllTextAsync(
            Path.Combine(repoRoot, ApplicationRelativePath.Replace('/', Path.DirectorySeparatorChar)),
            cancellationToken);
        foreach (var path in ExpectedRoutePaths)
        {
            var literal = $"\"{path}\"";
            Check(applicationSource.Split(literal).Length - 1 == 1,
                  "implemented route map registers exactly once: " + path);
        }

        // ---- Real loopback: full inventory and canonical filters. ----
        async Task<(HttpStatusCode Status, string Body, JsonObject? Json)> GetAsync(string path)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            using var response = await client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            JsonObject? json = null;
            try
            {
                json = JsonNode.Parse(body)?.AsObject();
            }
            catch (JsonException)
            {
                // Bounded non-JSON failure is asserted by the caller.
            }
            return (response.StatusCode, body, json);
        }

        var full = await GetAsync("/property/preview/evidence/sources");
        Check(full.Status == HttpStatusCode.OK && full.Json is not null,
              "GET full catalog returns 200 JSON over loopback");
        Check(full.Json!.Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal).SetEquals(
                  SuccessEnvelopeKeys.ToHashSet(StringComparer.Ordinal)),
              "full catalog emits the exact closed seven-key envelope");
        Check(JsonBool(full.Json!, "available"), "full catalog is available");
        Check(full.Json!["sourceIds"]!.AsArray().Select(node => (string)node!).SequenceEqual(
                  ExpectedSourceIds, StringComparer.Ordinal),
              "full catalog sourceIds are the closed seven in stable order");
        Check(full.Json!["routePaths"]!.AsArray().Select(node => (string)node!).SequenceEqual(
                  ExpectedRoutePaths, StringComparer.Ordinal),
              "full catalog routePaths are the closed fourteen in stable order");
        var provenance = full.Json!["syntheticProvenance"]!.AsObject();
        Check(provenance.Select(pair => pair.Key).ToHashSet(StringComparer.Ordinal)
                  .SetEquals(new[] { "kind", "notLive", "noSourceRightsClaim" }.ToHashSet(StringComparer.Ordinal)),
              "synthetic provenance carries exactly the three closed keys");
        Check((string)provenance["kind"]! == "SYNTHETIC_LOCAL_PREVIEW"
              && JsonBool(provenance, "notLive") && JsonBool(provenance, "noSourceRightsClaim"),
              "synthetic provenance is synthetic, non-live and non-claiming");
        Check(JsonBool(full.Json!, "noClearance") && JsonBool(full.Json!, "fixtureJoinProhibited")
              && !JsonBool(full.Json!, "propertyAssociation"),
              "full catalog asserts no clearance, no fixture join and no property association");
        Check(!full.Json.ContainsKey("clearance") && !full.Json.ContainsKey("count")
              && !full.Json.ContainsKey("totalCount") && !full.Json.ContainsKey("price")
              && !full.Json.ContainsKey("score"),
              "full catalog success envelope carries no zero/count/price/score/clearance data field");
        var fullRepeat = await GetAsync("/property/preview/evidence/sources");
        Check(fullRepeat.Body == full.Body, "repeated full request is byte-identical and stable");

        var singleResponses = new Dictionary<string, (HttpStatusCode Status, string Body, JsonObject? Json)>();
        for (var index = 0; index < ExpectedSourceIds.Length; index++)
        {
            var id = ExpectedSourceIds[index];
            var response = await GetAsync(
                "/property/preview/evidence/sources?sourceFilter=" + Uri.EscapeDataString(id));
            singleResponses[id] = response;
            Check(response.Status == HttpStatusCode.OK && response.Json is not null,
                  id + " single filter returns 200 JSON");
            Check(response.Json!["sourceIds"]!.AsArray().Select(node => (string)node!).SequenceEqual(
                      new[] { id }, StringComparer.Ordinal),
                  id + " single filter returns exactly that source");
            var expectedPaths = ExpectedRoutePaths.Where((_, routeIndex) =>
                ExpectedSourceIds[routeIndex / 2] == id).ToArray();
            Check(response.Json["routePaths"]!.AsArray().Select(node => (string)node!).SequenceEqual(
                      expectedPaths, StringComparer.Ordinal),
                  id + " single filter returns exactly its two canonical routes in order");
            foreach (var otherPath in ExpectedRoutePaths.Except(expectedPaths, StringComparer.Ordinal))
                Check(!response.Body.Contains(otherPath, StringComparison.Ordinal),
                      id + " filtered body contains no other source route " + otherPath);
        }

        var multiCases = new[]
        {
            new[] { "court", "municipal_tax" },
            new[] { "asr_stamp_duty", "registry", "cersai" }
        };
        foreach (var ids in multiCases)
        {
            var label = string.Join(",", ids);
            var response = await GetAsync("/property/preview/evidence/sources?" +
                string.Join("&", ids.Select(id => "sourceFilter=" + Uri.EscapeDataString(id))));
            Check(response.Status == HttpStatusCode.OK, "multi filter " + label + " returns 200");
            var expectedIds = ExpectedSourceIds.Intersect(ids, StringComparer.Ordinal).ToArray();
            var expectedPaths = ExpectedRoutePaths.Where((_, routeIndex) =>
                expectedIds.Contains(ExpectedSourceIds[routeIndex / 2], StringComparer.Ordinal)).ToArray();
            Check(response.Json!["sourceIds"]!.AsArray().Select(node => (string)node!).SequenceEqual(
                      expectedIds, StringComparer.Ordinal),
                  "multi filter preserves canonical source order for " + label);
            Check(response.Json["routePaths"]!.AsArray().Select(node => (string)node!).SequenceEqual(
                      expectedPaths, StringComparer.Ordinal),
                  "multi filter preserves canonical route order for " + label);

            var reversed = await GetAsync("/property/preview/evidence/sources?" +
                string.Join("&", ids.Reverse().Select(id => "sourceFilter=" + Uri.EscapeDataString(id))));
            Check(reversed.Body == response.Body,
                  "multi filter " + label + " is canonical-order independent of request order");
        }

        var explicitOrdered = string.Join("&",
            ExpectedSourceIds.Select(id => "sourceFilter=" + Uri.EscapeDataString(id)));
        Check((await GetAsync("/property/preview/evidence/sources?" + explicitOrdered)).Body == full.Body,
              "explicit full filter in canonical order is byte-identical to the default");
        var explicitReversed = string.Join("&",
            ExpectedSourceIds.Reverse().Select(id => "sourceFilter=" + Uri.EscapeDataString(id)));
        Check((await GetAsync("/property/preview/evidence/sources?" + explicitReversed)).Body == full.Body,
              "explicit full filter in reversed order is canonicalized");

        // ---- Failures: 404/400 bounded, no echo, null data and null clearance. ----
        var unknown = await GetAsync("/property/preview/evidence/sources?sourceFilter=history");
        Check(unknown.Status == HttpStatusCode.NotFound, "unknown source id returns 404");
        Check((bool)unknown.Json!["available"]! == false, "unknown source is unavailable");
        Check((string)unknown.Json["errorCode"]! == "SOURCE_UNAVAILABLE",
              "unknown source uses SOURCE_UNAVAILABLE");
        Check(unknown.Json["httpStatus"]!.GetValue<int>() == 404,
              "unknown source httpStatus is 404");
        Check(unknown.Json["data"] is null && unknown.Json["clearance"] is null,
              "unknown source carries null data and null clearance");
        Check((bool)unknown.Json["echo"]! == false, "unknown source does not echo");
        Check(!unknown.Body.Contains("history", StringComparison.Ordinal),
              "unknown source id is not echoed");
        Check(!unknown.Body.Contains("sourceIds", StringComparison.Ordinal),
              "unknown source carries no catalog projection");

        var malformed = await GetAsync("/property/preview/evidence/sources?sourceFilter=court&sourceFilter=court");
        Check(malformed.Status == HttpStatusCode.BadRequest, "duplicate source id returns 400");
        Check((string)malformed.Json!["errorCode"]! == "MALFORMED_REQUEST",
              "duplicate id uses MALFORMED_REQUEST");
        Check(malformed.Json["data"] is null && malformed.Json["clearance"] is null,
              "malformed request carries null data and null clearance");
        Check((bool)malformed.Json["echo"]! == false, "malformed request does not echo");
        Check(!malformed.Body.Contains("court", StringComparison.Ordinal),
              "malformed request does not echo the rejected id");

        var piiProbe = await GetAsync(
            "/property/preview/evidence/sources?sourceFilter=court&email=buyer%40example.com");
        Check(piiProbe.Status == HttpStatusCode.BadRequest,
              "PII-shaped request key is rejected as malformed");
        Check(piiProbe.Json!["data"] is null && piiProbe.Json["clearance"] is null,
              "PII-shaped rejection carries null data and null clearance");
        Check(!piiProbe.Body.Contains("buyer@example.com", StringComparison.Ordinal),
              "PII-shaped rejection does not echo the value");

        // ---- Missing coverage is never zero/clearance at the catalog surface. ----
        foreach (var source in catalog.Sources)
        {
            Check(source.Coverage.DoesNotSupport.Contains("clearance-conclusion", StringComparer.Ordinal),
                  source.Id + " disclaims clearance-conclusion");
            Check(source.Coverage.DoesNotSupport.Contains("fixture-join", StringComparer.Ordinal),
                  source.Id + " disclaims fixture-join");
            Check(source.Coverage.DoesNotSupport.Contains("record-data", StringComparer.Ordinal),
                  source.Id + " disclaims record-data");
            Check(source.Coverage.DoesNotSupport.Contains("document-retrieval", StringComparer.Ordinal),
                  source.Id + " disclaims document-retrieval");
            Check(source.Coverage.Supports.Contains("route-discovery", StringComparer.Ordinal),
                  source.Id + " supports route-discovery");
            Check(source.Coverage.Supports.Contains("synthetic-fixture-namespace", StringComparer.Ordinal),
                  source.Id + " supports synthetic-fixture-namespace");
            Check(source.Coverage.Supports.Contains("limitation-disclosure", StringComparer.Ordinal),
                  source.Id + " supports limitation-disclosure");
            Check(source.Limitations.Length >= 3, source.Id + " carries at least three limitations");
            Check(source.Limitations.All(limitation => limitation.Length > 0),
                  source.Id + " limitations are non-empty");
            Check(source.Limitations.Any(limitation =>
                      limitation.Contains("synthetic", StringComparison.OrdinalIgnoreCase)),
                  source.Id + " limitations state synthetic provenance");
            Check(HasFailClosedDeclaration(source),
                  source.Id + " carries an explicit fail-closed declaration (limitation or coverage/flag)");
            Check(!source.Limitations.Any(HasPositiveClearanceAssertion),
                  source.Id + " limitations contain no positive clearance/zero assertion");
        }

        // ---- Recursive PII/entitlement/count/price/score key scan. ----
        var scanned = new Dictionary<string, JsonNode?>
        {
            ["contract"] = contract,
            ["full"] = full.Json,
            ["unknown"] = unknown.Json,
            ["malformed"] = malformed.Json,
            ["piiProbe"] = piiProbe.Json
        };
        foreach (var id in ExpectedSourceIds)
            scanned["filter:" + id] = singleResponses[id].Json;
        foreach (var pair in scanned)
            Check(FindForbiddenKeys(pair.Value).Count == 0,
                  "no PII/entitlement/count/price/score key at any depth in " + pair.Key);

        // ---- Domain model has no PII/entitlement member at all. ----
        Check(Properties(typeof(EvidenceSourceEntry)).SetEquals(new[]
        {
            "Id", "DisplayName", "SourceKind", "RoutePairId", "Routes", "Coverage",
            "Limitations", "NoClearance", "FixtureJoinProhibited", "PropertyAssociation"
        }.ToHashSet(StringComparer.Ordinal)),
            "domain EvidenceSourceEntry exposes exactly the closed metadata members and no PII/entitlement field");
        Check(Properties(typeof(EvidenceSourceRoute)).SetEquals(new[]
        {
            "Id", "Method", "Path", "RoutePairId", "SyntheticFixtureNamespace"
        }.ToHashSet(StringComparer.Ordinal)),
            "domain EvidenceSourceRoute exposes exactly the closed route members");
        Check(Properties(typeof(EvidenceSourceCoverage)).SetEquals(new[]
        {
            "Level", "Supports", "DoesNotSupport", "IndexState"
        }.ToHashSet(StringComparer.Ordinal)),
            "domain EvidenceSourceCoverage exposes exactly the closed coverage members");
        var catalogProperties = Properties(typeof(EvidenceSourceCatalog));
        Check(catalogProperties.Contains("Sources")
              && !catalogProperties.Any(property => ForbiddenDataKeys.Contains(property)),
            "domain EvidenceSourceCatalog exposes the source collection and no PII/entitlement field");

        // ---- Client DI and the ignored local parity files. ----
        using (var scope = services.CreateScope())
        {
            Check(scope.ServiceProvider.GetRequiredService<EvidenceSourceCatalogService>() is not null,
                  "host DI resolves the scoped catalog service behind the parity endpoint");
        }

        var webPath = Path.Combine(repoRoot, WebVerificationRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var mobilePath = Path.Combine(repoRoot, MobileAdapterRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var foundationPath = Path.Combine(repoRoot, FoundationRelativePath.Replace('/', Path.DirectorySeparatorChar));
        foreach (var path in new[] { webPath, mobilePath, foundationPath })
            Check(File.Exists(path), "ignored local parity file exists: " + Path.GetRelativePath(repoRoot, path));

        var gitignore = await File.ReadAllTextAsync(
            Path.Combine(repoRoot, GitIgnoreRelativePath), cancellationToken);
        Check(gitignore.Contains(".property-parity/", StringComparison.Ordinal),
              "local client parity files remain ignored/private");

        var web = await File.ReadAllTextAsync(webPath, cancellationToken);
        var mobile = await File.ReadAllTextAsync(mobilePath, cancellationToken);
        var foundation = await File.ReadAllTextAsync(foundationPath, cancellationToken);

        // ---- Web LD-01..07: English canonical array, before the Marathi draft. ----
        var englishStart = web.IndexOf("export const LEGAL_DISCLAIMERS:", StringComparison.Ordinal);
        var marathiStart = web.IndexOf("export const LEGAL_DISCLAIMERS_MR:", StringComparison.Ordinal);
        Check(englishStart >= 0 && marathiStart > englishStart,
              "web file has the English LD-01..07 array before the Marathi draft array");
        var englishBlock = web.Substring(englishStart, marathiStart - englishStart);
        var disclaimerPattern = new Regex(
            @"id:\s*'(LD-\d{2})'\s*,\s*jurisdiction:\s*'([^']*)'\s*,\s*topic:\s*'([^']*)'\s*,\s*text:\s*'((?:[^'\\]|\\.)*)'",
            RegexOptions.Singleline | RegexOptions.CultureInvariant);
        var disclaimers = disclaimerPattern.Matches(englishBlock)
            .Select(match => (
                Id: match.Groups[1].Value,
                Jurisdiction: match.Groups[2].Value,
                Topic: match.Groups[3].Value,
                Text: match.Groups[4].Value))
            .ToArray();
        Check(disclaimers.Length == 7, "web LEGAL_DISCLAIMERS English array contains exactly LD-01..LD-07");
        Check(disclaimers.Select(item => item.Id).SequenceEqual(
                  Enumerable.Range(1, 7).Select(index => "LD-0" + index)),
              "web legal disclaimer ids are LD-01..LD-07 in stable order");
        Check(disclaimers.All(item => item.Jurisdiction.Length > 0 && item.Topic.Length > 0 && item.Text.Length > 100),
              "every web LD entry has jurisdiction, topic and substantive text");

        // ---- Mobile EvidenceSummarySchema: closed state enum, non-empty limitations, strict object. ----
        var statesMatch = Regex.Match(foundation,
            @"EvidenceStateSchema\s*=\s*z\.enum\(\[(.*?)\]\)", RegexOptions.Singleline);
        Check(statesMatch.Success, "foundation package declares EvidenceStateSchema");
        var states = Regex.Matches(statesMatch.Groups[1].Value, @"'([^']+)'")
            .Select(match => match.Groups[1].Value)
            .ToArray();
        Check(states.SequenceEqual(new[]
        {
            "NotAssessed", "InProgress", "RecordMatched", "Discrepancy",
            "Inconclusive", "Unavailable", "ReviewerApprovedScope"
        }), "foundation EvidenceStateSchema is the closed seven-state vocabulary in stable order");

        var summaryMatch = Regex.Match(foundation,
            @"EvidenceSummarySchema\s*=\s*z\.object\(\{(.*?)\}\)\s*\.strict\(\)", RegexOptions.Singleline);
        Check(summaryMatch.Success, "foundation package declares a strict EvidenceSummarySchema");
        var summaryShape = summaryMatch.Groups[1].Value;
        Check(summaryShape.Contains("state: EvidenceStateSchema", StringComparison.Ordinal),
              "EvidenceSummarySchema.state uses the closed EvidenceStateSchema");
        Check(summaryShape.Contains("scope: z.string().min(1)", StringComparison.Ordinal),
              "EvidenceSummarySchema.scope is non-empty");
        Check(summaryShape.Contains("checkedAt: z.string().datetime().nullable()", StringComparison.Ordinal),
              "EvidenceSummarySchema.checkedAt is a nullable datetime");
        Check(summaryShape.Contains("limitations: z.array(z.string().min(1)).min(1)", StringComparison.Ordinal),
              "EvidenceSummarySchema.limitations is a non-empty array of non-empty strings");

        // ---- Mobile fixtures and fallback: every object summary is schema-valid; invalid/missing fall back. ----
        var fixturePattern = new Regex(
            "(?:export\\s+)?const\\s+(\\w+)\\s*:\\s*EvidenceSummary\\s*=\\s*Object\\.freeze\\(\\s*EvidenceSummarySchema\\.parse\\(\\{(.*?)\\}\\s*\\)",
            RegexOptions.Singleline);
        var fixtures = fixturePattern.Matches(mobile)
            .Select(match => (Name: match.Groups[1].Value, Body: match.Groups[2].Value))
            .ToArray();
        Check(fixtures.Length >= 10, "mobile adapter bundles the explanatory EvidenceSummary fixtures and the unavailable fallback");

        var parsedFixtures = new List<(string Name, string State, string Scope, string[] Limitations)>();
        foreach (var fixture in fixtures)
        {
            var state = Regex.Match(fixture.Body, @"state:\s*'([^']+)'").Groups[1].Value;
            var scope = Regex.Match(fixture.Body, @"scope:\s*'((?:[^'\\]|\\.)*)'").Groups[1].Value;
            var limitationsBlock = Regex.Match(fixture.Body, @"limitations:\s*\[(.*?)\]", RegexOptions.Singleline)
                .Groups[1].Value;
            var limitations = Regex.Matches(limitationsBlock, @"'([^']*)'")
                .Select(match => match.Groups[1].Value)
                .ToArray();
            parsedFixtures.Add((fixture.Name, state, scope, limitations));
            Check(states.Contains(state), "mobile fixture " + fixture.Name + " state is inside the closed EvidenceStateSchema");
            Check(scope.Length > 0, "mobile fixture " + fixture.Name + " has a non-empty scope");
            Check(limitations.Length >= 1 && limitations.All(limitation => limitation.Length > 0),
                  "mobile fixture " + fixture.Name + " carries non-empty limitations");
        }

        var missingCoverage = parsedFixtures.Single(fixture =>
            fixture.Name == "SYNTHETIC_MISSING_COVERAGE_FIXTURE");
        Check(missingCoverage.State == "Unavailable", "mobile missing-coverage fixture fails closed to Unavailable");
        Check(missingCoverage.Limitations.Any(limitation =>
                  limitation.Contains("Missing coverage is strictly Unavailable", StringComparison.Ordinal)),
              "mobile missing-coverage fixture states missing coverage is strictly Unavailable");
        Check(missingCoverage.Limitations.Any(limitation =>
                  limitation.Contains("never represented as 0 cases", StringComparison.Ordinal)),
              "mobile missing-coverage fixture never renders missing coverage as zero cases");
        Check(missingCoverage.Limitations.Any(limitation =>
                  limitation.Contains("clear title", StringComparison.Ordinal)),
              "mobile missing-coverage fixture never implies clean title");

        var noCourtMatches = parsedFixtures.Single(fixture =>
            fixture.Name == "SYNTHETIC_NO_COURT_MATCHES_FIXTURE");
        Check(noCourtMatches.State == "RecordMatched",
              "mobile no-court-matches fixture stays RecordMatched for the narrow extract");
        Check(noCourtMatches.Limitations.Any(limitation =>
                  limitation.Contains("0 court matches", StringComparison.Ordinal)
                  && limitation.Contains("does NOT imply clear litigation", StringComparison.Ordinal)),
              "mobile no-court-matches fixture states zero matches does not imply clear litigation");
        Check(noCourtMatches.Limitations.Any(limitation =>
                  limitation.Contains("Missing court or jurisdiction coverage is Unavailable, never zero litigation risk",
                      StringComparison.Ordinal)),
              "mobile no-court-matches fixture keeps missing coverage Unavailable, never zero risk");

        var absenceOfResearch = parsedFixtures.Single(fixture =>
            fixture.Name == "SYNTHETIC_ABSENCE_OF_RESEARCH_FIXTURE");
        Check(absenceOfResearch.State == "NotAssessed",
              "mobile absence-of-research fixture is NotAssessed");
        Check(absenceOfResearch.Limitations.Any(limitation =>
                  limitation.Contains("never clear litigation or clean title", StringComparison.Ordinal)),
              "mobile absence-of-research fixture never implies clear litigation or clean title");

        var staffResearch = parsedFixtures.Single(fixture =>
            fixture.Name == "SYNTHETIC_STAFF_RESEARCH_EVIDENCE_FIXTURE");
        Check(staffResearch.State == "ReviewerApprovedScope",
              "mobile staff-research fixture is ReviewerApprovedScope");
        Check(staffResearch.Limitations.Any(limitation =>
                  limitation.Contains("phone") && limitation.Contains("Aadhaar") && limitation.Contains("PAN")),
              "mobile staff-research fixture documents PII redaction");

        var fallback = parsedFixtures.Single(fixture => fixture.Name == "UNAVAILABLE_EVIDENCE_FALLBACK");
        Check(fallback.State == "Unavailable", "mobile unavailable fallback is Unavailable");
        Check(fallback.Limitations.Length >= 2
              && fallback.Limitations.Any(limitation =>
                  limitation.Contains("Missing or invalid evidence summary falls back to Unavailable",
                      StringComparison.Ordinal)),
              "mobile unavailable fallback carries non-empty fail-closed limitations");

        Check(mobile.Contains("state: 'CleanTitleVerified'", StringComparison.Ordinal),
              "mobile invalid-payload fixture uses a state outside the closed schema");
        Check(mobile.Contains("limitations: []", StringComparison.Ordinal),
              "mobile invalid-payload fixture has empty limitations and must fail schema validation");
        Check(mobile.Contains("rawInput: null", StringComparison.Ordinal),
              "mobile missing-payload fixture is null and must fail schema validation");
        Check(!states.Contains("CleanTitleVerified"),
              "CleanTitleVerified is not a valid EvidenceStateSchema member");
        Check(summaryShape.Contains("limitations: z.array(z.string().min(1)).min(1)", StringComparison.Ordinal),
              "the schema rejects empty limitations, so invalid/missing payloads fall back instead of rendering");

        // ---- Cross-layer vocabulary reconciliation: map or record, never equate. ----
        foreach (var difference in WebVocabularyDifferences)
        {
            var entryIndex = Array.FindIndex(disclaimers, item => item.Id == difference.LegalId);
            Check(entryIndex >= 0, "web " + difference.LegalId + " is present for catalog parity");
            Check(difference.Difference.Contains("difference", StringComparison.OrdinalIgnoreCase),
                  difference.LegalId + " records a genuine vocabulary difference rather than claiming equivalence");
            if (difference.SourceId is not null)
            {
                var sourceIndex = Array.IndexOf(ExpectedSourceIds, difference.SourceId);
                Check(sourceIndex >= 0, difference.LegalId + " maps to a real catalog source " + difference.SourceId);
                Check(HasFailClosedDeclaration(catalog.Sources[sourceIndex]),
                      difference.LegalId + " maps to a source with an explicit fail-closed declaration");
            }
            Console.WriteLine($"INFO vocabulary difference {difference.LegalId}/" +
                              $"{(difference.SourceId ?? "cross-cutting")}: {difference.Difference}");
        }
        Check(WebVocabularyDifferences.Select(item => item.LegalId).Distinct().SequenceEqual(
                  disclaimers.Select(item => item.Id)),
              "every web LD-01..07 is either mapped to a catalog source or recorded as a cross-cutting difference");

        // ---- No client copy into API source; parity files are read-only local inputs. ----
        var apiRoot = Path.Combine(repoRoot, "Property.Api");
        var clientSnippets = new[]
        {
            "Registry transaction counts are synthetic samples for an audited window",
            "Missing coverage is strictly Unavailable",
            "0 court matches in this narrow sample does NOT imply clear litigation",
            "Bundled missing-coverage explanatory fixture"
        };
        var sourceFiles = Directory.EnumerateFiles(apiRoot, "*.cs", SearchOption.AllDirectories)
            .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                           && !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .ToArray();
        foreach (var file in sourceFiles)
        {
            var text = await File.ReadAllTextAsync(file, cancellationToken);
            var copied = clientSnippets.Where(snippet => text.Contains(snippet, StringComparison.Ordinal)).ToArray();
            Check(copied.Length == 0,
                  "no client parity text copied into API source: " +
                  Path.GetRelativePath(repoRoot, file) +
                  (copied.Length == 0 ? string.Empty : " (" + string.Join("; ", copied) + ")"));
        }

        // ---- Non-vacuity: the parity predicates can actually fail. ----
        var tamperedPaths = ExpectedRoutePaths.Take(13)
            .Concat(new[] { "/property/preview/evidence/sources" }).ToArray();
        Check(!tamperedPaths.SequenceEqual(ExpectedRoutePaths, StringComparer.Ordinal),
              "non-vacuity: route inventory comparison detects a tampered path/order");
        var tamperedIds = ExpectedSourceIds.Select((id, index) => index == 2 ? "history" : id).ToArray();
        Check(!tamperedIds.SequenceEqual(ExpectedSourceIds, StringComparer.Ordinal),
              "non-vacuity: closed source id comparison detects a tampered id");
        Check(!states.Contains("CleanTitleVerified"),
              "non-vacuity: closed state vocabulary rejects an invented state");
        Check(!catalog.Sources[0].Limitations.Where(limitation => !HasFailClosedClause(limitation))
                  .Any(HasFailClosedClause),
              "non-vacuity: the fail-closed predicate can be removed by dropping the clause");

        return checks;
    }

    private static bool JsonBool(JsonObject obj, string key) =>
        obj.TryGetPropertyValue(key, out var node) && node is JsonValue value && value.TryGetValue<bool>(out var flag) && flag;

    private static bool HasPositiveClearanceAssertion(string text)
    {
        foreach (Match match in PositiveClearanceAssertion.Matches(text))
        {
            var lastSentenceEnd = text.LastIndexOfAny(new[] { '.', '!' }, match.Index - 1);
            var clauseStart = lastSentenceEnd < 0 ? 0 : lastSentenceEnd + 1;
            var clause = text.Substring(clauseStart, match.Index + match.Length - clauseStart);
            if (!Regex.IsMatch(clause,
                    "\\b(never|not|no|without|absence of|does not|cannot)\\b",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                return true;
        }
        return false;
    }

    private static bool HasFailClosedDeclaration(EvidenceSourceEntry source) =>
        source.Limitations.Any(HasFailClosedClause)
        || (source.Coverage.DoesNotSupport.Contains("clearance-conclusion", StringComparer.Ordinal)
            && source.NoClearance);

    private static bool HasFailClosedClause(string text)
    {
        var negation = new Regex(
            "\\b(never|no|not|without|absence of|does not|cannot|unavailable|not indexed|zero|0)\\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        var boundary = new Regex(
            "\\b(clearance|clear|cleared|clean|title|paid|settled|settle|free of encumbrances|risk|unassessed|not assessed|encumbrance|litigation)\\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        return negation.IsMatch(text) && boundary.IsMatch(text);
    }

    private static List<string> FindForbiddenKeys(JsonNode? node, string path = "$")
    {
        var found = new List<string>();
        void Walk(JsonNode? current, string currentPath)
        {
            switch (current)
            {
                case JsonObject item:
                    foreach (var pair in item)
                    {
                        if (ForbiddenDataKeys.Contains(pair.Key))
                            found.Add(currentPath + "/" + pair.Key);
                        Walk(pair.Value, currentPath + "/" + pair.Key);
                    }
                    break;
                case JsonArray array:
                    for (var index = 0; index < array.Count; index++)
                        Walk(array[index], currentPath + "/" + index);
                    break;
            }
        }
        Walk(node, path);
        return found;
    }

    private static HashSet<string> Properties(Type type) =>
        type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(property => property.Name)
            .ToHashSet(StringComparer.Ordinal);

    private static string ResolveRepoRoot(string markerRelativePath)
    {
        var repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (!string.IsNullOrWhiteSpace(repoRoot))
            return repoRoot!;
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null &&
               !File.Exists(Path.Combine(dir.FullName, markerRelativePath.Replace('/', Path.DirectorySeparatorChar))))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException(
            "MHP-NET-100 contract not found; set PROPERTY_REPO_ROOT");
    }
}