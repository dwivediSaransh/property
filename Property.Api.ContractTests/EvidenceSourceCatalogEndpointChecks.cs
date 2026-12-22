using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;

// MHP-NET-099: focused HTTP checks for GET /property/preview/evidence/sources
// against the real numeric loopback host and the accepted NET096 contract JSON.
// The suite proves the closed catalog and exact filter, bounded 400/404
// rejections with no echoed value, repeated-key and private/mutation/
// entitlement rejection, forged headers granting nothing, non-GET rejection
// inside the contract's closed status set, unchanged neighbouring routes, DI
// wiring and determinism. No live provider, persistence, identity, entitlement,
// property association, client cutover or deployment is involved.
public static class EvidenceSourceCatalogEndpointChecks
{
    private const string CatalogRoute = "/property/preview/evidence/sources";
    private const string ContractName = "property-evidence-source-catalog";
    private const string ContractStory = "MHP-NET-096";

    private static readonly string[] ExpectedSourceIds =
    [
        "registry",
        "record_of_rights",
        "court",
        "maharera",
        "municipal_tax",
        "cersai",
        "asr_stamp_duty",
    ];

    private static readonly string[] ExpectedRouteIds =
    [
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
        "GET_STAMP_DUTY_GUIDANCE",
    ];

    private static readonly string[] ExpectedRoutePaths =
    [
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
        "/property/preview/valuation/stamp-duty",
    ];

    private static readonly string[] ClosedErrorCodes =
    [
        "SOURCE_UNAVAILABLE",
        "MALFORMED_REQUEST",
    ];

    private static readonly string[] ClosedFields =
    [
        "request",
        "sourceFilter",
        "suppliedFieldNames",
    ];

    // Exact success key set from the NET096 positive example. A new key fails
    // closed until the contract is revised under its own story.
    private static readonly string[] SuccessKeys =
    [
        "available",
        "sourceIds",
        "routePaths",
        "syntheticProvenance",
        "noClearance",
        "fixtureJoinProhibited",
        "propertyAssociation",
    ];

