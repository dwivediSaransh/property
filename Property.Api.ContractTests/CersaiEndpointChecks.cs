using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// MHP-NET-089: focused HTTP contract checks for
// GET /property/preview/encumbrance/cersai and
// GET /property/preview/encumbrance/charges against the SAME numeric loopback
// host as the accepted Property contract suite. Every route, query, code,
// status, fixture, legal notice and golden is read from the accepted NET086
// contract and driven through the real app/service/adapter. No live CERSAI
// portal, identity, provider, persistence, payment, PII log or client cutover
// is involved: no request value is stored, logged or echoed.
public static class CersaiEndpointChecks
{
    private const string SecurityInterestRoute = "/property/preview/encumbrance/cersai";
    private const string ChargesRoute = "/property/preview/encumbrance/charges";
    private const string ContractName = "property-cersai-security-interest-preview";
    private const string ContractStory = "MHP-NET-086";
    private const int MaxQueryBytes = 4 * 1024;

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
              && contract["version"]?.GetValue<int>() == 1
              && contract["languageNeutral"]?.GetValue<bool>() == true,
              "accepted NET086 CERSAI contract loaded for HTTP checks");
        Check(contract["boundary"]?["runtimeEndpointInThisSlice"]?.GetValue<bool>() == false,
              "NET086 contract explicitly defers the runtime endpoint to this slice");
        Check(contract["boundary"]?["provenanceOnly"]?.GetValue<bool>() == true
              && contract["boundary"]?["noLiveCersaiSearchClaim"]?.GetValue<bool>() == true
              && contract["boundary"]?["noTitleCertificationClaim"]?.GetValue<bool>() == true
              && contract["boundary"]?["noCleanEncumbranceClaim"]?.GetValue<bool>() == true
              && contract["boundary"]?["noPriorityOrEnforceabilityClaim"]?.GetValue<bool>() == true,
              "NET086 boundary stays provenance-only with no live-search/title/clean/priority claim");

        var operations = contract["operations"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var securityOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_CERSAI_SECURITY_INTEREST");
        var chargesOperation = operations.Single(item => item["id"]?.GetValue<string>() == "GET_ENCUMBRANCE_CHARGES");
        Check(operations.Length == 2
              && securityOperation["method"]?.GetValue<string>() == "GET"
              && securityOperation["path"]?.GetValue<string>() == SecurityInterestRoute
              && chargesOperation["method"]?.GetValue<string>() == "GET"
              && chargesOperation["path"]?.GetValue<string>() == ChargesRoute,
              "accepted contract names both exact CERSAI GET routes");

        var constraints = contract["constraints"]!.AsObject();
        var contractCodes = constraints["errorCodes"]!.AsArray().Select(code => code!.GetValue<string>()).ToArray();
        Check(contractCodes.Length == CersaiErrorCodes.All.Length
              && contractCodes.All(code => CersaiErrorCodes.All.Contains(code, StringComparer.Ordinal))
              && CersaiErrorCodes.All.All(contractCodes.Contains),
              "accepted closed error-code set equals the .NET boundary vocabulary");
        var errorEnvelope = constraints["errorEnvelope"]!.AsObject();
        Check(errorEnvelope["required"]!.AsArray().Select(value => value!.GetValue<string>())
                      .SequenceEqual(new[] { "error" })
              && errorEnvelope["error"]!.AsObject()["required"]!.AsArray()
                      .Select(value => value!.GetValue<string>())
                      .SequenceEqual(new[] { "code", "message", "clientSafe" }),
              "accepted error envelope requires only error.code/message/clientSafe");
        var forbidden = errorEnvelope["forbidden"]!.AsArray().Select(field => field!.GetValue<string>()).ToArray();
        Check(forbidden.SequenceEqual(CersaiLimits.ForbiddenResponseFields),
              "accepted forbidden response fields equal the .NET closed set");
        var statusCodes = constraints["statusCodes"]!.AsObject();
        Check(statusCodes.ContainsKey("200") && statusCodes.ContainsKey("400")
              && statusCodes.ContainsKey("403") && statusCodes.ContainsKey("404"),
              "accepted status map covers 200/400/403/404");

        var gates = constraints["pendingHumanGates"]!.AsArray().Select(gate => gate!.GetValue<string>()).ToArray();
        Check(gates.SequenceEqual(CersaiLimits.PendingHumanGates),
              "accepted pending human gates equal the closed .NET set");

        var assetContract = contract["assetId"]!.AsObject();
        Check(assetContract["pattern"]!.GetValue<string>() == CersaiLimits.AssetIdPattern
              && assetContract["length"]!.GetValue<int>() == CersaiLimits.AssetIdLength
              && assetContract["allowedFixtureIds"]!.AsArray().Select(id => id!.GetValue<string>())
                      .SequenceEqual(CersaiLimits.AllowedFixtureIds),
              "accepted asset-id shape and allow-list equal the .NET boundary");
        var surveyContract = contract["surveyNumber"]!.AsObject();
        Check(surveyContract["pattern"]!.GetValue<string>() == CersaiLimits.SurveyPattern
              && surveyContract["maxLength"]!.GetValue<int>() == CersaiLimits.SurveyMaxLength
              && surveyContract["allowedFixtureValues"]!.AsArray().Select(value => value!.GetValue<string>())
                      .SequenceEqual(CersaiLimits.AllowedSurveyValues),
              "accepted survey-number shape and allow-list equal the .NET boundary");
        var locales = contract["locales"]!.AsObject();
        Check(locales["allowedAfterNormalization"]!.AsArray().Select(value => value!.GetValue<string>())
                      .SequenceEqual(CersaiLimits.SupportedLocales)
              && locales["default"]!.GetValue<string>() == CersaiLimits.LocaleEnglish,
              "accepted locale allow-list and default equal the .NET boundary");

        var satisfactionCodes = contract["satisfactionStatusCatalog"]!.AsArray()
            .Select(item => item!["code"]!.GetValue<string>()).ToArray();
        Check(satisfactionCodes.SequenceEqual(CersaiLimits.SatisfactionStatuses),
              "accepted satisfaction catalog equals the closed .NET set");
        var chargeTypeCodes = contract["chargeTypeCatalog"]!.AsArray()
            .Select(item => item!["code"]!.GetValue<string>()).ToArray();
        Check(chargeTypeCodes.SequenceEqual(CersaiLimits.ChargeTypes),
              "accepted charge-type catalog equals the closed .NET set");
        var lenderCodes = contract["anonymizedLenderCatalog"]!.AsObject()["closedCodes"]!.AsArray()
            .Select(code => code!.GetValue<string>()).ToArray();
        Check(lenderCodes.SequenceEqual(CersaiLimits.LenderCodes),
              "accepted anonymized lender codes equal the closed .NET set");
        var indicators = contract["nonColorIndicators"]!.AsArray()
            .Select(item => item!.AsObject()).ToArray();
        Check(indicators.Length == 4
              && indicators.All(indicator => indicator["colorAlone"]!.GetValue<bool>() == false)
              && indicators.Select(indicator => indicator["symbol"]!.GetValue<string>())
                      .SequenceEqual(new[] { CersaiLimits.SymbolActive, CersaiLimits.SymbolSatisfied,
                                             CersaiLimits.SymbolPartial, CersaiLimits.SymbolNotIndexed }),
              "accepted non-color indicators are the closed four-symbol set with colorAlone=false");

        // ---- Accepted fixture parity: the .NET synthetic catalogue mirrors the
        // contract asset and charge fixtures field for field. ----
        var contractAssets = contract["cersaiSecurityInterestFixtures"]!.AsArray()
            .Select(item => item!.AsObject()).ToArray();
        Check(contractAssets.Length == CersaiFixtureCatalog.Assets.Count,
              "accepted security-interest fixture count equals the synthetic catalog");
        foreach (var fixture in contractAssets)
        {
            var assetId = fixture["assetId"]!.GetValue<string>();
            var asset = CersaiFixtureCatalog.Assets.Single(item => item.AssetId == assetId);
            Check(CersaiWire.Code(asset.AssetCategory) == fixture["assetCategory"]!.GetValue<string>()
                  && asset.SurveyNumber == fixture["surveyNumber"]!.GetValue<string>()
                  && CersaiWire.Code(asset.CoverageState) == fixture["coverageState"]!.GetValue<string>()
                  && asset.SourceRightsStatus == fixture["sourceRightsStatus"]!.GetValue<string>(),
                  assetId + " asset fixture matches the accepted contract");
            var expectedInterests = fixture["securityInterests"]!.AsArray();
            Check(asset.SecurityInterests.Count == expectedInterests.Count,
                  assetId + " security-interest count matches the contract");
            for (var index = 0; index < expectedInterests.Count; index++)
            {
                var item = asset.SecurityInterests[index];
                var entry = expectedInterests[index]!.AsObject();
                Check(item.ChargeId == entry["chargeId"]!.GetValue<string>()
                      && CersaiWire.Code(item.ChargeType) == entry["chargeType"]!.GetValue<string>()
                      && item.LenderCode == entry["lenderCode"]!.GetValue<string>()
                      && item.RegistrationDate == entry["registrationDate"]!.GetValue<string>()
                      && item.RegistrationNumber == entry["registrationNumber"]!.GetValue<string>()
                      && CersaiWire.Code(item.SatisfactionStatus) == entry["satisfactionStatus"]!.GetValue<string>()
                      && item.SatisfactionDate == entry["satisfactionDate"]?.GetValue<string>()
                      && item.ChargeAmountINR == entry["chargeAmountINR"]!.GetValue<string>()
                      && item.SourceRightsStatus == entry["sourceRightsStatus"]!.GetValue<string>(),
                      assetId + $" security-interest[{index}] matches the contract field for field");
            }
        }
        var contractCharges = contract["chargeFixtures"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        Check(contractCharges.Length == CersaiFixtureCatalog.Charges.Count,
              "accepted charge fixture count equals the synthetic catalog");
        foreach (var fixture in contractCharges)
        {
            var assetId = fixture["assetId"]!.GetValue<string>();
            var charge = CersaiFixtureCatalog.Charges.Single(candidate =>
                candidate.AssetId == assetId
                && candidate.SurveyNumber == fixture["surveyNumber"]!.GetValue<string>()
                && candidate.ChargeId == fixture["chargeId"]?.GetValue<string>());
            Check(charge.SurveyNumber == fixture["surveyNumber"]!.GetValue<string>()
                  && charge.ChargeId == fixture["chargeId"]?.GetValue<string>()
                  && (charge.ChargeType is null ? fixture["chargeType"] is null
                      : CersaiWire.Code(charge.ChargeType!.Value) == fixture["chargeType"]!.GetValue<string>())
                  && (charge.LenderCode is null ? fixture["lenderCode"] is null
                      : charge.LenderCode == fixture["lenderCode"]!.GetValue<string>())
                  && (charge.RegistrationDate is null ? fixture["registrationDate"] is null
                      : charge.RegistrationDate == fixture["registrationDate"]!.GetValue<string>())
                  && CersaiWire.Code(charge.SatisfactionStatus) == fixture["satisfactionStatus"]!.GetValue<string>()
                  && charge.SatisfactionDate == fixture["satisfactionDate"]?.GetValue<string>()
                  && charge.NonColorIndicator == fixture["nonColorIndicator"]!.GetValue<string>()
                  && charge.SourceRightsStatus == fixture["sourceRightsStatus"]!.GetValue<string>(),
                  assetId + "/" + (fixture["chargeId"]?.GetValue<string>() ?? "null")
                      + " charge fixture matches the accepted contract field for field");
        }

        // ---- Actual host DI wiring: app-owned service + immutable reader. ----
        using (var scope = services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<CersaiPreviewService>();
            Check(service is not null, "host DI resolves the scoped CERSAI preview service");
            var reader = scope.ServiceProvider.GetRequiredService<ICersaiPreviewRead>();
            Check(reader is SyntheticCersaiPreviewRead,
                  "host DI resolves the app-owned immutable synthetic CERSAI reader");
            Check(ReferenceEquals(service, scope.ServiceProvider.GetRequiredService<CersaiPreviewService>()),
                  "CERSAI service resolves consistently within a scope");
            Check(ReferenceEquals(reader, scope.ServiceProvider.GetRequiredService<ICersaiPreviewRead>()),
                  "immutable CERSAI reader resolves consistently within a scope");
        }
        using (var other = services.CreateScope())
        {
            Check(!ReferenceEquals(other.ServiceProvider.GetRequiredService<CersaiPreviewService>(),
                    services.CreateScope().ServiceProvider.GetRequiredService<CersaiPreviewService>()),
                  "CERSAI service is scoped, not shared mutable state");
            Check(ReferenceEquals(services.CreateScope().ServiceProvider.GetRequiredService<ICersaiPreviewRead>(),
                    other.ServiceProvider.GetRequiredService<ICersaiPreviewRead>()),
                  "immutable CERSAI fixture reader is shared across scopes");
        }

        var examples = contract["exactExamples"]!.AsArray().Select(item => item!.AsObject()).ToArray();
        var requestExamples = examples.Where(item => item["direction"]?.GetValue<string>() == "request").ToArray();
        var responseExamples = examples.Where(item => item["direction"]?.GetValue<string>() == "response").ToArray();
        int acceptedRequests = 0, rejectedRequests = 0, acceptedResponses = 0;

        // ---- Every NET086 request example over real loopback HTTP. ----
        foreach (var entry in requestExamples)
        {
            var id = entry["id"]!.GetValue<string>();
            var route = RouteFor(entry["op"]!.GetValue<string>());
            var queryObject = entry["payload"]!["query"]!.AsObject();
            var queryString = BuildQuery(queryObject);
            var headers = entry["payload"]!["headers"] as JsonObject;
            var expect = entry["expect"]!.AsObject();
            var (status, contentType, body, json) = await GetAsync(
                client, route, queryString, headers, cancellationToken);

            var expectedStatus = expect.ContainsKey("status")
                ? (HttpStatusCode)expect["status"]!.GetValue<int>()
                : HttpStatusCode.OK;
            Check(status == expectedStatus, id + " returns the bounded HTTP status for its outcome");
            Check(contentType is not null && contentType.MediaType == "application/json"
                  && string.Equals(contentType.CharSet?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase),
                  id + " serves Content-Type application/json; charset=utf-8");
            AssertNoLeak(body, id, Check);
            Check(json is JsonObject, id + " returns a JSON object");
            if (expect["valid"]!.GetValue<bool>())
            {
                acceptedRequests++;
                Check(json is JsonObject payload && payload.ContainsKey("assetId"),
                      id + " accepted response carries a projected asset envelope");
            }
            else
            {
                rejectedRequests++;
                AssertError(json, expect["errorCode"]!.GetValue<string>(), id, Check);
                if (expect["noEcho"]!.GetValue<bool>())
                    foreach (var value in queryObject.Select(pair => Scalar(pair.Value)))
                        if (value.Length >= 6)
                            Check(!body.Contains(value, StringComparison.Ordinal),
                                  id + " never echoes a rejected query value");
            }
        }
        Check(acceptedRequests == 5 && rejectedRequests == 10 && requestExamples.Length == 15,
              "all fifteen NET086 request examples exercised over real HTTP (5 accepted, 10 rejected)");

        // ---- Every NET086 response golden matched on the wire. ----
        foreach (var entry in responseExamples)
        {
            var id = entry["id"]!.GetValue<string>();
            var route = RouteFor(entry["op"]!.GetValue<string>());
            // Response examples carry the expected body, not a request query;
            // the identical request is reconstructed from its assetId,
            // optional surveyNumber and locale.
            var queryString = BuildQueryFromPayload(entry["payload"]!.AsObject());
            var (status, contentType, body, json) = await GetAsync(
                client, route, queryString, entry["payload"]!["headers"] as JsonObject, cancellationToken);
            Check(status == HttpStatusCode.OK, id + " serves a bounded 200 success");
            Check(contentType is not null && contentType.MediaType == "application/json"
                  && string.Equals(contentType.CharSet?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase),
                  id + " serves Content-Type application/json; charset=utf-8 on success");
            AssertNoLeak(body, id, Check);
            Check(json is JsonObject, id + " returns a JSON object");
            acceptedResponses++;
            var golden = entry["payload"]!.AsObject();
            var wire = json!.AsObject();
            AssertGoldenSubset(wire, golden, id, Check);
            AssertClosedTopLevel(wire, golden, entry["op"]!.GetValue<string>(), id, Check);
            AssertSuccessWire(wire, entry["op"]!.GetValue<string>(), id,
                contract["legalBoundaryDisclosures"]!.AsObject(), gates, Check);
        }
        Check(acceptedResponses == 3 && responseExamples.Length == 3,
              "all three NET086 response goldens matched on the wire");

        // ---- Transport-only negative cases beyond the contract examples. ----
        {
            var (status, _, _, json) = await GetAsync(client, SecurityInterestRoute,
                "assetId=CER-0000000001&assetId=CER-0000000002&lang=en", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "duplicate assetId is rejected as a bounded 400");
            AssertError(json, CersaiErrorCodes.InvalidQuery, "duplicate assetId", Check);
        }
        {
            var (status, _, _, json) = await GetAsync(client, ChargesRoute,
                "assetId=CER-0000000001&surveyNumber=231/A/512&surveyNumber=88/412&lang=en", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "duplicate surveyNumber is rejected as a bounded 400");
            AssertError(json, CersaiErrorCodes.InvalidQuery, "duplicate surveyNumber", Check);
        }
        {
            var (status, contentType, body, json) = await GetAsync(client, SecurityInterestRoute,
                "assetId=CER-0000000001&lang=en&padding=" + new string('a', 5 * 1024), null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "oversized query is capped to a bounded 400");
            Check(contentType is not null && contentType.MediaType == "application/json",
                  "oversized query 400 still carries application/json");
            AssertError(json, CersaiErrorCodes.InvalidPayloadSize, "oversized query", Check);
            Check(!body.Contains("padding", StringComparison.Ordinal), "oversized query never echoes padding");
        }
        {
            var (status, _, _, json) = await GetAsync(client, ChargesRoute,
                "assetId=CER-0000000001&surveyNumber=999/999&lang=en", null, cancellationToken);
            Check(status == HttpStatusCode.NotFound, "well-formed but unrecognised survey is a bounded 404");
            AssertError(json, CersaiErrorCodes.UnknownSurveyNumber, "unknown survey", Check);
        }
        {
            // A survey that belongs to another asset is never borrowed.
            var (status, _, _, json) = await GetAsync(client, ChargesRoute,
                "assetId=CER-0000000002&surveyNumber=231/A/512&lang=en", null, cancellationToken);
            Check(status == HttpStatusCode.NotFound, "survey scoped to another asset is a bounded 404");
            AssertError(json, CersaiErrorCodes.UnknownSurveyNumber, "cross-asset survey", Check);
        }
        {
            var (status, _, _, json) = await GetAsync(client, SecurityInterestRoute,
                "assetId=CER-0000000001&accountNumber=XXXX&lang=en", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "private field is rejected as a bounded 400");
            AssertError(json, CersaiErrorCodes.PrivateFieldsPresent, "private field", Check);
        }
        {
            var (status, _, body, json) = await GetAsync(client, SecurityInterestRoute,
                "assetId=CER-0000000001&liveCersaiFeed=true&lang=en", null, cancellationToken);
            Check(status == HttpStatusCode.Forbidden, "asserted live feed is a bounded 403");
            AssertError(json, CersaiErrorCodes.SourceRightsDenied, "source-rights assertion", Check);
            Check(body.IndexOf("CHG-", StringComparison.Ordinal) < 0, "source-rights 403 carries no data");
        }
        {
            var (status, _, _, json) = await GetAsync(client, SecurityInterestRoute,
                "assetId=12345&lang=en", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "all-digit non-string asset id is a bounded 400");
            AssertError(json, CersaiErrorCodes.InvalidAssetId, "non-string asset id", Check);
        }
        {
            var (status, _, _, json) = await GetAsync(client, SecurityInterestRoute,
                "assetId=CER-0000000001&grantEntitlement=true&lang=en", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "entitlement assertion is rejected as a bounded 400");
            AssertError(json, CersaiErrorCodes.MutationFieldsPresent, "mutation field", Check);
        }
        {
            var (status, _, _, json) = await GetAsync(client, SecurityInterestRoute,
                "assetId=CER-0000000001&lang=EN", null, cancellationToken);
            Check(status == HttpStatusCode.BadRequest, "uppercase locale is rejected as a bounded 400");
            AssertError(json, CersaiErrorCodes.InvalidLocale, "uppercase locale", Check);
        }

        // ---- Exact bounded fidelity behind the goldens, verified on the wire. ----
        {
            var (_, _, _, json) = await GetAsync(client, SecurityInterestRoute,
                "assetId=CER-0000000001&lang=en", null, cancellationToken);
            var wire = json!.AsObject();
            var interests = wire["securityInterests"]!.AsArray();
            Check(interests.Count == 1
                  && interests[0]!["chargeId"]!.GetValue<string>() == "CHG-0001-A"
                  && interests[0]!["chargeType"]!.GetValue<string>() == CersaiLimits.ChargeSimpleMortgage
                  && interests[0]!["lenderCode"]!.GetValue<string>() == CersaiLimits.LenderScA
                  && interests[0]!["satisfactionStatus"]!.GetValue<string>() == CersaiLimits.SatisfactionActive
                  && interests[0]!["satisfactionDate"] is null
                  && interests[0]!["chargeAmountINR"]!.GetValue<string>() == "4500000"
                  && wire["coverage"]!.AsObject()["state"]!.GetValue<string>() == CersaiLimits.CoverageRecorded
                  && wire["coverage"]!.AsObject()["countLabel"]!.GetValue<string>()
                      == CersaiLimits.RecordedSecurityInterestCountLabel
                  && wire["coverage"]!.AsObject()["notice"]!.GetValue<string>()
                      == CersaiLimits.RecordedSecurityInterestNotice,
                  "active fixture projects the exact single SIMPLE_MORTGAGE with a preserved null satisfaction date");
        }
        {
            var (_, _, _, json) = await GetAsync(client, ChargesRoute,
                "assetId=CER-0000000002&surveyNumber=88/412&lang=en", null, cancellationToken);
            var wire = json!.AsObject();
            var charges = wire["charges"]!.AsArray();
            Check(charges.Count == 2
                  && charges[0]!["chargeId"]!.GetValue<string>() == "CHG-0002-A"
                  && charges[0]!["satisfactionStatus"]!.GetValue<string>() == CersaiLimits.SatisfactionSatisfied
                  && charges[0]!["satisfactionDate"]!.GetValue<string>() == "2024-06-12"
                  && charges[0]!["nonColorIndicator"]!.GetValue<string>() == CersaiLimits.SymbolSatisfied
                  && charges[1]!["chargeId"]!.GetValue<string>() == "CHG-0002-B"
                  && charges[1]!["satisfactionStatus"]!.GetValue<string>() == CersaiLimits.SatisfactionPartiallySatisfied
                  && charges[1]!["satisfactionDate"] is null
                  && charges[1]!["nonColorIndicator"]!.GetValue<string>() == CersaiLimits.SymbolPartial
                  && wire["coverage"]!.AsObject()["countLabel"]!.GetValue<string>()
                      == CersaiLimits.RecordedChargeCountLabel,
                  "satisfied and partial charges keep distinct dates and non-color symbols");
        }
        {
            var (_, _, _, json) = await GetAsync(client, ChargesRoute,
                "assetId=CER-0000000003&lang=en", null, cancellationToken);
            var wire = json!.AsObject();
            Check(wire["charges"]!.AsArray().Count == 0
                  && wire["coverage"]!.AsObject()["state"]!.GetValue<string>() == CersaiLimits.CoverageNotIndexed
                  && wire["coverage"]!.AsObject()["countLabel"]!.GetValue<string>()
                      == CersaiLimits.NotIndexedCountLabel,
                  "unindexed charge register stays empty with NOT_INDEXED coverage and no placeholder charge");
        }
        {
            var (_, _, _, en) = await GetAsync(client, SecurityInterestRoute,
                "assetId=CER-0000000001&lang=en-IN", null, cancellationToken);
            var (_, _, _, baseEn) = await GetAsync(client, SecurityInterestRoute,
                "assetId=CER-0000000001&lang=en", null, cancellationToken);
            Check(JsonNode.DeepEquals(en, baseEn),
                  "en-IN normalizes to en and preserves the canonical wire projection");
        }
        {
            var (_, _, _, mr) = await GetAsync(client, SecurityInterestRoute,
                "assetId=CER-0000000001&lang=mr-IN", null, cancellationToken);
            var mrWire = mr!.AsObject();
            var (_, _, _, en) = await GetAsync(client, SecurityInterestRoute,
                "assetId=CER-0000000001&lang=en", null, cancellationToken);
            Check(mrWire["locale"]!.GetValue<string>() == CersaiLimits.LocaleMarathi
                  && JsonNode.DeepEquals(mrWire["securityInterests"], en!["securityInterests"])
                  && JsonNode.DeepEquals(mrWire["disclosures"], en!["disclosures"]),
                  "mr-IN normalizes to mr without altering the canonical English legal copy");
        }
        {
            var (_, _, _, noSurvey) = await GetAsync(client, ChargesRoute,
                "assetId=CER-0000000002", null, cancellationToken);
            Check(noSurvey!.AsObject()["surveyNumber"] is null
                  && noSurvey["charges"]!.AsArray().Count == 2,
                  "omitted optional surveyNumber is null and still returns both asset charges");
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
            var (_, _, _, json) = await GetAsync(client, ChargesRoute,
                "assetId=CER-0000000002&surveyNumber=88/412&lang=en", forged, cancellationToken);
            var wire = json!.AsObject();
            Check(wire.Count == 8
                  && wire["charges"]!.AsArray().Count == 2,
                  "forged client headers do not widen or reshape the bounded charges envelope");
        }
        {
            using var foundation = await client.GetAsync("/property/foundation", cancellationToken);
            Check(foundation.StatusCode == HttpStatusCode.OK, "/property/foundation still serves its contract");
            var (_, _, _, tax) = await GetAsync(client, "/property/preview/tax/assessment",
                "ptin=PTIN00000001&authority=PMC&assessmentYear=2025-26&lang=en", null, cancellationToken);
            Check(tax is JsonObject && tax.AsObject().ContainsKey("ptin"),
                  "neighbouring municipal tax route remains wired after CERSAI registration");
            var (_, _, _, court) = await GetAsync(client, "/property/preview/court/records",
                "listingId=court-pune-civil-142&lang=en", null, cancellationToken);
            Check(court is JsonObject && court.AsObject().ContainsKey("records"),
                  "neighbouring Court Record route remains wired after CERSAI registration");
        }

        return checks;
    }

    private static string RouteFor(string op) => op switch
    {
        "GET_CERSAI_SECURITY_INTEREST" => SecurityInterestRoute,
        "GET_ENCUMBRANCE_CHARGES" => ChargesRoute,
        _ => throw new InvalidOperationException("Unknown NET086 operation: " + op),
    };

    // Success wire: every field comes from the closed domain projection; the
    // legal notices are verbatim contract copy, the indicator is non-color and
    // no private/source-rights/forbidden key is ever emitted at any depth.
    private static void AssertSuccessWire(JsonObject actual, string op, string label,
        JsonObject legal, string[] gates, Action<bool, string> check)
    {
        var assetId = actual["assetId"]?.GetValue<string>();
        check(assetId is not null
              && Regex.IsMatch(assetId, CersaiLimits.AssetIdPattern)
              && CersaiLimits.AllowedFixtureIds.Contains(assetId, StringComparer.Ordinal),
              label + " echoes only a validated allow-listed asset id");
        check(actual["locale"]?.GetValue<string>() is CersaiLimits.LocaleEnglish or CersaiLimits.LocaleMarathi,
              label + " echoes a supported locale");
        var provenance = actual["provenance"]?.AsObject();
        check(provenance is not null && provenance.Count == 3
              && provenance["kind"]?.GetValue<string>() == CersaiLimits.SyntheticProvenanceKind
              && provenance["notLive"]?.GetValue<bool>() == true
              && provenance["sourceRightsStatus"]?.GetValue<string>() == CersaiLimits.SourceRightsNotApproved,
              label + " keeps synthetic, non-live, NOT_APPROVED provenance without the internal statement");
        var coverage = actual["coverage"]?.AsObject();
        check(coverage is not null && coverage.Count == 3
              && CersaiLimits.CoverageStates.Contains(coverage["state"]?.GetValue<string>(), StringComparer.Ordinal)
              && !string.IsNullOrWhiteSpace(coverage["countLabel"]?.GetValue<string>())
              && !string.IsNullOrWhiteSpace(coverage["notice"]?.GetValue<string>()),
              label + " coverage is a closed state with non-empty client-safe label and notice");
        var items = op == "GET_ENCUMBRANCE_CHARGES" ? actual["charges"] : actual["securityInterests"];
        check(items is JsonArray, label + " carries the operation's item array");
        if (items is JsonArray array)
        {
            if (op == "GET_ENCUMBRANCE_CHARGES")
            {
                foreach (var item in array)
                {
                    var entry = item!.AsObject();
                    check(entry.Count == 10, label + " charge entry carries exactly the closed ten fields");
                    check(entry["chargeType"] is null
                          || CersaiLimits.ChargeTypes.Contains(entry["chargeType"]!.GetValue<string>(), StringComparer.Ordinal),
                          label + " charge type is a closed catalog code or absent");
                    check(CersaiLimits.SatisfactionStatuses.Contains(entry["satisfactionStatus"]?.GetValue<string>() ?? "",
                          StringComparer.Ordinal),
                          label + " satisfaction status is a closed catalog code");
                    check(entry["assetId"]?.GetValue<string>() == assetId,
                          label + " charge asset id matches the envelope");
                    check(entry["surveyNumber"] is null
                          || CersaiLimits.AllowedSurveyValues.Contains(entry["surveyNumber"]!.GetValue<string>(), StringComparer.Ordinal),
                          label + " charge survey number is a validated allow-list value or null");
                    check(entry["sourceRightsStatus"]?.GetValue<string>() == CersaiLimits.SourceRightsNotApproved,
                          label + " charge keeps NOT_APPROVED source rights");
                    var status = entry["satisfactionStatus"]?.GetValue<string>();
                    check(status is not null
                          && entry["nonColorIndicator"]?.GetValue<string>()
                              == SatisfactionStatusCatalog.All.First(definition => definition.Code == status).Symbol,
                          label + " charge non-color indicator equals the closed catalog symbol");
                }
            }
            else
            {
                foreach (var item in array)
                {
                    var entry = item!.AsObject();
                    check(entry.Count == 9, label + " security-interest entry carries exactly the closed nine fields");
                    check(CersaiLimits.ChargeTypes.Contains(entry["chargeType"]?.GetValue<string>() ?? "",
                          StringComparer.Ordinal),
                          label + " charge type is a closed catalog code");
                    check(CersaiLimits.SatisfactionStatuses.Contains(entry["satisfactionStatus"]?.GetValue<string>() ?? "",
                          StringComparer.Ordinal),
                          label + " satisfaction status is a closed catalog code");
                    check(entry["sourceRightsStatus"]?.GetValue<string>() == CersaiLimits.SourceRightsNotApproved,
                          label + " interest keeps NOT_APPROVED source rights");
                }
            }
        }
        check(actual["pendingHumanGates"] is JsonArray gateArray
              && gateArray.Select(item => item!.GetValue<string>()).SequenceEqual(gates),
              label + " carries exactly the accepted pending human gate list");
        AssertNoForbiddenKeys(actual, CersaiLimits.ForbiddenResponseFields, label, check);
        check(actual["disclosures"] is JsonObject disclosures
              && disclosures.AsObject().Count == legal.Count
              && legal.All(pair => disclosures.TryGetPropertyValue(pair.Key, out var emitted)
                                  && emitted?.GetValue<string>() == pair.Value?.GetValue<string>()),
              label + " carries the full closed legal-boundary disclosure set verbatim");
    }

    // Golden subset: every golden field is present with the exact contract
    // value; the closed top-level and disclosure key-set checks reject extras.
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

    private static void AssertClosedTopLevel(JsonObject wire, JsonObject golden, string op,
        string label, Action<bool, string> check)
    {
        var expectedKeys = golden.Select(pair => pair.Key).ToArray();
        check(wire.Count == expectedKeys.Length
              && expectedKeys.All(key => wire.TryGetPropertyValue(key, out _)),
              label + " emits the closed top-level field set with no extra keys");
        if (op == "GET_ENCUMBRANCE_CHARGES")
        {
            check(wire.TryGetPropertyValue("charges", out _) && wire["charges"] is JsonArray,
                  label + " charges envelope carries charges");
            check(!wire.TryGetPropertyValue("securityInterests", out _),
                  label + " charges envelope carries no securityInterests");
        }
        else
        {
            check(wire.TryGetPropertyValue("securityInterests", out _) && wire["securityInterests"] is JsonArray,
                  label + " security-interest envelope carries securityInterests");
            check(!wire.TryGetPropertyValue("charges", out _),
                  label + " security-interest envelope carries no charges");
        }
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
        check(error["message"]?.GetValue<string>() == CersaiErrorCodes.ClientMessages[expectedCode],
              label + " uses the accepted bounded client-safe message");
        check(error["clientSafe"]?.GetValue<bool>() == true,
              label + " error is marked client-safe");
        check(error["field"] is null && error["echoedInput"] is null && error["value"] is null,
              label + " error never exposes the rejected field or input");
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
            while (dir is not null
                   && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "CERSAI_SECURITY_INTEREST_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET086 contract not found; set PROPERTY_REPO_ROOT");
        return JsonNode.Parse(await File.ReadAllTextAsync(
            Path.Combine(repoRoot, "contracts", "api-preview", "CERSAI_SECURITY_INTEREST_PREVIEW_CONTRACT.json"), cancellationToken))!.AsObject();
    }

    private static string BuildQueryFromPayload(JsonObject payload)
    {
        var parts = new List<string>
        {
            "assetId=" + Uri.EscapeDataString(payload["assetId"]!.GetValue<string>()),
        };
        if (payload.TryGetPropertyValue("surveyNumber", out var survey)
            && survey?.GetValue<string>() is { Length: > 0 } surveyValue)
            parts.Add("surveyNumber=" + Uri.EscapeDataString(surveyValue));
        if (payload.TryGetPropertyValue("locale", out var locale)
            && locale?.GetValue<string>() is { Length: > 0 } localeValue)
            parts.Add("lang=" + Uri.EscapeDataString(localeValue));
        return string.Join("&", parts);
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

    private static async Task<(HttpStatusCode Status, MediaTypeHeaderValue? ContentType, string Body, JsonNode? Json)>
        GetAsync(HttpClient client, string route, string query, JsonObject? headers,
            CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get, route + (query.Length == 0 ? "" : "?" + query));
        if (headers is not null)
        {
            foreach (var (key, value) in headers)
                request.Headers.TryAddWithoutValidation(key, value?.GetValue<string>());
        }
        using var response = await client.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        JsonNode? json = null;
        try
        {
            json = JsonNode.Parse(body);
        }
        catch (JsonException)
        {
            json = null;
        }
        return (response.StatusCode, response.Content.Headers.ContentType, body, json);
    }
}
