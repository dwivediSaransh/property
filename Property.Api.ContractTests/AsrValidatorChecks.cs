using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-092 checks: exercise the real pure ASR domain types and
// validator against every accepted NET091 request/response/rejection example,
// with closed-envelope classification, exact fixture goldens, verbatim LD-04
// parity against the web source, non-coercion, stamp-duty no-amount rules,
// locale/listing strictness and bounded client-safe errors. No HTTP endpoint,
// identity, persistence, provider or client cutover is exercised here
// (NET093 service, NET094 route and NET095 parity are later slices).
public static class AsrValidatorChecks
{
    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        var repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName,
                "contracts", "api-preview",
                "ASR_VALUATION_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET091 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "ASR_VALUATION_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!;
        var verificationTrust = await File.ReadAllTextAsync(
            Path.Combine(repoRoot, ".property-parity", "apps", "property", "src", "app", "verification-trust.ts"), cancellationToken);

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static bool? RawBool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static int? RawInt(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<int>(out var number) ? number : null;
        static string[] Strings(JsonNode? node) =>
            node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();

        static bool HasNull(JsonObject obj, string key)
        {
            // JSON null is a null JsonNode in System.Text.Json.Nodes, distinct
            // from a missing property; TryGetPropertyValue preserves that difference.
            return obj.TryGetPropertyValue(key, out var node) && node is null;
        }

        // A bounded client-safe message may legitimately contain short tokens
        // ("en" inside "then"). No-echo means the rejected value is not
        // reproduced as a whole token or a distinctive substring; raw substring
        // matching on 2-character values is invalid.
        static bool Echoes(string text, string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 4) return false;
            var tokens = Regex.Split(text, @"[^\p{L}\p{N}]+");
            if (tokens.Any(token => string.Equals(token, value, StringComparison.OrdinalIgnoreCase)))
                return true;
            return value.Length >= 6 && text.Contains(value, StringComparison.OrdinalIgnoreCase);
        }

        static AsrValuationQueryRequest Request(
            string method = "GET",
            string path = AsrValuationLimits.PathAsrValuation,
            string? operation = null,
            string? listingId = AsrValuationLimits.WakadListingId,
            bool listingPresent = true,
            string? lang = null,
            bool langPresent = false,
            IEnumerable<string>? unknown = null) =>
            new(listingId, listingPresent, lang, langPresent, method, path, operation,
                unknown?.ToArray());

        static AsrValuationValidationResult ValidateRequest(
            string method = "GET",
            string path = AsrValuationLimits.PathAsrValuation,
            string? operation = null,
            string? listingId = AsrValuationLimits.WakadListingId,
            bool listingPresent = true,
            string? lang = null,
            bool langPresent = false,
            IEnumerable<string>? unknown = null) =>
            AsrValuationValidator.Validate(Request(
                method, path, operation, listingId, listingPresent, lang, langPresent, unknown));

        static AsrGuidanceValue GuidanceForFixture(string listingId) =>
            AsrValuationFixture.Find(listingId)?.Asr
            ?? throw new InvalidOperationException("missing ASR fixture: " + listingId);

        static AsrValuationProjection Projection(
            string operation, string listingId, string locale, AsrGuidanceValue asr) =>
            AsrValuationProjectionFactory.Create(operation, listingId, locale, asr);

        var webOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        JsonNode ProjectionJson(AsrValuationProjection projection) =>
            JsonNode.Parse(JsonSerializer.Serialize(projection, webOptions))!;

        void CheckDenied(string label, AsrValuationValidationResult result,
            string expectedCode, params string[] rejectedValues)
        {
            Check(!result.Valid && result.Query is null && result.Errors.Count > 0,
                label + " returns only a denied envelope with no projection");
            Check(result.Errors.Count == 1, label + " returns exactly one bounded error");
            foreach (var error in result.Errors)
            {
                Check(error.ClientSafe && error.Code == expectedCode
                      && AsrValuationErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                    label + " uses the closed client-safe code " + expectedCode);
                Check(error.Message == AsrValuationErrorCodes.ClientMessages[error.Code],
                    label + " uses the bounded client-safe message for " + expectedCode);
                Check(error.Status == AsrValuationErrorCodes.Status(expectedCode),
                    label + " carries the contract HTTP status for " + expectedCode);
                Check(new[] { AsrValuationLimits.FieldRequest, AsrValuationLimits.FieldListingId,
                              AsrValuationLimits.FieldLang }.Contains(error.Field, StringComparer.Ordinal),
                    label + " field label comes from the closed set");
                Check(!error.Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains('/') && !error.Message.Contains('\\')
                      && !error.Message.Contains('@') && !error.Message.Contains('<')
                      && !error.Message.Contains('>'),
                    label + " error message carries no diagnostic or private detail");
                foreach (var rejected in rejectedValues)
                    Check(!Echoes(error.Message, rejected) && !Echoes(error.Field, rejected),
                        label + " does not echo the rejected value");
            }
        }

        // ---- Contract identity, boundary and closed vocabulary parity. ----
        Check(RawString(contract["contract"]) == AsrValuationLimits.Contract,
              "NET091 contract identity matches domain constant");
        Check(RawString(contract["story"]) == AsrValuationLimits.ContractStory,
              "contract story is the accepted predecessor MHP-NET-091");
        Check(RawBool(contract["languageNeutral"]) is true
              && RawBool(contract["boundary"]?["runtimeEndpointInThisSlice"]) is false
              && RawBool(contract["boundary"]?["provenanceOnly"]) is true,
              "contract is language-neutral, reserves no endpoint and stays provenance only");
        Check(RawBool(contract["boundary"]?["noLiveIgreAsrClaim"]) is true
              && RawBool(contract["boundary"]?["noOfficialValuationClaim"]) is true
              && RawBool(contract["boundary"]?["noStampDutyComputationOrPaymentClaim"]) is true
              && RawBool(contract["boundary"]?["noTitleApprovalClaim"]) is true
              && RawBool(contract["boundary"]?["noLegalAdviceClaim"]) is true
              && RawBool(contract["boundary"]?["noPriceInferenceClaim"]) is true,
              "contract forbids live e-ASR, official valuation, computation/payment, title, legal and price-inference claims");

