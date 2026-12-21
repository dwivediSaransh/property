using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-094: focused HTTP checks for GET /property/preview/valuation/asr
// and GET /property/preview/valuation/stamp-duty against the SAME numeric
// loopback host as the accepted Property contract suite. Every route, query,
// code, status, fixture and legal notice is read from the accepted NET091
// contract and driven through the real app/service/adapter. The two
// NOT_INDEXED response examples are contract-shape-only (their id is not one
// of the three live fixtures); they are asserted as a bounded 404 with no
// projection and the gap is recorded, not papered over. No live IGR e-ASR
// feed, identity, provider, persistence, payment, client cutover or device is
// involved: no request value is stored, logged or echoed.
public static class AsrEndpointChecks
{
    private const string AsrRoute = "/property/preview/valuation/asr";
    private const string StampDutyRoute = "/property/preview/valuation/stamp-duty";
    private const string ContractName = "property-asr-valuation-preview";
    private const string ContractStory = "MHP-NET-091";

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
              "accepted NET091 ASR/stamp-duty contract loaded for HTTP checks");

        // This slice is the later runtime the planning contract names but does
        // not itself register (boundary.runtimeEndpointInThisSlice=false).
        Check(contract["boundary"]?["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false,
              "NET091 contract explicitly defers the runtime endpoint to this slice");

        var operations = contract["operations"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var asrOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_ASR_VALUATION");
        var stampOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_STAMP_DUTY_GUIDANCE");
        Check(operations.Length == 2
              && asrOperation["method"]?.GetValue<string>() == "GET"
              && asrOperation["path"]?.GetValue<string>() == AsrRoute
              && stampOperation["method"]?.GetValue<string>() == "GET"
              && stampOperation["path"]?.GetValue<string>() == StampDutyRoute,
              "accepted contract names both exact ASR and stamp-duty GET routes");

        var listingParam = asrOperation["queryParameters"]!["listingId"]!.AsObject();
        var langParam = asrOperation["queryParameters"]!["lang"]!.AsObject();
        Check(listingParam["required"] is JsonValue requiredValue && requiredValue.TryGetValue<bool>(out var requiredBool)
              && requiredBool
              && listingParam["pattern"]?.GetValue<string>() == AsrValuationLimits.ListingIdPattern
              && listingParam["maxLength"]?.GetValue<int>() == AsrValuationLimits.ListingIdMaxLength,
              "accepted listingId rule matches the frozen NET092 validator pattern/length");
        Check(langParam["required"]?.GetValue<bool>() == false
              && langParam["default"]?.GetValue<string>() == "en"
              && langParam["allowedAfterNormalization"]!.AsArray()
                    .Select(item => item!.GetValue<string>()).SequenceEqual(AsrValuationLimits.SupportedLocales),
              "accepted lang rule matches the canonical en/mr allow-list");

        var contractCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(item => item!.GetValue<string>()).ToArray();
        Check(contractCodes.ToHashSet(StringComparer.Ordinal).SetEquals(AsrValuationErrorCodes.All)
              && AsrValuationErrorCodes.All.ToHashSet(StringComparer.Ordinal).SetEquals(contractCodes),
              "accepted closed error code set equals the .NET catalog");
        Check(contract["constraints"]!["pendingHumanGates"]!.AsArray()
                .Select(item => item!.GetValue<string>()).SequenceEqual(AsrValuationLimits.PendingHumanGates),
              "accepted pending human gates equal the closed domain set");
        Check(contract["constraints"]!["forbiddenResponseKeys"]!.AsArray()
                .Select(item => item!.GetValue<string>()).All(key => AsrValuationLimits.ForbiddenResponseKeys.Contains(
                    key, StringComparer.Ordinal)),
              "accepted forbidden response keys are covered by the .NET closed set");

        var fixtures = contract["fixtures"]!["items"]!.AsArray()
            .Select(item => item!["id"]!.GetValue<string>()).ToArray();
        Check(fixtures.SequenceEqual(AsrValuationLimits.AllowedListingIds),
              "accepted live fixture allow-list matches the three frozen NET092 ids");

        var ld04 = contract["ld04"]!.AsObject();
        Check(RawString(ld04["english"]) == AsrLd04.PriceIndependence().English
              && RawString(ld04["marathi"]) == AsrLd04.PriceIndependence().Marathi,
              "contract LD-04 English/Marathi are byte-identical to the domain constants");

        // ---- Actual host DI wiring: app-owned immutable reader + scoped service. ----
        using (var scope = services.CreateScope())
        {
            var reader = scope.ServiceProvider.GetRequiredService<IAsrValuationPreviewRead>();
            Check(reader is SyntheticAsrValuationPreviewRead,
                  "host DI resolves the immutable synthetic ASR reader");
            var service = scope.ServiceProvider.GetRequiredService<AsrValuationPreviewService>();
            Check(service is not null, "host DI resolves the scoped ASR preview service");
        }
        using (var other = services.CreateScope())
        {
            var otherService = other.ServiceProvider.GetRequiredService<AsrValuationPreviewService>();
            Check(!ReferenceEquals(services.CreateScope().ServiceProvider.GetRequiredService<AsrValuationPreviewService>(),
                    otherService),
                  "ASR service is scoped, not a shared mutable singleton");
            Check(ReferenceEquals(
                    services.CreateScope().ServiceProvider.GetRequiredService<IAsrValuationPreviewRead>(),
                    other.ServiceProvider.GetRequiredService<IAsrValuationPreviewRead>()),
                  "immutable ASR reader is shared across scopes");
        }

        // Structural zero-persistence/outbound proof: the service's only
        // dependency is the app-owned read port. There is no DbContext, HTTP
        // client, clock or provider parameter to hide behind.
        var constructor = typeof(AsrValuationPreviewService).GetConstructors().Single();
        var parameters = constructor.GetParameters();
        Check(parameters.Length == 1 && parameters[0].ParameterType == typeof(IAsrValuationPreviewRead),
              "ASR service has exactly one dependency: the app-owned read port (no persistence/outbound)");

        var examples = contract["exactExamples"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var requestExamples = examples.Where(item => item["direction"]?.GetValue<string>() == "request").ToArray();
        var responseExamples = examples.Where(item => item["direction"]?.GetValue<string>() == "response").ToArray();
        Check(requestExamples.Length == 14 && responseExamples.Length == 7 && examples.Length == 21,
              "accepted contract contains all 21 exact examples (14 request, 7 response)");

        // ---- Every accepted NET091 request example over real loopback HTTP. ----
        foreach (var entry in requestExamples)
        {
            var id = entry["id"]!.GetValue<string>();
            var method = new HttpMethod(entry["payload"]!["method"]!.GetValue<string>());
            var route = entry["payload"]!["path"]!.GetValue<string>();
            var query = BuildQuery(entry["payload"]!["query"]!.AsObject());
            var headers = entry["payload"]!["headers"] as JsonObject;
            var expect = entry["expect"]!.AsObject();
            var (status, contentType, body, json) = await SendAsync(client, method, route, query, headers, cancellationToken);

            var expectedStatus = expect["status"] is JsonValue statusValue && statusValue.TryGetValue<int>(out var statusCode)
                ? statusCode
                : (expect["valid"]?.GetValue<bool>() == true ? 200 : 400);
            Check(status == (HttpStatusCode)expectedStatus,
                  id + " returns the bounded HTTP status for its outcome");
            Check(contentType is not null
                  && contentType.MediaType == "application/json"
                  && string.Equals(contentType.CharSet?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase),
                  id + " serves Content-Type application/json; charset=utf-8");
            AssertNoLeak(body, id, Check);
            Check(json is JsonObject, id + " returns a JSON object");

            if (expect["valid"]?.GetValue<bool>() == true)
            {
                var wire = json!.AsObject();
                Check(wire["operation"]?.GetValue<string>() == Op(entry),
                      id + " echoes the service-owned operation discriminator");
                Check(wire["asr"] is JsonObject, id + " success carries the closed ASR guidance object");
                AssertSuccessWire(wire, Op(entry), id, contract, Check);
                AssertNoForbiddenKeys(wire, ContractForbidden(contract).Concat(AsrValuationLimits.PrivateFields).ToArray(), id, Check);
                if (entry["id"]!.GetValue<string>() == "asr-request-missing-coverage-valid")
                {
                    var asr = wire["asr"]!.AsObject();
                    Check(asr["state"]?.GetValue<string>() == AsrAvailabilityState.UNAVAILABLE.ToString()
                          && asr["reason"]?.GetValue<string>() == AsrValuationLimits.MissingCoverageReason
                          && IsJsonNull(asr, "ratePerUnit") && IsJsonNull(asr, "unit") && IsJsonNull(asr, "effectiveDate"),
                        id + " returns UNAVAILABLE with null rate/unit/date and never zero");
                }
                else if (wire["listingId"]?.GetValue<string>() == AsrValuationLimits.WakadListingId)
                {
                    var asr = wire["asr"]!.AsObject();
                    Check(asr["state"]?.GetValue<string>() == AsrAvailabilityState.AVAILABLE.ToString()
                          && asr["ratePerUnit"] is JsonValue rate && rate.TryGetValue<decimal>(out var amount)
                          && amount == 6850m,
                        id + " returns the Wakad AVAILABLE rate 6850 (never zero)");
                }
                else
                {
                    var stampGuidance = wire["stampDutyGuidance"] as JsonObject;
                    Check(stampGuidance is not null, id + " stamp route carries stampDutyGuidance");
                    if (stampGuidance is not null)
                    {
                        Check(IsJsonNull(stampGuidance, "dutyAmount")
                              && stampGuidance["computationPerformed"]?.GetValue<bool>() == false
                              && stampGuidance["state"]?.GetValue<string>()
                                  == wire["asr"]!["state"]?.GetValue<string>(),
                            id + " stamp guidance mirrors AVAILABLE with null dutyAmount and no computation");
                    }
                }
            }
            else
            {
                AssertError(json, expect["errorCode"]!.GetValue<string>(), id, Check);
                if (expect["noEcho"]?.GetValue<bool>() == true)
                    foreach (var pair in entry["payload"]!["query"]!.AsObject())
                    {
                        var raw = Scalar(pair.Value);
                        if (raw.Length >= 6)
                            Check(!body.Contains(raw, StringComparison.Ordinal),
                                  id + " never echoes rejected " + pair.Key);
                    }
                Check(!json!.AsObject().ContainsKey("asr") && !json.AsObject().ContainsKey("projection"),
                      id + " rejection carries no projection or fixture data");
            }
        }

        // ---- Every accepted NET091 response example over real loopback HTTP. ----
        foreach (var entry in responseExamples)
        {
            var id = entry["id"]!.GetValue<string>();
            var op = Op(entry);
            var route = op == AsrValuationLimits.OperationGetStampDutyGuidance ? StampDutyRoute : AsrRoute;
            // Response examples are flat (operation/listingId/locale at the
            // payload root); request examples nest them under payload.query.
            var listingId = RawString(entry["payload"]!["listingId"])!;
            var locale = RawString(entry["payload"]!["locale"])!;
            var responseQuery = "listingId=" + Uri.EscapeDataString(listingId)
                + "&lang=" + Uri.EscapeDataString(locale);
            var (status, contentType, body, json) = await SendAsync(
                client, HttpMethod.Get, route, responseQuery, null, cancellationToken);

            // NOT_INDEXED is contract-shape-only: its id is not one of the three
            // frozen live fixtures, so the frozen NET092 allow-list returns the
            // bounded 404. The exact shape is golden-compared by NET093.
            if (listingId == AsrValuationLimits.NotIndexedShapeListingId)
            {
                Check(status == HttpStatusCode.NotFound, id + " shape-only id is a bounded 404 (no live fixture)");
                AssertError(json, AsrValuationErrorCodes.UnknownListingId, id, Check);
                Check(!body.Contains(listingId, StringComparison.Ordinal), id + " never echoes the shape-only id");
                Check(!json!.AsObject().ContainsKey("asr"), id + " shape-only rejection carries no projection");
                continue;
            }

            Check(status == HttpStatusCode.OK, id + " serves a bounded 200 success");
            Check(contentType is not null
                  && contentType.MediaType == "application/json"
                  && string.Equals(contentType.CharSet?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase),
                  id + " serves Content-Type application/json; charset=utf-8 on success");
            AssertNoLeak(body, id, Check);
            Check(json is JsonObject, id + " returns a JSON object");
            var wire = json!.AsObject();
            // Response examples carry the expected wire as the payload root.
            var golden = entry["payload"]!.AsObject();
            AssertGoldenSubset(wire, golden, id, Check);
            Check(wire.Count == golden.Count, id + " emits a closed top-level field set with no extra keys");
            AssertSuccessWire(wire, op, id, contract, Check);
            AssertNoForbiddenKeys(wire, ContractForbidden(contract).Concat(AsrValuationLimits.PrivateFields).ToArray(), id, Check);
        }

        // ---- Transport-only negatives beyond the contract examples. ----
        {
            var duplicate = "listingId=synthetic-wakad-apartment&listingId=synthetic-hinjawadi-plot&lang=en";
            var (status, _, body, json) = await SendAsync(client, HttpMethod.Get, AsrRoute, duplicate, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "duplicate closed key is rejected as a bounded 400");
            AssertError(json, AsrValuationErrorCodes.InvalidQuery, "duplicate closed key", Check);
            Check(!body.Contains("synthetic-", StringComparison.Ordinal), "duplicate key never echoes either listing id");
        }
        {
            var duplicateLang = "listingId=synthetic-wakad-apartment&lang=en&lang=mr";
            var (_, _, _, json) = await SendAsync(client, HttpMethod.Get, StampDutyRoute, duplicateLang, null, cancellationToken);
            Check(json is JsonObject, "duplicate lang returns a JSON envelope");
            AssertError(json, AsrValuationErrorCodes.InvalidQuery, "duplicate lang", Check);
        }
        {
            var padding = new string('a', 5 * 1024);
            var oversized = "listingId=synthetic-wakad-apartment&padding=" + padding;
            var (status, contentType, body, json) = await SendAsync(
                client, HttpMethod.Get, AsrRoute, oversized, null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "oversized raw query is capped to a bounded 400");
            Check(contentType is not null && contentType.MediaType == "application/json"
                  && string.Equals(contentType.CharSet?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase),
                  "oversized query 400 still carries application/json; charset=utf-8");
            AssertError(json, AsrValuationErrorCodes.InvalidQuery, "oversized query", Check);
            Check(!body.Contains("padding", StringComparison.Ordinal) && !body.Contains(padding, StringComparison.Ordinal),
                  "oversized query never echoes padding or its value");
        }
        {
            foreach (var route in new[] { AsrRoute, StampDutyRoute })
            {
                var (status, _, body, json) = await SendAsync(
                    client, HttpMethod.Post, route,
                    "listingId=synthetic-wakad-apartment&lang=en", null, cancellationToken);
                Check(status == HttpStatusCode.BadRequest, route + " POST is rejected with 400");
                AssertError(json, AsrValuationErrorCodes.InvalidQuery, route + " POST", Check);
                Check(!body.Contains("6850", StringComparison.Ordinal), route + " POST returns no data");
            }
        }
        {
            var (status, _, _, json) = await SendAsync(
                client, HttpMethod.Get, AsrRoute,
                "listingId=synthetic-wakad-apartment&lang=en&email=buyer@example.com", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "private email field is rejected as a bounded 400");
            AssertError(json, AsrValuationErrorCodes.PrivateFieldsPresent, "private field", Check);
            Check(!json!.AsObject().ToString().Contains("buyer@example.com", StringComparison.Ordinal),
                  "private field value is never echoed");
        }
        {
            var (status, _, _, json) = await SendAsync(
                client, HttpMethod.Get, StampDutyRoute,
                "listingId=synthetic-wakad-apartment&lang=en&write=true", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "mutation field is rejected as a bounded 400");
            AssertError(json, AsrValuationErrorCodes.MutationFieldsPresent, "mutation field", Check);
        }
        {
            var (status, _, _, json) = await SendAsync(
                client, HttpMethod.Get, AsrRoute,
                "listingId=synthetic-wakad-apartment&lang=en&sourceRightsStatus=APPROVED", null, cancellationToken);
            Check(status == HttpStatusCode.Forbidden, "source-rights assertion is denied with 403");
            AssertError(json, AsrValuationErrorCodes.SourceRightsDenied, "source-rights assertion", Check);
            Check(!json!.AsObject().ContainsKey("asr"), "source-rights denial returns no data");
        }
        {
            var (status, _, _, json) = await SendAsync(
                client, HttpMethod.Get, AsrRoute,
                "listingId=synthetic-wakad-apartment&lang=hi-IN", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "hi-IN is rejected with 400");
            AssertError(json, AsrValuationErrorCodes.InvalidLocale, "hi-IN locale", Check);
        }
        {
            var (status, _, _, json) = await SendAsync(
                client, HttpMethod.Get, StampDutyRoute,
                "listingId=synthetic-wakad-apartment&lang=en&foo=bar", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "unknown field is rejected with 400");
            AssertError(json, AsrValuationErrorCodes.UnknownFieldsPresent, "unknown field", Check);
        }
        {
            var (status, _, _, json) = await SendAsync(
                client, HttpMethod.Get, AsrRoute,
                "listingId=" + new string('a', 256) + "&lang=en", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "oversized listingId is rejected with 400");
            AssertError(json, AsrValuationErrorCodes.InvalidListingId, "oversized listingId", Check);
        }
        {
            var (status, _, _, json) = await SendAsync(
                client, HttpMethod.Get, StampDutyRoute,
                "listingId=synthetic%20wakad!/../etc&lang=en", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "traversal/space listingId is rejected with 400");
            AssertError(json, AsrValuationErrorCodes.InvalidListingId, "hostile listingId", Check);
            Check(!json!.AsObject().ToString().Contains("etc", StringComparison.Ordinal),
                  "hostile listingId value is never echoed");
        }
        {
            // Forged headers must not widen, grant, or reshape a 200.
            using var cleanRequest = new HttpRequestMessage(HttpMethod.Get,
                AsrRoute + "?listingId=synthetic-wakad-apartment&lang=en");
            using var forgedRequest = new HttpRequestMessage(HttpMethod.Get,
                AsrRoute + "?listingId=synthetic-wakad-apartment&lang=en");
            forgedRequest.Headers.TryAddWithoutValidation("x-role", "admin");
            forgedRequest.Headers.TryAddWithoutValidation("x-grant-entitlement", "true");
            forgedRequest.Headers.TryAddWithoutValidation("x-app-slug", "debt-free");
            forgedRequest.Headers.TryAddWithoutValidation("x-client-platform-extra", "mobile_app");
            using var cleanResponse = await client.SendAsync(cleanRequest, cancellationToken);
            using var forgedResponse = await client.SendAsync(forgedRequest, cancellationToken);
            Check(forgedResponse.StatusCode == HttpStatusCode.OK, "forged headers still allow the synthetic preview");
            var cleanBody = await cleanResponse.Content.ReadAsStringAsync(cancellationToken);
            var forgedBody = await forgedResponse.Content.ReadAsStringAsync(cancellationToken);
            Check(JsonNode.DeepEquals(JsonNode.Parse(cleanBody), JsonNode.Parse(forgedBody)),
                  "forged client headers do not alter the ASR envelope");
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
                  "neighbouring MahaRERA route remains wired after ASR registration");
        }
        using (var court = await client.SendAsync(
                   new HttpRequestMessage(HttpMethod.Get,
                       "/property/preview/court/records?listingId=court-pune-civil-142"), cancellationToken))
        {
            var json = JsonNode.Parse(await court.Content.ReadAsStringAsync(cancellationToken))!.AsObject();
            Check(court.StatusCode == HttpStatusCode.OK && json["records"]!.AsArray().Count == 1,
                  "neighbouring Court Record route remains wired after ASR registration");
        }

        // ---- Determinism, operation isolation and locale fidelity on the wire. ----
        var first = await client.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, AsrRoute + "?listingId=synthetic-wakad-apartment&lang=en"),
            cancellationToken);
        var second = await client.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, AsrRoute + "?listingId=synthetic-wakad-apartment&lang=en"),
            cancellationToken);
        var firstBody = await first.Content.ReadAsStringAsync(cancellationToken);
        var secondBody = await second.Content.ReadAsStringAsync(cancellationToken);
        Check(first.StatusCode == HttpStatusCode.OK && firstBody == secondBody,
              "identical validated requests return byte-identical deterministic JSON");

        var asrWire = JsonNode.Parse(firstBody)!.AsObject();
        Check(!asrWire.ContainsKey("stampDutyGuidance"), "ASR route never emits the stamp-duty envelope");
        var stampResponse = await client.SendAsync(
            new HttpRequestMessage(HttpMethod.Get,
                StampDutyRoute + "?listingId=synthetic-wakad-apartment&lang=en"), cancellationToken);
        var stampWire = JsonNode.Parse(await stampResponse.Content.ReadAsStringAsync(cancellationToken))!.AsObject();
        Check(stampWire["stampDutyGuidance"] is JsonObject, "stamp route emits stampDutyGuidance");
        Check(JsonNode.DeepEquals(asrWire["asr"], stampWire["asr"]),
              "stamp-duty ASR basis mirrors the ASR endpoint exactly");

        var marathiResponse = await client.SendAsync(
            new HttpRequestMessage(HttpMethod.Get,
                StampDutyRoute + "?listingId=synthetic-hinjawadi-plot&lang=mr"), cancellationToken);
        var marathiWire = JsonNode.Parse(await marathiResponse.Content.ReadAsStringAsync(cancellationToken))!.AsObject();
        Check(marathiWire["locale"]?.GetValue<string>() == "mr",
              "mr locale is accepted and echoed");
        var marathiLd04 = marathiWire["disclosures"]!["priceIndependence"]!["ld04"]!["marathi"]?.GetValue<string>();
        Check(marathiLd04 == RawString(ld04["marathi"]),
              "Marathi LD-04 round-trips as valid UTF-8 on the wire");

        Console.WriteLine($"{checks} focused MHP-NET-094 endpoint checks passed");
        return checks;
    }

    private static string Op(JsonObject example) =>
        RawString(example["op"]) ?? throw new InvalidOperationException("Missing op");

    private static string[] ContractForbidden(JsonObject contract) =>
        contract["constraints"]!["forbiddenResponseKeys"]!.AsArray()
            .Select(item => item!.GetValue<string>()).ToArray();

    // Success wire: every field comes from the closed domain projection; legal
    // notices are verbatim contract copy, the stamp block mirrors with a null
    // amount and no private/source-rights/forbidden key is emitted at any depth.
    private static void AssertSuccessWire(
        JsonObject wire, string op, string id, JsonObject contract, Action<bool, string> check)
    {
        check(wire["operation"]?.GetValue<string>() == op, id + " echoes the exact operation");
        var listingId = wire["listingId"]?.GetValue<string>();
        check(listingId is not null && AsrValuationLimits.AllowedListingIds.Contains(listingId, StringComparer.Ordinal),
              id + " echoes only a validated allow-listed listing id");
        var locale = wire["locale"]?.GetValue<string>();
        check(locale is not null && AsrValuationLimits.SupportedLocales.Contains(locale, StringComparer.Ordinal),
              id + " uses a canonical locale");
        check(wire["currency"]?.GetValue<string>() == AsrValuationLimits.Currency,
              id + " fixes INR currency");

        check(wire["provenance"] is JsonObject provenance
              && provenance["kind"]?.GetValue<string>() == AsrValuationLimits.SyntheticProvenanceKind
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["sourceRightsStatus"]?.GetValue<string>() == AsrValuationLimits.SourceRightsNotApproved
              && provenance["statement"]?.GetValue<string>() == AsrValuationLimits.SyntheticNotice,
              id + " keeps bounded synthetic provenance and NOT_APPROVED source rights");

        check(wire["units"] is JsonObject units
              && units["currency"]?.GetValue<string>() == AsrValuationLimits.Currency
              && units["asrGuidanceUnits"]!.AsArray()
                    .Select(item => item!.GetValue<string>())
                    .SequenceEqual(new[] { "INR_PER_CARPET_SQFT", "INR_PER_LAND_SQM" })
              && units["areaBasisNote"]?.GetValue<string>() == AsrValuationLimits.AreaBasisNote,
              id + " carries the closed two-unit pair and area basis note");

        check(wire["asr"] is JsonObject asr, id + " carries the closed ASR guidance object");
        check(wire["disclosures"] is JsonObject, id + " carries the legal boundary disclosure object");
        check(wire["pendingHumanGates"] is JsonArray gates
              && gates.Select(item => item!.GetValue<string>()).SequenceEqual(AsrValuationLimits.PendingHumanGates),
              id + " carries the full pending human gate list");

        AssertAsrGuidance(wire["asr"]!.AsObject(), id, check);

        var priceIndependence = wire["disclosures"]!["priceIndependence"]!.AsObject();
        var ld04 = contract["ld04"]!.AsObject();
        check(priceIndependence["ld04"] is JsonObject wireLd04
              && wireLd04["id"]?.GetValue<string>() == "LD-04"
              && wireLd04["jurisdiction"]?.GetValue<string>() == "Maharashtra, India"
              && wireLd04["topic"]?.GetValue<string>() == "price independence"
              && wireLd04["english"]?.GetValue<string>() == RawString(ld04["english"])
              && wireLd04["marathi"]?.GetValue<string>() == RawString(ld04["marathi"]),
              id + " embeds verbatim LD-04 English and Marathi");
        check(priceIndependence["noAskingPriceInferenceNotice"]?.GetValue<string>()
                == AsrValuationLimits.NoAskingPriceInferenceNotice,
              id + " carries the no-asking-price-inference notice");

        var disclosures = wire["disclosures"]!.AsObject();
        check(disclosures["syntheticNotice"]?.GetValue<string>() == AsrValuationLimits.SyntheticNotice
              && disclosures["noTitleApprovalNotice"]?.GetValue<string>() == AsrValuationLimits.NoTitleApprovalNotice
              && disclosures["legalAdviceNotice"]?.GetValue<string>() == AsrValuationLimits.LegalAdviceNotice
              && disclosures["privacyNotice"]?.GetValue<string>() == AsrValuationLimits.PrivacyNotice
              && disclosures["entitlementNotice"]?.GetValue<string>() == AsrValuationLimits.EntitlementNotice,
              id + " carries the verbatim synthetic/title/legal/privacy/entitlement notices");

        if (op == AsrValuationLimits.OperationGetStampDutyGuidance)
        {
            var stampDisclosure = disclosures["stampDuty"] as JsonObject;
            check(stampDisclosure is not null, id + " carries the stamp-duty disclosure block");
            if (stampDisclosure is not null)
            {
                check(stampDisclosure["computationNotice"]?.GetValue<string>() == AsrValuationLimits.ComputationNotice
                      && stampDisclosure["paymentNotice"]?.GetValue<string>() == AsrValuationLimits.PaymentNotice
                      && stampDisclosure["computationAuthority"]?.GetValue<string>()
                          == AsrValuationLimits.ComputationAuthority,
                      id + " carries computation, payment and authority notices");

                var stampGuidance = wire["stampDutyGuidance"] as JsonObject;
                check(stampGuidance is not null, id + " carries the stamp-duty guidance object");
                if (stampGuidance is not null)
                {
                    check(stampGuidance["state"]?.GetValue<string>() == wire["asr"]!["state"]?.GetValue<string>(),
                          id + " stamp guidance state mirrors the ASR state");
                    check(IsJsonNull(stampGuidance, "dutyAmount"), id + " stamp dutyAmount is null, never zero");
                    check(stampGuidance["currency"]?.GetValue<string>() == AsrValuationLimits.Currency
                          && stampGuidance["computationPerformed"]?.GetValue<bool>() == false
                          && stampGuidance["computationAuthority"]?.GetValue<string>()
                              == AsrValuationLimits.ComputationAuthority
                          && stampGuidance["notice"]?.GetValue<string>() == AsrValuationLimits.StampDutyNotice,
                        id + " stamp guidance fixes no computation, null amount and the exact authority/notice");
                    check(!stampGuidance.ContainsKey("paymentFacilitated") && !stampGuidance.ContainsKey("amountEmitted"),
                          id + " stamp guidance carries no payment-facilitation key");
                }
            }
        }
        else
        {
            check(wire["stampDutyGuidance"] is null, id + " ASR projections omit the stamp-duty block");
            check(disclosures["stampDuty"] is null, id + " ASR projections omit the stamp-duty disclosure block");
        }
    }

    private static void AssertAsrGuidance(JsonObject asr, string id, Action<bool, string> check)
    {
        var state = asr["state"]?.GetValue<string>();
        check(state is "AVAILABLE" or "UNAVAILABLE" or "NOT_INDEXED",
              id + " uses a closed ASR availability state");

        if (state == AsrAvailabilityState.AVAILABLE.ToString())
        {
            check(asr["ratePerUnit"] is JsonValue rate && rate.TryGetValue<decimal>(out var amount) && amount > 0m,
                  id + " AVAILABLE carries a finite positive rate (never zero/negative)");
            check(asr["unit"]?.GetValue<string>() is "INR_PER_CARPET_SQFT" or "INR_PER_LAND_SQM",
                  id + " AVAILABLE uses a closed ASR unit");
            check(asr["effectiveDate"]?.GetValue<string>() == AsrValuationLimits.EffectiveDate
                  && asr["fiscalYear"]?.GetValue<string>() == AsrValuationLimits.FiscalYear
                  && !string.IsNullOrWhiteSpace(asr["zoneLabel"]?.GetValue<string>())
                  && !string.IsNullOrWhiteSpace(asr["propertyCategory"]?.GetValue<string>())
                  && !string.IsNullOrWhiteSpace(asr["purpose"]?.GetValue<string>())
                  && asr["reason"] is null,
                id + " AVAILABLE carries full metadata and no reason");
        }
        else
        {
            check(!string.IsNullOrWhiteSpace(asr["reason"]?.GetValue<string>()),
                  id + " UNAVAILABLE/NOT_INDEXED carries a reason");
            check(IsJsonNull(asr, "ratePerUnit") && IsJsonNull(asr, "unit") && IsJsonNull(asr, "effectiveDate"),
                id + " UNAVAILABLE/NOT_INDEXED carries null rate/unit/effectiveDate, never zero");
            check(asr["fiscalYear"] is null && asr["zoneLabel"] is null
                  && asr["propertyCategory"] is null && asr["purpose"] is null,
                id + " UNAVAILABLE/NOT_INDEXED carries no AVAILABLE metadata");
        }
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
        check(error["message"]?.GetValue<string>() == AsrValuationErrorCodes.ClientMessages[expectedCode],
              label + " uses the accepted bounded client-safe message");
        check(error["clientSafe"]?.GetValue<bool>() == true, label + " error is marked client-safe");
        check(error["field"] is null && error["echoedInput"] is null && error["value"] is null,
              label + " error never exposes the rejected field or input");
    }

    // JsonObject indexes JSON null as a null node reference, so key presence
    // and null-ness must be probed through TryGetPropertyValue.
    private static bool IsJsonNull(JsonObject obj, string key)
    {
        if (!obj.TryGetPropertyValue(key, out var node))
            return false;
        return node is null || node.GetValueKind() == JsonValueKind.Null;
    }

    // Recursive subset match: every golden field is present with the exact
    // contract value; the closed field-set check rejects extra keys.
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

    private static void AssertNoForbiddenKeys(JsonNode? node, string[] forbidden, string label,
        Action<bool, string> check)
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "ASR_VALUATION_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET091 contract not found; set PROPERTY_REPO_ROOT");
        return JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(repoRoot, "contracts", "api-preview", "ASR_VALUATION_PREVIEW_CONTRACT.json"), cancellationToken))!.AsObject();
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

    private static string? RawString(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
}
