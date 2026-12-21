using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-084: focused checks for GET /property/preview/tax/assessment and
// GET /property/preview/tax/dues against the SAME numeric loopback host as the
// accepted Property contract suite. Every route, query, code, status, fixture
// and legal notice is read from the accepted NET081 contract and driven through
// the real app/service/adapter. No live PMC/PCMC portal, identity, provider,
// persistence, payment, PII log or client cutover is involved: no request value
// is stored, logged or echoed.
public static class MunicipalTaxEndpointChecks
{
    private const string AssessmentRoute = "/property/preview/tax/assessment";
    private const string DuesRoute = "/property/preview/tax/dues";
    private const string ContractName = "property-municipal-tax-preview";
    private const string ContractStory = "MHP-NET-081";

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
              "accepted NET081 municipal tax contract loaded for HTTP checks");

        // This slice is the later runtime endpoint the planning contract names
        // but does not itself register (boundary.runtimeEndpointInThisSlice=false).
        Check(contract["boundary"]?["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false,
              "NET081 contract explicitly defers the runtime endpoint to this slice");

        var operations = contract["operations"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var assessmentOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_TAX_ASSESSMENT");
        var duesOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_TAX_DUES");
        Check(operations.Length == 2
              && assessmentOperation["method"]?.GetValue<string>() == "GET"
              && assessmentOperation["path"]?.GetValue<string>() == AssessmentRoute
              && duesOperation["method"]?.GetValue<string>() == "GET"
              && duesOperation["path"]?.GetValue<string>() == DuesRoute,
              "accepted contract names both exact municipal tax GET routes");
        foreach (var operation in operations)
        {
            var success = operation["success"]!.AsObject();
            Check(success["status"]?.GetValue<int>() == 200
                  && success["contentType"]?.GetValue<string>() == "application/json; charset=utf-8",
                  operation["id"]?.GetValue<string>() + " fixes bounded 200 JSON success media type");
            var codes = operation["errors"]!.AsArray().Select(code => code!.GetValue<string>()).ToArray();
            Check(codes.Length == MunicipalTaxErrorCodes.ContractCodes.Length
                  && codes.All(MunicipalTaxErrorCodes.ContractCodes.Contains)
                  && MunicipalTaxErrorCodes.ContractCodes.All(codes.Contains),
                  operation["id"]?.GetValue<string>() + " errors equal the closed contract code set");
        }

        var ptinPattern = contract["ptin"]!["pattern"]!.GetValue<string>();
        var fixtures = contract["ptin"]!["allowedFixtureIds"]!.AsArray()
            .Select(id => id!.GetValue<string>()).ToArray();
        Check(fixtures.SequenceEqual(MunicipalTaxLimits.AllowedFixtureIds),
              "accepted PTIN fixture allow-list matches the .NET boundary");
        var locales = contract["locales"]!["allowedAfterNormalization"]!.AsArray()
            .Select(locale => locale!.GetValue<string>()).ToArray();
        Check(locales.SequenceEqual(MunicipalTaxLimits.SupportedLocales),
              "accepted supported locales equal the en|mr API allow-list");
        var statuses = contract["assessmentStatusCatalog"]!.AsArray()
            .Select(item => item!["code"]!.GetValue<string>()).ToArray();
        Check(statuses.Length == 4 && statuses.All(status =>
                  status is MunicipalTaxLimits.StatusCleared or MunicipalTaxLimits.StatusOverdue
                      or MunicipalTaxLimits.StatusDisputed or MunicipalTaxLimits.StatusUnindexed),
              "accepted assessment-status catalog matches the closed domain set");
        var legal = contract["legalBoundaryDisclosures"]!.AsObject();
        var gates = contract["constraints"]!["pendingHumanGates"]!.AsArray()
            .Select(gate => gate!.GetValue<string>()).ToArray();
        Check(gates.SequenceEqual(MunicipalTaxLimits.PendingHumanGates),
              "accepted pending human gates equal the closed domain set");
        var forbidden = contract["forbiddenFields"]!.AsArray()
            .Select(field => field!.GetValue<string>()).ToArray();
        Check(forbidden.All(field => MunicipalTaxLimits.ForbiddenResponseFields.Contains(
                  field, StringComparer.Ordinal)),
              "accepted forbidden response fields are covered by the .NET closed set");

        // ---- Actual host DI wiring: app-owned service + immutable reader. ----
        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<MunicipalTaxPreviewService>();
            Check(service is not null, "host DI resolves the scoped municipal-tax preview service");
            var reader = scope.ServiceProvider.GetRequiredService<IMunicipalTaxPreviewRead>();
            Check(reader is SyntheticMunicipalTaxPreviewRead,
                  "host DI resolves the app-owned immutable synthetic municipal-tax reader");
            Check(ReferenceEquals(service,
                      scope.ServiceProvider.GetRequiredService<MunicipalTaxPreviewService>()),
                  "municipal-tax service resolves consistently within a scope");
            Check(ReferenceEquals(reader,
                      scope.ServiceProvider.GetRequiredService<IMunicipalTaxPreviewRead>()),
                  "immutable municipal-tax reader resolves consistently within a scope");
        }
        using (var other = services.CreateScope())
        {
            var otherService = other.ServiceProvider.GetRequiredService<MunicipalTaxPreviewService>();
            Check(!ReferenceEquals(otherService,
                      services.CreateScope().ServiceProvider.GetRequiredService<MunicipalTaxPreviewService>()),
                  "municipal-tax service is scoped, not shared mutable state");
            Check(ReferenceEquals(
                      services.CreateScope().ServiceProvider.GetRequiredService<IMunicipalTaxPreviewRead>(),
                      other.ServiceProvider.GetRequiredService<IMunicipalTaxPreviewRead>()),
                  "immutable municipal-tax fixture reader is shared across scopes");
        }

        var examples = contract["exactExamples"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var requestExamples = examples.Where(item => item["direction"]?.GetValue<string>() == "request").ToArray();
        var responseExamples = examples.Where(item => item["direction"]?.GetValue<string>() == "response").ToArray();
        int accepted = 0, rejected = 0;

        // ---- Every accepted NET081 request example over real loopback HTTP. ----
        foreach (var entry in requestExamples)
        {
            var id = entry["id"]!.GetValue<string>();
            var op = entry["op"]!.GetValue<string>();
            var route = RouteFor(op);
            var queryObject = entry["payload"]!["query"]!.AsObject();
            var queryString = BuildQuery(queryObject);
            var headers = entry["payload"]!["headers"] as JsonObject;
            var expect = entry["expect"]!.AsObject();
            var (status, contentType, body, json) = await GetAsync(client, route, queryString, headers, cancellationToken);

            var expectedStatus = (HttpStatusCode)expect["status"]!.GetValue<int>();
            Check(status == expectedStatus, id + " returns the bounded HTTP status for its accepted outcome");
            Check(contentType is not null
                  && contentType.MediaType == "application/json"
                  && string.Equals(contentType.CharSet?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase),
                  id + " serves Content-Type application/json; charset=utf-8");
            AssertNoLeak(body, id, Check);
            Check(json is JsonObject, id + " returns a JSON object");
            rejected++;
            AssertError(json, expect["errorCode"]!.GetValue<string>(), id, Check);
            if (expect["noEcho"]!.GetValue<bool>())
                foreach (var value in queryObject.Select(pair => Scalar(pair.Value)))
                    if (value.Length >= 6)
                        Check(!body.Contains(value, StringComparison.Ordinal),
                              id + " never echoes a rejected query value");
        }
        Check(accepted == 0 && rejected == 10 && requestExamples.Length == 10,
              "all ten NET081 rejection examples exercised over real HTTP");

        // ---- Every accepted NET081 response golden matched on the wire. ----
        foreach (var entry in responseExamples)
        {
            var id = entry["id"]!.GetValue<string>();
            var op = entry["op"]!.GetValue<string>();
            var route = RouteFor(op);
            var queryString = BuildQuery(entry["payload"]!["query"]!.AsObject());
            var (status, contentType, body, json) = await GetAsync(client, route, queryString,
                entry["payload"]!["headers"] as JsonObject, cancellationToken);
            Check(status == HttpStatusCode.OK, id + " serves a bounded 200 success");
            Check(contentType is not null
                  && contentType.MediaType == "application/json"
                  && string.Equals(contentType.CharSet?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase),
                  id + " serves Content-Type application/json; charset=utf-8 on success");
            AssertNoLeak(body, id, Check);
            Check(json is JsonObject, id + " returns a JSON object");
            accepted++;
            var golden = entry["response"]!["body"]!.AsObject();
            var wire = json!.AsObject();
            AssertGoldenSubset(wire, golden, id, Check);
            Check(wire.Count == golden.Count, id + " emits a closed top-level field set with no extra keys");
            AssertSuccessWire(wire, op, id, legal, gates, ptinPattern, forbidden, Check);
        }
        Check(accepted == 10 && rejected == 10 && examples.Length == 20,
              "all twenty NET081 examples exercised over real HTTP (10 accepted, 10 rejected)");

        // ---- Exact bounded fidelity behind the goldens, verified on the wire. ----
        {
            var (_, _, _, json) = await GetAsync(client, AssessmentRoute,
                "ptin=PTIN00000001&authority=PMC&assessmentYear=2025-26&lang=en", null, cancellationToken);
            var wire = json!.AsObject();
            var receipts = wire["receiptHistory"]!.AsArray();
            Check(wire["ptin"]!.GetValue<string>() == "PTIN00000001"
                  && wire["authority"]!.GetValue<string>() == "PMC"
                  && wire["authorityName"]!.GetValue<string>() == "Pune Municipal Corporation"
                  && wire["city"]!.GetValue<string>() == "Pune"
                  && wire["locality"]!.GetValue<string>() == "Shivajinagar"
                  && wire["assessmentYear"]!.GetValue<string>() == "2025-26"
                  && wire["assessmentStatus"]!.GetValue<string>() == MunicipalTaxLimits.StatusCleared
                  && wire["annualRateableValueInr"]!.GetValue<int>() == 480000
                  && wire["currency"]!.GetValue<string>() == "INR"
                  && wire["lastBillDate"]!.GetValue<string>() == "2025-04-10"
                  && wire["lastReceiptDate"]!.GetValue<string>() == "2025-09-18"
                  && receipts.Count == 2
                  && receipts[0]!["challanNumber"]!.GetValue<string>() == "CH-PMC-2025-000111"
                  && receipts[1]!["challanNumber"]!.GetValue<string>() == "CH-PMC-2025-000112",
                  "cleared fixture projects exact PMC rateable value, dates and two paid challans");
            Check(wire["disputedNotice"] is null && wire["unindexedNotice"] is null,
                  "cleared fixture carries no conditional status notice");
        }
        {
            var (_, _, _, json) = await GetAsync(client, DuesRoute,
                "ptin=PTIN00000002&authority=PCMC&assessmentYear=2024-25", null, cancellationToken);
            var wire = json!.AsObject();
            var breakdown = wire["duesBreakdown"]!.AsObject();
            Check(wire["objectionFiled"]!.GetValue<bool>() == false
                  && wire["objectionReference"] is null
                  && breakdown["arrearsPrincipalInr"]!.GetValue<int>() == 24000
                  && breakdown["penaltyInr"]!.GetValue<int>() == 2400
                  && breakdown["interestInr"]!.GetValue<int>() == 1800
                  && breakdown["rebateAppliedInr"]!.GetValue<int>() == 0
                  && breakdown["totalOutstandingInr"]!.GetValue<int>() == 28200
                  && breakdown["currency"]!.GetValue<string>() == "INR",
                  "overdue fixture keeps the derived 24000+2400+1800-0=28200 dues breakdown");
        }
        {
            var (_, _, _, json) = await GetAsync(client, DuesRoute,
                "ptin=PTIN00000003&authority=PMC&assessmentYear=2025-26", null, cancellationToken);
            var wire = json!.AsObject();
            Check(wire["objectionFiled"]!.GetValue<bool>() == true
                  && wire["objectionReference"]!.GetValue<string>() == "OBJ-PMC-2025-000317"
                  && wire["disputedNotice"]!.GetValue<string>() == MunicipalTaxLimits.DisputedNotice
                  && wire["unindexedNotice"] is null,
                  "disputed fixture records the objection and denies a final adjudication");
        }
        {
            var (_, _, _, json) = await GetAsync(client, AssessmentRoute,
                "ptin=PTIN00000004&authority=PCMC&assessmentYear=2025-26", null, cancellationToken);
            var wire = json!.AsObject();
            Check(wire["annualRateableValueInr"] is null
                  && wire["lastBillDate"] is null
                  && wire["lastReceiptDate"] is null
                  && wire["receiptHistory"]!.AsArray().Count == 0
                  && wire["unindexedNotice"]!.GetValue<string>() == MunicipalTaxLimits.UnindexedNotice
                  && wire["disputedNotice"] is null,
                  "unindexed fixture keeps null ARV/dates, empty receipts and denies nil liability");
        }
        {
            // A locale variant changes resolution but never the canonical copy.
            var (_, _, _, en) = await GetAsync(client, AssessmentRoute,
                "ptin=PTIN00000001&authority=PMC&assessmentYear=2025-26&lang=en-IN", null, cancellationToken);
            var (_, _, _, enBase) = await GetAsync(client, AssessmentRoute,
                "ptin=PTIN00000001&authority=PMC&assessmentYear=2025-26&lang=en", null, cancellationToken);
            Check(JsonNode.DeepEquals(en, enBase),
                  "en-IN normalizes to en and preserves the canonical wire projection");
        }

        // ---- Transport-only negative cases beyond the contract examples. ----
        {
            var oversized = "ptin=PTIN00000001&authority=PMC&assessmentYear=2025-26&padding="
                            + new string('a', 5 * 1024);
            var (status, contentType, body, json) = await GetAsync(
                client, AssessmentRoute, oversized, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "oversized query is capped to a bounded 400");
            Check(contentType is not null && contentType.MediaType == "application/json"
                  && string.Equals(contentType.CharSet?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase),
                  "oversized query 400 still carries application/json; charset=utf-8");
            AssertError(json, MunicipalTaxErrorCodes.InvalidPayloadSize, "oversized query", Check);
            Check(!body.Contains("padding", StringComparison.Ordinal), "oversized query never echoes padding");
        }
        {
            var duplicate = "ptin=PTIN00000001&ptin=PTIN00000002&authority=PMC&assessmentYear=2025-26";
            var (status, _, _, json) = await GetAsync(
                client, AssessmentRoute, duplicate, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "duplicate closed key is rejected as a bounded 400");
            AssertError(json, MunicipalTaxErrorCodes.InvalidQuery, "duplicate closed key", Check);
        }
        {
            var (status, _, _, json) = await GetAsync(client, DuesRoute,
                "ptin=PTIN00000001&authority=PMC&assessmentYear=2025-26&aadhaar=1234", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "private aadhaar field is rejected as a bounded 400");
            AssertError(json, MunicipalTaxErrorCodes.PrivateFieldsPresent, "private field", Check);
        }

        // ---- Client headers and neighbouring routes never widen or break. ----
        {
            var forged = new JsonObject
            {
                ["x-app-slug"] = "property",
                ["x-client-platform"] = "web",
                ["x-role"] = "admin",
                ["x-grant-entitlement"] = "true",
                ["x-client-platform-extra"] = "mobile_app",
            };
            var (_, _, _, json) = await GetAsync(client, AssessmentRoute,
                "ptin=PTIN00000001&authority=PMC&assessmentYear=2025-26", forged, cancellationToken);
            var wire = json!.AsObject();
            Check(wire.Count == 16 && wire["ptin"]!.GetValue<string>() == "PTIN00000001",
                  "forged client headers do not widen or reshape the bounded assessment envelope");
        }
        {
            using var foundation = await client.GetAsync("/property/foundation", cancellationToken);
            Check(foundation.StatusCode == HttpStatusCode.OK, "/property/foundation still serves its contract");
            var (_, _, _, maha) = await GetAsync(client, "/property/preview/maharera/projects",
                "registrationNumber=P52100000001", null, cancellationToken);
            Check(maha is JsonObject && maha!["projects"]!.AsArray().Count == 1,
                  "neighbouring MahaRERA route remains wired after municipal-tax registration");
            var (_, _, _, court) = await GetAsync(client, "/property/preview/court/records",
                "listingId=court-pune-civil-142", null, cancellationToken);
            Check(court is JsonObject && court!["records"]!.AsArray().Count == 1,
                  "neighbouring Court Record route remains wired after municipal-tax registration");
        }

        return checks;
    }

    private static string RouteFor(string op) => op switch
    {
        "GET_TAX_ASSESSMENT" => AssessmentRoute,
        "GET_TAX_DUES" => DuesRoute,
        _ => throw new InvalidOperationException("Unknown NET081 operation: " + op),
    };

    // Success wire: every field comes from the closed domain projection; the
    // legal notices are verbatim contract copy, the indicator is non-color and
    // no private/source-rights/forbidden key is ever emitted at any depth.
    private static void AssertSuccessWire(JsonObject actual, string op, string label,
        JsonObject legal, string[] gates, string ptinPattern, string[] forbidden,
        Action<bool, string> check)
    {
        var ptin = actual["ptin"]?.GetValue<string>();
        check(ptin is not null && System.Text.RegularExpressions.Regex.IsMatch(ptin, ptinPattern)
              && ptin.Length == MunicipalTaxLimits.PtinLength,
              label + " echoes only a validated PTIN");
        check(actual["authority"]?.GetValue<string>() is MunicipalTaxLimits.AuthorityPmc
                  or MunicipalTaxLimits.AuthorityPcmc,
              label + " uses a closed municipal authority code");
        check(actual["assessmentStatus"]?.GetValue<string>() is
                  MunicipalTaxLimits.StatusCleared or MunicipalTaxLimits.StatusOverdue
                      or MunicipalTaxLimits.StatusDisputed or MunicipalTaxLimits.StatusUnindexed,
              label + " uses a closed assessment status");
        check(actual["sourceRightsStatus"]?.GetValue<string>() == MunicipalTaxLimits.SourceRightsNotApproved
              && actual["provenance"]?.GetValue<string>() == MunicipalTaxLimits.SyntheticProvenanceKind,
              label + " keeps bounded synthetic provenance and NOT_APPROVED source rights");
        AssertIndicator(actual["statusIndicator"] as JsonObject, label + " status indicator", check);
        AssertStatutoryNotices(actual["legalBoundaryDisclosures"] as JsonObject, legal, check);
        AssertNoForbiddenKeys(actual, forbidden.Concat(MunicipalTaxLimits.PrivateFields).ToArray(),
                              label, check);

        var status = actual["assessmentStatus"]!.GetValue<string>();
        var disputed = actual["disputedNotice"]?.GetValue<string>();
        var unindexed = actual["unindexedNotice"]?.GetValue<string>();
        check((status == MunicipalTaxLimits.StatusDisputed) == (disputed is not null),
              label + " emits disputedNotice only for a disputed assessment");
        check((status == MunicipalTaxLimits.StatusUnindexed) == (unindexed is not null),
              label + " emits unindexedNotice only for an unindexed assessment");
        if (op == "GET_TAX_ASSESSMENT")
        {
            check(actual["receiptHistory"] is JsonArray
                  && actual["objectionFiled"] is null && actual["duesBreakdown"] is null,
                  label + " keeps the assessment envelope closed to assessment fields");
        }
        else
        {
            check(actual["objectionFiled"] is JsonValue
                  && actual["duesBreakdown"] is JsonObject or null
                  && actual["annualRateableValueInr"] is null && actual["receiptHistory"] is null,
                  label + " keeps the dues envelope closed to dues fields");
        }
    }

    private static void AssertStatutoryNotices(JsonObject? actual, JsonObject legal, Action<bool, string> check)
    {
        check(actual is not null, "response carries the statutory disclosure object");
        if (actual is null) return;
        foreach (var (key, value) in legal)
        {
            if (value?.GetValueKind() != JsonValueKind.String) continue;
            if (actual.TryGetPropertyValue(key, out var emitted))
                check(string.Equals(emitted?.GetValue<string>(), value?.GetValue<string>(), StringComparison.Ordinal),
                      "disclosure " + key + " is verbatim from the accepted contract");
            else
                check(false, "disclosure " + key + " is present on the wire");
        }
        check(actual.Count == legal.Count(x => x.Value?.GetValueKind() == JsonValueKind.String),
              "disclosure object carries exactly the accepted notice set");
    }

    private static void AssertIndicator(JsonObject? actual, string label, Action<bool, string> check)
    {
        check(actual is not null && actual.Count == 6
              && !string.IsNullOrWhiteSpace(actual["code"]?.GetValue<string>())
              && !string.IsNullOrWhiteSpace(actual["symbol"]?.GetValue<string>())
              && !string.IsNullOrWhiteSpace(actual["shape"]?.GetValue<string>())
              && !string.IsNullOrWhiteSpace(actual["ariaLabel"]?.GetValue<string>())
              && !string.IsNullOrWhiteSpace(actual["meaning"]?.GetValue<string>())
              && actual["colorAlone"]?.GetValue<bool>() == false,
              label + " carries code/symbol/shape/text/meaning with colorAlone=false");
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
        check(error["message"]?.GetValue<string>() == MunicipalTaxErrorCodes.ClientMessages[expectedCode],
              label + " uses the accepted bounded client-safe message");
        check(error["clientSafe"]?.GetValue<bool>() == true,
              label + " error is marked client-safe");
        check(error["field"] is null && error["echoedInput"] is null && error["value"] is null,
              label + " error never exposes the rejected field or input");
    }

    // Recursive subset match: every golden field is present with the exact
    // contract value; the closed field-set check above rejects extra keys.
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "MUNICIPAL_TAX_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET081 contract not found; set PROPERTY_REPO_ROOT");
        return JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(repoRoot, "contracts", "api-preview", "MUNICIPAL_TAX_PREVIEW_CONTRACT.json"), cancellationToken))!.AsObject();
    }

    private static string BuildQuery(JsonObject query)
    {
        var parts = new List<string>();
        foreach (var (key, value) in query)
        {
            var scalar = value?.GetValueKind() switch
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