        var contractUnits = Strings(contract["closedEnums"]!["AsrGuidanceUnit"]);
        var contractStates = Strings(contract["closedEnums"]!["AsrAvailabilityState"]);
        Check(contractUnits.SequenceEqual(Enum.GetNames<AsrGuidanceUnit>()),
              "AsrGuidanceUnit is exactly the contract's two closed units in order");
        Check(contractStates.SequenceEqual(Enum.GetNames<AsrAvailabilityState>()),
              "AsrAvailabilityState is exactly the contract's three closed states in order");
        Check(AsrGuidanceUnit.INR_PER_CARPET_SQFT.ToString() == contractUnits[0]
              && AsrGuidanceUnit.INR_PER_LAND_SQM.ToString() == contractUnits[1],
              "unit enum member names are the exact wire codes");
        Check(AsrAvailabilityState.AVAILABLE.ToString() == contractStates[0]
              && AsrAvailabilityState.UNAVAILABLE.ToString() == contractStates[1]
              && AsrAvailabilityState.NOT_INDEXED.ToString() == contractStates[2],
              "state enum member names are the exact wire codes");
        Check(AsrValuationWire.Code(AsrGuidanceUnit.INR_PER_CARPET_SQFT) == contractUnits[0]
              && AsrValuationWire.Code(AsrGuidanceUnit.INR_PER_LAND_SQM) == contractUnits[1],
              "unit wire mapping matches closed enum");
        Check(AsrValuationWire.Code(AsrAvailabilityState.AVAILABLE) == contractStates[0]
              && AsrValuationWire.Code(AsrAvailabilityState.UNAVAILABLE) == contractStates[1]
              && AsrValuationWire.Code(AsrAvailabilityState.NOT_INDEXED) == contractStates[2],
              "state wire mapping matches closed enum");
        Check(AsrValuationLimits.SupportedLocales.SequenceEqual(
                  Strings(contract["localePolicy"]!["canonicalLocales"])),
              "supported locales match the contract's canonical en/mr list");

        var contractCodes = Strings(contract["constraints"]!["errorCodes"])
            .OrderBy(code => code, StringComparer.Ordinal).ToArray();
        Check(AsrValuationErrorCodes.All.OrderBy(code => code, StringComparer.Ordinal)
                .SequenceEqual(contractCodes),
              "closed error code set matches contract exactly");
        Check(AsrValuationErrorCodes.ClientMessages.Keys.OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(contractCodes),
              "every closed code has one bounded client-safe message");
        Check(Strings(contract["constraints"]!["pendingHumanGates"])
                .SequenceEqual(AsrValuationLimits.PendingHumanGates),
              "pending human gates match accepted contract order and set");
        Check(Strings(contract["constraints"]!["forbiddenResponseKeys"])
                .SequenceEqual(AsrValuationLimits.ForbiddenResponseKeys),
              "forbidden response keys match contract");
        Check(RawBool(contract["constraints"]?["noEcho"]) is true,
              "contract requires zero input echo");
        Check(contract["operations"]![0]!["nonCoercion"] is JsonArray,
              "ASR operation carries non-coercion rules");

        // Status-code semantics: SOURCE_RIGHTS_DENIED is 403 and UNKNOWN_LISTING_ID
        // is 404; every other closed code is a 400.
        Check(AsrValuationErrorCodes.Status(AsrValuationErrorCodes.SourceRightsDenied) == 403,
              "SOURCE_RIGHTS_DENIED maps to HTTP 403");
        Check(AsrValuationErrorCodes.Status(AsrValuationErrorCodes.UnknownListingId) == 404,
              "UNKNOWN_LISTING_ID maps to HTTP 404");
        foreach (var code in AsrValuationErrorCodes.All.Where(code => code is not (AsrValuationErrorCodes.SourceRightsDenied or AsrValuationErrorCodes.UnknownListingId)))
            Check(AsrValuationErrorCodes.Status(code) == 400,
                  "non-source/non-unknown code " + code + " maps to HTTP 400");

        // Operations: exact methods, paths, query bounds and rejection rules.
        var asrOperation = contract["operations"]![0]!.AsObject();
        var stampOperation = contract["operations"]![1]!.AsObject();
        Check(RawString(asrOperation["id"]) == AsrValuationLimits.OperationGetAsrValuation
              && RawString(asrOperation["method"]) == "GET"
              && RawString(asrOperation["path"]) == AsrValuationLimits.PathAsrValuation,
              "ASR operation id/method/path match the contract");
        Check(RawString(stampOperation["id"]) == AsrValuationLimits.OperationGetStampDutyGuidance
              && RawString(stampOperation["method"]) == "GET"
              && RawString(stampOperation["path"]) == AsrValuationLimits.PathStampDutyGuidance,
              "stamp-duty operation id/method/path match the contract");
        foreach (var operation in new[] { asrOperation, stampOperation })
        {
            var listing = operation["queryParameters"]!["listingId"]!.AsObject();
            Check(RawString(listing["pattern"]) == AsrValuationLimits.ListingIdPattern
                  && RawInt(listing["maxLength"]) == AsrValuationLimits.ListingIdMaxLength
                  && RawBool(listing["required"]) is true,
                "operation listingId pattern, length and required-ness match the contract");
            var lang = operation["queryParameters"]!["lang"]!.AsObject();
            Check(RawString(lang["default"]) == "en"
                  && Strings(lang["allowedAfterNormalization"]).SequenceEqual(AsrValuationLimits.SupportedLocales),
                "operation lang default and allowed values match the contract");
            var validation = Strings(operation["validation"]);
            Check(validation.Length == (RawString(operation["id"]) == AsrValuationLimits.OperationGetAsrValuation ? 7 : 3),
                  "operation validation rule count matches the contract");
            var joined = string.Join("\n", validation);
            if (RawString(operation["id"]) == AsrValuationLimits.OperationGetAsrValuation)
            {
                foreach (var required in new[] { "INVALID_QUERY", "INVALID_LISTING_ID", "INVALID_LOCALE",
                            "UNKNOWN_FIELDS_PRESENT", "PRIVATE_FIELDS_PRESENT", "MUTATION_FIELDS_PRESENT",
                            "SOURCE_RIGHTS_DENIED", "UNKNOWN_LISTING_ID" })
                    Check(joined.Contains(required, StringComparison.Ordinal),
                          "operation validation names closed code " + required);
                Check(joined.Contains("hi-IN", StringComparison.Ordinal),
                      "operation validation rejects hi-IN without broadening");
            }
            else
            {
                Check(joined.Contains("Same strict", StringComparison.Ordinal)
                      && joined.Contains("source-rights", StringComparison.Ordinal),
                    "stamp-duty operation inherits the strict ASR validation rules");
            }
        }

