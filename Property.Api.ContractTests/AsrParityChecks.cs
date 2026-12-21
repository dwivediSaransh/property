using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Net;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Domain;

// MHP-NET-095: cross-layer parity proof for the accepted NET091 ASR Ready
// Reckoner contract. The suite compares the closed backend enums and null
// invariants, the accepted contract examples, the live NET094 loopback wire,
// the web verification-trust LD-04 literals and the mobile ASR guidance schema
// and synthetic fixtures. It fails closed on any unit-enum, null non-coercion,
// fixture or LD-04 divergence across backend, web and mobile. Synthetic/local
// preview only: no live IGR e-ASR, provider, persistence, payment, client
// cutover, deployment or device is exercised.
public static class AsrParityChecks
{
    private const string ContractRelativePath = "contracts/api-preview/ASR_VALUATION_PREVIEW_CONTRACT.json";
    private const string WebTrustRelativePath = ".property-parity/apps/property/src/app/verification-trust.ts";
    private const string WebBuyerIntentRelativePath = ".property-parity/apps/property/src/app/buyer-intent.ts";
    private const string MobileAdapterRelativePath = ".property-parity/apps/property-mobile/src/mobile-view.adapter.ts";
    private const string FoundationRelativePath = ".property-parity/packages/property-foundation/src/index.ts";

    private const string AsrRoute = "/property/preview/valuation/asr";
    private const string StampRoute = "/property/preview/valuation/stamp-duty";

    // Regex constants removed in favor of the manual TS scanners below (no escape ambiguity).

    public static async Task<int> RunAsync(HttpClient client, CancellationToken cancellationToken = default)
    {
        var checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException("MHP-NET-095 parity failed: " + label);
            checks++;
            Console.WriteLine("PASS " + label);
        }

        var repoRoot = ResolveRepoRoot();
        JsonObject contract = JsonNode.Parse(
            await File.ReadAllTextAsync(Path.Combine(repoRoot, ContractRelativePath), cancellationToken))!.AsObject();
        var webTrust = await File.ReadAllTextAsync(Path.Combine(repoRoot, WebTrustRelativePath), cancellationToken);
        var webBuyerIntent = await File.ReadAllTextAsync(Path.Combine(repoRoot, WebBuyerIntentRelativePath), cancellationToken);
        var mobileAdapter = await File.ReadAllTextAsync(Path.Combine(repoRoot, MobileAdapterRelativePath), cancellationToken);
        var foundation = await File.ReadAllTextAsync(Path.Combine(repoRoot, FoundationRelativePath), cancellationToken);

        AssertContractShape(contract, Check);

        var mobileUnits = ParseMobileUnitEnum(mobileAdapter, Check);
        var mobileSchema = ExtractMobileSchema(mobileAdapter, Check);
        AssertMobileSchema(mobileSchema, mobileAdapter, Check);
        var mobileFixtures = ParseMobileFixtures(mobileAdapter, contract, Check);
        AssertMobileInvalidPreset(mobileAdapter, Check);

        var webLd04 = ParseWebLd04(webTrust, contract, Check);
        AssertWebBuyerIntent(webBuyerIntent, Check);
        AssertFoundationNonCoercion(foundation, Check);
        AssertDomainEnumsAndNullInvariants(contract, mobileUnits, Check);

