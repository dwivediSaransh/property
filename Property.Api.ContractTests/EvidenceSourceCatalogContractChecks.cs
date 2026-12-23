using System.Text.Json;
using System.Text.Json.Nodes;

// Focused MHP-NET-096 checks: the contract JSON for the seven-source evidence
// catalog is loaded, its closed ids, stable order, route inventory, provenance,
// limitations, fixture-join and no-clearance rules are asserted, every catalog
// route is verified against the implemented PropertyApplication.cs route map,
// forbidden count/price/score/PII-shaped keys and stray numbers are rejected,
// and the positive/unavailable/malformed examples are replayed as contract
// shapes. No HTTP endpoint, live source, provider, persistence or client
// cutover is exercised here. The contract is read-only with respect to the API.
public static class EvidenceSourceCatalogContractChecks
{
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

    private static readonly string[] ExpectedExampleIds =
    {
        "catalog-example-positive-full-inventory",
        "catalog-example-unavailable-unknown-source",
        "catalog-example-malformed-request"
    };

    private static readonly HashSet<string> ForbiddenKeys = new(StringComparer.Ordinal)
    {
        "count",
        "totalCount",
        "recordCount",
        "price",
        "prices",
        "amount",
        "amounts",
        "score",
        "scores",
        "pii",
        "ssn",
        "phone",
        "email",
        "aadhaar",
        "pan",
        "cvv",
        "account"
    };

    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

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