        // ---- Fixtures, LD-04 and stamp-duty constants. ----
        Check(RawString(contract["fixtures"]!["fiscalYear"]) == AsrValuationLimits.FiscalYear
              && RawString(contract["fixtures"]!["effectiveDate"]) == AsrValuationLimits.EffectiveDate,
              "fixture fiscal year and effective date match domain constants");
        var fixtureItems = contract["fixtures"]!["items"]!.AsArray();
        Check(fixtureItems.Count == 3, "contract has exactly three live fixtures");
        var fixtureIds = fixtureItems.Select(item => RawString(item!["id"])!).ToArray();
        Check(fixtureIds.SequenceEqual(AsrValuationLimits.AllowedListingIds),
              "live fixture allow-list matches contract order");
        Check(AsrValuationLimits.AllowedListingIds.Contains(AsrValuationLimits.NotIndexedShapeListingId,
                  StringComparer.Ordinal) is false,
              "contract-shape-only NOT_INDEXED locality is not a live lookup fixture");

        var wakad = fixtureItems[0]!.AsObject();
        var wakadAsr = wakad["asr"]!.AsObject();
        Check(RawString(wakad["label"]) == "Wakad residential apartment (synthetic)"
              && RawString(wakadAsr["state"]) == "AVAILABLE"
              && RawInt(wakadAsr["ratePerUnit"]) == 6850
              && RawString(wakadAsr["unit"]) == "INR_PER_CARPET_SQFT"
              && RawString(wakadAsr["effectiveDate"]) == AsrValuationLimits.EffectiveDate
              && RawString(wakadAsr["fiscalYear"]) == AsrValuationLimits.FiscalYear
              && RawString(wakadAsr["zoneLabel"]) == AsrValuationLimits.WakadZoneLabel
              && RawString(wakadAsr["propertyCategory"]) == AsrValuationLimits.WakadPropertyCategory
              && RawString(wakadAsr["purpose"]) == AsrValuationLimits.GuidancePurpose,
              "Wakad fixture matches the contract exactly at 6850 INR_PER_CARPET_SQFT");

        var hinjawadi = fixtureItems[1]!.AsObject();
        var hinjawadiAsr = hinjawadi["asr"]!.AsObject();
        Check(RawString(hinjawadi["label"]) == "Hinjawadi development plot (synthetic)"
              && RawString(hinjawadiAsr["state"]) == "AVAILABLE"
              && RawInt(hinjawadiAsr["ratePerUnit"]) == 24500
              && RawString(hinjawadiAsr["unit"]) == "INR_PER_LAND_SQM"
              && RawString(hinjawadiAsr["effectiveDate"]) == AsrValuationLimits.EffectiveDate
              && RawString(hinjawadiAsr["fiscalYear"]) == AsrValuationLimits.FiscalYear
              && RawString(hinjawadiAsr["zoneLabel"]) == AsrValuationLimits.HinjawadiZoneLabel
              && RawString(hinjawadiAsr["propertyCategory"]) == AsrValuationLimits.HinjawadiPropertyCategory
              && RawString(hinjawadiAsr["purpose"]) == AsrValuationLimits.GuidancePurpose,
              "Hinjawadi fixture matches the contract exactly at 24500 INR_PER_LAND_SQM");

        var missing = fixtureItems[2]!.AsObject();
        var missingAsr = missing["asr"]!.AsObject();
        Check(RawString(missing["label"]) == "Missing ASR coverage (synthetic)"
              && RawString(missingAsr["state"]) == "UNAVAILABLE"
              && RawString(missingAsr["reason"]) == AsrValuationLimits.MissingCoverageReason
              && HasNull(missingAsr, "ratePerUnit")
              && HasNull(missingAsr, "unit")
              && HasNull(missingAsr, "effectiveDate"),
              "missing-coverage fixture is UNAVAILABLE with the exact reason and null rate/unit/date");

        var notIndexedShape = contract["fixtures"]!["notIndexedShapeExample"]!.AsObject();
        var notIndexedAsr = notIndexedShape["asr"]!.AsObject();
        Check(RawString(notIndexedShape["id"]) == AsrValuationLimits.NotIndexedShapeListingId
              && RawString(notIndexedAsr["state"]) == "NOT_INDEXED"
              && RawString(notIndexedAsr["reason"]) == AsrValuationLimits.NotIndexedReason
              && HasNull(notIndexedAsr, "ratePerUnit")
              && HasNull(notIndexedAsr, "unit")
              && HasNull(notIndexedAsr, "effectiveDate"),
              "NOT_INDEXED contract shape has the exact reason and null rate/unit/date");

        var ld04 = contract["ld04"]!.AsObject();
        var typedLd04 = AsrLd04.PriceIndependence();
        Check(RawString(ld04["id"]) == typedLd04.Id
              && RawString(ld04["jurisdiction"]) == typedLd04.Jurisdiction
              && RawString(ld04["topic"]) == typedLd04.Topic
              && RawString(ld04["english"]) == typedLd04.English
              && RawString(ld04["marathi"]) == typedLd04.Marathi,
              "LD-04 constants match the contract verbatim");
        var ldMatches = Regex.Matches(verificationTrust,
            @"id: 'LD-04'[\s\S]*?text: '(.*?)'", RegexOptions.Singleline);
        Check(ldMatches.Count == 2, "verification-trust.ts contains exactly two LD-04 entries (EN/MR)");
        if (ldMatches.Count == 2)
        {
            Check(ldMatches[0].Groups[1].Value == typedLd04.English,
                  "English LD-04 is byte-identical to verification-trust.ts LEGAL_DISCLAIMERS_EN");
            Check(ldMatches[1].Groups[1].Value == typedLd04.Marathi,
                  "Marathi LD-04 is byte-identical to verification-trust.ts LEGAL_DISCLAIMERS_MR");
        }