        await AssertLiveParityAsync(client, contract, mobileFixtures, webLd04.Item1, webLd04.Item2, Check, cancellationToken);
        return checks;
    }

    private static void AssertContractShape(JsonObject contract, Action<bool, string> check)
    {
        check(RequireString(contract["contract"], "contract.name") == "property-asr-valuation-preview",
            "contract id is property-asr-valuation-preview");
        check(RequireInt(contract["version"], "contract.version") == 1, "contract version is 1");
        check(RequireString(contract["story"], "contract.story") == "MHP-NET-091",
            "contract names its accepted MHP-NET-091 predecessor");
        check(RequireBool(contract["languageNeutral"], "contract.languageNeutral") == true,
            "contract is language-neutral");

        var boundary = RequireObject(contract["boundary"], "contract.boundary");
        check(RequireBool(boundary["runtimeEndpointInThisSlice"], "boundary.runtimeEndpointInThisSlice") == false,
            "contract keeps runtimeEndpointInThisSlice=false for this parity slice");
        check(RequireBool(boundary["provenanceOnly"], "boundary.provenanceOnly") == true,
            "contract remains provenance-only for live sources");
        check(RequireBool(boundary["noLiveIgreAsrClaim"], "boundary.noLiveIgreAsrClaim") == true,
            "contract carries no live IGR e-ASR claim");
        check(RequireBool(boundary["noOfficialValuationClaim"], "boundary.noOfficialValuationClaim") == true,
            "contract carries no official valuation claim");
        check(RequireBool(boundary["noStampDutyComputationOrPaymentClaim"], "boundary.noStampDutyComputationOrPaymentClaim") == true,
            "contract carries no stamp-duty computation or payment claim");
        check(RequireBool(boundary["noTitleApprovalClaim"], "boundary.noTitleApprovalClaim") == true,
            "contract carries no title approval claim");
        check(RequireBool(boundary["noLegalAdviceClaim"], "boundary.noLegalAdviceClaim") == true,
            "contract carries no legal advice claim");
        check(RequireBool(boundary["noPriceInferenceClaim"], "boundary.noPriceInferenceClaim") == true,
            "contract carries no price inference claim");
        check(RequireInt(boundary["timeboxMinutes"], "boundary.timeboxMinutes") == 50,
            "contract retains the 50-minute owner timebox");
        check(RequireString(boundary["predecessor"], "boundary.predecessor") == "MHP-NET-090",
            "contract names MHP-NET-090 as predecessor");

        var units = RequireArray(contract["closedEnums"]?["AsrGuidanceUnit"], "contract.AsrGuidanceUnit")
            .Select(item => item!.GetValue<string>()).ToArray();
        check(units.SequenceEqual(new[] { "INR_PER_CARPET_SQFT", "INR_PER_LAND_SQM" }),
            "contract closed unit enum is exactly the two ASR units in order");
        var states = RequireArray(contract["closedEnums"]?["AsrAvailabilityState"], "contract.AsrAvailabilityState")
            .Select(item => item!.GetValue<string>()).ToArray();
        check(states.SequenceEqual(new[] { "AVAILABLE", "UNAVAILABLE", "NOT_INDEXED" }),
            "contract closed state enum is exactly AVAILABLE/UNAVAILABLE/NOT_INDEXED in order");

        var fixtures = RequireObject(contract["fixtures"], "contract.fixtures");
        check(RequireString(fixtures["fiscalYear"], "fixtures.fiscalYear") == "FY 2026–27 (Synthetic preview)",
            "contract fixture fiscalYear is the synthetic FY 2026-27 label");
        check(RequireString(fixtures["effectiveDate"], "fixtures.effectiveDate") == "2026-04-01",
            "contract fixture effectiveDate is 2026-04-01");
        var items = RequireArray(fixtures["items"], "fixtures.items");
        check(items.Count == 3, "contract defines exactly three live fixtures");
        var byId = items.Select(item => item!.AsObject()).ToDictionary(item => RequireString(item["id"], "fixture.id"));
        check(byId.Count == 3 && byId.ContainsKey("synthetic-wakad-apartment")
              && byId.ContainsKey("synthetic-hinjawadi-plot")
              && byId.ContainsKey("synthetic-missing-coverage"),
            "contract fixture ids are the three accepted Wakad/Hinjawadi/missing-coverage ids");

        AssertContractGuidance(byId["synthetic-wakad-apartment"]!["asr"]!.AsObject(), "synthetic-wakad-apartment",
            6850m, "INR_PER_CARPET_SQFT", "Synthetic ASR Zone · PCMC Wakad Sample", "Residential Apartment", check);
        AssertContractGuidance(byId["synthetic-hinjawadi-plot"]!["asr"]!.AsObject(), "synthetic-hinjawadi-plot",
            24500m, "INR_PER_LAND_SQM", "Synthetic ASR Zone · Suburban Plot Sample", "Development Plot", check);

        var missing = byId["synthetic-missing-coverage"]!["asr"]!.AsObject();
        check(RequireString(missing["state"], "missing.state") == "UNAVAILABLE",
            "missing-coverage fixture is UNAVAILABLE");
        check(RequireString(missing["reason"], "missing.reason")
                == "Missing synthetic ASR zone coverage for this preview fixture or locality",
            "missing-coverage fixture carries the exact reason");
        check(IsJsonNull(missing, "ratePerUnit") && IsJsonNull(missing, "unit") && IsJsonNull(missing, "effectiveDate"),
            "missing-coverage fixture nulls rate/unit/effectiveDate instead of zero");

        var notIndexed = RequireObject(fixtures["notIndexedShapeExample"], "fixtures.notIndexedShapeExample")["asr"]!.AsObject();
        check(RequireString(notIndexed["state"], "notIndexed.state") == "NOT_INDEXED",
            "not-indexed shape is NOT_INDEXED");
        check(RequireString(notIndexed["reason"], "notIndexed.reason")
                == "Synthetic registry index has no ASR zone row for this listing or locality; NOT_INDEXED is distinct from UNAVAILABLE and never zero.",
            "not-indexed shape carries the exact distinction reason");
        check(IsJsonNull(notIndexed, "ratePerUnit") && IsJsonNull(notIndexed, "unit") && IsJsonNull(notIndexed, "effectiveDate"),
            "not-indexed shape nulls rate/unit/effectiveDate instead of zero");

        var ld04 = RequireObject(contract["ld04"], "contract.ld04");
        check(RequireString(ld04["id"], "ld04.id") == "LD-04", "LD-04 id is exact");
        check(RequireString(ld04["jurisdiction"], "ld04.jurisdiction") == "Maharashtra, India",
            "LD-04 jurisdiction is Maharashtra, India");
        check(RequireString(ld04["topic"], "ld04.topic") == "price independence",
            "LD-04 topic is price independence");
        check(RequireString(ld04["english"], "ld04.english")
                == "Asking price, registered consideration and ASR guidance are independent measures. Absence of one does not imply absence, zero or equality of another. No registered value or title claim is inferred from asking price or ASR.",
            "LD-04 English text is the canonical price-independence notice");
        check(RequireString(ld04["marathi"], "ld04.marathi")
                == "मागणी केलेली किंमत, नोंदणीकृत व्यवहार मोबदला आणि एएसआर मार्गदर्शन ही स्वतंत्र मूल्यमापने आहेत. एकाचा अभाव दुसऱ्याचा अभाव, शून्य किंवा समानता दर्शवत नाही. मागणी किंमत किंवा एएसआर वरून कोणताही नोंदणीकृत व्यवहार किंवा मालकी दावा गृहीत धरला जात नाही.",
            "LD-04 Marathi text is the canonical price-independence notice");
        check(RequireArray(ld04["appliesTo"], "ld04.appliesTo").Select(item => item!.GetValue<string>())
                .SequenceEqual(new[] { "GET_ASR_VALUATION", "GET_STAMP_DUTY_GUIDANCE" }),
            "LD-04 applies to both ASR and stamp-duty guidance");
        check(RequireString(ld04["requiredInEvery200"], "ld04.requiredInEvery200")
                == "disclosures.priceIndependence.ld04.english and .marathi",
            "LD-04 is required in every 200 response");
        check(RequireString(ld04["nonCoercion"], "ld04.nonCoercion")
                .Contains("Absence of one measure never implies absence, zero or equality of another", StringComparison.Ordinal),
            "LD-04 non-coercion statement is present");

        var stampDuty = RequireObject(contract["stampDuty"], "contract.stampDuty");
        check(RequireBool(stampDuty["computationPerformed"], "stampDuty.computationPerformed") == false,
            "contract stampDuty computationPerformed is false");
        check(RequireBool(stampDuty["paymentFacilitated"], "stampDuty.paymentFacilitated") == false,
            "contract stampDuty paymentFacilitated is false");
        check(RequireBool(stampDuty["amountEmitted"], "stampDuty.amountEmitted") == false,
            "contract stampDuty amountEmitted is false");
        check(IsJsonNull(stampDuty, "dutyAmount"), "contract stampDuty dutyAmount is null");
        check(RequireString(stampDuty["computationAuthority"], "stampDuty.computationAuthority")
                == "Registrar of Assurances / Government of Maharashtra",
            "contract stampDuty names the Registrar of Assurances authority");
        check(RequireString(stampDuty["statutoryNote"], "stampDuty.statutoryNote")
                .Contains("does not compute or certify any amount", StringComparison.Ordinal),
            "contract stampDuty statutory note forbids computation/certification");
        check(RequireString(stampDuty["noLegalAdvice"], "stampDuty.noLegalAdvice")
                .Contains("not legal advice", StringComparison.Ordinal),
            "contract stampDuty carries the no-legal-advice boundary");

        var operations = RequireArray(contract["operations"], "contract.operations");
        check(operations.Count == 2, "contract defines exactly two operations");
        var operationIds = operations.Select(item => item!.AsObject()["id"]!.GetValue<string>()).ToArray();
        check(operationIds.SequenceEqual(new[] { "GET_ASR_VALUATION", "GET_STAMP_DUTY_GUIDANCE" }),
            "contract operation ids are the closed ASR/stamp-duty pair");
        foreach (var operation in operations.Select(item => item!.AsObject()))
        {
            var path = RequireString(operation["path"], "operation.path");
            check(path == (RequireString(operation["id"], "operation.id") == "GET_ASR_VALUATION"
                    ? AsrRoute : StampRoute),
                "operation path matches its closed id");
            var listing = RequireObject(operation["queryParameters"]!["listingId"], "operation.listingId");
            check(RequireString(listing["pattern"], "listingId.pattern") == "^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$",
                "listingId pattern is the NET091 allow-list pattern");
            check(RequireInt(listing["maxLength"], "listingId.maxLength") == 64,
                "listingId maxLength is 64");
            var lang = RequireObject(operation["queryParameters"]!["lang"], "operation.lang");
            check(RequireString(lang["default"], "lang.default") == "en", "lang default is en");
            check(RequireArray(lang["allowedAfterNormalization"], "lang.allowedAfterNormalization")
                    .Select(item => item!.GetValue<string>()).SequenceEqual(new[] { "en", "mr" }),
                "lang allows only en/mr after normalization");
        }

        var constraints = RequireObject(contract["constraints"], "contract.constraints");
        check(RequireArray(constraints["errorCodes"], "constraints.errorCodes")
                .Select(item => item!.GetValue<string>())
                .SequenceEqual(AsrValuationErrorCodes.All),
            "contract error catalog is exactly the eight closed NET092 codes");
        check(RequireArray(constraints["forbiddenResponseKeys"], "constraints.forbiddenResponseKeys")
                .Select(item => item!.GetValue<string>())
                .SequenceEqual(AsrValuationLimits.ForbiddenResponseKeys),
            "contract forbidden response keys match the frozen domain list");
        check(RequireArray(constraints["pendingHumanGates"], "constraints.pendingHumanGates")
                .Select(item => item!.GetValue<string>())
                .SequenceEqual(AsrValuationLimits.PendingHumanGates),
            "contract pending human gates match the frozen domain list");
        check(RequireBool(constraints["noEcho"], "constraints.noEcho") == true,
            "contract forbids request echo");
        check(RequireString(constraints["deterministicOutput"], "constraints.deterministicOutput")
                .Contains("No timestamps, randomness, request-derived echoes", StringComparison.Ordinal),
            "contract requires deterministic output with no echoes/randomness/timestamps");

        var examples = RequireArray(contract["exactExamples"], "contract.exactExamples");
        check(examples.Count == 21, "contract carries 21 exact examples (14 requests + 7 responses)");
        var requests = examples.Where(item => item!["direction"]!.GetValue<string>() == "request").ToArray();
        var responses = examples.Where(item => item!["direction"]!.GetValue<string>() == "response").ToArray();
        check(requests.Length == 14 && responses.Length == 7, "contract example directions split 14 requests / 7 responses");
        check(requests.Count(item => item!["expect"]!.AsObject()["valid"]!.GetValue<bool>()) == 3,
            "contract has three valid request examples");
        check(requests.Count(item => !(item!["expect"]!.AsObject()["valid"]!.GetValue<bool>())) == 11,
            "contract has eleven rejection request examples");
        foreach (var response in responses.Select(item => item!.AsObject()))
        {
            var expect = RequireObject(response["expect"], "response.expect");
            check(RequireInt(expect["status"], "response.expect.status") == 200,
                response["id"]!.GetValue<string>() + " expects HTTP 200");
            check(RequireString(expect["contentType"], "response.expect.contentType") == "application/json; charset=utf-8",
                response["id"]!.GetValue<string>() + " expects JSON utf-8");
            check(RequireString(expect["fixtureId"], "response.expect.fixtureId").Length > 0,
                response["id"]!.GetValue<string>() + " names its fixture");
        }
        foreach (var rejection in requests.Where(item => !(item!["expect"]!.AsObject()["valid"]!.GetValue<bool>()))
                     .Select(item => item!.AsObject()))
        {
            var expect = RequireObject(rejection["expect"], "rejection.expect");
            check(RequireBool(expect["noEcho"], "rejection.expect.noEcho") == true,
                rejection["id"]!.GetValue<string>() + " requires no echo");
            check(RequireInt(expect["status"], "rejection.expect.status") is 400 or 403 or 404,
                rejection["id"]!.GetValue<string>() + " uses a bounded 400/403/404 status");
            check(AsrValuationErrorCodes.All.Contains(RequireString(expect["errorCode"], "rejection.expect.errorCode"), StringComparer.Ordinal),
                rejection["id"]!.GetValue<string>() + " uses a closed error code");
        }

        var goldens = RequireArray(contract["goldens"], "contract.goldens");
        check(goldens.Count == 16, "contract carries 16 golden assertions");
        var goldenIds = goldens.Select(item => item!.AsObject()["id"]!.GetValue<string>()).ToArray();
        foreach (var required in new[]
                 {
                     "unit-enum-closed", "state-enum-closed", "wakad-fixture-fidelity",
                     "hinjawadi-fixture-fidelity", "missing-coverage-unavailable", "not-indexed-nulls",
                     "ld04-verbatim-english", "ld04-verbatim-marathi", "no-price-inference",
                     "error-envelope-closed", "no-live-igr-claim", "stamp-duty-no-amount",
                     "determinism", "locale-enum", "unknown-private-mutation", "consumer-parity-gap",
                 })
            check(goldenIds.Contains(required), "contract golden " + required + " is present");

        check(RequireArray(contract["consumerDifferences"], "contract.consumerDifferences").Count == 4,
            "contract records four consumer differences");
        check(RequireArray(contract["reuseTable"], "contract.reuseTable").Count == 6,
            "contract records six reuse rows");
        check(RequireArray(contract["gaps"], "contract.gaps").Count == 9,
            "contract records nine gaps");
    }

    private static void AssertContractGuidance(
        JsonObject asr, string fixtureId, decimal rate, string unit, string zoneLabel,
        string propertyCategory, Action<bool, string> check)
    {
        check(RequireString(asr["state"], fixtureId + ".state") == "AVAILABLE", fixtureId + " is AVAILABLE");
        check(RequireDecimal(asr["ratePerUnit"], fixtureId + ".ratePerUnit") == rate,
            fixtureId + " rate is exactly the synthetic fixture value");
        check(RequireString(asr["unit"], fixtureId + ".unit") == unit, fixtureId + " unit is the closed contract unit");
        check(RequireString(asr["effectiveDate"], fixtureId + ".effectiveDate") == "2026-04-01",
            fixtureId + " effectiveDate is 2026-04-01");
        check(RequireString(asr["fiscalYear"], fixtureId + ".fiscalYear") == "FY 2026–27 (Synthetic preview)",
            fixtureId + " fiscalYear is the synthetic label");
        check(RequireString(asr["zoneLabel"], fixtureId + ".zoneLabel") == zoneLabel,
            fixtureId + " zoneLabel matches the fixture");
        check(RequireString(asr["propertyCategory"], fixtureId + ".propertyCategory") == propertyCategory,
            fixtureId + " propertyCategory matches the fixture");
        check(RequireString(asr["purpose"], fixtureId + ".purpose")
                == "Statutory stamp-duty reference guidance (synthetic informational preview only)",
            fixtureId + " purpose is the canonical informational guidance");
        check(asr["reason"] is null, fixtureId + " AVAILABLE carries no reason");
        check(rate > 0m, fixtureId + " fixture rate is strictly positive (never zero)");
    }

    private static string[] ParseMobileUnitEnum(string mobileAdapter, Action<bool, string> check)
    {
        var enumStart = mobileAdapter.IndexOf("AsrGuidanceUnitSchema", StringComparison.Ordinal);
        check(enumStart >= 0, "mobile exports AsrGuidanceUnitSchema as z.enum");
        var open = mobileAdapter.IndexOf('[', enumStart);
        var close = mobileAdapter.IndexOf(']', open);
        check(open > enumStart && close > open, "mobile unit enum array is bounded");
        var values = ExtractQuotedStrings(mobileAdapter, open, close);
        check(!values.Contains("INVALID_UNIT"), "mobile unit enum rejects the INVALID_UNIT alias");
        return values;
    }

    private static string ExtractMobileSchema(string mobileAdapter, Action<bool, string> check)
    {
        var start = mobileAdapter.IndexOf("export const SyntheticAsrGuidanceSchema", StringComparison.Ordinal);
        check(start >= 0, "mobile exports SyntheticAsrGuidanceSchema");
        var end = mobileAdapter.IndexOf("\n]);", start, StringComparison.Ordinal);
        check(end > start, "mobile schema block is bounded");
        return mobileAdapter[start..(end + 4)];
    }

    private static void AssertMobileSchema(string schema, string mobileAdapter, Action<bool, string> check)
    {
        var literals = ExtractSchemaLiterals(schema).Distinct(StringComparer.Ordinal).ToArray();
        check(literals.SequenceEqual(new[] { "UNAVAILABLE", "AVAILABLE" }),
            "mobile guidance schema carries exactly UNAVAILABLE and AVAILABLE arms");
        check(!literals.Contains("NOT_INDEXED"),
            "mobile schema has no NOT_INDEXED arm (documented fail-closed parity gap)");
        check(schema.Contains("state: z.literal('UNAVAILABLE')") && schema.Contains("state: z.literal('AVAILABLE')"),
            "mobile schema declares both closed state literals");
        check(schema.Contains("ratePerUnit: z.null()") && schema.Contains("unit: z.null()")
                && schema.Contains("effectiveDate: z.null()"),
            "mobile unavailable arm nulls rate/unit/effectiveDate");
        check(schema.Contains("z.number().finite().positive()"),
            "mobile available arm requires a finite positive rate");
        check(mobileAdapter.Contains("readonly state: 'AVAILABLE' | 'UNAVAILABLE'"),
            "mobile panel state union is AVAILABLE|UNAVAILABLE and has no NOT_INDEXED");
        check(mobileAdapter.Contains("Invalid or incomplete ASR guidance input failed closed to Unavailable (not zero)."),
            "mobile resolver maps invalid/zero input to Unavailable (not zero)");
    }

    private static Dictionary<string, Dictionary<string, JsonNode?>> ParseMobileFixtures(
        string mobileAdapter, JsonObject contract, Action<bool, string> check)
    {
        var result = new Dictionary<string, Dictionary<string, JsonNode?>>(StringComparer.Ordinal);
        foreach (var (variable, id) in new[]
                 {
                     ("SYNTHETIC_ASR_RESIDENTIAL_WAKAD", "synthetic-wakad-apartment"),
                     ("SYNTHETIC_ASR_PLOT_HINJAWADI", "synthetic-hinjawadi-plot"),
                     ("SYNTHETIC_ASR_MISSING_COVERAGE", "synthetic-missing-coverage"),
                 })
        {
            var body = ExtractParseObjectBody(mobileAdapter, variable, variable);
            var parsed = ParseTsScalarObject(body);
            check(parsed.ContainsKey("state"), variable + " declares a state");
            result[id] = parsed;
            var contractFixture = ContractFixture(contract, id);
            AssertJsonEquals(ToJsonObject(parsed), contractFixture["asr"]!.AsObject(),
                variable + " equals the NET091 fixture", check);
            check(parsed.Count == contractFixture["asr"]!.AsObject().Count,
                variable + " exposes exactly the contract ASR keys");
        }
        return result;
    }

    private static void AssertMobileInvalidPreset(string mobileAdapter, Action<bool, string> check)
    {
        var functionStart = mobileAdapter.IndexOf("export function getAsrGuidanceFixtureInput", StringComparison.Ordinal);
        check(functionStart >= 0, "mobile exports getAsrGuidanceFixtureInput");
        var caseIndex = functionStart >= 0
            ? mobileAdapter.IndexOf("case 'invalid-payload':", functionStart, StringComparison.Ordinal)
            : -1;
        check(caseIndex >= 0, "mobile exports the invalid-payload preset case");
        var rawInputIndex = caseIndex >= 0
            ? mobileAdapter.IndexOf("rawInput: {", caseIndex, StringComparison.Ordinal)
            : -1;
        check(rawInputIndex > caseIndex, "invalid-payload preset carries an inline rawInput object");
        if (rawInputIndex <= caseIndex) return;
        var objectOpen = mobileAdapter.IndexOf('{', rawInputIndex);
        check(objectOpen > rawInputIndex, "mobile invalid-payload preset object is bounded");
        if (objectOpen <= rawInputIndex) return;
        var parsed = ParseTsScalarObject(ExtractBalancedBrace(mobileAdapter, objectOpen, "mobile invalid preset"));

        check(parsed["state"]?.GetValue<string>() == "AVAILABLE",
            "invalid preset is labelled AVAILABLE but is not a valid state");
        check(parsed["ratePerUnit"] is JsonValue rate && rate.TryGetValue<decimal>(out var zero) && zero == 0m,
            "invalid preset carries ratePerUnit 0, the forbidden zero value");
        check(parsed["unit"]?.GetValue<string>() == "INVALID_UNIT",
            "invalid preset carries the INVALID_UNIT alias");
        check(parsed["effectiveDate"]?.GetValue<string>() == "",
            "invalid preset carries an empty effective date");
        check(mobileAdapter.Contains("isUnavailableFallback"),
            "mobile resolver exposes the unavailable fallback discriminator");
        check(mobileAdapter.Contains("Missing, zero, negative, or malformed inputs always fail closed"),
            "mobile documents fail-closed handling for zero/malformed ASR input");
    }

    private static (string English, string Marathi) ParseWebLd04(
        string webTrust, JsonObject contract, Action<bool, string> check)
    {
        var entries = ExtractLd04Entries(webTrust);
        check(entries.Count == 2, "verification-trust.ts carries exactly two LD-04 entries (EN/MR)");
        string? english = null;
        string? marathi = null;
        foreach (var entry in entries)
        {
            if (entry.Jurisdiction.Contains("India", StringComparison.Ordinal) && entry.Topic == "price independence")
                english = entry.Text;
            else
                marathi = entry.Text;
        }
        check(english is not null, "verification-trust.ts English LD-04 entry found");
        check(marathi is not null, "verification-trust.ts Marathi LD-04 entry found");
        check(english == RequireString(contract["ld04"]?["english"], "contract.ld04.english"),
            "web English LD-04 is byte-identical to the NET091 contract");
        check(marathi == RequireString(contract["ld04"]?["marathi"], "contract.ld04.marathi"),
            "web Marathi LD-04 is byte-identical to the NET091 contract");
        check(webTrust.Contains("| 'LD-04'"), "verification-trust.ts legal disclaimer id union includes LD-04");
        return (english!, marathi!);
    }

    private static void AssertWebBuyerIntent(string buyerIntent, Action<bool, string> check)
    {
        check(buyerIntent.Contains("asrGuidanceState: 'UNAVAILABLE'"),
            "web buyer intent models ASR guidance unavailable, never zero");
        check(buyerIntent.Contains("remains separate from asking prices and registered consideration"),
            "web ASR unavailable notice keeps ASR separate from asking price and registered consideration");
        check(buyerIntent.Contains("missing data is never shown as 0"),
            "web registered-consideration unavailable notice rejects zero coercion");
    }

    private static void AssertFoundationNonCoercion(string foundation, Action<bool, string> check)
    {
        check(foundation.Contains("Numeric market output cannot be constructed from source absence or asking/ASR"),
            "foundation documents that numeric output cannot be built from absence or asking/ASR");
        check(foundation.Contains("MarketAvailabilitySchema"),
            "foundation exposes the market availability schema");
        check(foundation.Contains("state: z.literal('UNAVAILABLE'), reason: z.string().min(1), value: z.null()"),
            "foundation UNAVAILABLE carries a reason and a null value, never zero");
        check(foundation.Contains("state: z.literal('SUPPRESSED'), reason: z.string().min(1), value: z.null()"),
            "foundation SUPPRESSED carries a reason and a null value, never zero");
    }

    private static void AssertDomainEnumsAndNullInvariants(
        JsonObject contract, string[] mobileUnits, Action<bool, string> check)
    {
        var contractUnits = RequireArray(contract["closedEnums"]?["AsrGuidanceUnit"], "contract.AsrGuidanceUnit")
            .Select(item => item!.GetValue<string>()).ToArray();
        var contractStates = RequireArray(contract["closedEnums"]?["AsrAvailabilityState"], "contract.AsrAvailabilityState")
            .Select(item => item!.GetValue<string>()).ToArray();

        var backendUnits = Enum.GetNames<AsrGuidanceUnit>();
        check(backendUnits.SequenceEqual(contractUnits) && backendUnits.SequenceEqual(mobileUnits),
            "backend AsrGuidanceUnit exactly matches contract and mobile unit enums");
        var backendStates = Enum.GetNames<AsrAvailabilityState>();
        check(backendStates.SequenceEqual(contractStates),
            "backend AsrAvailabilityState exactly matches the contract three-state enum");
        check(backendStates.Length == 3 && mobileUnits.Length == 2,
            "mobile carries the documented two-arm subset while backend/contract carry three states");

        check(!Enum.IsDefined(typeof(AsrGuidanceUnit), 999), "undefined backend unit value is not representable");
        check(!Enum.IsDefined(typeof(AsrAvailabilityState), 999), "undefined backend state value is not representable");
        check(!Enum.TryParse<AsrGuidanceUnit>("INVALID_UNIT", ignoreCase: false, out _),
            "backend rejects the INVALID_UNIT alias");
        check(!Enum.TryParse<AsrGuidanceUnit>("inr_per_carpet_sqft", ignoreCase: false, out _),
            "backend enum parsing is case-sensitive");
        check(Enum.TryParse<AsrGuidanceUnit>("INR_PER_LAND_SQM", ignoreCase: false, out _),
            "backend accepts the INR_PER_LAND_SQM code");

        void NoThrow(Action action, string label)
        {
            try
            {
                action();
                check(true, label);
            }
            catch (Exception exception)
            {
                check(false, label + " threw " + exception.GetType().Name + ": " + exception.Message);
            }
        }

        void Throws<T>(Action action, string label) where T : Exception
        {
            try
            {
                action();
                check(false, label + " (no exception)");
            }
            catch (T)
            {
                check(true, label);
            }
            catch (Exception exception)
            {
                check(false, label + " (threw " + exception.GetType().Name + ")");
            }
        }

        var available = AsrGuidanceValue.Available(
            6850m, AsrGuidanceUnit.INR_PER_CARPET_SQFT, AsrValuationLimits.EffectiveDate,
            AsrValuationLimits.FiscalYear, AsrValuationLimits.WakadZoneLabel,
            AsrValuationLimits.WakadPropertyCategory, AsrValuationLimits.GuidancePurpose);
        NoThrow(() => available.Validate(), "AVAILABLE domain guidance validates");
        check(available.IsAvailable && available.RatePerUnit == 6850m
              && available.Unit == AsrGuidanceUnit.INR_PER_CARPET_SQFT,
            "AVAILABLE domain guidance preserves the positive rate and closed unit");

        var unavailable = AsrGuidanceValue.Unavailable(AsrValuationLimits.MissingCoverageReason);
        NoThrow(() => unavailable.Validate(), "UNAVAILABLE domain guidance validates");
        check(unavailable.State == AsrAvailabilityState.UNAVAILABLE
              && unavailable.RatePerUnit is null && unavailable.Unit is null && unavailable.EffectiveDate is null
              && unavailable.FiscalYear is null && unavailable.ZoneLabel is null
              && unavailable.PropertyCategory is null && unavailable.Purpose is null,
            "UNAVAILABLE domain guidance carries reason plus all-null rate/unit/date/metadata");

        var notIndexed = AsrGuidanceValue.NotIndexed(AsrValuationLimits.NotIndexedReason);
        NoThrow(() => notIndexed.Validate(), "NOT_INDEXED domain guidance validates");
        check(notIndexed.State == AsrAvailabilityState.NOT_INDEXED
              && notIndexed.RatePerUnit is null && notIndexed.Unit is null && notIndexed.EffectiveDate is null,
            "NOT_INDEXED domain guidance carries reason plus all-null rate/unit/date");

        Throws<InvalidOperationException>(() => new AsrGuidanceValue(
                AsrAvailabilityState.UNAVAILABLE, 0m, null, null, null, null, null, null, "reason").Validate(),
            "UNAVAILABLE with a numeric rate fails closed");
        Throws<InvalidOperationException>(() => new AsrGuidanceValue(
                AsrAvailabilityState.NOT_INDEXED, 0m, null, null, null, null, null, null, "reason").Validate(),
            "NOT_INDEXED with a numeric rate fails closed");
        Throws<InvalidOperationException>(() => new AsrGuidanceValue(
                AsrAvailabilityState.AVAILABLE, 0m, AsrGuidanceUnit.INR_PER_CARPET_SQFT,
                AsrValuationLimits.EffectiveDate, AsrValuationLimits.FiscalYear,
                AsrValuationLimits.WakadZoneLabel, AsrValuationLimits.WakadPropertyCategory,
                AsrValuationLimits.GuidancePurpose, null).Validate(),
            "AVAILABLE with a zero rate fails closed");
        Throws<ArgumentException>(() => AsrGuidanceValue.Available(
                0m, AsrGuidanceUnit.INR_PER_CARPET_SQFT, AsrValuationLimits.EffectiveDate,
                AsrValuationLimits.FiscalYear, AsrValuationLimits.WakadZoneLabel,
                AsrValuationLimits.WakadPropertyCategory, AsrValuationLimits.GuidancePurpose),
            "factory rejects a zero rate");
        Throws<ArgumentException>(() => AsrGuidanceValue.Available(
                -1m, AsrGuidanceUnit.INR_PER_LAND_SQM, AsrValuationLimits.EffectiveDate,
                AsrValuationLimits.FiscalYear, AsrValuationLimits.HinjawadiZoneLabel,
                AsrValuationLimits.HinjawadiPropertyCategory, AsrValuationLimits.GuidancePurpose),
            "factory rejects a negative rate");
        Throws<ArgumentException>(() => AsrGuidanceValue.Available(
                1m, AsrGuidanceUnit.INR_PER_CARPET_SQFT, string.Empty,
                AsrValuationLimits.FiscalYear, AsrValuationLimits.WakadZoneLabel,
                AsrValuationLimits.WakadPropertyCategory, AsrValuationLimits.GuidancePurpose),
            "factory rejects a blank effective date");
        Throws<ArgumentException>(() => AsrGuidanceValue.Unavailable("   "),
            "factory rejects a blank unavailable reason");
    }

    private static async Task AssertLiveParityAsync(
        HttpClient client, JsonObject contract,
        IReadOnlyDictionary<string, Dictionary<string, JsonNode?>> mobileFixtures,
        string webEnglish, string webMarathi, Action<bool, string> check, CancellationToken cancellationToken)
    {
        var units = new[] { "INR_PER_CARPET_SQFT", "INR_PER_LAND_SQM" };
        var forbidden = ResponseForbiddenKeys(contract);

        foreach (var listingId in new[]
                 {
                     "synthetic-wakad-apartment",
                     "synthetic-hinjawadi-plot",
                     "synthetic-missing-coverage",
                 })
        {
            var mobile = mobileFixtures[listingId];
            var state = mobile["state"]!.GetValue<string>();
            foreach (var locale in new[] { "en", "mr" })
            {
                foreach (var (route, op) in new[]
                         {
                             (AsrRoute, AsrValuationLimits.OperationGetAsrValuation),
                             (StampRoute, AsrValuationLimits.OperationGetStampDutyGuidance),
                         })
                {
                    var label = listingId + " " + locale + " " + route;
                    var query = "listingId=" + Uri.EscapeDataString(listingId) + "&lang=" + locale;
                    var (status, contentType, body, json) =
                        await SendAsync(client, route, query, cancellationToken);
                    check(status == HttpStatusCode.OK, label + " returns 200");
                    check(IsJsonUtf8(contentType), label + " returns application/json; charset=utf-8");
                    var wire = json!.AsObject();
                    check(wire["operation"]?.GetValue<string>() == op, label + " echoes the exact operation");
                    check(wire["listingId"]?.GetValue<string>() == listingId, label + " echoes only the validated listing id");
                    check(wire["locale"]?.GetValue<string>() == locale, label + " echoes the canonical locale");
                    check(wire["currency"]?.GetValue<string>() == "INR", label + " fixes INR currency");
                    check(wire["units"] is JsonObject unitsWire
                          && unitsWire["currency"]?.GetValue<string>() == "INR"
                          && unitsWire["asrGuidanceUnits"]!.AsArray()
                                .Select(item => item!.GetValue<string>()).SequenceEqual(units)
                          && unitsWire["areaBasisNote"]?.GetValue<string>() == AsrValuationLimits.AreaBasisNote,
                        label + " carries the closed two-unit pair and area basis note");
                    check(wire["provenance"] is JsonObject provenance
                          && provenance["kind"]?.GetValue<string>() == AsrValuationLimits.SyntheticProvenanceKind
                          && provenance["notLive"]?.GetValue<bool>() == true
                          && provenance["sourceRightsStatus"]?.GetValue<string>() == AsrValuationLimits.SourceRightsNotApproved
                          && provenance["statement"]?.GetValue<string>() == AsrValuationLimits.SyntheticNotice,
                        label + " keeps synthetic, non-live, NOT_APPROVED provenance");
                    AssertJsonEquals(wire["asr"], ToJsonObject(mobile), label + " live ASR equals the mobile fixture", check);
                    AssertNumericInvariants(wire["asr"]!.AsObject(), state, listingId, check);

                    var disclosures = wire["disclosures"]!.AsObject();
                    var priceIndependence = disclosures["priceIndependence"];
                    var priceIndependenceObject = priceIndependence as JsonObject;
                    check(priceIndependenceObject is not null
                          && priceIndependenceObject["ld04"] is JsonObject ld04
                          && ld04["id"]?.GetValue<string>() == "LD-04"
                          && ld04["jurisdiction"]?.GetValue<string>() == "Maharashtra, India"
                          && ld04["topic"]?.GetValue<string>() == "price independence"
                          && ld04["english"]?.GetValue<string>() == webEnglish
                          && ld04["marathi"]?.GetValue<string>() == webMarathi,
                        label + " embeds the verbatim web LD-04 English and Marathi");
                    check(priceIndependenceObject!["noAskingPriceInferenceNotice"]?.GetValue<string>()
                            == AsrValuationLimits.NoAskingPriceInferenceNotice,
                        label + " carries the no-asking-price-inference notice");
                    check(disclosures["syntheticNotice"]?.GetValue<string>() == AsrValuationLimits.SyntheticNotice
                          && disclosures["noTitleApprovalNotice"]?.GetValue<string>() == AsrValuationLimits.NoTitleApprovalNotice
                          && disclosures["legalAdviceNotice"]?.GetValue<string>() == AsrValuationLimits.LegalAdviceNotice
                          && disclosures["privacyNotice"]?.GetValue<string>() == AsrValuationLimits.PrivacyNotice
                          && disclosures["entitlementNotice"]?.GetValue<string>() == AsrValuationLimits.EntitlementNotice,
                        label + " carries the verbatim synthetic/title/legal/privacy/entitlement notices");
                    check(wire["pendingHumanGates"] is JsonArray gates
                          && gates.Select(item => item!.GetValue<string>()).SequenceEqual(AsrValuationLimits.PendingHumanGates),
                        label + " carries the full pending human gate list");
                    AssertNoForbiddenKeys(wire, forbidden, label, check);

                    if (route == StampRoute)
                    {
                        check(wire["stampDutyGuidance"] is JsonObject stampGuidance, label + " carries stampDutyGuidance");
                        if (wire["stampDutyGuidance"] is JsonObject stamp)
                        {
                            check(stamp["state"]?.GetValue<string>() == state,
                                label + " stamp guidance state mirrors the ASR state");
                            check(IsJsonNull(stamp, "dutyAmount"), label + " stamp dutyAmount is null, never zero");
                            check(stamp["currency"]?.GetValue<string>() == "INR", label + " stamp guidance currency is INR");
                            check(stamp["computationPerformed"]?.GetValue<bool>() == false,
                                label + " stamp computationPerformed is false");
                            check(stamp["computationAuthority"]?.GetValue<string>() == AsrValuationLimits.ComputationAuthority,
                                label + " stamp guidance fixes the computation authority");
                            check(stamp["notice"]?.GetValue<string>() == AsrValuationLimits.StampDutyNotice,
                                label + " stamp guidance carries the exact no-computation notice");
                            check(!stamp.ContainsKey("paymentFacilitated") && !stamp.ContainsKey("amountEmitted"),
                                label + " stamp guidance carries no payment-facilitation key");
                            var stampDisclosure = disclosures["stampDuty"] as JsonObject;
                            check(stampDisclosure is not null, label + " carries the stamp-duty disclosure block");
                            if (stampDisclosure is not null)
                            {
                                check(stampDisclosure["computationNotice"]?.GetValue<string>() == AsrValuationLimits.ComputationNotice,
                                    label + " carries the computation notice");
                                check(stampDisclosure["paymentNotice"]?.GetValue<string>() == AsrValuationLimits.PaymentNotice,
                                    label + " carries the payment notice");
                                check(stampDisclosure["computationAuthority"]?.GetValue<string>() == AsrValuationLimits.ComputationAuthority,
                                    label + " carries the computation authority");
                            }
                        }
                    }
                    else
                    {
                        check(wire["stampDutyGuidance"] is null, label + " ASR projection omits the stamp-duty envelope");
                        check(disclosures["stampDuty"] is null, label + " ASR projection omits the stamp-duty disclosure block");
                    }
                }
            }
        }

        // Determinism and forged-header neutrality on the real wire.
        var first = await SendAsync(client, AsrRoute, "listingId=synthetic-wakad-apartment&lang=en", cancellationToken);
        var second = await SendAsync(client, AsrRoute, "listingId=synthetic-wakad-apartment&lang=en", cancellationToken);
        check(first.Status == HttpStatusCode.OK && first.Body == second.Body,
            "identical validated ASR requests return byte-identical deterministic JSON");
        var forged = await SendAsync(client, AsrRoute, "listingId=synthetic-wakad-apartment&lang=en", cancellationToken,
            new Dictionary<string, string>
            {
                ["x-role"] = "admin",
                ["x-grant-entitlement"] = "true",
                ["x-app-slug"] = "debt-free",
                ["x-client-platform-extra"] = "mobile_app",
            });
        check(forged.Status == HttpStatusCode.OK && forged.Body == first.Body,
            "forged client headers do not alter the synthetic ASR body");

        // The NOT_INDEXED contract shape has no live lookup fixture; it must be
        // a bounded 404 with no data and no echo, not a fabricated projection.
        foreach (var route in new[] { AsrRoute, StampRoute })
        {
            var notIndexedId = AsrValuationLimits.NotIndexedShapeListingId;
            var (status, _, body, json) = await SendAsync(
                client, route, "listingId=" + Uri.EscapeDataString(notIndexedId) + "&lang=en", cancellationToken);
            check(status == HttpStatusCode.NotFound, route + " returns the bounded 404 for the contract-shape-only NOT_INDEXED id");
            AssertErrorEnvelope(json, AsrValuationErrorCodes.UnknownListingId, route + " NOT_INDEXED shape 404", check);
            check(!body.Contains(notIndexedId, StringComparison.Ordinal), route + " NOT_INDEXED shape 404 never echoes the id");
        }

        // Every accepted contract response example is replayed over the real
        // wire; the two NOT_INDEXED shapes are contract-shape-only and must
        // remain bounded 404s rather than fabricated 200s.
        var responseExamples = RequireArray(contract["exactExamples"], "contract.exactExamples")
            .Where(item => item!["direction"]!.GetValue<string>() == "response")
            .Select(item => item!.AsObject())
            .ToArray();
        check(responseExamples.Length == 7, "contract carries seven response examples");
        foreach (var example in responseExamples)
        {
            var id = example["id"]!.GetValue<string>();
            var payload = example["payload"]!.AsObject();
            var operation = payload["operation"]!.GetValue<string>();
            var route = operation == AsrValuationLimits.OperationGetAsrValuation ? AsrRoute : StampRoute;
            var listingId = payload["listingId"]!.GetValue<string>();
            var locale = payload["locale"] is JsonValue value && value.TryGetValue<string>(out var localeText)
                ? localeText
                : "en";
            var expect = example["expect"]!.AsObject();
            var query = "listingId=" + Uri.EscapeDataString(listingId) + "&lang=" + locale;
            var (status, contentType, body, json) = await SendAsync(client, route, query, cancellationToken);
            if (expect["fixtureId"]?.GetValue<string>() == notIndexedShapeId())
            {
                check(status == HttpStatusCode.NotFound, id + " is contract-shape-only and serves the bounded 404 live");
                AssertErrorEnvelope(json, AsrValuationErrorCodes.UnknownListingId, id + " 404", check);
                check(!body.Contains(listingId, StringComparison.Ordinal), id + " 404 never echoes the id");
                continue;
            }
            check(status == HttpStatusCode.OK, id + " returns 200 live");
            check(IsJsonUtf8(contentType), id + " returns JSON utf-8");
            var wire = json!.AsObject();
            check(wire.Count == payload.Count, id + " emits a closed top-level field set with no extra keys");
            AssertGoldenSubset(wire, payload, id, check);
            AssertNoForbiddenKeys(wire, forbidden, id, check);
        }

        // Every accepted contract rejection example is replayed over the real
        // wire with its closed code, bounded message, no echo and no data.
        var rejectionExamples = RequireArray(contract["exactExamples"], "contract.exactExamples")
            .Where(item => item!["direction"]!.GetValue<string>() == "request"
                          && !(item!["expect"]!.AsObject()["valid"]!.GetValue<bool>()))
            .Select(item => item!.AsObject())
            .ToArray();
        check(rejectionExamples.Length == 11, "contract carries eleven rejection examples");
        foreach (var example in rejectionExamples)
        {
            var id = example["id"]!.GetValue<string>();
            var payload = example["payload"]!.AsObject();
            var method = payload["method"]?.GetValue<string>() == "POST" ? HttpMethod.Post : HttpMethod.Get;
            var route = payload["path"]!.GetValue<string>();
            var query = BuildQuery(payload["query"]!.AsObject());
            var expect = example["expect"]!.AsObject();
            var expectedCode = RequireString(expect["errorCode"], id + ".expect.errorCode");
            var expectedStatus = (HttpStatusCode)RequireInt(expect["status"], id + ".expect.status");
            var (status, contentType, body, json) = await SendMethodAsync(client, method, route, query, cancellationToken);
            check(status == expectedStatus, id + " returns HTTP " + (int)expectedStatus);
            check(IsJsonUtf8(contentType), id + " returns a JSON utf-8 error");
            AssertErrorEnvelope(json, expectedCode, id, check);
            AssertNoForbiddenKeys(json, forbidden, id, check);
            AssertNoLeak(body, id, check);
            foreach (var token in EchoTokens(payload["query"]!.AsObject()))
                check(!body.Contains(token, StringComparison.Ordinal), id + " never echoes " + token);
        }
    }

    private static string notIndexedShapeId() => "synthetic-not-indexed-locality";

    private static void AssertNumericInvariants(JsonObject asr, string state, string listingId, Action<bool, string> check)
    {
        if (state == "AVAILABLE")
        {
            check(asr["ratePerUnit"] is JsonValue rate && rate.TryGetValue<decimal>(out var amount) && amount > 0m,
                listingId + " AVAILABLE carries a finite positive rate (never zero/negative)");
            check(asr["unit"]?.GetValue<string>() is "INR_PER_CARPET_SQFT" or "INR_PER_LAND_SQM",
                listingId + " AVAILABLE uses a closed unit");
            check(asr["reason"] is null, listingId + " AVAILABLE carries no reason");
        }
        else
        {
            check(!string.IsNullOrWhiteSpace(asr["reason"]?.GetValue<string>()),
                listingId + " " + state + " carries a reason");
            check(IsJsonNull(asr, "ratePerUnit") && IsJsonNull(asr, "unit") && IsJsonNull(asr, "effectiveDate"),
                listingId + " " + state + " carries null rate/unit/effectiveDate, never zero");
            check(asr["fiscalYear"] is null && asr["zoneLabel"] is null
                  && asr["propertyCategory"] is null && asr["purpose"] is null,
                listingId + " " + state + " carries no AVAILABLE metadata");
            foreach (var number in EnumerateNumbers(asr))
                check(number > 0m, listingId + " " + state + " carries no zero/negative numeric value");
        }
    }

    private static void AssertGoldenSubset(JsonObject actual, JsonObject expected, string label, Action<bool, string> check)
    {
        foreach (var (key, expectedValue) in expected)
        {
            if (!actual.TryGetPropertyValue(key, out var actualValue))
            {
                check(false, label + " response has golden field " + key);
                continue;
            }
            check(true, label + " response has golden field " + key);
            AssertJsonEquals(actualValue, expectedValue, label + "." + key, check);
        }
    }

    private static void AssertJsonEquals(JsonNode? actual, JsonNode? expected, string label, Action<bool, string> check)
    {
        if (expected is null || actual is null)
        {
            check(ReferenceEquals(actual, expected), label + " null equality");
            return;
        }
        if (expected is JsonObject expectedObject && actual is JsonObject actualObject)
        {
            check(actualObject.Count == expectedObject.Count, label + " key count");
            foreach (var (key, expectedItem) in expectedObject)
            {
                if (!actualObject.TryGetPropertyValue(key, out var actualItem))
                {
                    check(false, label + " has key " + key);
                    continue;
                }
                AssertJsonEquals(actualItem, expectedItem, label + "." + key, check);
            }
            return;
        }
        if (expected is JsonArray expectedArray && actual is JsonArray actualArray)
        {
            check(actualArray.Count == expectedArray.Count, label + " array length");
            for (var index = 0; index < Math.Min(actualArray.Count, expectedArray.Count); index++)
                AssertJsonEquals(actualArray[index], expectedArray[index], label + "[" + index + "]", check);
            return;
        }
        if (expected is JsonValue expectedValue && actual is JsonValue actualValue)
        {
            var equals = expectedValue.GetValueKind() == actualValue.GetValueKind()
                         && (expectedValue.GetValueKind() != JsonValueKind.Number
                             || (expectedValue.TryGetValue<decimal>(out var expectedNumber)
                                 && actualValue.TryGetValue<decimal>(out var actualNumber)
                                 && expectedNumber == actualNumber))
                         && (expectedValue.GetValueKind() != JsonValueKind.Number
                             || expectedValue.ToJsonString() == actualValue.ToJsonString());
            check(equals, label + " scalar " + expectedValue.ToJsonString() + " == " + actualValue.ToJsonString());
            return;
        }
        check(false, label + " JSON kind mismatch");
    }

    private static void AssertNoForbiddenKeys(JsonNode? node, string[] forbidden, string label, Action<bool, string> check)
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

    private static void AssertErrorEnvelope(JsonNode? json, string expectedCode, string label, Action<bool, string> check)
    {
        check(json is JsonObject && json.AsObject().Count == 1 && json.AsObject()["error"] is JsonObject,
            label + " exposes only the closed error object");
        if (json is not JsonObject root || root["error"] is not JsonObject error) return;
        check(error.Count == 3 && error["code"]?.GetValue<string>() == expectedCode,
            label + " reports the accepted closed code " + expectedCode);
        check(error["message"]?.GetValue<string>() == AsrValuationErrorCodes.ClientMessages[expectedCode],
            label + " uses the accepted bounded client-safe message");
        check(error["clientSafe"]?.GetValue<bool>() == true, label + " error is marked client-safe");
        check(!error.ContainsKey("field") && !error.ContainsKey("echoedInput") && !error.ContainsKey("value"),
            label + " error never exposes the rejected field or input");
    }

    private static void AssertNoLeak(string body, string label, Action<bool, string> check)
    {
        foreach (var marker in new[]
                 {
                     "Exception", "StackTrace", "services/property-api", "Microsoft.AspNetCore",
                     "connectionString", "credential",
                 })
            check(!body.Contains(marker, StringComparison.OrdinalIgnoreCase), label + " hides " + marker);
    }

    private static IEnumerable<decimal> EnumerateNumbers(JsonNode? node)
    {
        switch (node)
        {
            case JsonValue value when value.GetValueKind() == JsonValueKind.Number:
                if (value.TryGetValue<decimal>(out var scalar)) yield return scalar;
                break;
            case JsonObject obj:
                foreach (var (key, value) in obj)
                    foreach (var nested in EnumerateNumbers(value))
                        yield return nested;
                break;
            case JsonArray array:
                foreach (var item in array)
                    foreach (var nested in EnumerateNumbers(item))
                        yield return nested;
                break;
        }
    }

    private static string[] ForbiddenKeys(JsonObject contract) =>
        RequireArray(contract["constraints"]?["forbiddenResponseKeys"], "constraints.forbiddenResponseKeys")
            .Select(item => item!.GetValue<string>())
            .Concat(AsrValuationLimits.PrivateFields)
            .Concat(AsrValuationLimits.MutationFields)
            .Concat(AsrValuationLimits.SourceRightsAssertionFields)
            .Concat(new[] { "receipt", "challan", "paymentFacilitated", "amountEmitted" })
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

    private static string[] EchoTokens(JsonObject query)
    {
        var tokens = new List<string>();
        foreach (var (key, value) in query)
        {
            var scalar = Scalar(value);
            if (scalar.Length == 0) continue;
            if (key is "lang") continue;
            if (key is "listingId" or "sourceRightsStatus" or "certifiedOfficialRate")
            {
                tokens.Add(key + "=" + scalar);
            }
            else if (scalar is "true" or "false")
            {
                tokens.Add(key + "=" + scalar);
            }
            else if (scalar is "0")
            {
                tokens.Add(key + "=" + scalar);
            }
            else if (scalar.Length >= 3)
            {
                tokens.Add(scalar);
            }
        }
        return tokens.Distinct(StringComparer.Ordinal).ToArray();
    }

    private static string BuildQuery(JsonObject query)
    {
        var parts = new List<string>();
        foreach (var (key, value) in query)
        {
            var scalar = Scalar(value);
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

    private static async Task<(HttpStatusCode Status, System.Net.Http.Headers.MediaTypeHeaderValue? ContentType, string Body, JsonNode? Json)> SendAsync(
        HttpClient client, string route, string query, CancellationToken cancellationToken,
        IDictionary<string, string>? headers = null)
        => await SendMethodAsync(client, HttpMethod.Get, route, query, cancellationToken, headers);

    private static async Task<(HttpStatusCode Status, System.Net.Http.Headers.MediaTypeHeaderValue? ContentType, string Body, JsonNode? Json)> SendMethodAsync(
        HttpClient client, HttpMethod method, string route, string query, CancellationToken cancellationToken,
        IDictionary<string, string>? headers = null)
    {
        using var request = new HttpRequestMessage(method, route + (query.Length == 0 ? "" : "?" + query));
        if (headers is not null)
            foreach (var (key, value) in headers)
                request.Headers.TryAddWithoutValidation(key, value);
        using var response = await client.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        var json = string.IsNullOrWhiteSpace(body) ? null : JsonNode.Parse(body);
        return (response.StatusCode, response.Content.Headers.ContentType, body, json);
    }

    private static bool IsJsonUtf8(System.Net.Http.Headers.MediaTypeHeaderValue? contentType) =>
        contentType is not null
        && contentType.MediaType == "application/json"
        && string.Equals(contentType.CharSet?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase);

    private static bool IsJsonNull(JsonObject obj, string key)
    {
        if (!obj.TryGetPropertyValue(key, out var node)) return false;
        return node is null || node.GetValueKind() == JsonValueKind.Null;
    }

    private static string[] ResponseForbiddenKeys(JsonObject contract) =>
        RequireArray(contract["constraints"]?["forbiddenResponseKeys"], "constraints.forbiddenResponseKeys")
            .Select(item => item!.GetValue<string>())
            .ToArray();

    private static Dictionary<string, JsonNode?> ParseTsScalarObject(string body)
    {
        var result = new Dictionary<string, JsonNode?>(StringComparer.Ordinal);
        var index = 0;
        while (index < body.Length)
        {
            while (index < body.Length && (char.IsWhiteSpace(body[index]) || body[index] == ',')) index++;
            if (index >= body.Length || body[index] == '}') break;
            var keyStart = index;
            while (index < body.Length && (char.IsLetterOrDigit(body[index]) || body[index] == '_')) index++;
            if (index == keyStart) { index++; continue; }
            var key = body[keyStart..index];
            while (index < body.Length && char.IsWhiteSpace(body[index])) index++;
            if (index >= body.Length || body[index] != ':') { index++; continue; }
            index++;
            while (index < body.Length && char.IsWhiteSpace(body[index])) index++;
            if (index >= body.Length) break;
            JsonNode? value;
            if (body[index] == '\'' || body[index] == '"')
            {
                var quote = body[index];
                var builder = new StringBuilder();
                index++;
                while (index < body.Length && body[index] != quote)
                {
                    if (body[index] == '\\' && index + 1 < body.Length)
                    {
                        var escaped = body[index + 1];
                        builder.Append(escaped switch
                        {
                            'n' => '\n',
                            'r' => '\r',
                            't' => '\t',
                            'b' => '\b',
                            'f' => '\f',
                            '\\' => '\\',
                            '\'' => '\'',
                            '"' => '"',
                            _ => escaped,
                        });
                        index += 2;
                        continue;
                    }
                    builder.Append(body[index]);
                    index++;
                }
                if (index >= body.Length) throw new InvalidOperationException("Unterminated TS string in " + key);
                index++;
                value = JsonValue.Create(builder.ToString());
            }
            else if (StartsAt(body, index, "true"))
            {
                value = JsonValue.Create(true);
                index += 4;
            }
            else if (StartsAt(body, index, "false"))
            {
                value = JsonValue.Create(false);
                index += 5;
            }
            else if (StartsAt(body, index, "null"))
            {
                value = null;
                index += 4;
            }
            else
            {
                var numberStart = index;
                if (body[index] == '-') index++;
                while (index < body.Length && (char.IsDigit(body[index]) || body[index] == '.'
                       || body[index] == 'e' || body[index] == 'E' || body[index] == '+' || body[index] == '-'))
                    index++;
                var raw = body[numberStart..index];
                if (!decimal.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
                    throw new InvalidOperationException("Invalid TS numeric value " + raw + " for " + key);
                value = JsonValue.Create(number);
            }
            result[key] = value;
        }
        return result;
    }

    private static bool StartsAt(string source, int index, string literal) =>
        index >= 0 && index + literal.Length <= source.Length
        && string.Compare(source, index, literal, 0, literal.Length, StringComparison.Ordinal) == 0;

    private static JsonObject ToJsonObject(Dictionary<string, JsonNode?> values)
    {
        var obj = new JsonObject();
        foreach (var (key, value) in values)
            obj[key] = value?.DeepClone() ?? JsonValue.Create<string?>(null);
        return obj;
    }

    private static string ExtractParseObjectBody(string source, string variableName, string label)
    {
        var marker = "export const " + variableName;
        var start = source.IndexOf(marker, StringComparison.Ordinal);
        if (start < 0) throw new InvalidOperationException(label + " declaration not found");
        var parse = source.IndexOf("parse(", start, StringComparison.Ordinal);
        if (parse < 0) throw new InvalidOperationException(label + " parse call not found");
        var brace = source.IndexOf('{', parse);
        if (brace < 0) throw new InvalidOperationException(label + " object body not found");
        return ExtractBalancedBrace(source, brace, label);
    }

    private static string ExtractBalancedBrace(string source, int openIndex, string label)
    {
        var depth = 0;
        var inSingle = false;
        var inDouble = false;
        var escaped = false;
        for (var index = openIndex; index < source.Length; index++)
        {
            var character = source[index];
            if (escaped) { escaped = false; continue; }
            if (inSingle)
            {
                if (character == '\\') { escaped = true; continue; }
                if (character == '\'') inSingle = false;
                continue;
            }
            if (inDouble)
            {
                if (character == '\\') { escaped = true; continue; }
                if (character == '"') inDouble = false;
                continue;
            }
            switch (character)
            {
                case '\'': inSingle = true; break;
                case '"': inDouble = true; break;
                case '{': depth++; break;
                case '}':
                    depth--;
                    if (depth == 0) return source[openIndex..(index + 1)];
                    break;
            }
        }
        throw new InvalidOperationException(label + " unbalanced object body");
    }

    private static string UnescapeTsString(string raw)
    {
        var inner = raw[1..^1];
        var builder = new StringBuilder(inner.Length);
        for (var index = 0; index < inner.Length; index++)
        {
            if (inner[index] != '\\') { builder.Append(inner[index]); continue; }
            if (index + 1 >= inner.Length) throw new InvalidOperationException("Dangling TS escape");
            var next = inner[++index];
            builder.Append(next switch
            {
                'n' => '\n',
                'r' => '\r',
                't' => '\t',
                'b' => '\b',
                'f' => '\f',
                '\\' => '\\',
                '\'' => '\'',
                '"' => '"',
                '`' => '`',
                'u' => throw new InvalidOperationException("Unicode TS escapes are not used by these sources"),
                _ => next,
            });
        }
        return builder.ToString();
    }

    private static JsonObject ContractFixture(JsonObject contract, string id)
    {
        foreach (var item in RequireArray(contract["fixtures"]?["items"], "fixtures.items"))
        {
            var fixture = item!.AsObject();
            if (RequireString(fixture["id"], "fixture.id") == id) return fixture;
        }
        throw new InvalidOperationException("Contract fixture not found: " + id);
    }

    private static JsonObject RequireObject(JsonNode? node, string label) =>
        node as JsonObject ?? throw new InvalidOperationException("Missing object: " + label);

    private static JsonArray RequireArray(JsonNode? node, string label) =>
        node as JsonArray ?? throw new InvalidOperationException("Missing array: " + label);

    private static string RequireString(JsonNode? node, string label) =>
        node is JsonValue value && value.TryGetValue<string>(out var text)
            ? text
            : throw new InvalidOperationException("Missing string: " + label);

    private static int RequireInt(JsonNode? node, string label) =>
        node is JsonValue value && value.TryGetValue<int>(out var number)
            ? number
            : throw new InvalidOperationException("Missing int: " + label);

    private static decimal RequireDecimal(JsonNode? node, string label) =>
        node is JsonValue value && value.TryGetValue<decimal>(out var number)
            ? number
            : throw new InvalidOperationException("Missing decimal: " + label);

    private static bool RequireBool(JsonNode? node, string label) =>
        node is JsonValue value && value.TryGetValue<bool>(out var result)
            ? result
            : throw new InvalidOperationException("Missing bool: " + label);

    private static string[] ExtractQuotedStrings(string text, int openIndex, int closeIndex)
    {
        var values = new List<string>();
        var index = openIndex + 1;
        while (index < closeIndex)
        {
            if (text[index] != '\'') { index++; continue; }
            var builder = new StringBuilder();
            index++;
            while (index < closeIndex && text[index] != '\'')
            {
                if (text[index] == '\\' && index + 1 < closeIndex)
                {
                    var escaped = text[index + 1];
                    builder.Append(escaped switch
                    {
                        'n' => '\n',
                        'r' => '\r',
                        't' => '\t',
                        'b' => '\b',
                        'f' => '\f',
                        '\\' => '\\',
                        '\'' => '\'',
                        '"' => '"',
                        _ => escaped,
                    });
                    index += 2;
                    continue;
                }
                builder.Append(text[index]);
                index++;
            }
            if (index >= closeIndex) throw new InvalidOperationException("Unterminated unit enum string");
            values.Add(builder.ToString());
            index++;
        }
        return values.ToArray();
    }

    private static string[] ExtractSchemaLiterals(string schema)
    {
        const string marker = "z.literal('";
        var values = new List<string>();
        var index = 0;
        while (true)
        {
            var start = schema.IndexOf(marker, index, StringComparison.Ordinal);
            if (start < 0) break;
            var valueStart = start + marker.Length;
            var end = schema.IndexOf("')", valueStart, StringComparison.Ordinal);
            if (end < 0) throw new InvalidOperationException("Unterminated z.literal in mobile schema");
            values.Add(schema[valueStart..end]);
            index = end + 2;
        }
        return values.ToArray();
    }

    private sealed record Ld04Entry(string Jurisdiction, string Topic, string Text);

    private static List<Ld04Entry> ExtractLd04Entries(string webTrust)
    {
        const string marker = "id: 'LD-04'";
        var entries = new List<Ld04Entry>();
        var index = 0;
        while (true)
        {
            var start = webTrust.IndexOf(marker, index, StringComparison.Ordinal);
            if (start < 0) break;
            var cursor = start + marker.Length;
            var jurisdiction = ReadTsStringField(webTrust, ref cursor, "jurisdiction");
            var topic = ReadTsStringField(webTrust, ref cursor, "topic");
            var text = ReadTsStringField(webTrust, ref cursor, "text");
            entries.Add(new Ld04Entry(jurisdiction, topic, text));
            index = cursor;
        }
        return entries;
    }

    private static string ReadTsStringField(string source, ref int index, string key)
    {
        var keyIndex = source.IndexOf(key, index, StringComparison.Ordinal);
        if (keyIndex < 0) throw new InvalidOperationException("Missing LD-04 field " + key);
        var colon = source.IndexOf(':', keyIndex + key.Length);
        if (colon < 0) throw new InvalidOperationException("Missing colon after " + key);
        var quoteIndex = source.IndexOf('\'', colon);
        if (quoteIndex < 0) throw new InvalidOperationException("Missing string after " + key);
        var builder = new StringBuilder();
        var cursor = quoteIndex + 1;
        while (cursor < source.Length && source[cursor] != '\'')
        {
            if (source[cursor] == '\\' && cursor + 1 < source.Length)
            {
                var escaped = source[cursor + 1];
                builder.Append(escaped switch
                {
                    'n' => '\n',
                    'r' => '\r',
                    't' => '\t',
                    'b' => '\b',
                    'f' => '\f',
                    '\\' => '\\',
                    '\'' => '\'',
                    '"' => '"',
                    _ => escaped,
                });
                cursor += 2;
                continue;
            }
            builder.Append(source[cursor]);
            cursor++;
        }
        if (cursor >= source.Length) throw new InvalidOperationException("Unterminated LD-04 string " + key);
        index = cursor + 1;
        return builder.ToString();
    }

    private static string ResolveRepoRoot()
    {
        var configured = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (!string.IsNullOrWhiteSpace(configured)
            && File.Exists(Path.Combine(configured, ContractRelativePath)))
            return configured!;
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null;
             directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, ContractRelativePath)))
                return directory.FullName;
        }
        throw new InvalidOperationException("MHP-NET-095 contract not found; set PROPERTY_REPO_ROOT");
    }
}