        static string? Raw(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

        static bool? Flag(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;

        static int? Number(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<int>(out var number) ? number : null;

        static JsonArray Array(JsonNode? node) =>
            node is JsonArray array ? array : throw new InvalidOperationException("expected JSON array");

        static JsonObject Object(JsonNode? node) =>
            node is JsonObject item ? item : throw new InvalidOperationException("expected JSON object");

        static JsonObject Entry(JsonNode? node) =>
            node is JsonObject item ? item : throw new InvalidOperationException("expected JSON object");

        static string[] Strings(JsonNode? node) =>
            Array(node).Select(item => Raw(item) ?? throw new InvalidOperationException("expected string array item")).ToArray();

        static bool IsDeterministicToken(string value) =>
            value.Length > 0 && value.All(character =>
                (character >= 'a' && character <= 'z')
                || (character >= '0' && character <= '9')
                || character == '-');

        static bool AllowedNumber(string path) =>
            path == "/version"
            || path == "/boundary/timeboxMinutes"
            || (path.StartsWith("/closedEnums/httpStatuses/", StringComparison.Ordinal)
                && int.TryParse(path["/closedEnums/httpStatuses/".Length..], out _))
            || (path.StartsWith("/examples/", StringComparison.Ordinal)
                && (path.EndsWith("/expect/httpStatus", StringComparison.Ordinal)
                    || path.EndsWith("/payload/httpStatus", StringComparison.Ordinal)));

        void ScanForForbiddenAndNumbers(JsonNode? node, string path)
        {
            switch (node)
            {
                case JsonObject item:
                    foreach (var pair in item)
                    {
                        Check(!ForbiddenKeys.Contains(pair.Key), $"no forbidden key '{pair.Key}' at {path}");
                        ScanForForbiddenAndNumbers(pair.Value, path + "/" + pair.Key);
                    }
                    break;
                case JsonArray array:
                    for (var index = 0; index < array.Count; index++)
                        ScanForForbiddenAndNumbers(array[index], path + "/" + index);
                    break;
                case JsonValue value when value.TryGetValue<int>(out var number):
                    Check(AllowedNumber(path), $"no numeric payload at {path} (found {number}; only version/timebox/httpStatus are allowed)");
                    break;
            }
        }

        // Contract identity and slice boundary.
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
        Check(Number(boundary["timeboxMinutes"]) == 50, "boundary keeps the 50-minute timebox");
        Check(Raw(boundary["predecessor"]) == "MHP-NET-095", "boundary names the MHP-NET-095 predecessor");

        // Provenance must be synthetic and non-live with explicit no-claim flags.
        var provenance = Object(contractObject["provenance"]);
        Check(Raw(provenance["kind"]) == "SYNTHETIC_LOCAL_PREVIEW", "provenance kind is SYNTHETIC_LOCAL_PREVIEW");
        Check(Flag(provenance["notLive"]) == true, "provenance is not live");
        Check(Flag(provenance["noSourceRightsClaim"]) == true, "provenance makes no source-rights claim");
        Check(Flag(provenance["noTitleOrOwnershipClaim"]) == true, "provenance makes no title/ownership claim");
        Check(Flag(provenance["noLitigationClearanceClaim"]) == true, "provenance makes no litigation-clearance claim");
        Check(Flag(provenance["noEncumbranceClearanceClaim"]) == true, "provenance makes no encumbrance-clearance claim");
        Check(Flag(provenance["noTaxClearanceClaim"]) == true, "provenance makes no tax-clearance claim");
        Check(provenance.ContainsKey("statement") && Raw(provenance["statement"]) is { Length: > 40 },
              "provenance carries a substantive statement");

        // Closed enum vocabulary, in the canonical stable order.
        var closed = Object(contractObject["closedEnums"]);
        Check(Strings(closed["sourceIds"]).SequenceEqual(ExpectedSourceIds),
              "closed seven source IDs are exact and in stable order");
        Check(Strings(closed["coverageLevels"]).SequenceEqual(new[] { "ROUTE_METADATA_ONLY" }),
              "coverage level is closed to ROUTE_METADATA_ONLY");
        Check(Strings(closed["exampleClasses"]).SequenceEqual(new[] { "positive", "unavailable", "malformed" }),
              "example classes are closed to positive/unavailable/malformed");
        Check(Strings(closed["errorCodes"]).SequenceEqual(new[] { "SOURCE_UNAVAILABLE", "MALFORMED_REQUEST" }),
              "error codes are closed and stable");
        Check(Strings(closed["exampleDirections"]).SequenceEqual(new[] { "request", "response" }),
              "example directions are closed");

        // Source catalog: seven entries, two routes each, stable order, metadata.
        var sources = Array(contractObject["sourceCatalog"]);
        Check(sources.Count == 7, "source catalog contains exactly seven sources");
        var namespaces = new string[7];
        for (var index = 0; index < sources.Count; index++)
        {
            var source = Object(sources[index]);
            Check(Raw(source["id"]) == ExpectedSourceIds[index],
                  $"source[{index}] id is stable ({ExpectedSourceIds[index]})");
            Check(Raw(source["displayName"]) is { Length: > 0 }, $"source[{index}] display name present");
            Check(Raw(source["sourceKind"]) is { Length: > 0 }, $"source[{index}] source kind present");
            Check(Raw(source["routePairId"]) is { Length: > 0 }, $"source[{index}] route pair id present");

            var sourceRoutes = Array(source["routes"]);
            Check(sourceRoutes.Count == 2, $"source[{index}] has exactly an approved two-route pair");
            Check(Raw(Entry(sourceRoutes[0])["method"]) == "GET" && Raw(Entry(sourceRoutes[1])["method"]) == "GET",
                  $"source[{index}] routes are GET-only");
            Check(Raw(Entry(sourceRoutes[0])["routePairId"]) == Raw(Entry(sourceRoutes[1])["routePairId"]),
                  $"source[{index}] routes share one route pair id");
            Check(Raw(Entry(sourceRoutes[0])["path"]) == ExpectedRoutePaths[index * 2]
                  && Raw(Entry(sourceRoutes[1])["path"]) == ExpectedRoutePaths[index * 2 + 1],
                  $"source[{index}] route paths are exact and stable");
            Check(Raw(Entry(sourceRoutes[0])["id"]) == ExpectedRouteIds[index * 2]
                  && Raw(Entry(sourceRoutes[1])["id"]) == ExpectedRouteIds[index * 2 + 1],
                  $"source[{index}] route ids are exact and stable");

            var coverage = Object(source["coverage"]);
            Check(Raw(coverage["level"]) == "ROUTE_METADATA_ONLY",
                  $"source[{index}] coverage level is ROUTE_METADATA_ONLY");
            var doesNotSupport = Strings(coverage["doesNotSupport"]);
            Check(doesNotSupport.Contains("clearance-conclusion", StringComparer.Ordinal)
                  && doesNotSupport.Contains("fixture-join", StringComparer.Ordinal)
                  && doesNotSupport.Contains("record-data", StringComparer.Ordinal),
                  $"source[{index}] coverage disclaims data, clearance and joins");
            Check(Raw(coverage["indexState"]) == "NOT_INDEXED", $"source[{index}] is not indexed");

            var limitations = Strings(source["limitations"]);
            Check(limitations.Length >= 3, $"source[{index}] carries at least three explicit limitations");
            Check(limitations.Any(text => text.Contains("synthetic", StringComparison.OrdinalIgnoreCase)),
                  $"source[{index}] limitations state synthetic provenance");

            Check(Flag(source["noClearance"]) == true, $"source[{index}] declares no clearance");
            Check(Flag(source["fixtureJoinProhibited"]) == true, $"source[{index}] prohibits fixture joins");
            Check(Flag(source["propertyAssociation"]) == false, $"source[{index}] declares no property association");

            var namespaceId = Raw(Entry(sourceRoutes[0])["syntheticFixtureNamespace"]);
            Check(!string.IsNullOrWhiteSpace(namespaceId), $"source[{index}] declares a synthetic fixture namespace");
            namespaces[index] = namespaceId ?? string.Empty;
        }

        Check(namespaces.Distinct(StringComparer.Ordinal).Count() == 7,
              "seven source-specific synthetic fixture namespaces are all distinct");
        Check(namespaces.All(namespaceId => namespaceId.Contains("SYN-", StringComparison.Ordinal)),
              "every fixture namespace is synthetic-prefixed");

        // Route inventory: fourteen exact routes, grouped into seven pairs.
        var routeInventory = Array(contractObject["routeInventory"]);
        Check(routeInventory.Count == 14, "route inventory contains exactly fourteen routes");
        var inventoryIds = routeInventory.Select(item => Raw(Entry(item)["id"]) ?? string.Empty).ToArray();
        var inventoryPaths = routeInventory.Select(item => Raw(Entry(item)["path"]) ?? string.Empty).ToArray();
        Check(inventoryIds.SequenceEqual(ExpectedRouteIds), "route inventory ids are exact and stable");
        Check(inventoryPaths.SequenceEqual(ExpectedRoutePaths), "route inventory paths are exact and stable");
        Check(routeInventory.Select(item => Raw(Entry(item)["method"])).All(method => method == "GET"),
              "every inventory route is GET-only");
        Check(routeInventory.Select(item => Raw(Entry(item)["sourceId"])!)
                  .SequenceEqual(ExpectedSourceIds.SelectMany(sourceId => new[] { sourceId, sourceId })),
              "route inventory source assignments are exact and stable");
        Check(routeInventory.GroupBy(item => Raw(Entry(item)["routePairId"])!).All(group => group.Count() == 2),
              "every source route pair contains exactly two routes");
        Check(routeInventory.Select(item => Raw(Entry(item)["registeredIn"]))
                  .All(registered => registered == "PropertyApplication.cs"),
              "every inventory route names its implementation anchor");

        // The source catalog routes and the route inventory must agree exactly.
        var catalogPaths = sources.SelectMany(source => Array(Entry(source)["routes"]).Select(route => Raw(Entry(route)["path"])!)).ToArray();
        Check(catalogPaths.SequenceEqual(ExpectedRoutePaths),
              "source catalog route paths match the exact route inventory");
        var catalogIds = sources.SelectMany(source => Array(Entry(source)["routes"]).Select(route => Raw(Entry(route)["id"])!)).ToArray();
        Check(catalogIds.SequenceEqual(ExpectedRouteIds),
              "source catalog route ids match the exact route inventory");

        // Implementation source of truth: each path appears exactly once as a registration.
        var applicationPath = Path.Combine(repoRoot, "Property.Api", "PropertyApplication.cs");
        Check(File.Exists(applicationPath), "PropertyApplication.cs exists as the route implementation anchor");
        var applicationSource = await File.ReadAllTextAsync(applicationPath, cancellationToken);
        foreach (var routePath in ExpectedRoutePaths)
        {
            var literal = $"\"{routePath}\"";
            var occurrences = applicationSource.Split(literal).Length - 1;
            Check(occurrences == 1, $"route {routePath} is registered exactly once in PropertyApplication.cs");
        }

        // Global content rules: no forbidden key and no unexpected numeric payload.
        ScanForForbiddenAndNumbers(contract, string.Empty);
        Check(contractObject.ContainsKey("constraints") && Strings(contractObject["constraints"]).Length >= 8,
              "constraints are explicit and numerous enough to bind the catalog");
        Check(contractObject.ContainsKey("fixtureJoinRule")
              && Flag(Object(contractObject["fixtureJoinRule"])["prohibited"]) == true
              && Flag(Object(contractObject["fixtureJoinRule"])["crossSourceEqualityNeverAlias"]) == true
              && Flag(Object(contractObject["fixtureJoinRule"])["inferenceProhibited"]) == true,
              "fixture join is explicitly prohibited, including cross-source equality");

        // Examples: exactly three deterministic ids/classes with required semantics.
        var examples = Array(contractObject["examples"]);
        Check(examples.Count == 3, "examples contain exactly positive/unavailable/malformed cases");
        Check(examples.Select(item => Raw(Entry(item)["id"])!).SequenceEqual(ExpectedExampleIds),
              "example ids are deterministic and stable");
        Check(examples.Select(item => Raw(Entry(item)["class"])!).SequenceEqual(new[] { "positive", "unavailable", "malformed" }),
              "example classes are positive/unavailable/malformed in stable order");
        Check(examples.Select(item => Raw(Entry(item)["direction"])!).All(direction => direction == "response"),
              "catalog examples are response envelopes");
        Check(examples.Select(item => Raw(Entry(item)["id"])!).All(IsDeterministicToken),
              "example ids are deterministic lowercase/digit/hyphen tokens");

        var positive = Object(Entry(examples[0])["payload"]);
        Check(Flag(positive["available"]) == true, "positive example is available");
        Check(Strings(positive["sourceIds"]).SequenceEqual(ExpectedSourceIds),
              "positive example carries all seven source ids in stable order");
        Check(Strings(positive["routePaths"]).SequenceEqual(ExpectedRoutePaths),
              "positive example carries all fourteen route paths in stable order");
        Check(Flag(positive["noClearance"]) == true && Flag(positive["fixtureJoinProhibited"]) == true
              && Flag(positive["propertyAssociation"]) == false,
              "positive example carries no-clearance/no-join/no-association rules");
        var positiveProvenance = Object(positive["syntheticProvenance"]);
        Check(Raw(positiveProvenance["kind"]) == "SYNTHETIC_LOCAL_PREVIEW" && Flag(positiveProvenance["notLive"]) == true,
              "positive example carries synthetic non-live provenance");

        var unavailable = Object(Entry(examples[1])["payload"]);
        Check(Flag(unavailable["available"]) == false, "unavailable example is not available");
        Check(Raw(unavailable["errorCode"]) == "SOURCE_UNAVAILABLE", "unavailable example uses SOURCE_UNAVAILABLE");
        Check(Number(unavailable["httpStatus"]) == 404, "unavailable example uses HTTP 404");
        Check(unavailable.ContainsKey("data") && unavailable["data"] is null,
              "unavailable example carries no fabricated data");
        Check(unavailable.ContainsKey("clearance") && unavailable["clearance"] is null,
              "unavailable example carries no clearance");
        Check(Flag(unavailable["echo"]) == false, "unavailable example does not echo a value");

        var malformed = Object(Entry(examples[2])["payload"]);
        Check(Flag(malformed["available"]) == false, "malformed example is not available");
        Check(Raw(malformed["errorCode"]) == "MALFORMED_REQUEST", "malformed example uses MALFORMED_REQUEST");
        Check(Number(malformed["httpStatus"]) == 400, "malformed example uses HTTP 400");
        Check(Flag(malformed["echo"]) == false, "malformed example does not echo a value");

        Check(Number(Object(Entry(examples[0])["expect"])["httpStatus"]) == 200
              && Flag(Object(Entry(examples[0])["expect"])["valid"]) == true,
              "positive example expects HTTP 200 and validity");
        Check(Number(Object(Entry(examples[1])["expect"])["httpStatus"]) == 404
              && Flag(Object(Entry(examples[1])["expect"])["valid"]) == false,
              "unavailable example expects HTTP 404 and invalidity");
        Check(Number(Object(Entry(examples[2])["expect"])["httpStatus"]) == 400
              && Flag(Object(Entry(examples[2])["expect"])["valid"]) == false,
              "malformed example expects HTTP 400 and invalidity");

        Console.WriteLine($"{checks} evidence source catalog contract checks passed");
        return checks;
    }
}