        var stamp = contract["stampDuty"]!.AsObject();
        Check(RawBool(stamp["computationPerformed"]) is false
              && RawBool(stamp["amountEmitted"]) is false
              && RawBool(stamp["paymentFacilitated"]) is false
              && HasNull(stamp, "dutyAmount")
              && RawString(stamp["computationAuthority"]) == AsrValuationLimits.ComputationAuthority
              && RawString(stamp["statutoryNote"]) == AsrValuationLimits.StatutoryNote
              && RawString(stamp["noLegalAdvice"]) == AsrValuationLimits.NoLegalAdvice,
              "stamp-duty contract constants match domain no-amount/no-computation rules");

        // ---- Replay every accepted exactExamples request and response. ----
        var examples = contract["exactExamples"]!.AsArray();
        int requestValidCount = 0, requestRejectCount = 0, responseCount = 0;
        foreach (var exampleNode in examples)
        {
            var example = exampleNode!.AsObject();
            var id = RawString(example["id"])!;
            var direction = RawString(example["direction"]);
            var expect = example["expect"]!.AsObject();
            var payload = example["payload"]!.AsObject();
            var operation = RawString(example["op"])!;

            if (direction == "request")
            {
                var query = payload["query"]!.AsObject();
                var listingNode = query["listingId"];
                bool listingPresent = listingNode is not null;
                string? listing = listingNode is JsonValue lv && lv.TryGetValue<string>(out var lt) ? lt : null;
                var langNode = query["lang"];
                bool langPresent = langNode is not null;
                string? lang = langNode is JsonValue lv2 && lv2.TryGetValue<string>(out var lt2) ? lt2 : null;
                var unknown = query.Select(item => item.Key)
                    .Where(key => key is not ("listingId" or "lang")).ToArray();
                var result = AsrValuationValidator.Validate(new AsrValuationQueryRequest(
                    listing, listingPresent, lang, langPresent,
                    RawString(payload["method"])!, RawString(payload["path"])!, operation, unknown));

                if (RawBool(expect["valid"]) is true)
                {
                    requestValidCount++;
                    Check(result.Valid && result.Errors.Count == 0 && result.Query is not null,
                          "accepted request example validates: " + id);
                    Check(result.Query!.ListingId == listing
                          && result.Query.Operation == operation
                          && result.Query.Provenance.NotLive
                          && result.Query.Provenance.SourceRightsStatus == AsrValuationLimits.SourceRightsNotApproved,
                          "accepted request example yields the validated fixture and synthetic provenance: " + id);
                    Check(result.Query.Locale == (langPresent ? lang!.Trim().ToLowerInvariant() : "en"),
                          "accepted request example normalizes locale: " + id);
                }
                else
                {
                    requestRejectCount++;
                    var expectedCode = RawString(expect["errorCode"])!;
                    var offending = expectedCode == AsrValuationErrorCodes.InvalidLocale
                        ? lang ?? string.Empty
                        : listing ?? string.Empty;
                    var rejected = expect.ContainsKey("method")
                        ? new[] { offending, RawString(payload["method"])! }
                        : new[] { offending };
                    CheckDenied("rejected example " + id, result, expectedCode, rejected);
                    Check(result.Errors[0].Status == RawInt(expect["status"]),
                          "rejected example " + id + " uses the contract status");
                    Check(RawBool(expect["noEcho"]) is true,
                          "rejected example " + id + " requires no echo");
                    if (expect.ContainsKey("method"))
                        Check(RawString(payload["method"]) == RawString(expect["method"]),
                              "rejected example " + id + " records the unsupported method");
                }
            }
            else
            {
                responseCount++;
                var listingId = RawString(payload["listingId"])!;
                var locale = RawString(payload["locale"])!;
                var asr = listingId == AsrValuationLimits.NotIndexedShapeListingId
                    ? AsrValuationFixture.NotIndexedShape()
                    : GuidanceForFixture(listingId);
                var projection = Projection(operation, listingId, locale, asr);
                var actual = ProjectionJson(projection);
                Check(JsonNode.DeepEquals(actual, payload),
                      "response example matches the domain projection exactly: " + id);
                Check(RawString(payload["provenance"]!["kind"]) == AsrValuationLimits.SyntheticProvenanceKind
                      && RawBool(payload["provenance"]!["notLive"]) is true
                      && RawString(payload["provenance"]!["sourceRightsStatus"]) == AsrValuationLimits.SourceRightsNotApproved,
                      "response example carries synthetic not-live provenance: " + id);
                Check(Strings(payload["pendingHumanGates"])
                        .All(gate => AsrValuationLimits.PendingHumanGates.Contains(gate, StringComparer.Ordinal)),
                      "response example gates come from the closed set: " + id);
                if (operation == AsrValuationLimits.OperationGetStampDutyGuidance)
                {
                    var stampGuidance = payload["stampDutyGuidance"]!.AsObject();
                    Check(RawString(stampGuidance["state"]) == RawString(payload["asr"]!["state"])
                          && HasNull(stampGuidance, "dutyAmount")
                          && RawBool(stampGuidance["computationPerformed"]) is false
                          && RawString(stampGuidance["currency"]) == "INR"
                          && RawString(stampGuidance["computationAuthority"]) == AsrValuationLimits.ComputationAuthority,
                          "stamp example mirrors ASR state with null amount and no computation: " + id);
                    Check(payload["disclosures"]!.AsObject().ContainsKey("stampDuty"),
                          "stamp example includes the disclosure stamp-duty block: " + id);
                }
                else
                {
                    Check(!payload.AsObject().ContainsKey("stampDutyGuidance"),
                          "ASR example carries no stamp-duty guidance: " + id);
                    Check(!payload["disclosures"]!.AsObject().ContainsKey("stampDuty"),
                          "ASR example carries no stamp-duty disclosure block: " + id);
                }
                var serialized = payload.ToJsonString();
                foreach (var forbidden in AsrValuationLimits.ForbiddenResponseKeys)
                    Check(!serialized.Contains("\"" + forbidden + "\"", StringComparison.Ordinal),
                          "response example carries no forbidden key " + forbidden + ": " + id);
            }
        }
        Check(requestValidCount == 3 && requestRejectCount == 11 && responseCount == 7,
              "every accepted NET091 request/response example was exercised (3 valid, 11 rejected, 7 responses)");

