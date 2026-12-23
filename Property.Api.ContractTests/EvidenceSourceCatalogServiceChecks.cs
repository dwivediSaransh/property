using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-098 checks: exercise the real application service against
// the NET097 domain and the accepted NET096 contract JSON. Covers the full
// seven-source catalog, exact single/multi filters in canonical order,
// unknown/malformed requests with the contract's 404/400 mapping,
// missing-evidence non-assessment, forbidden count/price/score/PII/property
// members, order and repeatability, and cancellation. No HTTP endpoint, live
// source, provider, persistence or client cutover is exercised.
public static class EvidenceSourceCatalogServiceChecks
{
    private static readonly string[] ExpectedSourceIds =
    [
        "registry",
        "record_of_rights",
        "court",
        "maharera",
        "municipal_tax",
        "cersai",
        "asr_stamp_duty"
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
        "GET_STAMP_DUTY_GUIDANCE"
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
        "/property/preview/valuation/stamp-duty"
    ];

    private static readonly string[] ClosedErrorCodes =
    [
        "SOURCE_UNAVAILABLE",
        "MALFORMED_REQUEST"
    ];

    private static readonly string[] ClosedFields =
    [
        "request",
        "sourceFilter",
        "suppliedFieldNames"
    ];

    private static readonly string[] ForbiddenResultMembers =
    [
        "Data",
        "Available",
        "Clearance",
        "Count",
        "TotalCount",
        "RecordCount",
        "Price",
        "Prices",
        "Amount",
        "Amounts",
        "Score",
        "Scores",
        "Pii",
        "Ssn",
        "Phone",
        "Email",
        "Aadhaar",
        "Pan",
        "PropertyId",
        "ListingId",
        "PropertyIdentifier",
        "RiskScore",
        "Ownership",
        "Title",
        "Encumbrance",
        "Tax",
        "Fixture",
        "RawData"
    ];

    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        static string? Raw(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

        static bool? Flag(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;

        static JsonArray Array(JsonNode? node) =>
            node is JsonArray array ? array : throw new InvalidOperationException("expected JSON array");

        static JsonObject Object(JsonNode? node) =>
            node is JsonObject item ? item : throw new InvalidOperationException("expected JSON object");

        static string[] Strings(JsonNode? node) =>
            Array(node).Select(item => Raw(item) ?? throw new InvalidOperationException("expected string array item")).ToArray();

        static int[] Numbers(JsonNode? node) =>
            Array(node).Select(item => item is JsonValue value && value.TryGetValue<int>(out var number)
                    ? number
                    : throw new InvalidOperationException("expected integer array item"))
                .ToArray();

        static string[] RouteStrings(JsonNode? routesNode, string field) =>
            Array(routesNode).Select(route => Raw(Object(route)[field])!)
                .ToArray();

        // The accepted contract is read-only planning metadata; the service
        // must compose the domain implementation of it, never the JSON itself.
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null &&
                   !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "EVIDENCE_SOURCE_CATALOG_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("MHP-NET-096 contract not found; set PROPERTY_REPO_ROOT");

        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview", "EVIDENCE_SOURCE_CATALOG_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!;
        var contractObject = contract.AsObject();

        // ---- Contract identity and boundary (the accepted source contract). ----
        Check(Raw(contractObject["contract"]) == "property-evidence-source-catalog",
              "contract id is property-evidence-source-catalog");
        Check(Raw(contractObject["story"]) == "MHP-NET-096",
              "contract is bound to MHP-NET-096");
        Check(Flag(contractObject["languageNeutral"]) == true, "contract is language neutral");
        Check(Raw(contractObject["status"]) == "accepted-planning-contract",
              "contract status is accepted-planning-contract");

        var boundary = Object(contractObject["boundary"]);
        Check(Flag(boundary["runtimeEndpointInThisSlice"]) == false,
              "boundary declares no runtime endpoint in this slice");
        Check(Flag(boundary["provenanceOnly"]) == true, "boundary is provenance only");
        Check(Flag(boundary["noLiveSource"]) == true, "boundary declares no live source");
        Check(Flag(boundary["noPropertyAssociation"]) == true, "boundary declares no property association");
        Check(Flag(boundary["noClearance"]) == true, "boundary declares no clearance");
        Check(Flag(boundary["fixtureJoinProhibited"]) == true, "boundary prohibits fixture joins");
        Check(Flag(boundary["noCountsPricesOrPii"]) == true, "boundary prohibits counts, prices and PII");
        Check(Flag(boundary["noScores"]) == true, "boundary prohibits scores");

        var closedEnums = Object(contractObject["closedEnums"]);
        Check(Strings(closedEnums["sourceIds"]).SequenceEqual(ExpectedSourceIds),
              "contract closed source ids are the seven stable families");
        Check(Strings(closedEnums["coverageLevels"]).SequenceEqual(["ROUTE_METADATA_ONLY"]),
              "contract has one closed coverage level");
        Check(Strings(closedEnums["errorCodes"]).SequenceEqual(ClosedErrorCodes),
              "contract error codes are the two bounded codes");
        Check(Numbers(closedEnums["httpStatuses"]).SequenceEqual([200, 400, 404]),
              "contract http statuses are 200/400/404");

        // ---- Contract source inventory and route pairs. ----
        var contractSources = Array(contractObject["sourceCatalog"]);
        Check(contractSources.Count == 7, "contract declares exactly seven source families");
        Check(contractSources.Select(item => Raw(Object(item)["id"])).SequenceEqual(ExpectedSourceIds),
              "contract source ids and stable order are the closed seven");

        var contractRouteIds = contractSources.SelectMany(item => RouteStrings(Object(item)["routes"], "id")).ToArray();
        Check(contractRouteIds.SequenceEqual(ExpectedRouteIds),
              "contract route ids and stable order are the closed fourteen");
        var contractRoutePaths = contractSources.SelectMany(item => RouteStrings(Object(item)["routes"], "path")).ToArray();
        Check(contractRoutePaths.SequenceEqual(ExpectedRoutePaths),
              "contract route paths and stable order are the closed fourteen");

        foreach (var item in contractSources)
        {
            var entry = Object(item);
            var routes = Array(entry["routes"]);
            Check(routes.Count == 2, "contract source " + Raw(entry["id"]) + " declares exactly two routes");
            Check(Strings(entry["limitations"]).Length == 3,
                  "contract source " + Raw(entry["id"]) + " declares exactly three limitations");
            var coverage = Object(entry["coverage"]);
            Check(Raw(coverage["level"]) == "ROUTE_METADATA_ONLY",
                  "contract source " + Raw(entry["id"]) + " coverage is route metadata only");
            Check(Raw(coverage["indexState"]) == "NOT_INDEXED",
                  "contract source " + Raw(entry["id"]) + " index state is NOT_INDEXED");
            Check(Flag(entry["noClearance"]) == true, "contract source " + Raw(entry["id"]) + " declares no clearance");
            Check(Flag(entry["fixtureJoinProhibited"]) == true,
                  "contract source " + Raw(entry["id"]) + " prohibits fixture joins");
            Check(Flag(entry["propertyAssociation"]) == false,
                  "contract source " + Raw(entry["id"]) + " has no property association");
        }

        var contractFixtureNamespaces = contractSources
            .SelectMany(item => Array(Object(item)["routes"]).Select(route => Raw(Object(route)["syntheticFixtureNamespace"])!))
            .ToArray();
        Check(contractFixtureNamespaces.Distinct(StringComparer.Ordinal).Count() == 14,
              "contract has fourteen distinct synthetic fixture namespaces");
        Check(contractFixtureNamespaces.All(fixtureNamespace => !ExpectedSourceIds.Contains(fixtureNamespace)),
              "no synthetic fixture namespace is a source id");
        Check(contractRoutePaths.All(path => !path.Contains("property-", StringComparison.OrdinalIgnoreCase) || path.StartsWith("/property/preview/", StringComparison.Ordinal)),
              "no route path embeds a property identifier");

        // ---- Examples replayed against the contract. ----
        var examples = Array(contractObject["examples"]);
        Check(examples.Count == 3, "contract declares the three accepted examples");
        var exampleById = examples.ToDictionary(
            item => Raw(Object(item)["id"])!,
            item => Object(item),
            StringComparer.Ordinal);
        Check(exampleById.Count == 3, "example ids are unique and complete");

        var positiveExample = Object(exampleById["catalog-example-positive-full-inventory"]);
        Check(Raw(positiveExample["class"]) == "positive" && Raw(positiveExample["direction"]) == "response",
              "positive example is a response in the positive class");
        Check(Number(Object(positiveExample["expect"])["httpStatus"]) == 200,
              "positive example expects 200");

        var unavailableExample = Object(exampleById["catalog-example-unavailable-unknown-source"]);
        Check(Raw(unavailableExample["class"]) == "unavailable", "unavailable example is in the unavailable class");
        Check(Number(Object(unavailableExample["expect"])["httpStatus"]) == 404,
              "unavailable example expects 404");
        Check(Raw(Object(unavailableExample["payload"])["requestedSourceId"]) == "history",
              "unavailable example requests the unknown source id history");

        var malformedExample = Object(exampleById["catalog-example-malformed-request"]);
        Check(Raw(malformedExample["class"]) == "malformed", "malformed example is in the malformed class");
        Check(Number(Object(malformedExample["expect"])["httpStatus"]) == 400,
              "malformed example expects 400");

        // ---- Domain default catalog equals the accepted contract exactly. ----
        var catalog = EvidenceSourceCatalog.Default;
        Check(catalog.Sources.Length == 7, "default catalog has seven sources");
        Check(catalog.Sources.Select(source => source.Id).SequenceEqual(ExpectedSourceIds),
              "default catalog source ids and order are the closed seven");
        Check(catalog.Routes.Length == 14, "default catalog has fourteen routes");
        Check(catalog.RoutePaths.SequenceEqual(ExpectedRoutePaths),
              "default catalog route paths and order are the closed fourteen");
        Check(catalog.Routes.Select(route => route.Id).SequenceEqual(ExpectedRouteIds),
              "default catalog route ids and order are the closed fourteen");

        for (var index = 0; index < contractSources.Count; index++)
        {
            var contractEntry = Object(contractSources[index]);
            var id = Raw(contractEntry["id"])!;
            var source = catalog.Find(id);
            Check(source is not null, "default catalog contains contract source " + id);
            var entry = source!;

            Check(entry.DisplayName == Raw(contractEntry["displayName"]),
                  "default source " + id + " display name matches the contract");
            Check(entry.SourceKind == Raw(contractEntry["sourceKind"]),
                  "default source " + id + " source kind matches the contract");
            Check(entry.RoutePairId == Raw(contractEntry["routePairId"]),
                  "default source " + id + " route pair matches the contract");

            var contractRoutes = Array(contractEntry["routes"]);
            Check(entry.Routes.Length == contractRoutes.Count,
                  "default source " + id + " route count matches the contract");
            for (var routeIndex = 0; routeIndex < contractRoutes.Count; routeIndex++)
            {
                var contractRoute = Object(contractRoutes[routeIndex]);
                var route = entry.Routes[routeIndex];
                Check(route.Id == Raw(contractRoute["id"]),
                      "default source " + id + " route " + routeIndex + " id matches the contract");
                Check(route.Method == Raw(contractRoute["method"]),
                      "default source " + id + " route " + routeIndex + " method matches the contract");
                Check(route.Path == Raw(contractRoute["path"]),
                      "default source " + id + " route " + routeIndex + " path matches the contract");
                Check(route.RoutePairId == Raw(contractRoute["routePairId"]),
                      "default source " + id + " route " + routeIndex + " route pair matches the contract");
                Check(route.SyntheticFixtureNamespace == Raw(contractRoute["syntheticFixtureNamespace"]),
                      "default source " + id + " route " + routeIndex + " fixture namespace matches the contract");
            }

            var contractCoverage = Object(contractEntry["coverage"]);
            Check(entry.Coverage.Level == EvidenceSourceCoverageLevel.RouteMetadataOnly
                  && Raw(contractCoverage["level"]) == "ROUTE_METADATA_ONLY",
                  "default source " + id + " coverage level matches the contract");
            Check(entry.Coverage.Supports.SequenceEqual(Strings(contractCoverage["supports"])),
                  "default source " + id + " supports match the contract");
            Check(entry.Coverage.DoesNotSupport.SequenceEqual(Strings(contractCoverage["doesNotSupport"])),
                  "default source " + id + " does-not-support match the contract");
            Check(entry.Coverage.IndexState == EvidenceSourceIndexState.NotIndexed
                  && Raw(contractCoverage["indexState"]) == "NOT_INDEXED",
                  "default source " + id + " index state matches the contract");
            Check(entry.Limitations.SequenceEqual(Strings(contractEntry["limitations"])),
                  "default source " + id + " limitations match the contract exactly");

            Check(entry.NoClearance && Flag(contractEntry["noClearance"]) == true,
                  "default source " + id + " keeps evidence unassessed (no clearance)");
            Check(entry.FixtureJoinProhibited && Flag(contractEntry["fixtureJoinProhibited"]) == true,
                  "default source " + id + " prohibits fixture joins");
            Check(!entry.PropertyAssociation && Flag(contractEntry["propertyAssociation"]) == false,
                  "default source " + id + " has no property association");
            Check(entry.Limitations.Length == 3
                  && entry.Limitations.Any(limitation => limitation.StartsWith("Synthetic", StringComparison.Ordinal))
                  && entry.Limitations.All(limitation => limitation.EndsWith('.') && limitation.Length > 40),
                  "default source " + id + " limitations are three synthetic full sentences");
        }

        Check(catalog.Sources.All(source => source.Routes.All(route => route.Method == "GET")),
              "every catalog route is a read-only GET");
        Check(catalog.Routes.Select(route => route.Id).Distinct(StringComparer.Ordinal).Count() == 14,
              "all fourteen route ids are unique");
        Check(catalog.RoutePaths.Distinct(StringComparer.Ordinal).Count() == 14,
              "all fourteen route paths are unique");
        Check(catalog.Sources.Select(source => source.RoutePairId).Distinct(StringComparer.Ordinal).Count() == 7,
              "all seven route pairs are unique per source");
        Check(catalog.Sources.All(source => source.Coverage.Level == EvidenceSourceCoverageLevel.RouteMetadataOnly),
              "every default entry is route-metadata-only coverage");
        Check(catalog.Sources.All(source => source.Coverage.IndexState == EvidenceSourceIndexState.NotIndexed),
              "every default entry is NOT_INDEXED");

        // ---- Service: positive full catalog. ----
        var service = new EvidenceSourceCatalogService();
        var positive = await service.GetCatalogAsync(Request(filter: null, filterPresent: false), cancellationToken);
        Check(positive.IsSuccess, "service returns a success for a request with no filter");
        Check(positive.StatusCode == 200, "service full catalog status is 200");
        Check(positive.Outcome == "CATALOG", "service full catalog outcome is CATALOG");
        Check(positive.Catalog is not null, "service full catalog carries a catalog");
        Check(positive.Errors.Length == 0, "service full catalog carries no errors");
        Check(positive.Catalog!.Sources.Length == 7, "service full catalog has seven sources");
        Check(positive.Catalog.Sources.Select(source => source.Id).SequenceEqual(ExpectedSourceIds),
              "service full catalog preserves the closed source order");
        Check(positive.Catalog.RoutePaths.SequenceEqual(ExpectedRoutePaths),
              "service full catalog preserves the closed route order");
        Check(positive.Catalog.RoutePaths.SequenceEqual(catalog.RoutePaths),
              "service full catalog equals the domain default catalog routes");

        var positivePayload = Object(positiveExample["payload"]);
        Check(Strings(positivePayload["sourceIds"]).SequenceEqual(positive.Catalog.SourceIds),
              "contract positive example source ids are exactly the service catalog");
        Check(Strings(positivePayload["routePaths"]).SequenceEqual(positive.Catalog.RoutePaths),
              "contract positive example route paths are exactly the service catalog");
        Check(Flag(positivePayload["noClearance"]) == true && positive.Catalog.Sources.All(source => source.NoClearance),
              "contract positive example no-clearance matches the service catalog");
        Check(Flag(positivePayload["fixtureJoinProhibited"]) == true
              && positive.Catalog.Sources.All(source => source.FixtureJoinProhibited),
              "contract positive example fixture-join prohibition matches the service catalog");
        Check(Flag(positivePayload["propertyAssociation"]) == false
              && positive.Catalog.Sources.All(source => !source.PropertyAssociation),
              "contract positive example no property association matches the service catalog");

        // ---- Service: exact single filters return one entry. ----
        foreach (var id in ExpectedSourceIds)
        {
            var filtered = await service.GetCatalogAsync(Request([id], true), cancellationToken);
            Check(filtered.IsSuccess && filtered.StatusCode == 200 && filtered.Outcome == "CATALOG",
                  "service accepts an exact single filter for " + id);
            Check(filtered.Catalog is not null, "service filtered catalog for " + id + " carries a catalog");
            Check(filtered.Catalog!.Sources.Length == 1,
                  "service exact filter for " + id + " returns exactly one entry");
            Check(filtered.Catalog.Sources[0].Id == id,
                  "service exact filter for " + id + " returns that source");
            Check(filtered.Catalog.Sources[0].Routes.SequenceEqual(catalog.Find(id)!.Routes),
                  "service exact filter for " + id + " preserves that source's routes");
            Check(filtered.Catalog.RoutePaths.SequenceEqual(RoutePathsOf(catalog.Find(id)!)),
                  "service exact filter for " + id + " preserves that source's route order");
            Check(filtered.Catalog.Routes.Length == 2,
                  "service exact filter for " + id + " returns two routes");
            Check(filtered.Catalog.Sources.All(source => !source.PropertyAssociation),
                  "service filtered entry for " + id + " has no property association");
        }

        var multi = await service.GetCatalogAsync(Request(["court", "registry"], true), cancellationToken);
        Check(multi.IsSuccess && multi.Catalog is not null, "service accepts a two-source exact filter");
        Check(multi.Catalog!.Sources.Select(source => source.Id).SequenceEqual(["registry", "court"]),
              "service multi filter returns canonical order, not input order");
        Check(multi.Catalog.Sources.Length == 2, "service multi filter returns exactly two entries");
        var multiRoutePaths = RoutePathsOf(catalog.Find("registry")!).Concat(RoutePathsOf(catalog.Find("court")!)).ToArray();
        Check(multi.Catalog.RoutePaths.SequenceEqual(multiRoutePaths),
              "service multi filter concatenates routes in canonical source order");

        var allSeven = await service.GetCatalogAsync(Request(ExpectedSourceIds, true), cancellationToken);
        Check(allSeven.IsSuccess && allSeven.Catalog is not null, "service accepts a seven-source exact filter");
        Check(allSeven.Catalog!.Sources.Select(source => source.Id).SequenceEqual(ExpectedSourceIds),
              "service seven-source filter returns the full catalog in stable order");
        Check(allSeven.Catalog.RoutePaths.SequenceEqual(ExpectedRoutePaths),
              "service seven-source filter returns all fourteen routes in stable order");

        foreach (var permutation in Permutations(["court", "maharera", "cersai"]))
        {
            var ordered = await service.GetCatalogAsync(Request(permutation, true), cancellationToken);
            Check(ordered.IsSuccess && ordered.Catalog is not null,
                  "service accepts three-source filter " + string.Join(",", permutation));
            Check(ordered.Catalog!.Sources.Select(source => source.Id).SequenceEqual(["court", "maharera", "cersai"]),
                  "service three-source filter is independent of input order");
        }

        // Filtering must not mutate the default catalog.
        var afterFilters = await service.GetCatalogAsync(Request(filter: null, filterPresent: false), cancellationToken);
        Check(afterFilters.Catalog!.Sources.Length == 7
              && afterFilters.Catalog.RoutePaths.SequenceEqual(ExpectedRoutePaths),
              "service filters do not mutate the default seven-source catalog");

        // ---- Service: missing/invalid requests with the contract mapping. ----
        var unknown = await service.GetCatalogAsync(Request(["history"], true), cancellationToken);
        Check(!unknown.IsSuccess, "service rejects an unknown source id");
        Check(unknown.StatusCode == 404, "service unknown source id maps to 404");
        Check(unknown.Outcome == "UNAVAILABLE", "service unknown source id outcome is UNAVAILABLE");
        Check(unknown.Catalog is null, "service rejection carries no catalog");
        Check(unknown.Errors.Length == 1, "service rejection carries exactly one bounded error");
        Check(unknown.Errors[0].Code == "SOURCE_UNAVAILABLE", "service unknown source id uses SOURCE_UNAVAILABLE");
        Check(unknown.Errors[0].Field == "sourceFilter", "service unknown source id names the closed sourceFilter field");
        Check(unknown.Errors[0].Message == "Unknown source id. The closed catalog contains seven sources.",
              "service unknown source id uses the constant bounded message");
        Check(!unknown.Errors[0].Message.Contains("history", StringComparison.Ordinal),
              "service unknown source id does not echo the rejected id");
        Check(!unknown.Errors[0].Field.Contains("history", StringComparison.Ordinal),
              "service unknown source id does not echo the rejected id in the field");

        var wrongCase = await service.GetCatalogAsync(Request(["Court"], true), cancellationToken);
        Check(!wrongCase.IsSuccess && wrongCase.StatusCode == 404 && wrongCase.Errors[0].Code == "SOURCE_UNAVAILABLE",
              "service source ids are case-sensitive");

        var padded = await service.GetCatalogAsync(Request([" court"], true), cancellationToken);
        Check(!padded.IsSuccess && padded.StatusCode == 404,
              "service source ids are not whitespace-padded");

        var fixtureNamespace = await service.GetCatalogAsync(Request(["SYN-REG-TRANSACTION"], true), cancellationToken);
        Check(!fixtureNamespace.IsSuccess && fixtureNamespace.StatusCode == 404,
              "service rejects a synthetic fixture namespace as a source id");

        var propertyLike = await service.GetCatalogAsync(Request(["property-1"], true), cancellationToken);
        Check(!propertyLike.IsSuccess && propertyLike.StatusCode == 404,
              "service rejects a property-like id instead of treating it as a source");

        var emptyFilter = await service.GetCatalogAsync(Request([], true), cancellationToken);
        Check(!emptyFilter.IsSuccess && emptyFilter.StatusCode == 400
              && emptyFilter.Errors[0].Code == "MALFORMED_REQUEST"
              && emptyFilter.Errors[0].Field == "sourceFilter",
              "service rejects an empty source filter as malformed");

        var duplicate = await service.GetCatalogAsync(Request(["court", "court"], true), cancellationToken);
        Check(!duplicate.IsSuccess && duplicate.StatusCode == 400
              && duplicate.Errors[0].Code == "MALFORMED_REQUEST"
              && duplicate.Errors[0].Field == "sourceFilter",
              "service rejects a duplicate source filter as malformed");

        var overlongId = await service.GetCatalogAsync(Request([new string('a', 33)], true), cancellationToken);
        Check(!overlongId.IsSuccess && overlongId.StatusCode == 400
              && overlongId.Errors[0].Code == "MALFORMED_REQUEST",
              "service rejects an overlong source id as malformed");

        var tooMany = await service.GetCatalogAsync(Request(Enumerable.Repeat("court", 17).ToArray(), true), cancellationToken);
        Check(!tooMany.IsSuccess && tooMany.StatusCode == 400
              && tooMany.Errors[0].Code == "MALFORMED_REQUEST",
              "service rejects a seventeen-entry source filter as malformed");

        var deniedInFilter = await service.GetCatalogAsync(Request(["create"], true), cancellationToken);
        Check(!deniedInFilter.IsSuccess && deniedInFilter.StatusCode == 400
              && deniedInFilter.Errors[0].Code == "MALFORMED_REQUEST"
              && deniedInFilter.Errors[0].Field == "sourceFilter",
              "service rejects a mutation field name used as a source filter as malformed");

        var nullRequest = await service.GetCatalogAsync(null, cancellationToken);
        Check(!nullRequest.IsSuccess && nullRequest.StatusCode == 400
              && nullRequest.Errors[0].Code == "MALFORMED_REQUEST"
              && nullRequest.Errors[0].Field == "request"
              && nullRequest.Catalog is null,
              "service rejects a null request as malformed without a catalog");

        var nullFilterPresent = await service.GetCatalogAsync(new EvidenceSourceCatalogQueryRequest(null, true, null, false), cancellationToken);
        Check(!nullFilterPresent.IsSuccess && nullFilterPresent.StatusCode == 400
              && nullFilterPresent.Errors[0].Code == "MALFORMED_REQUEST"
              && nullFilterPresent.Errors[0].Field == "sourceFilter",
              "service rejects a present-but-null source filter key as malformed");

        var absentFilterPresent = await service.GetCatalogAsync(new EvidenceSourceCatalogQueryRequest(["court"], false, null, false), cancellationToken);
        Check(!absentFilterPresent.IsSuccess && absentFilterPresent.StatusCode == 400
              && absentFilterPresent.Errors[0].Field == "sourceFilter",
              "service rejects an absent source filter key that carries a value as malformed");

        var nullFieldsPresent = await service.GetCatalogAsync(new EvidenceSourceCatalogQueryRequest(null, false, null, true), cancellationToken);
        Check(!nullFieldsPresent.IsSuccess && nullFieldsPresent.StatusCode == 400
              && nullFieldsPresent.Errors[0].Code == "MALFORMED_REQUEST"
              && nullFieldsPresent.Errors[0].Field == "suppliedFieldNames",
              "service rejects a present-but-null supplied field names key as malformed");

        var phoneField = await service.GetCatalogAsync(Request(fields: ["phone"], fieldsPresent: true), cancellationToken);
        Check(!phoneField.IsSuccess && phoneField.StatusCode == 400
              && phoneField.Errors[0].Code == "MALFORMED_REQUEST"
              && phoneField.Errors[0].Field == "suppliedFieldNames",
              "service rejects a private field name in supplied field names");

        foreach (var denied in new[] { "entitlement", "isAdmin", "authorization", "create", "delete", "submit" })
        {
            var deniedResult = await service.GetCatalogAsync(Request(fields: [denied], fieldsPresent: true), cancellationToken);
            Check(!deniedResult.IsSuccess && deniedResult.StatusCode == 400
                  && deniedResult.Errors[0].Code == "MALFORMED_REQUEST"
                  && deniedResult.Errors[0].Field == "suppliedFieldNames",
                  "service rejects denied field name " + denied);
        }

        var overlongField = await service.GetCatalogAsync(Request(fields: [new string('q', 65)], fieldsPresent: true), cancellationToken);
        Check(!overlongField.IsSuccess && overlongField.StatusCode == 400
              && overlongField.Errors[0].Field == "suppliedFieldNames",
              "service rejects an overlong field name as malformed");

        var tooManyFields = await service.GetCatalogAsync(
            Request(fields: Enumerable.Range(0, 257).Select(index => "f" + index).ToArray(), fieldsPresent: true),
            cancellationToken);
        Check(!tooManyFields.IsSuccess && tooManyFields.StatusCode == 400
              && tooManyFields.Errors[0].Field == "suppliedFieldNames",
              "service rejects an oversized supplied field list as malformed");

        var benignFields = await service.GetCatalogAsync(Request(fields: ["title", "address", "locality"], fieldsPresent: true), cancellationToken);
        Check(benignFields.IsSuccess && benignFields.Catalog is not null
              && benignFields.Catalog.Sources.Length == 7,
              "service returns the full catalog for benign supplied field names");

        // Every rejection is one client-safe closed error with a constant
        // message, no catalog and no echo of the rejected value.
        string[] rejectedValues = ["history", "Court", " court", "SYN-REG-TRANSACTION", "property-1", "create"];
        foreach (var value in rejectedValues)
        {
            var result = await service.GetCatalogAsync(Request([value], true), cancellationToken);
            Check(!result.IsSuccess && result.Catalog is null && result.Errors.Length == 1,
                  "service rejection for " + value + " has no catalog and one error");
            var error = result.Errors[0];
            Check(error.ClientSafe, "service rejection for " + value + " is client-safe");
            Check(ClosedErrorCodes.Contains(error.Code) && ClosedFields.Contains(error.Field),
                  "service rejection for " + value + " uses a closed code and field");
            Check(error.Message == (error.Code == "SOURCE_UNAVAILABLE"
                    ? "Unknown source id. The closed catalog contains seven sources."
                    : "Malformed request. No catalog or value is echoed."),
                  "service rejection for " + value + " uses the constant message");
            Check(!ContainsToken(error.Message + " " + error.Field, value),
                  "service rejection for " + value + " does not echo the rejected value");
            Check(result.StatusCode == (error.Code == "SOURCE_UNAVAILABLE" ? 404 : 400),
                  "service rejection for " + value + " maps its closed code to 404/400");
        }

        // ---- Missing evidence remains explicitly unassessed. ----
        foreach (var id in ExpectedSourceIds)
        {
            var single = await service.GetCatalogAsync(Request([id], true), cancellationToken);
            var entry = single.Catalog!.Sources[0];
            Check(entry.NoClearance, "service entry " + id + " remains unassessed for clearance");
            Check(entry.FixtureJoinProhibited, "service entry " + id + " prohibits fixture joins");
            Check(!entry.PropertyAssociation, "service entry " + id + " has no property association");
            Check(entry.Coverage.Level == EvidenceSourceCoverageLevel.RouteMetadataOnly,
                  "service entry " + id + " is route-metadata-only");
            Check(entry.Coverage.IndexState == EvidenceSourceIndexState.NotIndexed,
                  "service entry " + id + " is NOT_INDEXED");
            Check(entry.Limitations.Length == 3
                  && entry.Limitations.Any(limitation => limitation.StartsWith("Synthetic", StringComparison.Ordinal))
                  && entry.Limitations.All(limitation => limitation.EndsWith('.')),
                  "service entry " + id + " keeps synthetic limitation disclosure");
        }

        // No success result or catalog member exposes forbidden data classes.
        foreach (var type in new[]
        {
            typeof(EvidenceSourceCatalogServiceResult),
            typeof(EvidenceSourceCatalog),
            typeof(EvidenceSourceEntry),
            typeof(EvidenceSourceRoute),
            typeof(EvidenceSourceCoverage),
            typeof(EvidenceSourceCatalogQueryRequest),
        })
        {
            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                Check(!ForbiddenResultMembers.Contains(property.Name),
                      type.Name + " exposes no forbidden member " + property.Name);
        }

        Check(typeof(EvidenceSourceCatalogService).GetConstructors().Length == 1,
              "service has a single public constructor");
        Check(typeof(EvidenceSourceCatalogService).GetConstructors()[0].GetParameters().Length == 0,
              "service constructor is parameterless and dependency-free");
        Check(typeof(EvidenceSourceCatalogService)
                  .GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                  .Length == 0,
              "service declares no instance state");
        Check(positive.Catalog!.Sources.All(source => source.Routes.All(route => route.Method == "GET")),
              "service catalog contains only read-only GET routes");
        Check(positive.Catalog.RoutePaths.All(path => !path.Contains("property-1", StringComparison.Ordinal)),
              "service catalog contains no route with a property identifier");

        // ---- Order and repeatability. ----
        var repeatA = await service.GetCatalogAsync(Request(filter: null, filterPresent: false), cancellationToken);
        var repeatB = await service.GetCatalogAsync(Request(filter: null, filterPresent: false), cancellationToken);
        Check(repeatA.Catalog!.Sources.Select(source => source.Id).SequenceEqual(repeatB.Catalog!.Sources.Select(source => source.Id)),
              "repeat full-catalog calls preserve source order");
        Check(repeatA.Catalog.RoutePaths.SequenceEqual(repeatB.Catalog.RoutePaths),
              "repeat full-catalog calls preserve route order");
        Check(repeatA.Catalog.Sources.All(source => repeatB.Catalog!.Sources.Any(candidate =>
                  candidate.Id == source.Id
                  && candidate.DisplayName == source.DisplayName
                  && RoutePathsOf(candidate).SequenceEqual(RoutePathsOf(source))
                  && candidate.Limitations.SequenceEqual(source.Limitations))),
              "repeat full-catalog calls preserve source metadata");

        var repeatFilteredA = await service.GetCatalogAsync(Request(["court", "maharera"], true), cancellationToken);
        var repeatFilteredB = await service.GetCatalogAsync(Request(["maharera", "court"], true), cancellationToken);
        Check(repeatFilteredA.Catalog!.Sources.Select(source => source.Id).SequenceEqual(repeatFilteredB.Catalog!.Sources.Select(source => source.Id)),
              "repeat filtered calls preserve canonical order regardless of input order");
        Check(repeatFilteredA.Catalog.RoutePaths.SequenceEqual(repeatFilteredB.Catalog.RoutePaths),
              "repeat filtered calls preserve route order");

        for (var attempt = 0; attempt < 5; attempt++)
        {
            var repeated = await service.GetCatalogAsync(Request(["cersai"], true), cancellationToken);
            Check(repeated.Catalog!.Sources.Length == 1
                  && repeated.Catalog.Sources[0].Id == "cersai"
                  && repeated.Catalog.RoutePaths.SequenceEqual(RoutePathsOf(catalog.Find("cersai")!)),
                  "repeated filtered call " + attempt + " is stable");
        }

        // ---- Cancellation. ----
        using (var cancellation = new CancellationTokenSource())
        {
            cancellation.Cancel();
            try
            {
                await service.GetCatalogAsync(Request(filter: null, filterPresent: false), cancellation.Token);
                throw new InvalidOperationException("Pre-cancelled token was ignored for the full catalog");
            }
            catch (OperationCanceledException)
            {
                Check(true, "service honors a pre-cancelled token for the full catalog");
            }
        }

        using (var cancellation = new CancellationTokenSource())
        {
            cancellation.Cancel();
            try
            {
                await service.GetCatalogAsync(Request(["history"], true), cancellation.Token);
                throw new InvalidOperationException("Pre-cancelled token was ignored for a rejected request");
            }
            catch (OperationCanceledException)
            {
                Check(true, "service honors a pre-cancelled token for a rejected request");
            }
        }

        // ---- Contract unavailable/malformed examples replay. ----
        var replayUnavailable = await service.GetCatalogAsync(
            Request([Raw(Object(unavailableExample["payload"])["requestedSourceId"])!], true),
            cancellationToken);
        Check(!replayUnavailable.IsSuccess && replayUnavailable.StatusCode == 404,
              "contract unavailable example replays to a 404");
        Check(replayUnavailable.Errors[0].Code == "SOURCE_UNAVAILABLE",
              "contract unavailable example replays to SOURCE_UNAVAILABLE");
        Check(replayUnavailable.Catalog is null, "contract unavailable example carries no catalog");
        var unavailableMessage = Raw(Object(unavailableExample["payload"])["message"]);
        Check(unavailableMessage is not null && !unavailableMessage.Contains("history", StringComparison.Ordinal),
              "contract unavailable example message does not echo the requested id");

        var replayMalformed = await service.GetCatalogAsync(Request([], true), cancellationToken);
        Check(!replayMalformed.IsSuccess && replayMalformed.StatusCode == 400
              && replayMalformed.Errors[0].Code == "MALFORMED_REQUEST",
              "contract malformed example replays to a 400 MALFORMED_REQUEST");
        Check(replayMalformed.Catalog is null, "contract malformed example carries no catalog");

        Console.WriteLine($"{checks} evidence source catalog service checks passed");
        return checks;

        static bool ContainsToken(string text, string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 4) return false;
            var tokens = text.Split(new[] { ' ', '\t', '\r', '\n', '/', '\\', '-', '_', '.', ':', ';', ',', '(', ')', '[', ']', '{', '}', '"', '\'' },
                StringSplitOptions.RemoveEmptyEntries);
            return tokens.Any(token => string.Equals(token, value, StringComparison.OrdinalIgnoreCase))
                   || (value.Length >= 6 && text.Contains(value, StringComparison.OrdinalIgnoreCase));
        }

        static int? Number(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<int>(out var number) ? number : null;
    }

    private static string[] RoutePathsOf(EvidenceSourceEntry source) =>
        source.Routes.Select(route => route.Path).ToArray();

    private static EvidenceSourceCatalogQueryRequest Request(
        IReadOnlyList<string>? filter = null,
        bool filterPresent = false,
        IReadOnlyList<string>? fields = null,
        bool fieldsPresent = false) =>
        new(filter, filterPresent, fields, fieldsPresent);

    private static IEnumerable<string[]> Permutations(string[] values)
    {
        if (values.Length <= 1)
        {
            yield return values;
            yield break;
        }

        for (var index = 0; index < values.Length; index++)
        {
            var rest = values.Where((_, candidate) => candidate != index).ToArray();
            foreach (var tail in Permutations(rest))
                yield return new[] { values[index] }.Concat(tail).ToArray();
        }
    }
}