    // Structural forbidden members: no counts, prices, amounts, scores, PII or
    // property/listing identifiers may appear in a success projection.
    private static readonly string[] ForbiddenSuccessKeys =
    [
        "Count",
        "TotalCount",
        "Price",
        "Amount",
        "Score",
        "Pii",
        "Ssn",
        "Phone",
        "Email",
        "Aadhaar",
        "Pan",
        "Passport",
        "DocumentNumber",
        "RegistrationNumber",
        "SurveyNumber",
        "CaseNumber",
        "AddressLine",
        "PinCode",
        "AccountNumber",
        "Ifsc",
        "BankAccount",
        "PropertyId",
        "ListingId",
        "PropertyIdentifier",
        "OwnerName",
        "OwnerContact",
        "Clearance",
        "Data",
    ];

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
              "accepted NET096 catalog contract loaded for HTTP checks");

        var closedEnums = contract["closedEnums"]!.AsObject();
        var contractSourceIds = closedEnums["sourceIds"]!.AsArray()
            .Select(item => item!.GetValue<string>()).ToArray();
        Check(contractSourceIds.SequenceEqual(ExpectedSourceIds),
              "contract closed source ids match the frozen seven in order");
        Check(closedEnums["coverageLevels"]!.AsArray()
                .Select(item => item!.GetValue<string>()).SequenceEqual(["ROUTE_METADATA_ONLY"]),
              "contract coverage level is the closed route-metadata-only value");
        Check(closedEnums["errorCodes"]!.AsArray()
                .Select(item => item!.GetValue<string>()).OrderBy(code => code, StringComparer.Ordinal)
                .SequenceEqual(ClosedErrorCodes.OrderBy(code => code, StringComparer.Ordinal)),
              "contract closed error codes equal the validator catalog");
        Check(closedEnums["httpStatuses"]!.AsArray()
                .Select(item => item!.GetValue<int>()).OrderBy(status => status)
                .SequenceEqual(new[] { 200, 400, 404 }),
              "contract closed http statuses are exactly 200/400/404");

        // Domain/contract parity: seven entries, fourteen routes, exact ids,
        // methods, paths, route-pair ids and synthetic fixture namespaces.
        var domain = EvidenceSourceCatalog.Default;
        Check(domain.Sources.Length == 7, "domain catalog has seven sources");
        Check(domain.SourceIds.SequenceEqual(ExpectedSourceIds),
              "domain source ids and order match the contract");
        Check(domain.RoutePaths.SequenceEqual(ExpectedRoutePaths),
              "domain route paths and order match the contract inventory");
        Check(domain.Routes.Length == 14, "domain catalog has fourteen routes");

        var contractSources = contract["sourceCatalog"]!.AsArray()
            .Select(item => item!.AsObject()).ToArray();
        Check(contractSources.Length == 7, "contract declares seven source entries");
        for (var index = 0; index < 7; index++)
        {
            var entry = contractSources[index];
            var source = domain.Sources[index];
            Check(entry["id"]?.GetValue<string>() == source.Id
                  && entry["displayName"]?.GetValue<string>() == source.DisplayName
                  && entry["sourceKind"]?.GetValue<string>() == source.SourceKind
                  && entry["routePairId"]?.GetValue<string>() == source.RoutePairId
                  && entry["noClearance"]?.GetValue<bool>() == source.NoClearance
                  && entry["fixtureJoinProhibited"]?.GetValue<bool>() == source.FixtureJoinProhibited
                  && entry["propertyAssociation"]?.GetValue<bool>() == source.PropertyAssociation,
                  "contract source " + index + " mirrors the domain entry metadata");
            var routes = entry["routes"]!.AsArray().Select(item => item!.AsObject()).ToArray();
            Check(routes.Length == 2, "contract source " + index + " declares two routes");
            for (var routeIndex = 0; routeIndex < 2; routeIndex++)
            {
                var route = routes[routeIndex];
                var domainRoute = source.Routes[routeIndex];
                Check(route["id"]?.GetValue<string>() == domainRoute.Id
                      && route["method"]?.GetValue<string>() == domainRoute.Method
                      && route["path"]?.GetValue<string>() == domainRoute.Path
                      && route["routePairId"]?.GetValue<string>() == domainRoute.RoutePairId
                      && route["syntheticFixtureNamespace"]?.GetValue<string>() == domainRoute.SyntheticFixtureNamespace
                      && route["registeredIn"]?.GetValue<string>() == "PropertyApplication.cs",
                      "contract route " + index + "." + routeIndex + " mirrors the domain route exactly");
            }
            var coverage = entry["coverage"]!.AsObject();
            Check(coverage["level"]?.GetValue<string>() == "ROUTE_METADATA_ONLY"
                  && coverage["indexState"]?.GetValue<string>() == "NOT_INDEXED"
                  && coverage["supports"]!.AsArray().Select(item => item!.GetValue<string>())
                        .SequenceEqual(["route-discovery", "synthetic-fixture-namespace", "limitation-disclosure"])
                  && coverage["doesNotSupport"]!.AsArray().Select(item => item!.GetValue<string>())
                        .SequenceEqual(["record-data", "document-retrieval", "clearance-conclusion", "fixture-join"]),
                  "contract source " + index + " carries the closed coverage and NOT_INDEXED state");
            Check(entry["limitations"]!.AsArray().All(item =>
                      item!.GetValue<string>().EndsWith('.') && item!.GetValue<string>().Length > 40),
                  "contract source " + index + " limitations are full synthetic sentences");
        }

        var inventory = contract["routeInventory"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        Check(inventory.Length == 14, "contract route inventory has fourteen entries");
        for (var index = 0; index < 14; index++)
        {
            var route = inventory[index];
            Check(route["id"]?.GetValue<string>() == ExpectedRouteIds[index]
                  && route["method"]?.GetValue<string>() == "GET"
                  && route["path"]?.GetValue<string>() == ExpectedRoutePaths[index]
                  && route["registeredIn"]?.GetValue<string>() == "PropertyApplication.cs",
                  "contract route inventory " + index + " is exact and registered in PropertyApplication.cs");
        }

        // Examples: three classes in stable order with the accepted directions.
        var examples = contract["examples"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        Check(examples.Length == 3, "contract contains all three catalog examples");
        Check(examples.Select(item => item["id"]?.GetValue<string>()).SequenceEqual([
            "catalog-example-positive-full-inventory",
            "catalog-example-unavailable-unknown-source",
            "catalog-example-malformed-request",
        ]), "contract example ids and order are stable");
        Check(examples.Select(item => item["class"]?.GetValue<string>()).SequenceEqual(
              ["positive", "unavailable", "malformed"]),
              "contract example classes are positive/unavailable/malformed");
        Check(examples.All(item => item["direction"]?.GetValue<string>() == "response"),
              "catalog examples are response shapes");

        // Actual host DI wiring: exactly one route endpoint, GET metadata, scoped
        // stateless service with no dependency to hide persistence/outbound behind.
        var endpointDataSource = services.GetRequiredService<EndpointDataSource>();
        var catalogEndpoints = endpointDataSource.Endpoints
            .OfType<RouteEndpoint>()
            .Where(endpoint => endpoint.RoutePattern.RawText == CatalogRoute)
            .ToArray();
        Check(catalogEndpoints.Length == 1,
              "host registers exactly one /property/preview/evidence/sources endpoint");

        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<EvidenceSourceCatalogService>();
            Check(service is not null, "host DI resolves the catalog service");
            using var otherScope = services.CreateScope();
            var otherService = otherScope.ServiceProvider.GetRequiredService<EvidenceSourceCatalogService>();
            Check(!ReferenceEquals(service, otherService),
                  "catalog service is scoped, not a shared mutable singleton");
        }
        var serviceConstructor = typeof(EvidenceSourceCatalogService).GetConstructors().Single();
        Check(serviceConstructor.GetParameters().Length == 0,
              "catalog service has exactly zero dependencies (pure composition, no persistence/outbound)");

        // Contract consistency: every inventory route is a real GET in the
        // implementation map and no catalog-only route was invented.
        var sourceFile = await File.ReadAllTextAsync(
            Path.Combine(await RepoRootAsync(cancellationToken), "Property.Api", "PropertyApplication.cs"),
            cancellationToken);
        foreach (var path in ExpectedRoutePaths)
            Check(sourceFile.Contains($"\"{path}\"", StringComparison.Ordinal),
                  "implementation registers catalog route " + path);
        Check(!sourceFile.Contains("/property/preview/evidence/sources/", StringComparison.Ordinal),
              "no invented catalog subpath exists in the implementation");

        // ---- Full catalog over real loopback HTTP. ----
        var full = await SendAsync(client, HttpMethod.Get, CatalogRoute, "", null, cancellationToken);
        Check(full.Status == HttpStatusCode.OK, "GET catalog returns 200");
        Check(full.ContentType is not null
              && full.ContentType.MediaType == "application/json"
              && string.Equals(full.ContentType.CharSet?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase),
              "GET catalog serves application/json; charset=utf-8");
        Check(full.Json is JsonObject, "GET catalog returns a JSON object");
        AssertNoLeak(full.Body, "full catalog", Check);

        var fullWire = full.Json!.AsObject();
        Check(ExactKeys(fullWire, SuccessKeys, "full catalog"), "full catalog emits the closed seven-key envelope");
        Check(fullWire["available"]?.GetValue<bool>() == true, "full catalog is available");
        Check(fullWire["sourceIds"]!.AsArray().Select(item => item!.GetValue<string>()).SequenceEqual(ExpectedSourceIds),
              "full catalog returns all seven source ids in canonical order");
        Check(fullWire["routePaths"]!.AsArray().Select(item => item!.GetValue<string>()).SequenceEqual(ExpectedRoutePaths),
              "full catalog returns all fourteen route paths in canonical order");
        var provenance = fullWire["syntheticProvenance"]!.AsObject();
        Check(provenance.Count == 3
              && provenance["kind"]?.GetValue<string>() == EvidenceSourceCatalog.ProvenanceKind
              && provenance["kind"]?.GetValue<string>() == "SYNTHETIC_LOCAL_PREVIEW"
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["noSourceRightsClaim"]?.GetValue<bool>() == true,
              "full catalog carries the closed synthetic provenance flags");
        Check(fullWire["noClearance"]?.GetValue<bool>() == true, "full catalog asserts no clearance");
        Check(fullWire["fixtureJoinProhibited"]?.GetValue<bool>() == true, "full catalog prohibits fixture joins");
        Check(fullWire["propertyAssociation"]?.GetValue<bool>() == false, "full catalog has no property association");
        AssertNoForbiddenKeys(fullWire, ForbiddenSuccessKeys, "full catalog", Check);
        AssertNoPrivateSentinels(fullWire, "full catalog", Check);

        // ---- Exact single filter. ----
        var court = await SendAsync(
            client, HttpMethod.Get, CatalogRoute, "sourceFilter=court", null, cancellationToken);
        Check(court.Status == HttpStatusCode.OK, "exact single filter returns 200");
        var courtWire = court.Json!.AsObject();
        Check(ExactKeys(courtWire, SuccessKeys, "court filter"), "court filter uses the closed envelope");
        Check(courtWire["sourceIds"]!.AsArray().Select(item => item!.GetValue<string>()).SequenceEqual(["court"]),
              "exact single filter returns exactly one source");
        Check(courtWire["routePaths"]!.AsArray().Select(item => item!.GetValue<string>())
                .SequenceEqual(["/property/preview/court/records", "/property/preview/court/tribunals"]),
              "exact single filter returns exactly that source's two routes");
        Check(!court.Body.Contains("registry", StringComparison.Ordinal)
              && !court.Body.Contains("asr_stamp_duty", StringComparison.Ordinal),
              "filtered catalog never contains an unfiltered source id");
        Check(!court.Body.Contains("/property/preview/registry/transactions", StringComparison.Ordinal),
              "filtered catalog never contains an unfiltered route path");
        AssertNoForbiddenKeys(courtWire, ForbiddenSuccessKeys, "court filter", Check);
        AssertNoPrivateSentinels(courtWire, "court filter", Check);

        // ---- Multi filter canonicalizes to catalog order, not input order. ----
        var multi = await SendAsync(
            client, HttpMethod.Get, CatalogRoute,
            "sourceFilter=cersai&sourceFilter=registry", null, cancellationToken);
        Check(multi.Status == HttpStatusCode.OK, "multi filter returns 200");
        Check(multi.Json!.AsObject()["sourceIds"]!.AsArray()
                .Select(item => item!.GetValue<string>()).SequenceEqual(["registry", "cersai"]),
              "multi filter returns canonical order, not input order");
        Check(multi.Json!.AsObject()["routePaths"]!.AsArray().Select(item => item!.GetValue<string>())
                .SequenceEqual(
                [
                    "/property/preview/registry/transactions",
                    "/property/preview/registry/encumbrance",
                    "/property/preview/encumbrance/cersai",
                    "/property/preview/encumbrance/charges",
                ]),
              "multi filter returns the four canonical routes for those sources");

        // ---- Full explicit filter equals the default catalog exactly. ----
        var reversed = string.Join("&",
            ExpectedSourceIds.Reverse().Select(id => "sourceFilter=" + Uri.EscapeDataString(id)));
        var explicitFull = await SendAsync(client, HttpMethod.Get, CatalogRoute, reversed, null, cancellationToken);
        Check(explicitFull.Status == HttpStatusCode.OK, "explicit full filter returns 200");
        Check(explicitFull.Body == full.Body,
              "explicit full filter in non-canonical order is byte-identical to the default catalog");
        Check(explicitFull.Json!.AsObject()["sourceIds"]!.AsArray()
                .Select(item => item!.GetValue<string>()).SequenceEqual(ExpectedSourceIds),
              "explicit full filter preserves canonical order");

        // ---- Unavailable: unknown source id is 404 without echo or projection. ----
        var unavailable = await SendAsync(
            client, HttpMethod.Get, CatalogRoute, "sourceFilter=history", null, cancellationToken);
        Check(unavailable.Status == HttpStatusCode.NotFound, "unknown source id returns 404");
        AssertCatalogError(unavailable.Json, "SOURCE_UNAVAILABLE", 404, "unknown source id", Check);
        Check(!unavailable.Body.Contains("history", StringComparison.Ordinal),
              "unknown source id value is never echoed");
        Check(unavailable.Json!.AsObject().ContainsKey("requestedSourceId") == false,
              "unavailable envelope omits the illustrative requestedSourceId (no echo)");

        foreach (var rejected in new[] { "Court", "COURT", " court", "history ", "SYN-REG-TRANSACTION", "property-1", "listing-1" })
        {
            var response = await SendAsync(
                client, HttpMethod.Get, CatalogRoute,
                "sourceFilter=" + Uri.EscapeDataString(rejected), null, cancellationToken);
            Check(response.Status == HttpStatusCode.NotFound,
                  "non-canonical or property-like id '" + rejected + "' returns 404");
            AssertCatalogError(response.Json, "SOURCE_UNAVAILABLE", 404,
                "rejected source id '" + rejected + "'", Check);
            Check(!response.Body.Contains(rejected.Trim(), StringComparison.Ordinal),
                  "rejected source id '" + rejected + "' is never echoed");
        }

        // 32-character unknown id is unavailable, not malformed; 33 is malformed.
        var unknown32 = new string('b', 32);
        var unknown32Response = await SendAsync(
            client, HttpMethod.Get, CatalogRoute, "sourceFilter=" + unknown32, null, cancellationToken);
        Check(unknown32Response.Status == HttpStatusCode.NotFound,
              "32-character unknown id is unavailable (404)");
        AssertCatalogError(unknown32Response.Json, "SOURCE_UNAVAILABLE", 404, "32-char unknown id", Check);
        Check(!unknown32Response.Body.Contains(unknown32, StringComparison.Ordinal),
              "32-character unknown id is never echoed");

        var overlong33 = new string('a', 33);
        var overlongResponse = await SendAsync(
            client, HttpMethod.Get, CatalogRoute, "sourceFilter=" + overlong33, null, cancellationToken);
        Check(overlongResponse.Status == HttpStatusCode.BadRequest,
              "33-character source id is malformed (400)");
        AssertCatalogError(overlongResponse.Json, "MALFORMED_REQUEST", 400, "overlong source id", Check);
        Check(!overlongResponse.Body.Contains(overlong33, StringComparison.Ordinal),
              "overlong source id is never echoed");

        // ---- Duplicate ids and duplicate non-filter keys are 400, no echo. ----
        var duplicateId = await SendAsync(
            client, HttpMethod.Get, CatalogRoute, "sourceFilter=court&sourceFilter=court", null, cancellationToken);
        Check(duplicateId.Status == HttpStatusCode.BadRequest, "duplicate source id is 400");
        AssertCatalogError(duplicateId.Json, "MALFORMED_REQUEST", 400, "duplicate source id", Check);
        Check(!duplicateId.Body.Contains("court", StringComparison.Ordinal),
              "duplicate source id value is never echoed");

        var duplicateOther = await SendAsync(
            client, HttpMethod.Get, CatalogRoute, "sourceFilter=court&email=a&email=b", null, cancellationToken);
        Check(duplicateOther.Status == HttpStatusCode.BadRequest, "duplicate non-filter key is 400");
        AssertCatalogError(duplicateOther.Json, "MALFORMED_REQUEST", 400, "duplicate non-filter key", Check);
        Check(!duplicateOther.Body.Contains("email", StringComparison.Ordinal)
              && !duplicateOther.Body.Contains("a&email=b", StringComparison.Ordinal),
              "duplicate non-filter key is never echoed");

        var emptyFilter = await SendAsync(
            client, HttpMethod.Get, CatalogRoute, "sourceFilter=", null, cancellationToken);
        Check(emptyFilter.Status == HttpStatusCode.BadRequest, "empty sourceFilter is 400");
        AssertCatalogError(emptyFilter.Json, "MALFORMED_REQUEST", 400, "empty sourceFilter", Check);

        // ---- Private/mutation/entitlement field names are 400 with no echo. ----
        string[] deniedFields = ["email", "phone", "aadhaar", "pan", "registrationNumber",
            "create", "update", "delete", "write", "upsert", "role", "admin", "permissions", "scope"];
        foreach (var field in deniedFields)
        {
            var response = await SendAsync(
                client, HttpMethod.Get, CatalogRoute,
                "sourceFilter=court&" + field + "=sentinel-value", null, cancellationToken);
            Check(response.Status == HttpStatusCode.BadRequest,
                  "denied query key '" + field + "' is 400");
            AssertCatalogError(response.Json, "MALFORMED_REQUEST", 400,
                "denied query key '" + field + "'", Check);
            Check(!response.Body.Contains("sentinel-value", StringComparison.Ordinal),
                  "denied query key '" + field + "' value is never echoed");
        }

        var overlongField = new string('z', 65);
        var overlongFieldResponse = await SendAsync(
            client, HttpMethod.Get, CatalogRoute,
            "sourceFilter=court&" + overlongField + "=1", null, cancellationToken);
        Check(overlongFieldResponse.Status == HttpStatusCode.BadRequest,
              "overlong supplied field name is 400");
        AssertCatalogError(overlongFieldResponse.Json, "MALFORMED_REQUEST", 400,
            "overlong supplied field name", Check);
        Check(!overlongFieldResponse.Body.Contains(overlongField, StringComparison.Ordinal),
              "overlong field name is never echoed");

        var manyFields = string.Join("&",
            Enumerable.Range(0, 257).Select(index => "f" + index + "=1"));
        var manyFieldsResponse = await SendAsync(
            client, HttpMethod.Get, CatalogRoute, "sourceFilter=court&" + manyFields, null, cancellationToken);
        Check(manyFieldsResponse.Status == HttpStatusCode.BadRequest,
              "257 supplied field names are 400");
        AssertCatalogError(manyFieldsResponse.Json, "MALFORMED_REQUEST", 400, "257 supplied field names", Check);

        // ---- Oversized raw query is capped before shaping, with no echo. ----
        var padding = new string('p', 5 * 1024);
        var oversized = await SendAsync(
            client, HttpMethod.Get, CatalogRoute,
            "sourceFilter=court&padding=" + padding, null, cancellationToken);
        Check(oversized.Status == HttpStatusCode.BadRequest, "oversized raw query is a bounded 400");
        AssertCatalogError(oversized.Json, "MALFORMED_REQUEST", 400, "oversized raw query", Check);
        Check(!oversized.Body.Contains(padding, StringComparison.Ordinal)
              && !oversized.Body.Contains("padding", StringComparison.Ordinal),
              "oversized query never echoes padding or its key");

        // ---- Neutral unknown key is accepted by the frozen validator, never echoed. ----
        var neutral = await SendAsync(
            client, HttpMethod.Get, CatalogRoute,
            "sourceFilter=court&neutralField=1", null, cancellationToken);
        Check(neutral.Status == HttpStatusCode.OK, "neutral supplied field name stays valid");
        Check(neutral.Json!.AsObject()["sourceIds"]!.AsArray()
                .Select(item => item!.GetValue<string>()).SequenceEqual(["court"]),
              "neutral supplied field name does not alter the exact filter");
        Check(!neutral.Body.Contains("neutralField", StringComparison.Ordinal),
              "neutral supplied field name is never echoed");

        // ---- Non-GET methods are rejected with the closed 400 envelope. ----
        foreach (var method in new[] { HttpMethod.Post, HttpMethod.Put, HttpMethod.Patch,
            HttpMethod.Delete, HttpMethod.Head, HttpMethod.Options })
        {
            var response = await SendAsync(client, method, CatalogRoute, "sourceFilter=court", null, cancellationToken);
            Check(response.Status == HttpStatusCode.BadRequest,
                  method.Method + " catalog route is rejected with 400");
            if (method == HttpMethod.Head)
            {
                // HTTP semantics: HEAD carries headers but no body, so the
                // envelope assertions apply to the other methods only.
                Check(response.Body.Length == 0, "HEAD catalog route carries no body per HTTP semantics");
                continue;
            }
            AssertCatalogError(response.Json, "MALFORMED_REQUEST", 400,
                method.Method + " catalog route", Check);
            Check(response.Json!.AsObject().ContainsKey("sourceIds") == false,
                  method.Method + " catalog route returns no catalog projection");
        }

        // ---- Forged role/app headers grant nothing and do not alter the payload. ----
        using var cleanRequest = new HttpRequestMessage(
            HttpMethod.Get, CatalogRoute + "?sourceFilter=court");
        using var forgedRequest = new HttpRequestMessage(
            HttpMethod.Get, CatalogRoute + "?sourceFilter=court");
        forgedRequest.Headers.TryAddWithoutValidation("x-role", "admin");
        forgedRequest.Headers.TryAddWithoutValidation("x-grant-entitlement", "true");
        forgedRequest.Headers.TryAddWithoutValidation("x-app-slug", "debt-free");
        forgedRequest.Headers.TryAddWithoutValidation("x-client-platform-extra", "mobile_app");
        forgedRequest.Headers.TryAddWithoutValidation("x-permissions", "property:research:read");
        using var cleanResponse = await client.SendAsync(cleanRequest, cancellationToken);
        using var forgedResponse = await client.SendAsync(forgedRequest, cancellationToken);
        Check(cleanResponse.StatusCode == HttpStatusCode.OK, "clean catalog request succeeds");
        Check(forgedResponse.StatusCode == HttpStatusCode.OK, "forged headers still allow the synthetic preview");
        var cleanBody = await cleanResponse.Content.ReadAsStringAsync(cancellationToken);
        var forgedBody = await forgedResponse.Content.ReadAsStringAsync(cancellationToken);
        Check(JsonNode.DeepEquals(JsonNode.Parse(cleanBody), JsonNode.Parse(forgedBody)),
              "forged role/app/entitlement headers do not alter the catalog envelope");

        // Forged headers must not upgrade a rejection either: unknown ids and
        // malformed inputs stay 404/400 with no projection.
        foreach (var (query, expectedStatus) in new[] { ("sourceFilter=history", 404), ("sourceFilter=court&email=x", 400) })
        {
            using var forgedNegative = new HttpRequestMessage(HttpMethod.Get, CatalogRoute + "?" + query);
            forgedNegative.Headers.TryAddWithoutValidation("x-role", "admin");
            forgedNegative.Headers.TryAddWithoutValidation("x-grant-entitlement", "true");
            forgedNegative.Headers.TryAddWithoutValidation("x-app-slug", "debt-free");
            using var forgedNegativeResponse = await client.SendAsync(forgedNegative, cancellationToken);
            Check((int)forgedNegativeResponse.StatusCode == expectedStatus,
                  "forged headers do not upgrade " + query + " to a catalog");
            var forgedNegativeBody = await forgedNegativeResponse.Content.ReadAsStringAsync(cancellationToken);
            Check(forgedNegativeBody.Contains("sourceIds") == false,
                  "forged headers on a rejection return no catalog projection");
        }

        // ---- Neighbouring routes remain wired and unchanged. ----
        using (var foundation = await client.SendAsync(
                   new HttpRequestMessage(HttpMethod.Get, "/property/foundation"), cancellationToken))
        {
            Check(foundation.StatusCode == HttpStatusCode.OK, "/property/foundation still serves its contract");
        }
        using (var maha = await client.SendAsync(
                   new HttpRequestMessage(HttpMethod.Get,
                       "/property/preview/maharera/projects?registrationNumber=P52100000001"), cancellationToken))
        {
            var json = JsonNode.Parse(await maha.Content.ReadAsStringAsync(cancellationToken))!.AsObject();
            Check(maha.StatusCode == HttpStatusCode.OK && json["projects"]!.AsArray().Count == 1,
                  "neighbouring MahaRERA route remains wired after catalog registration");
        }
        using (var courtRoute = await client.SendAsync(
                   new HttpRequestMessage(HttpMethod.Get,
                       "/property/preview/court/records?listingId=court-pune-civil-142"), cancellationToken))
        {
            var json = JsonNode.Parse(await courtRoute.Content.ReadAsStringAsync(cancellationToken))!.AsObject();
            Check(courtRoute.StatusCode == HttpStatusCode.OK && json["records"]!.AsArray().Count == 1,
                  "neighbouring Court Record route remains wired after catalog registration");
        }
        foreach (var path in new[] { "/property/preview/evidence", "/property/preview/evidence/source",
            "/property/preview/evidence/sources/extra" })
        {
            using var unknown = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, path), cancellationToken);
            Check(unknown.StatusCode == HttpStatusCode.NotFound, path + " is not exposed");
        }

        // ---- Determinism and operation isolation on the wire. ----
        var first = await SendAsync(client, HttpMethod.Get, CatalogRoute, "", null, cancellationToken);
        var second = await SendAsync(client, HttpMethod.Get, CatalogRoute, "", null, cancellationToken);
        Check(first.Body == second.Body, "identical full requests return byte-identical deterministic JSON");
        var courtAgain = await SendAsync(
            client, HttpMethod.Get, CatalogRoute, "sourceFilter=court", null, cancellationToken);
        Check(courtAgain.Body == court.Body, "repeat identical filtered requests are byte-identical");
        Check(!courtAgain.Body.Contains("/property/preview/valuation/asr", StringComparison.Ordinal),
              "court filtered response never exposes an unrelated source route");

        // The endpoint passes the request-aborted token to the service; the
        // service-level cancellation proof lives in NET098. This source check
        // pins the wiring so a future edit cannot drop the token silently.
        var endpointSource = await File.ReadAllTextAsync(
            Path.Combine(await RepoRootAsync(cancellationToken), "Property.Api", "PropertyApplication.cs"),
            cancellationToken);
        Check(endpointSource.Contains("service.GetCatalogAsync(request, cancellationToken)", StringComparison.Ordinal),
              "catalog handler passes the request cancellation token to the service");

        Console.WriteLine($"{checks} focused MHP-NET-099 endpoint checks passed");
        return checks;
    }

    private static bool ExactKeys(JsonObject wire, string[] expected, string label)
    {
        if (wire.Count != expected.Length) return false;
        foreach (var key in expected)
            if (!wire.ContainsKey(key)) return false;
        return true;
    }

    private static void AssertCatalogError(JsonNode? json, string expectedCode, int expectedStatus,
        string label, Action<bool, string> check)
    {
        var wire = json?.AsObject();
        check(wire is not null, label + " carries a JSON object");
        if (wire is null) return;
        check(wire.Count == 7,
              label + " exposes the closed seven-key failure envelope");
        check(wire["available"]?.GetValue<bool>() == false, label + " is marked unavailable");
        check(wire["errorCode"]?.GetValue<string>() == expectedCode,
              label + " carries the accepted code " + expectedCode);
        check(wire["httpStatus"]?.GetValue<int>() == expectedStatus,
              label + " carries httpStatus " + expectedStatus);
        check(wire["message"]?.GetValue<string>() == (expectedCode == "MALFORMED_REQUEST"
                ? "Malformed request. No catalog or value is echoed."
                : "Unknown source id. The closed catalog contains seven sources."),
              label + " uses the constant bounded message");
        check(wire["echo"]?.GetValue<bool>() == false, label + " explicitly does not echo");
        check(wire["data"] is null, label + " carries null data");
        check(wire["clearance"] is null, label + " carries null clearance");
        check(!wire.ContainsKey("requestedSourceId"), label + " never carries the rejected id");
        check(!wire.ContainsKey("catalog") && !wire.ContainsKey("projection"),
              label + " carries no catalog or projection");
        check(!wire.ContainsKey("field") && !wire.ContainsKey("echoedInput") && !wire.ContainsKey("value"),
              label + " never exposes the rejected field or input");
    }

    private static void AssertNoForbiddenKeys(JsonNode? node, string[] forbidden, string label,
        Action<bool, string> check)
    {
        if (node is JsonObject obj)
        {
            foreach (var (key, value) in obj)
            {
                check(!forbidden.Contains(key, StringComparer.Ordinal),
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

    private static void AssertNoPrivateSentinels(JsonNode? node, string label, Action<bool, string> check)
    {
        if (node is JsonObject obj)
        {
            foreach (var (key, value) in obj)
            {
                check(!key.Contains("password", StringComparison.OrdinalIgnoreCase)
                      && !key.Contains("token", StringComparison.OrdinalIgnoreCase)
                      && !key.Contains("secret", StringComparison.OrdinalIgnoreCase),
                      label + " has no credential-like field " + key);
                AssertNoPrivateSentinels(value, label + "." + key, check);
            }
        }
        else if (node is JsonArray array)
        {
            var index = 0;
            foreach (var item in array)
                AssertNoPrivateSentinels(item, label + "[" + index++ + "]", check);
        }
        else if (node is JsonValue value && value.GetValueKind() == JsonValueKind.String)
        {
            var text = value.GetValue<string>();
            check(!text.Contains("SYN-", StringComparison.Ordinal),
                  label + " carries no synthetic fixture namespace");
        }
    }

    private static void AssertNoLeak(string body, string label, Action<bool, string> check)
    {
        foreach (var marker in new[]
                 { "Exception", "StackTrace", "services/property-api", "Microsoft.AspNetCore",
                   "connectionString", "credential", "password" })
            check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
    }

    private static async Task<JsonObject> LoadContractAsync(CancellationToken cancellationToken)
    {
        var repoRoot = await RepoRootAsync(cancellationToken);
        return JsonNode.Parse(await File.ReadAllTextAsync(
            Path.Combine(repoRoot, "contracts", "api-preview", "EVIDENCE_SOURCE_CATALOG_CONTRACT.json"),
            cancellationToken))!.AsObject();
    }

    private static async Task<string> RepoRootAsync(CancellationToken cancellationToken)
    {
        var fromEnvironment = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (!string.IsNullOrWhiteSpace(fromEnvironment))
            return fromEnvironment;
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null
               && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "EVIDENCE_SOURCE_CATALOG_CONTRACT.json")))
            dir = dir.Parent;
        if (dir is null)
            throw new InvalidOperationException("NET096 contract not found; set PROPERTY_REPO_ROOT");
        return dir.FullName;
    }

    private static async Task<(HttpStatusCode Status, System.Net.Http.Headers.MediaTypeHeaderValue? ContentType,
        string Body, JsonNode? Json)> SendAsync(
        HttpClient client, HttpMethod method, string route, string query, JsonObject? headers,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, route + (query.Length == 0 ? "" : "?" + query));
        if (headers is not null)
            foreach (var (key, value) in headers)
                request.Headers.TryAddWithoutValidation(key, value?.GetValue<string>() ?? string.Empty);
        using var response = await client.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        var json = string.IsNullOrWhiteSpace(body) ? null : JsonNode.Parse(body);
        return (response.StatusCode, response.Content.Headers.ContentType, body, json);
    }
}