        // ---- Explicit positive acceptance and locale normalization. ----
        foreach (var fixture in AsrValuationFixture.All)
        {
            var accepted = ValidateRequest(listingId: fixture.ListingId);
            Check(accepted.Valid && accepted.Query!.ListingId == fixture.ListingId
                  && accepted.Query.Locale == "en"
                  && accepted.Query.Operation == AsrValuationLimits.OperationGetAsrValuation,
                  "live fixture accepted with default locale: " + fixture.ListingId);
        }
        foreach (var nonCanonicalLocale in new[] { "EN", "MR", "En", " en", "en ", " en " })
            CheckDenied("non-canonical locale rejected without mapping: " + nonCanonicalLocale,
                ValidateRequest(lang: nonCanonicalLocale, langPresent: true),
                AsrValuationErrorCodes.InvalidLocale, nonCanonicalLocale);
        Check(ValidateRequest(lang: "en", langPresent: true).Query!.Locale == "en"
              && ValidateRequest(lang: "mr", langPresent: true).Query!.Locale == "mr",
              "canonical locales are accepted exactly and preserve the contract value");
        Check(ValidateRequest(path: AsrValuationLimits.PathStampDutyGuidance,
                operation: AsrValuationLimits.OperationGetStampDutyGuidance).Query!.Operation
                  == AsrValuationLimits.OperationGetStampDutyGuidance,
              "stamp-duty operation is accepted for its own path");
        Check(ValidateRequest(operation: null).Query!.Operation
                  == AsrValuationLimits.OperationGetAsrValuation,
              "omitted operation defaults to the path's ASR operation");

        // ---- Explicit negative / malformed / hostile rejection. ----
        string[] malformedListingIds =
        [
            "synthetic wakad!/../etc", new string('a', 65),
            " synthetic-wakad-apartment", "synthetic-wakad-apartment ",
            "-synthetic-wakad-apartment", "_synthetic-wakad-apartment",
            "synthetic.wakad", "synthetic/wakad", "synthetic%20wakad",
            "synthetic-wakad-apartment\n", "synthetic-wakad-apartment\u0000",
            "javascript:alert(1)", "<script>alert(1)</script>",
            "synthetic-wakad-apartment'; DROP TABLE--", "ünicode-listing",
            "synthetic-wakad-apartment?", "synthetic-wakad-apartment#frag",
            "synthetic-wakad-apartment&x=1",
        ];
        foreach (var bad in malformedListingIds)
            CheckDenied("malformed listing rejected: " + bad,
                ValidateRequest(listingId: bad), AsrValuationErrorCodes.InvalidListingId, bad);
        CheckDenied("missing listingId rejected", ValidateRequest(listingPresent: false),
            AsrValuationErrorCodes.InvalidQuery);
        CheckDenied("blank listingId rejected", ValidateRequest(listingId: "   ", listingPresent: true),
            AsrValuationErrorCodes.InvalidQuery);
        CheckDenied("non-string listingId rejected", ValidateRequest(listingId: null, listingPresent: true),
            AsrValuationErrorCodes.InvalidQuery);
        CheckDenied("well-formed unknown listing is a safe 404",
            ValidateRequest(listingId: "synthetic-not-in-index"),
            AsrValuationErrorCodes.UnknownListingId, "synthetic-not-in-index");
        CheckDenied("contract-shape-only NOT_INDEXED locality is not a live fixture",
            ValidateRequest(listingId: AsrValuationLimits.NotIndexedShapeListingId),
            AsrValuationErrorCodes.UnknownListingId, AsrValuationLimits.NotIndexedShapeListingId);

        // Only exact lowercase en/mr are canonical: casing and whitespace are
        // never normalised, so EN/MR/" en"/"en " are rejected rather than mapped.
        foreach (var badLocale in new[] { "hi-IN", "en-IN", "mr-IN", "hi", "ta", "en_US",
            "", "   ", "<b>", "en-IN-extra", "e", "english", "mr-IN-x",
            "EN", "MR", "En", " en", "en ", " en " })
            CheckDenied("unsupported locale rejected: " + badLocale,
                ValidateRequest(lang: badLocale, langPresent: true),
                AsrValuationErrorCodes.InvalidLocale, badLocale);
        CheckDenied("null request rejected", AsrValuationValidator.Validate(null),
            AsrValuationErrorCodes.InvalidQuery);

        foreach (var method in new[] { "POST", "PUT", "DELETE", "PATCH", "HEAD", "OPTIONS", "TRACE", "", "get" })
            CheckDenied("non-GET method rejected: " + method,
                ValidateRequest(method: method),
                AsrValuationErrorCodes.InvalidQuery, method);
        foreach (var path in new[] { "/property/preview/valuation/asr/", "/property/preview/valuation/stamp-duty/",
            "/property/preview/valuation", "/property/preview/valuation", "/other/asr", "" })
            CheckDenied("unsupported path rejected: " + path,
                ValidateRequest(path: path),
                AsrValuationErrorCodes.InvalidQuery, path);
        CheckDenied("operation/path disagreement rejected (ASR path, stamp operation)",
            ValidateRequest(path: AsrValuationLimits.PathAsrValuation,
                operation: AsrValuationLimits.OperationGetStampDutyGuidance),
            AsrValuationErrorCodes.InvalidQuery);
        CheckDenied("operation/path disagreement rejected (stamp path, ASR operation)",
            ValidateRequest(path: AsrValuationLimits.PathStampDutyGuidance,
                operation: AsrValuationLimits.OperationGetAsrValuation),
            AsrValuationErrorCodes.InvalidQuery);

