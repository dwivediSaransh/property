using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-074: focused checks for GET /property/preview/court/records and
// GET /property/preview/court/tribunals against the SAME numeric loopback host
// as the accepted Property contract suite. Every route, query, code, status
// and legal copy is read from the accepted NET071 contract and driven through
// the real app/service/adapter. No live eCourts/CIS/DRT connection, identity,
// provider, persistence, PII log or client cutover is involved: no request
// value is stored, logged or echoed.
public static class CourtRecordEndpointChecks
{
    private const string RecordsRoute = "/property/preview/court/records";
    private const string TribunalsRoute = "/property/preview/court/tribunals";
    private const string ContractName = "property-court-record-preview";
    private const string ContractStory = "MHP-NET-071";
    private const string RecordedId = "court-pune-civil-142";
    private const string ZeroId = "court-pcmc-zero-matches";
    private const string DrtId = "court-pune-drt-27";
    private const string PrivateProbe = "aadhaar-9930000000";
    private const string UnknownProbe = "note-7f31c2@example.invalid";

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
              "accepted NET071 Court Record contract loaded for HTTP checks");

        var operations = contract["operations"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var recordsOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_COURT_RECORDS");
        var tribunalsOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_COURT_TRIBUNALS");
        Check(recordsOperation["method"]?.GetValue<string>() == "GET"
              && recordsOperation["path"]?.GetValue<string>() == RecordsRoute
              && tribunalsOperation["method"]?.GetValue<string>() == "GET"
              && tribunalsOperation["path"]?.GetValue<string>() == TribunalsRoute,
              "accepted contract names both exact Court Record GET routes");

        var closedCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(code => code!.GetValue<string>()).ToArray();
        Check(closedCodes.SequenceEqual(CourtRecordErrorCodes.All),
              "accepted closed error codes equal the .NET validator code set");
        var forbidden = contract["constraints"]!["errorEnvelope"]!["forbidden"]!.AsArray()
            .Select(field => field!.GetValue<string>()).ToArray();
        var privateFields = contract["partyRoleCatalog"]!["forbiddenFields"]!.AsArray()
            .Select(field => field!.GetValue<string>()).ToArray();
        Check(privateFields.All(field => CourtRecordLimits.PrivateFields.Contains(
                  field, StringComparer.Ordinal)),
              "accepted party-role forbidden fields are covered by the .NET closed private set");
        var fixtures = contract["listingId"]!["allowedFixtureIds"]!.AsArray()
            .Select(id => id!.GetValue<string>()).ToArray();
        Check(fixtures.SequenceEqual(CourtRecordLimits.AllowedFixtureIds),
              "accepted fixture allow-list matches the .NET boundary");
        var locales = contract["locales"]!["supported"]!.AsArray()
            .Select(locale => locale!.GetValue<string>()).ToArray();
        Check(locales.SequenceEqual(CourtRecordLimits.SupportedLocales),
              "accepted supported locales equal the en|mr API allow-list");
        var statusCodes = contract["constraints"]!["statusCodes"]!.AsObject();
        Check(statusCodes["200"] is not null && statusCodes["400"] is not null
              && statusCodes["403"] is not null && statusCodes["404"] is not null,
              "accepted contract fixes the bounded 200/400/403/404 statuses");
        var legal = contract["legalBoundaryDisclosures"]!.AsObject();
        var gates = contract["constraints"]!["pendingHumanGates"]!.AsArray()
            .Select(gate => gate!.GetValue<string>()).ToArray();
        var cnrPattern = contract["cnrShape"]!["pattern"]!.GetValue<string>();
        var stayCatalog = contract["interimStayCatalog"]!.AsArray().Select(item => item!.AsObject())
            .ToDictionary(item => item["code"]!.GetValue<string>(), StringComparer.Ordinal);

        // ---- Actual host DI wiring: app-owned service + immutable reader. ----
        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<CourtRecordPreviewService>();
            Check(service is not null, "host DI resolves the scoped Court Record preview service");
            var reader = scope.ServiceProvider.GetRequiredService<ICourtRecordPreviewRead>();
            Check(reader is SyntheticCourtRecordPreviewRead,
                  "host DI resolves the app-owned immutable synthetic Court reader");
            Check(ReferenceEquals(service,
                      scope.ServiceProvider.GetRequiredService<CourtRecordPreviewService>()),
                  "Court service resolves consistently within a scope");
            Check(ReferenceEquals(reader,
                      scope.ServiceProvider.GetRequiredService<ICourtRecordPreviewRead>()),
                  "immutable Court reader resolves consistently within a scope");
        }
        using (var other = services.CreateScope())
        {
            var otherService = other.ServiceProvider.GetRequiredService<CourtRecordPreviewService>();
            Check(!ReferenceEquals(otherService,
                      services.CreateScope().ServiceProvider.GetRequiredService<CourtRecordPreviewService>()),
                  "Court service is scoped, not shared mutable state");
            Check(ReferenceEquals(
                      services.CreateScope().ServiceProvider.GetRequiredService<ICourtRecordPreviewRead>(),
                      other.ServiceProvider.GetRequiredService<ICourtRecordPreviewRead>()),
                  "immutable fixture reader is shared across scopes");
        }

        // ---- Every accepted NET071 request example over real loopback HTTP. ----
        var examples = contract["exactExamples"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var requestExamples = examples.Where(item => item["direction"]?.GetValue<string>() == "request").ToArray();
        int accepted = 0, rejected = 0;
        foreach (var entry in requestExamples)
        {
            var id = entry["id"]!.GetValue<string>();
            var op = entry["op"]!.GetValue<string>();
            var route = op == "GET_COURT_RECORDS" ? RecordsRoute : TribunalsRoute;
            var queryObject = entry["payload"]!["query"]!.AsObject();
            var queryString = BuildQuery(queryObject);
            var headers = entry["payload"]!["headers"] as JsonObject;
            var expect = entry["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();
            var (status, body, json) = await GetAsync(client, route, queryString, headers, cancellationToken);

            var expectedStatus = valid ? HttpStatusCode.OK
                : (HttpStatusCode)expect["status"]!.GetValue<int>();
            Check(status == expectedStatus, id + " returns the bounded HTTP status for its accepted outcome");
            AssertNoLeak(body, id, Check);
            Check(json is JsonObject, id + " returns a JSON object");

            if (valid)
            {
                accepted++;
                AssertSuccessWire(json!.AsObject(), op, id, legal, gates, stayCatalog, cnrPattern,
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
        Check(accepted == 5 && rejected == 6 && requestExamples.Length == 11,
              "all eleven NET071 request examples exercised over real HTTP (5 accepted, 6 rejected)");

        // ---- Every accepted response example matched as a subset of the wire. ----
        foreach (var (requestId, responseId) in new[]
                 {
                     ("records-request-recorded", "records-response-recorded"),
                     ("records-request-zero-matches", "records-response-zero-matches"),
                     ("records-request-unavailable-drt", "records-response-unavailable-drt"),
                     ("records-request-mr", "records-response-mr"),
                     ("tribunals-request-pcmc", "tribunals-response-pcmc"),
                 })
        {
            var request = examples.Single(entry => entry["id"]?.GetValue<string>() == requestId);
            var route = request["op"]!.GetValue<string>() == "GET_COURT_RECORDS" ? RecordsRoute : TribunalsRoute;
            var queryString = BuildQuery(request["payload"]!["query"]!.AsObject());
            var (_, body, json) = await GetAsync(client, route, queryString,
                request["payload"]!["headers"] as JsonObject, cancellationToken);
            AssertNoLeak(body, responseId, Check);
            var golden = examples.Single(entry => entry["id"]?.GetValue<string>() == responseId)["payload"]!.AsObject();
            AssertGoldenSubset(json!.AsObject(), golden, responseId, Check);
        }

        // ---- Exact bounded values behind the goldens, verified on the wire. ----
        {
            var (_, _, json) = await GetAsync(client, RecordsRoute,
                "listingId=" + RecordedId, null, cancellationToken);
            var record = json!["records"]!.AsArray().Single()!.AsObject();
            var cnr = record["cnr"]!.GetValue<string>();
            Check(record["filingYear"]!.GetValue<int>() == 2024
                  && Regex.IsMatch(cnr, cnrPattern) && cnr.Length == CourtRecordLimits.CnrLength
                  && cnr[^4..] == "2024"
                  && record["caseClassification"]!.GetValue<string>() == CourtRecordLimits.CaseCivilSuit
                  && record["partyRole"]!.GetValue<string>() == CourtRecordLimits.RolePlaintiff
                  && record["interimStay"]!.GetValue<string>() == CourtRecordLimits.StayActive
                  && record["courtComplex"]!.GetValue<string>() == "Pune District Court",
                  "recorded fixture projects exactly one fidelity-checked civil-suit record");
            Check(record["caseClassificationLabel"] is null && record["partyRoleLabel"] is null
                  && record["interimStayLabel"] is null,
                  "English records carry no Marathi-only localized label");
        }
        {
            var (_, _, json) = await GetAsync(client, RecordsRoute,
                "listingId=" + RecordedId + "&lang=mr-IN", null, cancellationToken);
            var record = json!["records"]!.AsArray().Single()!.AsObject();
            Check(json["locale"]!.GetValue<string>() == CourtRecordLimits.LocaleMarathi
                  && record["interimStayLabel"] is not null
                  && record["caseClassificationLabel"] is not null
                  && record["partyRoleLabel"] is not null,
                  "mr-IN normalizes to mr and emits the three localized labels");
        }
        foreach (var (id, state) in new[] { (ZeroId, CourtRecordLimits.CoverageZero),
                                            (DrtId, CourtRecordLimits.CoverageUnavailable) })
        {
            var (_, body, json) = await GetAsync(client, RecordsRoute, "listingId=" + id, null, cancellationToken);
            AssertNoLeak(body, id, Check);
            Check(json!["coverage"]!["state"]!.GetValue<string>() == state
                  && json["records"]!.AsArray().Count == 0,
                  id + " keeps its closed coverage state with an empty records[]");
            var unavailable = json["disclosures"]!["unavailableNotice"];
            Check((id == DrtId) == (unavailable is not null),
                  id + " emits the unavailable notice only for genuinely unavailable coverage");
            if (id == DrtId)
                Check(!body.Contains("MHDRT000002722024", StringComparison.Ordinal)
                      && !body.Contains(CourtRecordLimits.CaseDrtOriginal, StringComparison.Ordinal),
                      "unindexed DRT exemplar is never projected as an indexed record");
        }
        {
            var (_, _, json) = await GetAsync(client, TribunalsRoute,
                "listingId=" + ZeroId, null, cancellationToken);
            var badge = json!["noCleanLitigationBadge"]!.AsObject();
            var expectedBadge = examples
                .Single(entry => entry["id"]?.GetValue<string>() == "tribunals-response-pcmc")
                ["payload"]!["noCleanLitigationBadge"]!.AsObject();
            AssertIndicator(badge, expectedBadge, "no-clean-litigation badge", Check);
            Check(json["tribunalScope"]!["indexedTribunals"]!.AsArray().Single()!.GetValue<string>()
                      == "Pune District Court"
                  && json["tribunalScope"]!["unindexedTribunals"]!.AsArray()
                      .Select(node => node!.GetValue<string>())
                      .Contains("Debt Recovery Tribunal"),
                  "tribunal scope indexes only Pune District Court and keeps DRT unindexed");
        }

        // ---- Transport edge: duplicate keys, unknown keys and forged headers. ----
        {
            var (status, _, json) = await GetAsync(client, RecordsRoute,
                "listingId=" + RecordedId + "&listingId=" + ZeroId, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest
                  && json?["error"]?["code"]?.GetValue<string>() == CourtRecordErrorCodes.InvalidQuery,
                  "duplicate closed listing key is a client-safe 400 INVALID_QUERY");
        }
        {
            var (status, _, json) = await GetAsync(client, TribunalsRoute,
                "listingId=" + RecordedId + "&lang=en&lang=mr", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest
                  && json?["error"]?["code"]?.GetValue<string>() == CourtRecordErrorCodes.InvalidQuery,
                  "duplicate closed lang key is a client-safe 400 INVALID_QUERY");
        }
        {
            var (status, _, json) = await GetAsync(client, RecordsRoute,
                "listingId=" + RecordedId + "&lang=" + new string('x', 200), null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest
                  && json?["error"]?["code"]?.GetValue<string>() == CourtRecordErrorCodes.InvalidPayloadSize,
                  "oversized lang is rejected before a fixture lookup with INVALID_PAYLOAD_SIZE");
        }
        {
            var (status, _, json) = await GetAsync(client, RecordsRoute,
                "listingId=" + RecordedId + "&" + UnknownProbe + "=ignored", null, cancellationToken);
            Check(status == HttpStatusCode.OK && json?["listingId"]?.GetValue<string>() == RecordedId
                  && json?["error"] is null,
                  "a truly unknown query key is ignored without echo and never blocks a bounded preview");
        }
        {
            var (_, body, json) = await GetAsync(client, RecordsRoute,
                "listingId=" + RecordedId + "&partyName=" + PrivateProbe, null, cancellationToken);
            Check(body.Contains(PrivateProbe, StringComparison.Ordinal) == false
                  && json?["error"]?["code"]?.GetValue<string>() == CourtRecordErrorCodes.PrivateFieldsPresent,
                  "private key is denied with no value echo even from the raw query edge");
        }
        {
            var (status, _, foundation) = await GetAsync(client, "/property/foundation", "", null, cancellationToken);
            Check(status == HttpStatusCode.OK && foundation is JsonObject obj && obj.Count == 6,
                  "the neighbouring foundation route is unchanged");
        }

        Console.WriteLine($"{checks} focused MHP-NET-074 checks passed");
        return checks;
    }

    private static void AssertSuccessWire(JsonObject result, string op, string label,
        JsonObject legal, string[] gates, Dictionary<string, JsonObject> stayCatalog,
        string cnrPattern, string[] privateFields, string[] forbidden, Action<bool, string> check)
    {
        var expectedKeys = op == "GET_COURT_RECORDS"
            ? new[] { "listingId", "locale", "provenance", "coverage", "records", "disclosures", "pendingHumanGates" }
            : new[] { "listingId", "locale", "provenance", "tribunalScope", "jurisdictionScope", "dateScope",
                      "noCleanLitigationBadge", "disclosures", "pendingHumanGates" };
        check(result.Select(property => property.Key).OrderBy(key => key, StringComparer.Ordinal)
                  .SequenceEqual(expectedKeys.OrderBy(key => key, StringComparer.Ordinal)),
              label + " exposes exactly the accepted success envelope keys");
        check(result["error"] is null && result["outcome"] is null && result["boundary"] is null
              && result["sourceFixtureId"] is null,
              label + " success carries no error or internal boundary/fixture field");

        var provenance = result["provenance"] as JsonObject;
        check(provenance is not null
              && provenance["kind"]?.GetValue<string>() == CourtRecordLimits.SyntheticProvenanceKind
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["sourceRightsStatus"]?.GetValue<string>() == CourtRecordLimits.SourceRightsNotApproved
              && provenance["sourceRightsApproved"] is null && provenance["statement"] is null,
              label + " provenance is synthetic, source-rights denied and hides internal fields");

        var disclosures = result["disclosures"] as JsonObject;
        check(disclosures is not null, label + " carries the legal boundary disclosures");
        if (disclosures is not null)
            foreach (var pair in legal)
            {
                if (pair.Key == "alwaysPresent") continue;
                // Optional notices are emitted only for their trigger state;
                // their presence semantics are asserted by the golden and
                // fixture-specific checks. Here only verify canonical copy.
                if (pair.Key is "unavailableNotice" or "marathiDraftNotice")
                {
                    if (disclosures[pair.Key] is not null)
                        check(disclosures[pair.Key]?.GetValue<string>() == pair.Value?.GetValue<string>(),
                              label + " carries the canonical legal copy for " + pair.Key);
                    continue;
                }
                check(disclosures[pair.Key]?.GetValue<string>() == pair.Value?.GetValue<string>(),
                      label + " carries the canonical legal copy for " + pair.Key);
            }
        check(result["pendingHumanGates"]!.AsArray().Select(node => node!.GetValue<string>())
                  .SequenceEqual(gates)
              && gates.SequenceEqual(CourtRecordLimits.PendingHumanGates),
              label + " lists the full closed pending human gate list");

        if (op == "GET_COURT_RECORDS")
        {
            var coverage = result["coverage"]!.AsObject();
            check(coverage["state"] is not null && coverage["countLabel"] is not null
                  && coverage["notice"] is not null,
                  label + " coverage carries state, count label and the bounded notice");
            foreach (var node in result["records"]!.AsArray())
            {
                var record = node!.AsObject();
                check(Regex.IsMatch(record["cnr"]!.GetValue<string>(), cnrPattern)
                      && record["sourceRightsStatus"]!.GetValue<string>() == CourtRecordLimits.SourceRightsNotApproved,
                      label + " record keeps the synthetic CNR shape and source-rights-denied marker");
                var indicator = record["interimStayIndicator"] as JsonObject;
                check(indicator is not null,
                      label + " record carries a non-color interim-stay indicator");
                if (indicator is not null)
                    AssertIndicator(indicator,
                        stayCatalog[record["interimStay"]!.GetValue<string>()],
                        label + " interim-stay indicator", check);
            }
        }
        AssertNoForbiddenKeys(result, privateFields.Concat(forbidden).Distinct(StringComparer.Ordinal).ToArray(),
                              label, check);
    }

    private static void AssertIndicator(JsonObject actual, JsonObject expected, string label,
        Action<bool, string> check, bool matchText = true)
    {
        check(actual["symbol"]?.GetValue<string>() == expected["symbol"]?.GetValue<string>()
              && actual["shape"]?.GetValue<string>() == expected["shape"]?.GetValue<string>()
              && actual["ariaLabel"]?.GetValue<string>() == expected["ariaLabel"]?.GetValue<string>()
              && actual["colorAlone"]?.GetValue<bool>() == false
              && (!matchText || actual["textLabel"]?.GetValue<string>() == expected["textLabel"]?.GetValue<string>()),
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
        check(error["message"]?.GetValue<string>() == CourtRecordErrorCodes.ClientMessages[expectedCode],
              label + " uses the accepted bounded client-safe message");
        check(error["clientSafe"]?.GetValue<bool>() == true,
              label + " error is marked client-safe");
        check(error["field"] is null && error["echoedInput"] is null && error["cnrEcho"] is null,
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
            if (label.Contains(".disclosures", StringComparison.Ordinal)) continue;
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "COURT_RECORD_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET071 contract not found; set PROPERTY_REPO_ROOT");
        return JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(repoRoot, "contracts", "api-preview", "COURT_RECORD_PREVIEW_CONTRACT.json"), cancellationToken))!.AsObject();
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

    private static async Task<(HttpStatusCode Status, string Body, JsonNode? Json)> GetAsync(
        HttpClient client, string route, string query, JsonObject? headers, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, route + (query.Length == 0 ? "" : "?" + query));
        if (headers is not null)
            foreach (var (key, value) in headers)
                request.Headers.TryAddWithoutValidation(key, value?.GetValue<string>() ?? string.Empty);
        using var response = await client.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        var json = string.IsNullOrWhiteSpace(body) ? null : JsonNode.Parse(body);
        return (response.StatusCode, body, json);
    }
}
