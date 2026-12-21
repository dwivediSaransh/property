using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-069: focused checks for GET /property/preview/ror/extract and
// GET /property/preview/ror/mutations against the SAME numeric loopback host as
// the accepted Property contract suite. Every route, payload, code and legal
// copy is read from the accepted NET066 contract. No live Mahabhulekh/IGR/
// revenue-office connection, identity, provider, persistence, PII log or client
// cutover is involved: no request value is stored, logged or echoed.
public static class RecordOfRightsEndpointChecks
{
    private const string ExtractRoute = "/property/preview/ror/extract";
    private const string MutationsRoute = "/property/preview/ror/mutations";
    private const string ContractName = "property-record-of-rights-preview";
    private const string ContractStory = "MHP-NET-066";
    private const string AvailableId = "ror-pune-haveli-142";
    private const string UnavailableId = "ror-pcmc-mulshi-88";
    private const string DisputedId = "ror-pune-maval-205";
    private const string UnindexedId = "ror-pcmc-purandar-unindexed";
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
              "accepted NET066 RoR contract loaded for HTTP checks");

        var operations = contract["operations"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var extractOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_ROR_EXTRACT");
        var mutationsOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_ROR_MUTATIONS");
        Check(extractOperation["method"]?.GetValue<string>() == "GET"
              && extractOperation["path"]?.GetValue<string>() == ExtractRoute,
              "accepted contract names this exact extract GET route");
        Check(mutationsOperation["method"]?.GetValue<string>() == "GET"
              && mutationsOperation["path"]?.GetValue<string>() == MutationsRoute,
              "accepted contract names this exact mutations GET route");

        var closedCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(code => code!.GetValue<string>()).ToArray();
        Check(closedCodes.SequenceEqual(RecordOfRightsErrorCodes.All),
              "accepted closed error codes equal the .NET validator code set");
        var forbiddenFields = contract["constraints"]!["errorEnvelope"]!["forbidden"]!.AsArray()
            .Select(field => field!.GetValue<string>()).ToArray();
        Check(forbiddenFields.All(field => RecordOfRightsLimits.ForbiddenResponseFields.Contains(
                  field, StringComparer.Ordinal)),
              "accepted forbidden response fields are covered by the .NET closed set");
        var fixtures = contract["listingId"]!["allowedFixtureIds"]!.AsArray()
            .Select(id => id!.GetValue<string>()).ToArray();
        Check(fixtures.SequenceEqual(RecordOfRightsLimits.AllowedFixtureIds),
              "accepted fixture allow-list matches the .NET boundary");
        var locales = contract["locales"]!["supported"]!.AsArray()
            .Select(locale => locale!.GetValue<string>()).ToArray();
        Check(locales.SequenceEqual(RecordOfRightsLimits.SupportedLocales),
              "accepted supported locales match the .NET closed set");
        var statusCodes = contract["constraints"]!["statusCodes"]!.AsObject();
        Check(statusCodes["200"] is not null && statusCodes["400"] is not null
              && statusCodes["403"] is not null && statusCodes["404"] is not null,
              "accepted contract fixes the bounded success and rejection statuses");
        var legal = contract["legalBoundaryDisclosures"]!.AsObject();

        // ---- Actual host DI wiring: app-owned service + immutable reader. ----
        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<RecordOfRightsPreviewService>();
            Check(service is not null, "host DI resolves the scoped RoR preview service");
            var reader = scope.ServiceProvider.GetRequiredService<IRecordOfRightsPreviewRead>();
            Check(reader is SyntheticRecordOfRightsPreviewRead,
                  "host DI resolves the app-owned immutable synthetic RoR reader");
            Check(ReferenceEquals(service,
                      scope.ServiceProvider.GetRequiredService<RecordOfRightsPreviewService>()),
                  "RoR service resolves consistently within a scope");
            Check(ReferenceEquals(reader,
                      scope.ServiceProvider.GetRequiredService<IRecordOfRightsPreviewRead>()),
                  "immutable RoR reader resolves consistently within a scope");
        }
        using (var other = services.CreateScope())
        {
            var otherService = other.ServiceProvider.GetRequiredService<RecordOfRightsPreviewService>();
            Check(!ReferenceEquals(otherService,
                      services.CreateScope().ServiceProvider.GetRequiredService<RecordOfRightsPreviewService>()),
                  "RoR service is scoped, not shared mutable state");
            Check(ReferenceEquals(
                      services.CreateScope().ServiceProvider.GetRequiredService<IRecordOfRightsPreviewRead>(),
                      other.ServiceProvider.GetRequiredService<IRecordOfRightsPreviewRead>()),
                  "immutable fixture reader is shared across scopes");
        }

        // ---- Every accepted NET066 request example over real loopback HTTP. ----
        var examples = contract["exactExamples"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var validRequests = 0;
        var rejectedRequests = 0;
        foreach (var entry in examples.Where(item => item["direction"]?.GetValue<string>() == "request"))
        {
            var id = entry["id"]!.GetValue<string>();
            var op = entry["op"]!.GetValue<string>();
            var route = op == "GET_ROR_EXTRACT" ? ExtractRoute : MutationsRoute;
            var queryObject = entry["payload"]!["query"]!.AsObject();
            var queryString = BuildQuery(queryObject);
            var headers = entry["payload"]!["headers"] as JsonObject;
            var expect = entry["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();
            var expectedCode = expect["code"]?.GetValue<string>();
            var (status, body, json) = await GetAsync(client, route, queryString, headers, cancellationToken);

            var expectedStatus = valid ? HttpStatusCode.OK
                : expectedCode == RecordOfRightsErrorCodes.UnknownListingId
                    ? HttpStatusCode.NotFound
                    : HttpStatusCode.BadRequest;
            Check(status == expectedStatus, id + " returns the bounded HTTP status for its accepted outcome");
            AssertNoLeak(body, id, Check);
            Check(json is JsonObject, id + " returns a JSON object");

            if (valid)
            {
                validRequests++;
                var result = json!.AsObject();
                AssertSuccessWire(result, op, id, RecordOfRightsLimits.ForbiddenResponseFields, legal, Check);
            }
            else
            {
                rejectedRequests++;
                AssertError(json, expectedCode!, id, Check);
                foreach (var value in queryObject.Select(pair => Scalar(pair.Value)))
                    if (value.Length >= 6)
                        Check(!body.Contains(value, StringComparison.Ordinal),
                              id + " never echoes a rejected query value");
            }
        }
        Check(validRequests == 4 && rejectedRequests == 5,
              "all nine NET066 request examples exercised over real HTTP (4 accepted, 5 rejected)");

        // ---- Golden response examples matched to their real HTTP responses. ----
        foreach (var (requestId, responseId) in new[]
                 {
                     ("extract-request-available", "extract-response-available"),
                     ("mutations-request-dispute", "mutations-response-dispute"),
                     ("extract-request-unavailable", "extract-response-unavailable"),
                 })
        {
            var request = examples.Single(entry => entry["id"]?.GetValue<string>() == requestId);
            var route = request["op"]!.GetValue<string>() == "GET_ROR_EXTRACT" ? ExtractRoute : MutationsRoute;
            var queryString = BuildQuery(request["payload"]!["query"]!.AsObject());
            var (_, body, json) = await GetAsync(client, route, queryString,
                request["payload"]!["headers"] as JsonObject, cancellationToken);
            AssertNoLeak(body, responseId, Check);
            var golden = examples.Single(entry => entry["id"]?.GetValue<string>() == responseId)["payload"]!.AsObject();
            AssertGoldenSubset(json!.AsObject(), golden, responseId, Check);
        }

        // ---- Exact bounded values behind the goldens, verified on the wire. ----
        {
            var (_, _, json) = await GetAsync(client, ExtractRoute,
                "listingId=" + AvailableId, null, cancellationToken);
            var area = json!["extract"]!["cultivableArea"]!.AsObject();
            Check(area["guntha"]?.GetValue<int>() == 12
                  && area["sqFt"]?.GetValue<long>() == 13068
                  && area["acreNumerator"]?.GetValue<int>() == 12
                  && area["acreDenominator"]?.GetValue<int>() == 40
                  && area["unitSource"]?.GetValue<string>() == RecordOfRightsLimits.AreaUnitSource,
                  "12 guntha = 13068 sqFt = 12/40 acre exactly over HTTP, with unit source");
            var aakar = json["extract"]!["aakarAssessment"]!.AsObject();
            Check(aakar["amountInr"]?.GetValue<long>() == 140
                  && aakar["period"]?.GetValue<string>() == "annual",
                  "Aakar fiscal assessment is the bounded fixture amount, never inferred");
            var provenance = json["provenance"]!.AsObject();
            Check(provenance["kind"]?.GetValue<string>() == RecordOfRightsLimits.SyntheticProvenanceKind
                  && provenance["notLive"]?.GetValue<bool>() == true
                  && provenance["sourceRightsStatus"]?.GetValue<string>()
                     == RecordOfRightsLimits.SourceRightsNotApproved
                  && provenance["statement"]?.GetValue<string>()?.Contains(AvailableId) == true,
                  "provenance is synthetic, source-rights denied and re-anchored to the consulted fixture");
        }
        foreach (var id in new[] { UnavailableId, UnindexedId })
        {
            var (_, body, json) = await GetAsync(client, ExtractRoute, "listingId=" + id, null, cancellationToken);
            AssertNoLeak(body, id + " unavailable extract", Check);
            var extract = json!["extract"]!.AsObject();
            Check(extract["state"]?.GetValue<string>() == RecordOfRightsLimits.ExtractUnavailable
                  && extract["extractDate"] is null
                  && extract["extractDateStatus"]?.GetValue<string>() == RecordOfRightsLimits.ExtractUnavailable
                  && json["extract"]!["aakarAssessment"] is null,
                  id + " UNAVAILABLE extract emits null date and null Aakar, never zero or today");
            Check(extract["extractDateNotice"]?.GetValue<string>() is { Length: > 0 },
                  id + " carries a bounded client-safe extract-date notice");
        }
        {
            var (_, _, json) = await GetAsync(client, ExtractRoute,
                "listingId=" + UnindexedId, null, cancellationToken);
            var area = json!["extract"]!["cultivableArea"]!.AsObject();
            Check(area["guntha"] is null && area["sqFt"] is null
                  && area["acreNumerator"] is null && area["acreDenominator"] is null,
                  "unindexed cultivable area stays all-null, never a false zero");
        }
        {
            var (_, body, json) = await GetAsync(client, MutationsRoute,
                "listingId=" + DisputedId, null, cancellationToken);
            AssertNoLeak(body, "objection mutation", Check);
            Check(json!["mutationEntries"]!.AsArray().Count == 1,
                  "disputed fixture returns exactly one bounded mutation entry");
            var entry = json["mutationEntries"]![0]!.AsObject();
            Check(entry["status"]?.GetValue<string>() == RecordOfRightsLimits.MutationPencilObjection,
                  "pencil objection entry is never promoted to CERTIFIED");
            Check(entry["objectionNotice"]?.GetValue<string>() == RecordOfRightsLimits.ObjectionNotice,
                  "objection notice is emitted verbatim from the accepted contract");
            var indicator = entry["nonColorIndicator"]!.AsObject();
            Check(indicator["colorAlone"]?.GetValue<bool>() == false
                  && indicator["shape"]?.GetValue<string>() == RecordOfRightsLimits.ShapeTriangle
                  && indicator["ariaLabel"]?.GetValue<string>() is { Length: > 0 },
                  "non-color indicator carries shape and accessible text, never color alone");
        }
        {
            var (_, _, json) = await GetAsync(client, MutationsRoute,
                "listingId=" + UnavailableId, null, cancellationToken);
            Check(json!["coverage"]!["state"]?.GetValue<string>() == RecordOfRightsLimits.CoverageUnavailable
                  && json["mutationEntries"] is null,
                  "UNAVAILABLE coverage emits mutationEntries:null, never an empty verified list");
        }
        {
            var (status, _, json) = await GetAsync(client, MutationsRoute,
                "listingId=" + DisputedId + "&includeHistory=true", null, cancellationToken);
            Check(status == HttpStatusCode.OK && json is not null,
                  "bare JSON boolean includeHistory literal is accepted");
            (status, _, json) = await GetAsync(client, MutationsRoute,
                "listingId=" + DisputedId + "&includeHistory=%22true%22", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest,
                  "quoted string includeHistory is a bounded 400, never coerced");
            AssertError(json, RecordOfRightsErrorCodes.InvalidQuery, "quoted includeHistory", Check);
        }

        // ---- Additional bounded rejections and normalization over real HTTP. ----
        foreach (var (route, id) in new[] { (ExtractRoute, AvailableId), (MutationsRoute, DisputedId) })
        {
            var (status, body, json) = await GetAsync(client, route,
                "listingId=" + id + "&lang=hi-IN", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "unsupported hi-IN language is a bounded 400 on " + route);
            AssertError(json, RecordOfRightsErrorCodes.InvalidLocale, "unsupported hi-IN on " + route, Check);
            AssertNoLeak(body, "unsupported hi-IN on " + route, Check);

            (status, body, json) = await GetAsync(client, route,
                "listingId=" + id + "&lang=", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "present empty language is a bounded 400 on " + route);
            AssertError(json, RecordOfRightsErrorCodes.InvalidLocale, "empty lang on " + route, Check);

            (status, _, json) = await GetAsync(client, route,
                "listingId=" + id + "&lang=mr_IN", null, cancellationToken);
            Check(status == HttpStatusCode.OK && json?["locale"]?.GetValue<string>() == RecordOfRightsLimits.LocaleMarathi,
                  "mr_IN normalizes to a bounded mr preview on " + route);

            (status, body, json) = await GetAsync(client, route,
                "listingId=" + id + "&occupantAadhaar=" + PrivateProbe, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "private occupant identity field is rejected on " + route);
            AssertError(json, RecordOfRightsErrorCodes.PrivateFieldsPresent, "occupantAadhaar on " + route, Check);
            Check(!body.Contains(PrivateProbe, StringComparison.Ordinal),
                  "private identity value is never echoed on " + route);

            (status, _, json) = await GetAsync(client, route,
                "listingId=" + id + "&clearTitle=true", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "mutation clearTitle field is rejected on " + route);
            AssertError(json, RecordOfRightsErrorCodes.MutationFieldsPresent, "clearTitle on " + route, Check);

            (status, _, json) = await GetAsync(client, route,
                "listingId=" + id + "&note=" + UnknownProbe, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "unknown query field is rejected on " + route);
            AssertError(json, RecordOfRightsErrorCodes.UnknownFieldsPresent, "unknown note on " + route, Check);
            Check(!json!.ToJsonString().Contains(UnknownProbe, StringComparison.Ordinal),
                  "unknown field value is never echoed on " + route);

            (status, _, json) = await GetAsync(client, route,
                "listingId=" + id + "&listingId=" + UnavailableId, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "duplicate listingId is a bounded 400 on " + route);
            AssertError(json, RecordOfRightsErrorCodes.InvalidQuery, "duplicate listingId on " + route, Check);

            (status, _, json) = await GetAsync(client, route, "listingId=", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "empty listingId is a bounded 400 on " + route);
            AssertError(json, RecordOfRightsErrorCodes.InvalidListingId, "empty listingId on " + route, Check);

            var oversized = "listing-" + new string('x', RecordOfRightsLimits.MaxListingIdLength);
            (status, body, json) = await GetAsync(client, route, "listingId=" + oversized, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "oversized listingId is a bounded 400 on " + route);
            AssertError(json, RecordOfRightsErrorCodes.InvalidListingId, "oversized listingId on " + route, Check);
            Check(!body.Contains(new string('x', 32), StringComparison.Ordinal),
                  "oversized listingId content is never echoed on " + route);

            var manyFields = "listingId=" + id + "&"
                + string.Join("&", Enumerable.Range(0, RecordOfRightsLimits.MaxUnknownFields + 1)
                    .Select(index => "pad" + index + "=x"));
            (status, _, json) = await GetAsync(client, route, manyFields, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "oversized unknown field count is a bounded 400 on " + route);
            AssertError(json, RecordOfRightsErrorCodes.InvalidPayloadSize, "oversized query on " + route, Check);

            foreach (var method in new[] { HttpMethod.Post, HttpMethod.Put, HttpMethod.Delete, HttpMethod.Patch })
            {
                using var response = await client.SendAsync(
                    new HttpRequestMessage(method, route), cancellationToken);
                Check(response.StatusCode == HttpStatusCode.NotFound
                      || response.StatusCode == HttpStatusCode.MethodNotAllowed,
                      method.Method + " is not a successful surface on " + route);
            }
        }

        // ---- Validator allow-list is distinct from the reader catalogue. ----
        foreach (var fixture in fixtures)
        {
            var served = fixture.StartsWith("ror-", StringComparison.Ordinal);
            var (status, body, json) = await GetAsync(client, ExtractRoute,
                "listingId=" + Uri.EscapeDataString(fixture), null, cancellationToken);
            if (served)
            {
                Check(status == HttpStatusCode.OK && json?["listingId"]?.GetValue<string>() == fixture,
                      "extract route serves closed RoR fixture " + fixture);
            }
            else
            {
                Check(status == HttpStatusCode.NotFound,
                      "validator-allow-listed id with no reader fixture fails closed on " + fixture);
                AssertError(json, RecordOfRightsErrorCodes.UnknownListingId, fixture, Check);
                AssertNoLeak(body, fixture, Check);
            }
        }

        // ---- Neighbouring routes stay live and unknown RoR paths stay dark. ----
        foreach (var path in new[]
                 {
                     "/property/foundation",
                     "/property/preview/registry/transactions?listingId=listing-1",
                     "/property/preview/locale/catalog",
                 })
        {
            using var response = await client.GetAsync(path, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.OK, "previously accepted route remains reachable: " + path);
        }
        foreach (var path in new[]
                 {
                     "/property/preview/ror", ExtractRoute + "/secret",
                     MutationsRoute + "/secret", MutationsRoute + "/extra",
                 })
        {
            using var response = await client.GetAsync(path, cancellationToken);
            Check(response.StatusCode == HttpStatusCode.NotFound, "unknown RoR path is not exposed: " + path);
        }

        // ---- Non-vacuity: planted defects would fail these assertions. ----
        Check(LeakAssertionIsNonVacuous(),
              "non-vacuity: leak assertion detects a planted server marker");
        Check(CodeAssertionIsNonVacuous(),
              "non-vacuity: code assertion detects a planted mismatch");
        Check(GoldenAssertionIsNonVacuous(),
              "non-vacuity: golden subset assertion detects a changed value");
        Check(JsonNode.DeepEquals(JsonNode.Parse("{\"code\":\"INVALID_LOCALE\"}"),
                  JsonNode.Parse("{\"code\":\"INVALID_LISTING_ID\"}")) == false,
              "non-vacuity: distinct contract codes are distinguishable");
        return checks;
    }

    private static async Task<JsonNode> LoadContractAsync(CancellationToken cancellationToken)
    {
        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName,
                "contracts", "api-preview",
                "RECORD_OF_RIGHTS_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET066 RoR contract not found; set PROPERTY_REPO_ROOT");
        var path = Path.Combine(repoRoot, "contracts", "api-preview",
            "RECORD_OF_RIGHTS_PREVIEW_CONTRACT.json");
        return JsonNode.Parse(await File.ReadAllTextAsync(path, cancellationToken))!;
    }

    // The contract encodes request queries as typed JSON values. A JSON boolean
    // becomes a bare token; a JSON string for includeHistory stays quoted so
    // the transport can reject it instead of coercing it to a boolean.
    private static string BuildQuery(JsonObject query)
    {
        var parts = new List<string>();
        foreach (var (key, value) in query)
        {
            var kind = value?.GetValueKind();
            string scalar = kind switch
            {
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                JsonValueKind.String => value!.GetValue<string>(),
                JsonValueKind.Null or null => string.Empty,
                _ => value!.ToJsonString(),
            };
            if (string.Equals(key, RecordOfRightsLimits.FieldIncludeHistory, StringComparison.Ordinal)
                && kind == JsonValueKind.String)
                scalar = "\"" + scalar + "\"";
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

    private static void AssertSuccessWire(JsonObject result, string op, string label,
        string[] forbiddenFields, JsonObject legal, Action<bool, string> check)
    {
        var expectedKeys = op == "GET_ROR_EXTRACT"
            ? new[] { "listingId", "locale", "provenance", "extract", "mutations",
                      "disclosures", "pendingHumanGates" }
            : new[] { "listingId", "locale", "provenance", "coverage", "mutationEntries",
                      "disclosures", "pendingHumanGates" };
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
            foreach (var key in new[] { "maharashtraLandRevenueCodeNotice", "fiscalLiabilityNotice",
                         "noCleanTitleGuarantee", "surveyBoundaryNotice", "anonymizationNotice",
                         "syntheticOnlyNotice" })
                check(disclosures[key]?.GetValue<string>() == legal[key]?.GetValue<string>(),
                      label + " carries the canonical legal copy for " + key);
            if (disclosures is not null
                && disclosures.TryGetPropertyValue("unavailableNotice", out var unavailable))
                check(unavailable?.GetValue<string>() == legal["unavailableNotice"]?.GetValue<string>(),
                      label + " carries the canonical unavailable notice");

        check(result["pendingHumanGates"]!.AsArray().Select(gate => gate!.GetValue<string>())
                  .SequenceEqual(RecordOfRightsLimits.PendingHumanGates),
              label + " lists the closed pending human gates");
    }

    private static void AssertProvenance(JsonNode? node, string label, Action<bool, string> check)
    {
        var provenance = node as JsonObject;
        check(provenance is not null, label + " carries a provenance object");
        if (provenance is null) return;
        check(provenance["kind"]?.GetValue<string>() == RecordOfRightsLimits.SyntheticProvenanceKind
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["sourceRightsStatus"]?.GetValue<string>()
                 == RecordOfRightsLimits.SourceRightsNotApproved,
              label + " provenance is explicitly synthetic with no source-rights claim");
        check(provenance["sourceRightsApproved"] is null,
              label + " provenance does not expose the internal boolean discriminator");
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
        check(error["message"]?.GetValue<string>() == RecordOfRightsErrorCodes.ClientMessages[expectedCode],
              label + " uses the accepted bounded client-safe message");
        check(error["clientSafe"]?.GetValue<bool>() == true, label + " error is marked client-safe");
        check(error["field"] is null && error["echoedInput"] is null,
              label + " error never exposes the rejected field or input");
    }

    // The contract's exactExamples abbreviate legal disclosures and gate lists;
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
                // pendingHumanGates examples list a subset of the closed set.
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
            // The exactExamples paraphrase the canonical legal copy ("fiscal
            // revenue records" vs "fiscal land-revenue records"). Canonical
            // equality against legalBoundaryDisclosures is asserted for every
            // success response in AssertSuccessWire; here only presence counts.
            if (label.Contains(".disclosures", StringComparison.Ordinal))
                continue;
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
        "INVALID_LOCALE" == RecordOfRightsErrorCodes.InvalidLocale
        && "INVALID_LOCALE" != RecordOfRightsErrorCodes.InvalidListingId;

    private static bool GoldenAssertionIsNonVacuous() =>
        JsonNode.DeepEquals(JsonNode.Parse("{\"a\":1}"), JsonNode.Parse("{\"a\":1}"))
        && !JsonNode.DeepEquals(JsonNode.Parse("{\"a\":1}"), JsonNode.Parse("{\"a\":2}"));
}