        string[] unknownFields = ["foo", "totallyUnknownField", "", "listingId", "lang", "method", "path", "operation"];
        foreach (var field in unknownFields)
            CheckDenied("unknown/envelope-duplicate field rejected: " + field,
                ValidateRequest(unknown: [field]),
                AsrValuationErrorCodes.UnknownFieldsPresent, field);
        string[] privateFields = ["email", "phone", "ownerName", "aadhaar", "documentImage",
            "buyerEmail", "contactPhone", "identityNumber"];
        foreach (var field in privateFields)
            CheckDenied("private field rejected: " + field,
                ValidateRequest(unknown: [field]),
                AsrValuationErrorCodes.PrivateFieldsPresent, field);
        string[] mutationFields = ["write", "approved", "verified", "titleVerified", "clearTitle",
            "zoneCode", "area", "areaSqFt", "ratePerUnit"];
        foreach (var field in mutationFields)
            CheckDenied("mutation/area/rate field rejected: " + field,
                ValidateRequest(unknown: [field]),
                AsrValuationErrorCodes.MutationFieldsPresent, field);
        string[] sourceRightsFields = ["sourceRightsStatus", "certifiedOfficialRate", "officialIgreAsr",
            "licensedIgreData", "certifiedRate", "governmentVerifiedRate"];
        foreach (var field in sourceRightsFields)
            CheckDenied("source-rights assertion rejected: " + field,
                ValidateRequest(unknown: [field]),
                AsrValuationErrorCodes.SourceRightsDenied, field);
        CheckDenied("source-rights assertion wins over private-field classification",
            ValidateRequest(unknown: ["email", "sourceRightsStatus"]),
            AsrValuationErrorCodes.SourceRightsDenied, "sourceRightsStatus", "email");
        CheckDenied("source-rights assertion wins over mutation-field classification",
            ValidateRequest(unknown: ["write", "certifiedOfficialRate"]),
            AsrValuationErrorCodes.SourceRightsDenied, "certifiedOfficialRate");

        CheckDenied("oversized listingId rejected",
            ValidateRequest(listingId: new string('a', AsrValuationLimits.ListingIdMaxLength + 1)),
            AsrValuationErrorCodes.InvalidListingId);
        CheckDenied("oversized locale rejected",
            ValidateRequest(lang: new string('a', AsrValuationLimits.MaxTextLength + 1), langPresent: true),
            AsrValuationErrorCodes.InvalidLocale);
        CheckDenied("too many unknown fields rejected",
            ValidateRequest(unknown: Enumerable.Range(0, AsrValuationLimits.MaxUnknownFields + 1)
                .Select(i => "field" + i).ToArray()),
            AsrValuationErrorCodes.UnknownFieldsPresent);
        CheckDenied("oversized unknown key rejected",
            ValidateRequest(unknown: [new string('k', AsrValuationLimits.MaxTextLength + 1)]),
            AsrValuationErrorCodes.UnknownFieldsPresent);

        // ---- Closed envelope and non-echo on every denial. ----
        foreach (var code in AsrValuationErrorCodes.All)
        {
            var probe = code switch
            {
                AsrValuationErrorCodes.InvalidQuery => ValidateRequest(listingPresent: false),
                AsrValuationErrorCodes.InvalidListingId => ValidateRequest(listingId: "bad id"),
                AsrValuationErrorCodes.InvalidLocale => ValidateRequest(lang: "fr-FR", langPresent: true),
                AsrValuationErrorCodes.UnknownFieldsPresent => ValidateRequest(unknown: ["foo"]),
                AsrValuationErrorCodes.PrivateFieldsPresent => ValidateRequest(unknown: ["email"]),
                AsrValuationErrorCodes.MutationFieldsPresent => ValidateRequest(unknown: ["write"]),
                AsrValuationErrorCodes.SourceRightsDenied => ValidateRequest(unknown: ["sourceRightsStatus"]),
                _ => ValidateRequest(listingId: "synthetic-not-in-index"),
            };
            CheckDenied("closed code probe " + code, probe, code);
        }

        // ---- Determinism, non-coercion and JSON shape. ----
        var first = ValidateRequest(listingId: AsrValuationLimits.HinjawadiListingId, lang: "mr", langPresent: true);
        var second = ValidateRequest(listingId: AsrValuationLimits.HinjawadiListingId, lang: "mr", langPresent: true);
        Check(first.Valid && second.Valid && first.Query!.ListingId == second.Query!.ListingId
              && first.Query.Locale == second.Query.Locale && first.Query.Operation == second.Query.Operation,
              "identical validated input yields an identical accepted query");
        var projectionA = Projection(AsrValuationLimits.OperationGetAsrValuation,
            AsrValuationLimits.HinjawadiListingId, "mr", GuidanceForFixture(AsrValuationLimits.HinjawadiListingId));
        var projectionB = Projection(AsrValuationLimits.OperationGetAsrValuation,
            AsrValuationLimits.HinjawadiListingId, "mr", GuidanceForFixture(AsrValuationLimits.HinjawadiListingId));
        Check(JsonNode.DeepEquals(ProjectionJson(projectionA), ProjectionJson(projectionB)),
              "identical validated input yields an identical projection (determinism)");

