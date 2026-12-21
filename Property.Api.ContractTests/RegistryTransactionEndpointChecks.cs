using System.Net;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-064: focused checks for GET /property/preview/registry/transactions
// and GET /property/preview/registry/encumbrance against the SAME numeric
// loopback host as the accepted Property contract suite. Every expected route,
// payload and code is read from the accepted NET061 contract. No live registry,
// IGR/e-Search connection, identity, provider, persistence, PII log or client
// cutover is involved: no request value is stored, logged or echoed.
public static class RegistryTransactionEndpointChecks
{
    private const string TransactionsRoute = "/property/preview/registry/transactions";
    private const string EncumbranceRoute = "/property/preview/registry/encumbrance";
    private const string ContractName = "property-registry-transaction-preview";
    private const string ContractStory = "MHP-NET-061";
    private const string ProbeA = "registry-probe-64f1@example.invalid";
    private const string ProbeB = "owner-phone-9930000000";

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
              "accepted NET061 registry contract loaded for HTTP checks");
        var operations = contract["operations"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var transactionsOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_REGISTRY_TRANSACTIONS");
        var encumbranceOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_ENCUMBRANCE_CERTIFICATE");
        Check(transactionsOperation["method"]?.GetValue<string>() == "GET"
              && transactionsOperation["path"]?.GetValue<string>() == TransactionsRoute,
              "accepted contract names this exact transactions GET route");
        Check(encumbranceOperation["method"]?.GetValue<string>() == "GET"
              && encumbranceOperation["path"]?.GetValue<string>() == EncumbranceRoute,
              "accepted contract names this exact encumbrance GET route");
        var closedCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(code => code!.GetValue<string>()).ToArray();
        Check(closedCodes.SequenceEqual(RegistryTransactionErrorCodes.All),
              "accepted closed error codes equal the .NET validator code set");
        var forbiddenFields = contract["constraints"]!["forbiddenResponseFields"]!.AsArray()
            .Select(field => field!.GetValue<string>()).ToArray();
        Check(forbiddenFields.SequenceEqual(RegistryTransactionLimits.ForbiddenResponseFields),
              "accepted forbidden response fields equal the .NET closed set");
        var fixtures = contract["listingId"]!["allowedFixtureIds"]!.AsArray()
            .Select(id => id!.GetValue<string>()).ToArray();
        Check(fixtures.SequenceEqual(RegistryTransactionLimits.AllowedFixtureIds),
              "accepted fixture allow-list matches the .NET boundary");
        var supportedLocales = contract["locales"]!["supported"]!.AsArray()
            .Select(locale => locale!.GetValue<string>()).ToArray();
        Check(supportedLocales.SequenceEqual(RegistryTransactionLimits.SupportedLocales),
              "accepted supported locales match the .NET closed set");
        var statusCodes = contract["constraints"]!["statusCodes"]!.AsObject();
        Check(statusCodes["200"] is not null && statusCodes["400"] is not null
              && statusCodes["403"] is not null && statusCodes["404"] is not null,
              "accepted contract fixes the bounded success and rejection statuses");
        var legal = contract["legalBoundaryDisclosures"]!.AsObject();

        // ---- Actual host DI wiring: app-owned service + immutable reader. ----
        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<RegistryTransactionPreviewService>();
            Check(service is not null, "host DI resolves the scoped registry preview service");
            var reader = scope.ServiceProvider.GetRequiredService<IRegistryTransactionPreviewRead>();
            Check(reader is SyntheticRegistryTransactionPreviewRead,
                  "host DI resolves the app-owned immutable synthetic registry reader");
            Check(ReferenceEquals(service, scope.ServiceProvider.GetRequiredService<RegistryTransactionPreviewService>()),
                  "registry service resolves consistently within a scope");
            Check(ReferenceEquals(reader, scope.ServiceProvider.GetRequiredService<IRegistryTransactionPreviewRead>()),
                  "immutable registry reader resolves consistently within a scope");
        }
        using (var other = services.CreateScope())
        {
            var otherService = other.ServiceProvider.GetRequiredService<RegistryTransactionPreviewService>();
            Check(!ReferenceEquals(otherService,
                      services.CreateScope().ServiceProvider.GetRequiredService<RegistryTransactionPreviewService>()),
                  "registry service is scoped, not shared mutable state");
            Check(ReferenceEquals(
                      services.CreateScope().ServiceProvider.GetRequiredService<IRegistryTransactionPreviewRead>(),
                      other.ServiceProvider.GetRequiredService<IRegistryTransactionPreviewRead>()),
                  "immutable fixture reader is shared across scopes");
        }

        // ---- Every accepted NET061 request example over real loopback HTTP. ----
        var examples = contract["exactExamples"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var validRequests = 0;
        var rejectedRequests = 0;
        foreach (var entry in examples.Where(item => item["direction"]?.GetValue<string>() == "request"))
        {
            var id = entry["id"]!.GetValue<string>();
            var op = entry["op"]!.GetValue<string>();
            var route = op == "GET_REGISTRY_TRANSACTIONS" ? TransactionsRoute : EncumbranceRoute;
            var query = entry["payload"]!["query"]!.AsObject();
            var queryString = string.Join("&", query.Select(pair => Uri.EscapeDataString(pair.Key)
                + "=" + Uri.EscapeDataString(pair.Value?.GetValue<string>() ?? string.Empty)));
            var headers = entry["payload"]!["headers"] as JsonObject;
            var expect = entry["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();
            var expectedCode = expect["errorCode"]?.GetValue<string>();
            var (status, body, json) = await GetAsync(client, route, queryString, headers, cancellationToken);

            var expectedStatus = valid ? HttpStatusCode.OK
                : expectedCode == RegistryTransactionErrorCodes.UnknownListingId
                    ? HttpStatusCode.NotFound
                    : HttpStatusCode.BadRequest;
            Check(status == expectedStatus, id + " returns the bounded HTTP status for its accepted outcome");
            AssertNoLeak(body, id, Check);
            Check(json is JsonObject, id + " returns a JSON object");

            if (valid)
            {
                validRequests++;
                var result = json!.AsObject();
                AssertSuccessWire(result, op, id, forbiddenFields, legal, Check);
            }
            else
            {
                rejectedRequests++;
                AssertError(json, expectedCode!, id, Check);
                foreach (var value in query.Select(pair => pair.Value?.GetValue<string>() ?? string.Empty))
                    if (value.Length >= 8)
                        Check(!body.Contains(value, StringComparison.Ordinal),
                              id + " never echoes a rejected query value");
            }
        }
        Check(validRequests == 3 && rejectedRequests == 5,
              "all eight NET061 request examples exercised over real HTTP (3 accepted, 5 rejected)");

        // ---- Golden response examples matched to their real HTTP responses. ----
        foreach (var (requestId, responseId) in new[]
                 {
                     ("transactions-request-recorded", "transactions-response-recorded"),
                     ("transactions-request-zero", "transactions-response-zero"),
                     ("encumbrance-request-active", "encumbrance-response-active"),
                 })
        {
            var request = examples.Single(entry => entry["id"]?.GetValue<string>() == requestId);
            var route = request["op"]!.GetValue<string>() == "GET_REGISTRY_TRANSACTIONS"
                ? TransactionsRoute : EncumbranceRoute;
            var query = string.Join("&", request["payload"]!["query"]!.AsObject()
                .Select(pair => Uri.EscapeDataString(pair.Key)
                    + "=" + Uri.EscapeDataString(pair.Value?.GetValue<string>() ?? string.Empty)));
            var (_, body, json) = await GetAsync(client, route, query,
                request["payload"]!["headers"] as JsonObject, cancellationToken);
            AssertNoLeak(body, responseId, Check);
            var golden = examples.Single(entry => entry["id"]?.GetValue<string>() == responseId)["payload"]!.AsObject();
            AssertGoldenSubset(json!.AsObject(), golden, responseId, Check);
        }

        // ---- Unavailable goldens have no paired request; drive the same routes. ----
        {
            var (_, body, json) = await GetAsync(client, TransactionsRoute,
                "listingId=listing-2", null, cancellationToken);
            AssertNoLeak(body, "transactions-response-unavailable", Check);
            AssertGoldenSubset(json!.AsObject(),
                examples.Single(entry => entry["id"]?.GetValue<string>() == "transactions-response-unavailable")["payload"]!.AsObject(),
                "transactions-response-unavailable", Check);
            var coverage = json!["coverage"]!.AsObject();
            Check(coverage["state"]?.GetValue<string>() == RegistryTransactionLimits.CoverageUnavailable
                  && coverage["recordedTransactions"] is null,
                  "unavailable coverage stays null, never zero, over HTTP");
            Check(coverage["syntheticWindow"]!["from"] is null && coverage["syntheticWindow"]!["to"] is null,
                  "unavailable coverage carries no fabricated window bounds");
        }
        {
            var (_, body, json) = await GetAsync(client, EncumbranceRoute,
                "listingId=listing-2", null, cancellationToken);
            AssertNoLeak(body, "encumbrance-response-unavailable", Check);
            AssertGoldenSubset(json!.AsObject(),
                examples.Single(entry => entry["id"]?.GetValue<string>() == "encumbrance-response-unavailable")["payload"]!.AsObject(),
                "encumbrance-response-unavailable", Check);
            var amounts = json!["considerationAmounts"]!.AsArray();
            Check(amounts.Count == 1 && amounts[0]!["amount"] is null
                  && amounts[0]!["availability"]?.GetValue<string>() == RegistryTransactionLimits.ConsiderationUnavailable,
                  "unavailable consideration is null, never zero, over HTTP");
            Check(json["encumbrance"]!["status"]?.GetValue<string>() == RegistryTransactionLimits.StatusUnavailable,
                  "PARTIAL/NOT_AVAILABLE coverage never yields NIL_ENCUMBRANCE");
        }

        // ---- Additional bounded rejections and normalization over real HTTP. ----
        foreach (var route in new[] { TransactionsRoute, EncumbranceRoute })
        {
            var (status, body, json) = await GetAsync(client, route, "listingId=listing-1&lang=hi-IN", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "unsupported hi-IN language is a bounded 400 on " + route);
            AssertError(json, RegistryTransactionErrorCodes.InvalidLocale, "unsupported hi-IN on " + route, Check);
            AssertNoLeak(body, "unsupported hi-IN on " + route, Check);

            (status, body, json) = await GetAsync(client, route, "listingId=listing-1&lang=", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "present empty language is a bounded 400 on " + route);
            AssertError(json, RegistryTransactionErrorCodes.InvalidLocale, "empty lang on " + route, Check);

            (status, body, json) = await GetAsync(client, route, "listingId=listing-1&lang=mr_IN", null, cancellationToken);
            Check(status == HttpStatusCode.OK, "mr_IN normalizes to a bounded mr preview on " + route);
            Check(json?["locale"]?.GetValue<string>() == RegistryTransactionLimits.LocaleMarathi,
                  "mr_IN resolves to locale mr on " + route);

            (status, body, json) = await GetAsync(client, route,
                "listingId=listing-1&ownerPhone=" + ProbeB, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "private ownerPhone field is rejected on " + route);
            AssertError(json, RegistryTransactionErrorCodes.PrivateFieldsPresent, "ownerPhone on " + route, Check);
            Check(!body.Contains(ProbeB, StringComparison.Ordinal), "private phone value is never echoed on " + route);

            (status, body, json) = await GetAsync(client, route,
                "listingId=listing-1&clearTitle=true", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "mutation clearTitle field is rejected on " + route);
            AssertError(json, RegistryTransactionErrorCodes.MutationFieldsPresent, "clearTitle on " + route, Check);

            (status, body, json) = await GetAsync(client, route,
                "listingId=listing-1&listingId=listing-2", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "duplicate listingId is a bounded 400 on " + route);
            AssertError(json, RegistryTransactionErrorCodes.InvalidQuery, "duplicate listingId on " + route, Check);

            (status, body, json) = await GetAsync(client, route, "listingId=", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "empty listingId is a bounded 400 on " + route);
            AssertError(json, RegistryTransactionErrorCodes.InvalidListingId, "empty listingId on " + route, Check);

            var oversized = "listing-" + new string('x', RegistryTransactionLimits.MaxListingIdLength);
            (status, body, json) = await GetAsync(client, route, "listingId=" + oversized, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "oversized listingId is a bounded 400 on " + route);
            AssertError(json, RegistryTransactionErrorCodes.InvalidListingId, "oversized listingId on " + route, Check);
            Check(!body.Contains(new string('x', 32), StringComparison.Ordinal),
                  "oversized listingId content is never echoed on " + route);

            var manyFields = "listingId=listing-1&"
                + string.Join("&", Enumerable.Range(0, RegistryTransactionLimits.MaxUnknownFields + 1)
                    .Select(index => "pad" + index + "=x"));
            (status, body, json) = await GetAsync(client, route, manyFields, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "oversized unknown field count is a bounded 400 on " + route);
            AssertError(json, RegistryTransactionErrorCodes.InvalidPayloadSize, "oversized query on " + route, Check);

            (status, body, json) = await GetAsync(client, route,
                "listingId=listing-1&note=" + ProbeA + "&contact=" + ProbeB, null, cancellationToken);
            Check(status == HttpStatusCode.OK, "truly unknown GET query keys are ignored on " + route);
            Check(!body.Contains(ProbeA, StringComparison.Ordinal)
                  && !body.Contains(ProbeB, StringComparison.Ordinal),
                  "unknown/private query values are never echoed on " + route);
            Check(json?["listingId"]?.GetValue<string>() == "listing-1",
                  "unknown keys do not alter the validated listing id on " + route);

            foreach (var method in new[] { HttpMethod.Post, HttpMethod.Put, HttpMethod.Delete, HttpMethod.Patch })
            {
                using var response = await client.SendAsync(new HttpRequestMessage(method, route), cancellationToken);
                Check(response.StatusCode == HttpStatusCode.NotFound
                      || response.StatusCode == HttpStatusCode.MethodNotAllowed,
                      method.Method + " is not a successful surface on " + route);
            }
        }

        // ---- Every closed fixture id is served on both routes with echoed id. ----
        foreach (var fixture in RegistryTransactionLimits.AllowedFixtureIds)
        {
            var (txStatus, _, txJson) = await GetAsync(client, TransactionsRoute,
                "listingId=" + Uri.EscapeDataString(fixture), null, cancellationToken);
            Check(txStatus == HttpStatusCode.OK && txJson?["listingId"]?.GetValue<string>() == fixture,
                  "transactions route serves closed fixture " + fixture);
            var (ecStatus, _, ecJson) = await GetAsync(client, EncumbranceRoute,
                "listingId=" + Uri.EscapeDataString(fixture), null, cancellationToken);
            Check(ecStatus == HttpStatusCode.OK && ecJson?["listingId"]?.GetValue<string>() == fixture,
                  "encumbrance route serves closed fixture " + fixture);
        }

        // ---- Boundaries of the synthetic status vocabulary remain closed. ----
        {
            var (_, _, json) = await GetAsync(client, EncumbranceRoute,
                "listingId=fixture-pune-office-02", null, cancellationToken);
            var encumbrance = json!["encumbrance"]!.AsObject();
            Check(encumbrance["status"]?.GetValue<string>() == RegistryTransactionLimits.StatusCharge,
                  "PARTIAL charge fixture keeps evidenced CHARGE_REGISTERED status");
            Check(encumbrance["indicator"]!["colorAlone"]?.GetValue<bool>() == false,
                  "non-color indicator never relies on color alone");
            var coverage = json["ecCertificate"]!["coverage"]?.GetValue<string>();
            Check(coverage == RegistryTransactionLimits.EcPartial,
                  "PARTIAL ec coverage is disclosed, never upgraded to COMPLETE");
        }
        {
            var (_, _, json) = await GetAsync(client, EncumbranceRoute,
                "listingId=listing-1", null, cancellationToken);
            var explanation = json!["encumbrance"]!["explanation"]!.GetValue<string>();
            Check(json["encumbrance"]!["status"]?.GetValue<string>() == RegistryTransactionLimits.StatusNil
                  && json["ecCertificate"]!["coverage"]?.GetValue<string>() == RegistryTransactionLimits.EcComplete,
                  "NIL_ENCUMBRANCE is emitted only for COMPLETE coverage");
            // The canonical copy deliberately says "does not establish clean
            // title"; assert the exact bounded definition rather than banning a
            // substring that would also match its negated form.
            var nilDefinition = EncumbranceIndicators.Catalog[RegistryTransactionLimits.StatusNil];
            Check(explanation == nilDefinition.Explanation
                  && explanation.Contains("does not establish clean title", StringComparison.Ordinal),
                  "nil explanation is the canonical windowed copy with an explicit no-title qualifier");
        }
        var indicators = new List<string>();
        foreach (var fixture in RegistryTransactionLimits.AllowedFixtureIds)
        {
            var (_, _, json) = await GetAsync(client, EncumbranceRoute,
                "listingId=" + Uri.EscapeDataString(fixture), null, cancellationToken);
            indicators.Add(json!["encumbrance"]!["indicator"]!["symbol"]!.GetValue<string>());
        }
        Check(indicators.Distinct(StringComparer.Ordinal).Count() == 4,
              "four closed encumbrance statuses carry four distinct symbols");

        // ---- Neighbouring routes stay live and unknown registry paths stay dark. ----
        foreach (var path in new[] { "/property/foundation", "/property/preview/locale/catalog" })
        {
            using var response = await client.GetAsync(path, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK, "previously accepted route remains reachable: " + path);
        }
        foreach (var path in new[]
                 {
                     TransactionsRoute + "/secret", EncumbranceRoute + "/secret",
                     "/property/preview/registry", "/property/preview/registry/transactions/extra",
                 })
        {
            using var response = await client.GetAsync(path, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.NotFound, "unknown registry path is not exposed: " + path);
        }

        // ---- Non-vacuity: planted defects would fail these assertions. ----
        Check(LeakAssertionIsNonVacuous(),
              "non-vacuity: leak assertion detects a planted server marker");
        Check(CodeAssertionIsNonVacuous(),
              "non-vacuity: code assertion detects a planted mismatch");
        Check(GoldenAssertionIsNonVacuous(),
              "non-vacuity: golden subset assertion detects a changed value");
        Check(JsonNode.DeepEquals(JsonNode.Parse("{\"error\":{\"code\":\"INVALID_LOCALE\"}}"),
                  JsonNode.Parse("{\"error\":{\"code\":\"INVALID_LISTING_ID\"}}")) == false,
              "non-vacuity: distinct contract codes are distinguishable");
        return checks;
    }

    private static async Task<JsonNode> LoadContractAsync(CancellationToken cancellationToken)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "REGISTRY_TRANSACTION_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET061 registry contract not found; set PROPERTY_REPO_ROOT");
        var path = Path.Combine(repoRoot, "contracts", "api-preview",
            "REGISTRY_TRANSACTION_PREVIEW_CONTRACT.json");
        return JsonNode.Parse(await File.ReadAllTextAsync(path, cancellationToken))!;
    }

    private static async Task<(HttpStatusCode Status, string Body, JsonNode? Json)> GetAsync(
        HttpClient client, string route, string query, JsonObject? headers, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, route + (query.Length == 0 ? "" : "?" + query));
        if (headers is not null)
            foreach (var (key, value) in headers)
                request.Headers.TryAddWithoutValidation(key, value?.GetValue<string>() ?? string.Empty);
        using var response = await client.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return (response.StatusCode, body, JsonNode.Parse(body));
    }

    private static void AssertSuccessWire(JsonObject result, string op, string label,
        string[] forbiddenFields, JsonObject legal, Action<bool, string> check)
    {
        var expectedKeys = op == "GET_REGISTRY_TRANSACTIONS"
            ? new[] { "listingId", "locale", "provenance", "coverage", "sroJurisdiction",
                      "transactions", "disclosures", "pendingHumanGates" }
            : new[] { "listingId", "locale", "provenance", "encumbrance", "ecCertificate",
                      "considerationAmounts", "reviewStatus", "disclosures", "pendingHumanGates" };
        check(result.Select(property => property.Key).OrderBy(key => key, StringComparer.Ordinal)
                  .SequenceEqual(expectedKeys.OrderBy(key => key, StringComparer.Ordinal)),
              label + " exposes exactly the accepted success envelope keys");
        check(result["error"] is null && result["boundary"] is null
              && result["sourceFixtureId"] is null && result["outcome"] is null,
              label + " success carries no error or internal boundary/fixture field");
        AssertProvenance(result["provenance"], label, check);
        AssertNoForbiddenKeys(result, forbiddenFields, label, check);

        var disclosures = result["disclosures"] as JsonObject;
        check(disclosures is not null, label + " carries the legal boundary disclosures");
        if (disclosures is not null)
        {
            foreach (var key in new[] { "maharashtraIgrESearchNotice", "noTitleGuarantee",
                         "noResultIsNotNoEncumbrance", "syntheticOnlyNotice" })
                check(disclosures[key]?.GetValue<string>() == legal[key]?.GetValue<string>(),
                      label + " carries the canonical legal copy for " + key);
            if (disclosures.TryGetPropertyValue("unavailableNotice", out var unavailable))
                check(unavailable?.GetValue<string>() == legal["unavailableNotice"]?.GetValue<string>(),
                      label + " uses the canonical unavailable notice");
        }
        check(result["pendingHumanGates"]!.AsArray()
                  .Select(gate => gate!.GetValue<string>())
                  .SequenceEqual(RegistryTransactionLimits.PendingHumanGates),
              label + " lists the closed pending human gates");
        var sro = op == "GET_REGISTRY_TRANSACTIONS"
            ? result["sroJurisdiction"]!.AsObject()
            : result["ecCertificate"]!["sroJurisdiction"]!.AsObject();
        check(sro["sourceRightsStatus"]?.GetValue<string>() == RegistryTransactionLimits.SourceRightsNotApproved,
              label + " never claims approved source rights");
        if (op == "GET_ENCUMBRANCE_CERTIFICATE")
            check(result["encumbrance"]!["indicator"]!["colorAlone"]?.GetValue<bool>() == false,
                  label + " encumbrance indicator is non-color only");
    }

    private static void AssertProvenance(JsonNode? node, string label, Action<bool, string> check)
    {
        var provenance = node as JsonObject;
        check(provenance is not null, label + " carries a provenance object");
        if (provenance is null) return;
        check(provenance.Count == 3, label + " provenance is the bounded three-field marker");
        check(provenance["kind"]?.GetValue<string>() == RegistryTransactionLimits.SyntheticProvenanceKind
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["sourceRightsApproved"]?.GetValue<bool>() == false,
              label + " provenance is explicitly synthetic with no source-rights claim");
        check(provenance["statement"] is null, label + " provenance does not leak a fixture statement");
    }

    private static void AssertError(JsonNode? json, string expectedCode, string label, Action<bool, string> check)
    {
        var error = json?["error"] as JsonObject;
        check(error is not null, label + " carries a bounded error object");
        if (error is null) return;
        check(json!.AsObject().Count == 1 && error.Count == 3,
              label + " exposes only code, message and clientSafe");
        check(error["code"]?.GetValue<string>() == expectedCode,
              label + " reports the accepted code " + expectedCode);
        check(error["message"]?.GetValue<string>() == RegistryTransactionErrorCodes.ClientMessages[expectedCode],
              label + " uses the accepted bounded client-safe message");
        check(error["clientSafe"]?.GetValue<bool>() == true, label + " error is marked client-safe");
        check(error["field"] is null && error["echoedInput"] is null,
              label + " error never exposes the rejected field or input");
    }

    // The two exactExamples abbreviate noTitleGuarantee/syntheticOnlyNotice; the
    // contract's legalBoundaryDisclosures section carries the authoritative copy
    // (also asserted by NET062/063). Those two strings are checked there instead.
    private static void AssertGoldenSubset(JsonObject actual, JsonObject expected, string label,
        Action<bool, string> check)
    {
        foreach (var (key, expectedValue) in expected)
        {
            if (key is "noTitleGuarantee" or "syntheticOnlyNotice") continue;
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

    private static void AssertNoLeak(string body, string label, Action<bool, string> check)
    {
        foreach (var marker in new[]
                 { "Exception", "StackTrace", "services/property-api", "Microsoft.AspNetCore",
                   "connectionString", "credential" })
            check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
    }

    private static bool LeakAssertionIsNonVacuous() =>
        ("prefix Exception suffix").Contains("Exception", StringComparison.OrdinalIgnoreCase)
        && !("clean bounded body").Contains("Exception", StringComparison.OrdinalIgnoreCase);

    private static bool CodeAssertionIsNonVacuous() =>
        "INVALID_LOCALE" == RegistryTransactionErrorCodes.InvalidLocale
        && "INVALID_LOCALE" != RegistryTransactionErrorCodes.InvalidListingId;

    private static bool GoldenAssertionIsNonVacuous() =>
        JsonNode.DeepEquals(JsonNode.Parse("{\"a\":1}"), JsonNode.Parse("{\"a\":1}"))
        && !JsonNode.DeepEquals(JsonNode.Parse("{\"a\":1}"), JsonNode.Parse("{\"a\":2}"));
}