        foreach (var fixture in AsrValuationFixture.All)
        {
            var asr = fixture.Asr;
            asr.Validate();
            Check(true, "fixture guidance validates: " + fixture.ListingId);
            if (asr.State == AsrAvailabilityState.AVAILABLE)
            {
                Check(asr.RatePerUnit is > 0m && asr.Unit is not null,
                    "AVAILABLE fixture has a finite positive rate and unit: " + fixture.ListingId);
                Check(asr.EffectiveDate == AsrValuationLimits.EffectiveDate
                      && asr.FiscalYear == AsrValuationLimits.FiscalYear,
                    "AVAILABLE fixture carries the contract date and fiscal year: " + fixture.ListingId);
            }
            else
            {
                Check(asr.RatePerUnit is null && asr.Unit is null && asr.EffectiveDate is null
                      && !string.IsNullOrWhiteSpace(asr.Reason),
                    "UNAVAILABLE/NOT_INDEXED fixture has null rate/unit/date and a reason: " + fixture.ListingId);
            }
            foreach (var operation in new[] { AsrValuationLimits.OperationGetAsrValuation,
                                               AsrValuationLimits.OperationGetStampDutyGuidance })
            {
                var projection = Projection(operation, fixture.ListingId, "en", asr);
                var json = ProjectionJson(projection);
                var serialized = json.ToJsonString();
                foreach (var forbidden in AsrValuationLimits.ForbiddenResponseKeys)
                    Check(!serialized.Contains("\"" + forbidden + "\"", StringComparison.Ordinal),
                          "projection carries no forbidden key " + forbidden + ": " + fixture.ListingId);
                var stampGuidance = projection.StampDutyGuidance;
                if (projection.IsStampDutyOperation)
                {
                    Check(stampGuidance is not null && stampGuidance.IsMirrorOf(asr)
                          && stampGuidance.DutyAmount is null && !stampGuidance.ComputationPerformed,
                        "stamp guidance mirrors ASR with null amount and no computation: " + fixture.ListingId);
                }
                else
                {
                    Check(stampGuidance is null, "ASR projection carries no stamp guidance: " + fixture.ListingId);
                }
            }
        }

        var unavailableProjection = Projection(AsrValuationLimits.OperationGetAsrValuation,
            AsrValuationLimits.MissingCoverageListingId, "en",
            GuidanceForFixture(AsrValuationLimits.MissingCoverageListingId));
        var unavailableJson = ProjectionJson(unavailableProjection);
        var unavailableAsr = unavailableJson["asr"]!.AsObject();
        Check(RawString(unavailableAsr["state"]) == "UNAVAILABLE"
              && HasNull(unavailableAsr, "ratePerUnit")
              && HasNull(unavailableAsr, "unit")
              && HasNull(unavailableAsr, "effectiveDate"),
            "missing-coverage projection emits null rate/unit/date, never zero");
        Check(!unavailableJson.ToJsonString().Contains("\"ratePerUnit\":0", StringComparison.Ordinal),
              "missing-coverage projection never emits a zero rate");

        var notIndexedProjection = Projection(AsrValuationLimits.OperationGetAsrValuation,
            AsrValuationLimits.NotIndexedShapeListingId, "en", AsrValuationFixture.NotIndexedShape());
        Check(notIndexedProjection.Asr.State == AsrAvailabilityState.NOT_INDEXED
              && notIndexedProjection.Asr.RatePerUnit is null
              && notIndexedProjection.Asr.Unit is null && notIndexedProjection.Asr.EffectiveDate is null,
            "NOT_INDEXED projection carries nulls and is distinct from UNAVAILABLE");
        Check(notIndexedProjection.Asr.State != unavailableProjection.Asr.State,
              "NOT_INDEXED and UNAVAILABLE are distinct coverage states");

        // Exact JSON key sets for the wire shape (nulls omitted only where the
        // contract omits them; unavailable rate/unit/date are explicit nulls).
        var asrAvailableKeys = ProjectionJson(projectionA)
            ["asr"]!.AsObject().Select(item => item.Key).OrderBy(key => key, StringComparer.Ordinal).ToArray();
        Check(asrAvailableKeys.SequenceEqual(new[] { "effectiveDate", "fiscalYear", "purpose",
                "propertyCategory", "ratePerUnit", "state", "unit", "zoneLabel" }.OrderBy(key => key, StringComparer.Ordinal)),
            "AVAILABLE guidance JSON has exactly the contract's available keys");
        var unavailableKeys = unavailableJson["asr"]!.AsObject().Select(item => item.Key)
            .OrderBy(key => key, StringComparer.Ordinal).ToArray();
        Check(unavailableKeys.SequenceEqual(new[] { "effectiveDate", "ratePerUnit", "reason", "state", "unit" }
            .OrderBy(key => key, StringComparer.Ordinal)),
            "UNAVAILABLE guidance JSON has exactly the contract's unavailable keys");
        Check(ProjectionJson(projectionA).AsObject().Select(item => item.Key).OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(new[] { "asr", "currency", "disclosures", "locale", "operation", "pendingHumanGates",
                    "provenance", "units", "listingId" }.OrderBy(key => key, StringComparer.Ordinal)),
            "ASR projection JSON top-level keys are exactly the contract's envelope");
        Check(ProjectionJson(Projection(AsrValuationLimits.OperationGetStampDutyGuidance,
                AsrValuationLimits.WakadListingId, "en", GuidanceForFixture(AsrValuationLimits.WakadListingId)))
            .AsObject().ContainsKey("stampDutyGuidance"),
            "stamp-duty projection JSON carries the top-level stampDutyGuidance");
        Check(!ProjectionJson(projectionA).AsObject().ContainsKey("stampDutyGuidance"),
            "ASR projection JSON omits stampDutyGuidance");
        var stampProjection = Projection(AsrValuationLimits.OperationGetStampDutyGuidance,
            AsrValuationLimits.WakadListingId, "en", GuidanceForFixture(AsrValuationLimits.WakadListingId));
        var stampJson = ProjectionJson(stampProjection);
        Check(stampJson["stampDutyGuidance"]!.AsObject().Select(item => item.Key).OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(new[] { "computationAuthority", "computationPerformed", "currency",
                    "dutyAmount", "notice", "state" }.OrderBy(key => key, StringComparer.Ordinal)),
            "stampDutyGuidance JSON has exactly the contract's keys with null dutyAmount");
        Check(stampJson["disclosures"]!.AsObject().ContainsKey("stampDuty")
              && stampJson["disclosures"]!["stampDuty"]!.AsObject().Select(item => item.Key)
                    .OrderBy(key => key, StringComparer.Ordinal)
                    .SequenceEqual(new[] { "computationAuthority", "computationNotice", "paymentNotice" }
                        .OrderBy(key => key, StringComparer.Ordinal)),
            "stamp disclosures include exactly the computation/payment/authority block");

        // ---- Domain invariants: no zero/negative/non-finite path, fail closed. ----
        CheckThrows<ArgumentException>("zero rate rejected at domain construction",
            () => AsrGuidanceValue.Available(0m, AsrGuidanceUnit.INR_PER_CARPET_SQFT,
                AsrValuationLimits.EffectiveDate, AsrValuationLimits.FiscalYear,
                AsrValuationLimits.WakadZoneLabel, AsrValuationLimits.WakadPropertyCategory,
                AsrValuationLimits.GuidancePurpose));
        CheckThrows<ArgumentException>("negative rate rejected at domain construction",
            () => AsrGuidanceValue.Available(-1m, AsrGuidanceUnit.INR_PER_LAND_SQM,
                AsrValuationLimits.EffectiveDate, AsrValuationLimits.FiscalYear,
                AsrValuationLimits.WakadZoneLabel, AsrValuationLimits.WakadPropertyCategory,
                AsrValuationLimits.GuidancePurpose));
        CheckThrows<ArgumentException>("blank effective date rejected at domain construction",
            () => AsrGuidanceValue.Available(6850m, AsrGuidanceUnit.INR_PER_CARPET_SQFT,
                "", AsrValuationLimits.FiscalYear, AsrValuationLimits.WakadZoneLabel,
                AsrValuationLimits.WakadPropertyCategory, AsrValuationLimits.GuidancePurpose));
        CheckThrows<InvalidOperationException>("hand-built AVAILABLE with null metadata fails closed",
            () => new AsrGuidanceValue(AsrAvailabilityState.AVAILABLE, 6850m,
                AsrGuidanceUnit.INR_PER_CARPET_SQFT, AsrValuationLimits.EffectiveDate,
                null, null, null, null, null).Validate());
        CheckThrows<InvalidOperationException>("hand-built UNAVAILABLE with a non-null rate fails closed",
            () => new AsrGuidanceValue(AsrAvailabilityState.UNAVAILABLE, 0m, null, null, null, null, null, null,
                AsrValuationLimits.MissingCoverageReason).Validate());
        CheckThrows<ArgumentException>("blank unavailable reason rejected at domain construction",
            () => AsrGuidanceValue.Unavailable("  "));
        CheckThrows<InvalidOperationException>("stamp guidance with a non-null amount fails closed",
            () => new AsrStampDutyGuidance(AsrAvailabilityState.AVAILABLE, 0m, "INR", false,
                AsrValuationLimits.ComputationAuthority, AsrValuationLimits.StampDutyNotice).Validate());
        CheckThrows<InvalidOperationException>("stamp guidance with computation enabled fails closed",
            () => new AsrStampDutyGuidance(AsrAvailabilityState.AVAILABLE, null, "INR", true,
                AsrValuationLimits.ComputationAuthority, AsrValuationLimits.StampDutyNotice).Validate());
        CheckThrows<InvalidOperationException>("units with a non-closed currency fail closed",
            () => new AsrUnits("USD", new[] { AsrGuidanceUnit.INR_PER_CARPET_SQFT,
                AsrGuidanceUnit.INR_PER_LAND_SQM }, AsrValuationLimits.AreaBasisNote).Validate());
        CheckThrows<ArgumentOutOfRangeException>("undefined unit wire code throws instead of defaulting",
            () => AsrValuationWire.Code((AsrGuidanceUnit)999));
        CheckThrows<ArgumentOutOfRangeException>("undefined state wire code throws instead of defaulting",
            () => AsrValuationWire.Code((AsrAvailabilityState)999));
        CheckThrows<ArgumentException>("projection factory rejects an unknown operation",
            () => AsrValuationProjectionFactory.Create("GET_OTHER", "synthetic-wakad-apartment", "en",
                GuidanceForFixture(AsrValuationLimits.WakadListingId)));
        CheckThrows<ArgumentException>("projection factory rejects a blank listingId",
            () => AsrValuationProjectionFactory.Create(AsrValuationLimits.OperationGetAsrValuation,
                "   ", "en", GuidanceForFixture(AsrValuationLimits.WakadListingId)));
        CheckThrows<InvalidOperationException>("ASR projection cannot carry stamp-duty guidance",
            () => new AsrValuationProjection(
                AsrValuationLimits.OperationGetAsrValuation,
                AsrValuationLimits.WakadListingId, "en",
                AsrValuationProvenance.Synthetic(), "INR", AsrUnits.Synthetic(),
                GuidanceForFixture(AsrValuationLimits.WakadListingId), AsrDisclosures.Create(false),
                AsrValuationLimits.PendingHumanGates,
                AsrStampDutyGuidance.For(GuidanceForFixture(AsrValuationLimits.WakadListingId))).Validate());

        // ---- Fixture lookup and closed-enum helpers. ----
        Check(AsrValuationFixture.Find(AsrValuationLimits.WakadListingId)?.Asr.RatePerUnit == 6850m
              && AsrValuationFixture.Find(AsrValuationLimits.HinjawadiListingId)?.Asr.RatePerUnit == 24500m
              && AsrValuationFixture.Find(AsrValuationLimits.MissingCoverageListingId)?.Asr.State == AsrAvailabilityState.UNAVAILABLE,
            "fixture lookup returns the exact rates/state for the three live fixtures");
        Check(AsrValuationFixture.Find(AsrValuationLimits.NotIndexedShapeListingId) is null,
              "fixture lookup does not treat the contract-shape NOT_INDEXED locality as live");
        Check(Enum.GetNames<AsrGuidanceUnit>().Length == 2 && Enum.GetNames<AsrAvailabilityState>().Length == 3,
              "enum member counts are closed at two units and three states");

        void CheckThrows<TException>(string label, Action action) where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException)
            {
                checks++;
                Console.WriteLine("PASS " + label);
                return;
            }
            throw new InvalidOperationException("Expected " + typeof(TException).Name + ": " + label);
        }

        Console.WriteLine($"{checks} ASR validator/domain checks passed");
        return checks;
    }
}
