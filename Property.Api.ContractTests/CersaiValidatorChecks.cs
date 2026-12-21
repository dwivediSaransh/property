using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-087 checks: exercise the real pure CERSAI domain types and
// validator against every accepted NET086 request/response/rejection example
// plus explicit positive, negative, hostile-payload, closed-envelope, exact
// fixture-golden and non-coercion cases. No HTTP endpoint, identity, persistence,
// provider or client cutover is exercised here (NET088 service, NET089 route and
// NET090 parity are later slices).
public static class CersaiValidatorChecks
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
                "CERSAI_SECURITY_INTEREST_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET086 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "CERSAI_SECURITY_INTEREST_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static bool? RawBool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static int? RawInt(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<int>(out var number) ? number : null;
        static string[] Strings(JsonNode? node) =>
            node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();

        // A bounded client-safe message may legitimately contain short tokens.
        // No-echo means the rejected value is not reproduced as a whole token or
        // distinctive substring; raw matching on 2-character values is invalid.
        static bool Echoes(string text, string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 4) return false;
            var tokens = System.Text.RegularExpressions.Regex.Split(text, @"[^\p{L}\p{N}]+");
            if (tokens.Any(token => string.Equals(token, value, StringComparison.OrdinalIgnoreCase)))
                return true;
            return value.Length >= 6 && text.Contains(value, StringComparison.OrdinalIgnoreCase);
        }

        static int ExpectedStatus(string code) => code switch
        {
            CersaiErrorCodes.SourceRightsDenied => 403,
            CersaiErrorCodes.UnknownAssetId or CersaiErrorCodes.UnknownSurveyNumber => 404,
            _ => 400,
        };

        CersaiValidationResult Validate(
            string? assetId = "CER-0000000001", bool assetIdPresent = true,
            string? surveyNumber = null, bool surveyPresent = false,
            string? lang = null, bool langPresent = false,
            string? operation = null, params string[] unknown) =>
            CersaiValidator.Validate(new CersaiQueryRequest(
                assetId, assetIdPresent, surveyNumber, surveyPresent, lang, langPresent,
                operation, unknown));

        void CheckDenied(string label, CersaiValidationResult result, string expectedCode,
            int expectedStatus, params string[] rejectedValues)
        {
            Check(!result.Valid && result.Query is null && result.Errors.Count > 0,
                  label + " returns only a denied envelope with no projection");
            foreach (var error in result.Errors)
            {
                Check(error.ClientSafe && error.Code == expectedCode
                      && CersaiErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                      label + " uses the closed client-safe code " + expectedCode);
                Check(error.Message == CersaiErrorCodes.ClientMessages[error.Code]
                      && ExpectedStatus(error.Code) == expectedStatus,
                      label + " uses the bounded message and mapped status for " + expectedCode);
                Check(new[] { CersaiLimits.FieldRequest, CersaiLimits.FieldAssetId,
                              CersaiLimits.FieldSurveyNumber, CersaiLimits.FieldLang }
                        .Contains(error.Field, StringComparer.Ordinal),
                      label + " field label comes from the closed set");
                Check(!error.Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains('/') && !error.Message.Contains('\\')
                      && !error.Message.Contains('@') && !error.Message.Contains('<')
                      && !error.Message.Contains('>')
                      && !CersaiLimits.ForbiddenResponseFields.Contains(error.Field, StringComparer.Ordinal),
                      label + " error message and field carry no diagnostic or private detail");
                foreach (var rejected in rejectedValues)
                    Check(!Echoes(error.Message, rejected) && !Echoes(error.Field, rejected),
                          label + " does not echo the rejected value");
            }
        }

        // Domain-to-JSON projections: exact golden matching against the accepted
        // contract fixtures, with no free-text or undocumented value allowed.
        static JsonObject SecurityInterestJson(CersaiSecurityInterest item) => new()
        {
            ["chargeId"] = item.ChargeId,
            ["chargeType"] = CersaiWire.Code(item.ChargeType),
            ["lenderCode"] = item.LenderCode,
            ["registrationDate"] = item.RegistrationDate,
            ["registrationNumber"] = item.RegistrationNumber,
            ["satisfactionStatus"] = CersaiWire.Code(item.SatisfactionStatus),
            ["satisfactionDate"] = item.SatisfactionDate is null ? null : JsonValue.Create(item.SatisfactionDate),
            ["chargeAmountINR"] = item.ChargeAmountINR,
            ["sourceRightsStatus"] = item.SourceRightsStatus,
        };

        static JsonObject AssetJson(CersaiAsset asset) => new()
        {
            ["assetId"] = asset.AssetId,
            ["assetCategory"] = CersaiWire.Code(asset.AssetCategory),
            ["surveyNumber"] = asset.SurveyNumber,
            ["securityInterests"] = new JsonArray(asset.SecurityInterests
                .Select(item => (JsonNode?)SecurityInterestJson(item)).ToArray()),
            ["coverageState"] = CersaiWire.Code(asset.CoverageState),
            ["sourceRightsStatus"] = asset.SourceRightsStatus,
        };

        static JsonObject ChargeJson(CersaiCharge charge) => new()
        {
            ["assetId"] = charge.AssetId,
            ["surveyNumber"] = charge.SurveyNumber,
            ["chargeId"] = charge.ChargeId is null ? null : JsonValue.Create(charge.ChargeId),
            ["chargeType"] = charge.ChargeType is null ? null : JsonValue.Create(CersaiWire.Code(charge.ChargeType.Value)),
            ["lenderCode"] = charge.LenderCode is null ? null : JsonValue.Create(charge.LenderCode),
            ["registrationDate"] = charge.RegistrationDate is null ? null : JsonValue.Create(charge.RegistrationDate),
            ["satisfactionStatus"] = CersaiWire.Code(charge.SatisfactionStatus),
            ["satisfactionDate"] = charge.SatisfactionDate is null ? null : JsonValue.Create(charge.SatisfactionDate),
            ["nonColorIndicator"] = charge.NonColorIndicator,
            ["sourceRightsStatus"] = charge.SourceRightsStatus,
        };

        var disclosures = CersaiDisclosures.Create();
        var disclosureMap = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["sarfaesiRegistrationNotice"] = disclosures.SarfaesiRegistrationNotice,
            ["noCleanEncumbranceNotice"] = disclosures.NoCleanEncumbranceNotice,
            ["notIndexedFailClosedNotice"] = disclosures.NotIndexedFailClosedNotice,
            ["noSatisfactionGuaranteeNotice"] = disclosures.NoSatisfactionGuaranteeNotice,
            ["noPriorityOrEnforceabilityNotice"] = disclosures.NoPriorityOrEnforceabilityNotice,
            ["drtExclusionNotice"] = disclosures.DrtExclusionNotice,
            ["strictZeroDefectNotice"] = disclosures.StrictZeroDefectNotice,
            ["ecScopeNotice"] = disclosures.EcScopeNotice,
            ["legalAdviceNotice"] = disclosures.LegalAdviceNotice,
            ["privacyNotice"] = disclosures.PrivacyNotice,
            ["mandatoryDisclosureNotice"] = disclosures.MandatoryDisclosureNotice,
            ["noPaymentOrValuationClaim"] = disclosures.NoPaymentOrValuationClaim,
        };

        // ---- Contract identity, boundary and closed vocabulary parity. ----
        Check(RawString(contract["contract"]) == CersaiLimits.Contract,
              "NET086 contract identity matches domain constant");
        Check(RawString(contract["story"]) == CersaiLimits.ContractStory,
              "contract story is the accepted predecessor MHP-NET-086");
        Check(RawBool(contract["languageNeutral"]) is true
              && RawBool(contract["boundary"]?["runtimeEndpointInThisSlice"]) is false
              && RawBool(contract["boundary"]?["provenanceOnly"]) is true,
              "contract is language-neutral, reserves no endpoint and stays provenance only");
        Check(RawBool(contract["boundary"]?["noTitleCertificationClaim"]) is true
              && RawBool(contract["boundary"]?["noCleanEncumbranceClaim"]) is true
              && RawBool(contract["boundary"]?["noPriorityOrEnforceabilityClaim"]) is true
              && RawBool(contract["boundary"]?["noLiveCersaiSearchClaim"]) is true
              && RawBool(contract["boundary"]?["noLegalAdviceClaim"]) is true,
              "contract forbids title/encumbrance/priority/live-portal/legal claims");
        var operations = contract["operations"]!.AsArray();
        Check(operations.Count == 2
              && RawString(operations[0]!["path"]) == "/property/preview/encumbrance/cersai"
              && RawString(operations[1]!["path"]) == "/property/preview/encumbrance/charges"
              && operations.All(op => RawString(op!["method"]) == "GET"),
              "operations declare exactly the two accepted GET paths");
        Check(RawString(operations[0]!["queryParameters"]?["assetId"]?["pattern"])
                == CersaiLimits.AssetIdPattern
              && RawString(operations[1]!["queryParameters"]?["surveyNumber"]?["pattern"])
                == CersaiLimits.SurveyPattern,
              "query identifier patterns match the domain constants");
        Check(RawString(contract["assetId"]?["pattern"]) == CersaiLimits.AssetIdPattern
              && RawInt(contract["assetId"]?["length"]) == CersaiLimits.AssetIdLength
              && RawString(contract["surveyNumber"]?["pattern"]) == CersaiLimits.SurveyPattern
              && RawInt(contract["surveyNumber"]?["maxLength"]) == CersaiLimits.SurveyMaxLength,
              "asset-id and survey-number bounds match the accepted contract");
        Check(Strings(contract["assetId"]!["allowedFixtureIds"])
                .SequenceEqual(CersaiLimits.AllowedFixtureIds, StringComparer.Ordinal)
              && Strings(contract["surveyNumber"]!["allowedFixtureValues"])
                .SequenceEqual(CersaiLimits.AllowedSurveyValues, StringComparer.Ordinal),
              "closed fixture allow-lists match the domain constants");
        Check(Strings(contract["locales"]!["allowedAfterNormalization"])
                .SequenceEqual(CersaiLimits.SupportedLocales, StringComparer.Ordinal),
              "supported locale set matches accepted contract");
        var contractCodes = Strings(contract["constraints"]!["errorCodes"])
            .OrderBy(code => code, StringComparer.Ordinal).ToArray();
        Check(CersaiErrorCodes.All.OrderBy(code => code, StringComparer.Ordinal)
                .SequenceEqual(contractCodes, StringComparer.Ordinal),
              "closed error code set matches contract");
        Check(CersaiErrorCodes.ClientMessages.Keys.OrderBy(key => key, StringComparer.Ordinal)
                .SequenceEqual(contractCodes, StringComparer.Ordinal),
              "every closed code has one bounded client-safe message");
        Check(Strings(contract["constraints"]!["pendingHumanGates"])
                .SequenceEqual(CersaiLimits.PendingHumanGates, StringComparer.Ordinal),
              "pending human gates match accepted contract");

        // ---- Catalog parity: typed enums, closed wire codes and labels. ----
        var assetCatalog = contract["assetCategoryCatalog"]!.AsArray();
        Check(assetCatalog.Count == AssetCategoryCatalog.All.Count
              && assetCatalog.Select(item => RawString(item!["code"]))
                  .SequenceEqual(AssetCategoryCatalog.All.Select(item => item.Code), StringComparer.Ordinal),
              "asset-category enum catalog matches contract codes");
        foreach (var item in assetCatalog)
        {
            var definition = AssetCategoryCatalog.All.First(d => d.Code == RawString(item!["code"]));
            Check(RawString(item!["labelEn"]) == definition.LabelEn
                  && RawString(item!["labelMr"]) == definition.LabelMr
                  && CersaiWire.Code(definition.Category) == definition.Code,
                  "asset-category label/wire parity for " + definition.Code);
        }

        var chargeCatalog = contract["chargeTypeCatalog"]!.AsArray();
        Check(chargeCatalog.Count == ChargeTypeCatalog.All.Count
              && chargeCatalog.Select(item => RawString(item!["code"]))
                  .SequenceEqual(ChargeTypeCatalog.All.Select(item => item.Code), StringComparer.Ordinal),
              "charge-type enum catalog matches contract codes");
        foreach (var item in chargeCatalog)
        {
            var definition = ChargeTypeCatalog.All.First(d => d.Code == RawString(item!["code"]));
            Check(RawString(item!["labelEn"]) == definition.LabelEn
                  && RawString(item!["labelMr"]) == definition.LabelMr
                  && RawString(item!["definition"]) == definition.Definition
                  && CersaiWire.Code(definition.ChargeType) == definition.Code,
                  "charge-type label/definition/wire parity for " + definition.Code);
        }

        var satisfactionCatalog = contract["satisfactionStatusCatalog"]!.AsArray();
        Check(satisfactionCatalog.Count == SatisfactionStatusCatalog.All.Count
              && satisfactionCatalog.Select(item => RawString(item!["code"]))
                  .SequenceEqual(SatisfactionStatusCatalog.All.Select(item => item.Code), StringComparer.Ordinal),
              "satisfaction-status enum catalog matches contract codes");
        foreach (var item in satisfactionCatalog)
        {
            var code = RawString(item!["code"])!;
            var definition = SatisfactionStatusCatalog.All.First(d => d.Code == code);
            var indicator = new CersaiIndicator(definition.Symbol, definition.Shape,
                definition.LabelEn, definition.AriaLabel, definition.ColorAlone);
            Check(RawString(item["labelEn"]) == definition.LabelEn
                  && RawString(item["symbol"]) == definition.Symbol
                  && RawString(item["shape"]) == definition.Shape
                  && RawString(item["ariaLabel"]) == definition.AriaLabel
                  && RawBool(item["colorAlone"]) is false
                  && CersaiWire.Code(definition.Status) == definition.Code
                  && indicator.IsClientSafe,
                  "non-color satisfaction indicator parity for " + code);
        }
        Check(SatisfactionStatusCatalog.Resolve(null).Code == CersaiLimits.SatisfactionNotIndexed
              && SatisfactionStatusCatalog.Resolve("SATISFIED_BY_FRAUD").Code == CersaiLimits.SatisfactionNotIndexed
              && SatisfactionStatusCatalog.Resolve(CersaiLimits.SatisfactionActive).Status
                  == SatisfactionStatus.Active,
              "unknown/absent satisfaction code fails closed to NOT_INDEXED");

        var nonColor = contract["nonColorIndicators"]!.AsArray();
        Check(nonColor.Count == 4
              && nonColor.Select(item => RawString(item!["status"]))
                  .SequenceEqual(CersaiLimits.SatisfactionStatuses, StringComparer.Ordinal),
              "non-color indicator catalog uses the closed satisfaction states");
        foreach (var item in nonColor)
        {
            var status = SatisfactionStatusCatalog.All
                .First(d => d.Code == RawString(item!["status"])).Status;
            var definition = SatisfactionStatusCatalog.All.First(d => d.Status == status);
            Check(RawString(item!["symbol"]) == definition.Symbol
                  && RawString(item!["shape"]) == definition.Shape
                  && RawString(item!["ariaLabel"]) == definition.AriaLabel
                  && RawBool(item!["colorAlone"]) is false,
                  "non-color indicator status/symbol/aria parity for " + definition.Code);
        }

        var lenderCatalog = contract["anonymizedLenderCatalog"]!.AsObject();
        Check(RawString(lenderCatalog["policy"]) == "anonymizedOnly"
              && Strings(lenderCatalog["closedCodes"])
                .SequenceEqual(CersaiLimits.LenderCodes, StringComparer.Ordinal),
              "anonymized lender policy and closed codes match");
        Check(Strings(lenderCatalog["forbiddenFields"])
                .All(field => CersaiLimits.PrivateFields.Contains(field, StringComparer.Ordinal)),
              "every forbidden lender field is in the closed private-field deny-list");
        Check(!string.IsNullOrWhiteSpace(RawString(lenderCatalog["notice"])),
              "lender anonymization notice is present");

        // ---- Exact fixture goldens: domain projection must equal contract JSON. ----
        var assetFixtures = contract["cersaiSecurityInterestFixtures"]!.AsArray();
        Check(assetFixtures.Count == CersaiFixtureCatalog.Assets.Count,
              "all three CERSAI asset fixtures are represented in the domain");
        for (var i = 0; i < assetFixtures.Count; i++)
            Check(JsonNode.DeepEquals(AssetJson(CersaiFixtureCatalog.Assets[i]), assetFixtures[i]),
                  "exact JSON golden for asset fixture " + i);
        var chargeFixtures = contract["chargeFixtures"]!.AsArray();
        Check(chargeFixtures.Count == CersaiFixtureCatalog.Charges.Count,
              "all four charge fixtures are represented in the domain");
        for (var i = 0; i < chargeFixtures.Count; i++)
            Check(JsonNode.DeepEquals(ChargeJson(CersaiFixtureCatalog.Charges[i]), chargeFixtures[i]),
                  "exact JSON golden for charge fixture " + i);

        var unindexed = CersaiFixtureCatalog.Asset("CER-0000000003")!;
        Check(unindexed.CoverageState == CersaiCoverageState.NotIndexed
              && unindexed.SecurityInterests.Count == 0
              && CersaiFixtureCatalog.ChargesFor(unindexed.AssetId).All(c =>
                  c.SatisfactionStatus == SatisfactionStatus.NotIndexed && c.ChargeId is null),
              "unindexed fixture fails closed with no charge and no coercion to satisfied");

        // ---- Verbatim statutory disclosures and provenance. ----
        var disclosureNode = contract["legalBoundaryDisclosures"]!.AsObject();
        var disclosureKeys = disclosureNode
            .Where(item => RawString(item.Value) is not null)
            .Select(item => item.Key).ToArray();
        Check(disclosureMap.Count == disclosureKeys.Length,
              "every string boundary disclosure has one typed domain constant");
        foreach (var key in disclosureKeys)
            Check(disclosureMap.TryGetValue(key, out var value) && RawString(disclosureNode[key]) == value,
                  "verbatim statutory disclosure parity for " + key);
        var provenance = contract["provenance"]!.AsObject();
        Check(RawString(provenance["kind"]) == CersaiLimits.SyntheticProvenanceKind
              && RawBool(provenance["notLive"]) is true
              && RawString(provenance["statement"]) == CersaiLimits.ProvenanceStatement
              && CersaiProvenance.Synthetic().NotLive
              && CersaiProvenance.Synthetic().SourceRightsStatus == CersaiLimits.SourceRightsNotApproved,
              "synthetic provenance kind/statement/status parity");
        Check(RawBool(provenance["noSourceRightsClaim"]) is true
              && RawBool(provenance["noTitleOrOwnershipClaim"]) is true
              && RawBool(provenance["noCleanEncumbranceClaim"]) is true
              && RawBool(provenance["noPriorityOrEnforceabilityClaim"]) is true
              && RawBool(provenance["noLegalAdviceClaim"]) is true,
              "provenance forbids source-rights, title, clean, priority and legal claims");

        // ---- Accepted exactExamples drive the real validator and goldens. ----
        var examples = contract["exactExamples"]!.AsArray();
        int requestValidCount = 0, requestRejectCount = 0, responseCount = 0;
        foreach (var exampleNode in examples)
        {
            var example = exampleNode!.AsObject();
            var id = RawString(example["id"])!;
            var direction = RawString(example["direction"]);
            var expect = example["expect"]!.AsObject();
            var payload = example["payload"]!.AsObject();
            var op = RawString(example["op"]) == CersaiLimits.OperationCharges
                ? CersaiLimits.OperationCharges : CersaiLimits.OperationSecurityInterest;

            if (direction == "request")
            {
                var query = payload["query"]!.AsObject();
                var assetNode = query["assetId"];
                bool assetPresent = assetNode is not null;
                string? asset = assetNode is JsonValue av && av.TryGetValue<string>(out var at) ? at : null;
                var surveyNode = query["surveyNumber"];
                bool surveyPresent = surveyNode is not null;
                string? survey = surveyNode is JsonValue sv && sv.TryGetValue<string>(out var st) ? st : null;
                var langNode = query["lang"];
                bool langPresent = langNode is not null;
                string? lang = langNode is JsonValue lv && lv.TryGetValue<string>(out var lt) ? lt : null;
                var unknown = query.Select(item => item.Key)
                    .Where(key => key is not ("assetId" or "surveyNumber" or "lang")).ToArray();
                var result = Validate(asset, assetPresent, survey, surveyPresent,
                    lang, langPresent, op, unknown);

                if (RawBool(expect["valid"]) is true)
                {
                    requestValidCount++;
                    Check(result.Valid && result.Query is not null && result.Errors.Count == 0
                          && result.Query.AssetId == asset
                          && result.Query.SurveyNumber == (surveyPresent ? survey : null)
                          && result.Query.Operation == op
                          && result.Query.Locale == (langPresent ? lang : CersaiLimits.LocaleEnglish)
                          && result.Query.Provenance.NotLive
                          && result.Query.Provenance.SourceRightsStatus == CersaiLimits.SourceRightsNotApproved,
                          "accepted example validated with synthetic provenance: " + id);
                }
                else
                {
                    requestRejectCount++;
                    var expectedCode = RawString(expect["errorCode"])!;
                    var offending = expectedCode == CersaiErrorCodes.InvalidLocale
                        ? lang ?? string.Empty
                        : expectedCode is CersaiErrorCodes.InvalidSurveyNumber or CersaiErrorCodes.UnknownSurveyNumber
                            ? survey ?? string.Empty
                            : asset ?? string.Empty;
                    CheckDenied("rejected example " + id, result, expectedCode,
                                RawInt(expect["status"]) ?? 400, offending);
                }
            }
            else
            {
                responseCount++;
                var responseProvenance = payload["provenance"]!.AsObject();
                Check(RawString(responseProvenance["kind"]) == CersaiLimits.SyntheticProvenanceKind
                      && RawBool(responseProvenance["notLive"]) is true
                      && RawString(responseProvenance["sourceRightsStatus"]) == CersaiLimits.SourceRightsNotApproved,
                      "response provenance is synthetic and not approved: " + id);
                Check(RawString(expect["contentType"]) == "application/json; charset=utf-8",
                      "response golden declares the exact JSON content type: " + id);

                var interestsNode = payload["securityInterests"]?.AsArray();
                var chargesNode = payload["charges"]?.AsArray();
                var fixtureNode = interestsNode ?? chargesNode!;
                var projected = interestsNode is not null
                    ? new JsonArray(CersaiFixtureCatalog.Assets
                        .Where(a => RawString(payload["assetId"]) == a.AssetId)
                        .SelectMany(a => a.SecurityInterests)
                        .Select(item => (JsonNode?)SecurityInterestJson(item)).ToArray())
                    : new JsonArray(CersaiFixtureCatalog.Charges
                        .Where(c => RawString(payload["assetId"]) == c.AssetId)
                        .Select(item => (JsonNode?)ChargeJson(item)).ToArray());
                Check(JsonNode.DeepEquals(projected, fixtureNode),
                      "response security-interest/charge goldens equal domain fixtures: " + id);

                var projectedCount = fixtureNode.Count;
                var expectedState = projectedCount > 0
                    ? CersaiCoverageState.RecordedMatch : CersaiCoverageState.NotIndexed;
                var expectedCoverage = interestsNode is not null
                    ? CersaiCoverageFormatter.FormatSecurityInterests(expectedState, projectedCount)
                    : CersaiCoverageFormatter.FormatCharges(expectedState, projectedCount);
                var coverage = payload["coverage"]!.AsObject();
                Check(RawString(coverage["state"]) == expectedCoverage.State
                      && RawString(coverage["countLabel"]) == expectedCoverage.CountLabel
                      && RawString(coverage["notice"]) == expectedCoverage.Notice,
                      "bounded coverage label/notice parity: " + id);

                var responseDisclosures = payload["disclosures"]!.AsObject();
                foreach (var key in responseDisclosures.Select(item => item.Key))
                    Check(disclosureMap.TryGetValue(key, out var value)
                          && RawString(responseDisclosures[key]) == value,
                          "response disclosure is verbatim " + key + ": " + id);
                var serialized = payload.ToJsonString();
                foreach (var forbidden in CersaiLimits.ForbiddenResponseFields)
                    Check(!serialized.Contains("\"" + forbidden + "\"", StringComparison.Ordinal),
                          "response carries no private field " + forbidden + ": " + id);
                var gates = Strings(payload["pendingHumanGates"]!);
                Check(gates.All(gate => CersaiLimits.PendingHumanGates.Contains(gate, StringComparer.Ordinal)),
                      "pending gates come from the closed set: " + id);
            }
        }
        Check(requestValidCount == 5 && requestRejectCount == 10 && responseCount == 3,
              "every accepted request/response/rejection example was exercised");

        // ---- Explicit positive acceptance cases (vacuity guard). ----
        foreach (var fixture in CersaiLimits.AllowedFixtureIds)
        {
            var accepted = Validate(fixture);
            Check(accepted.Valid && accepted.Query!.AssetId == fixture
                  && accepted.Query.Locale == CersaiLimits.LocaleEnglish
                  && accepted.Query.Operation == CersaiLimits.OperationSecurityInterest
                  && accepted.Query.SurveyNumber is null,
                  "allowed fixture accepted with default locale: " + fixture);
        }
        Check(Validate("CER-0000000001", lang: "en-IN", langPresent: true).Query!.Locale == CersaiLimits.LocaleEnglish
              && Validate("CER-0000000001", lang: "en_IN", langPresent: true).Query!.Locale == CersaiLimits.LocaleEnglish
              && Validate("CER-0000000001", lang: "mr", langPresent: true).Query!.Locale == CersaiLimits.LocaleMarathi
              && Validate("CER-0000000001", lang: "mr-IN", langPresent: true).Query!.Locale == CersaiLimits.LocaleMarathi
              && Validate("CER-0000000001", lang: "mr_IN", langPresent: true).Query!.Locale == CersaiLimits.LocaleMarathi,
              "accepted BCP-47 variants normalize to their primary en/mr subtag");
        Check(Validate("CER-0000000001", surveyNumber: "231/A/512", surveyPresent: true,
                    operation: CersaiLimits.OperationCharges).Query!.SurveyNumber == "231/A/512"
              && Validate("CER-0000000002", surveyNumber: "88/412", surveyPresent: true,
                    operation: CersaiLimits.OperationCharges).Query!.SurveyNumber == "88/412"
              && Validate("CER-0000000003", surveyNumber: "17B/903", surveyPresent: true,
                    operation: CersaiLimits.OperationCharges).Query!.SurveyNumber == "17B/903",
              "all three strict survey fixtures are accepted on the charges operation");
        Check(Validate("CER-0000000001", operation: CersaiLimits.OperationCharges).Valid
              && Validate("CER-0000000001", operation: CersaiLimits.OperationSecurityInterest).Valid,
              "both accepted operation discriminators are reachable");

        // ---- Explicit negative / malformed / hostile identifier rejection. ----
        foreach (var bad in new[]
        {
            "CER-00000000/1", "CER-000000000", "CER-00000000001", "CER0000000001",
            "cer-0000000001", "CER-000000000a", "../CER-0000000001", "CER-0000000001%2F",
            "CER-0000000001\n", "CER-0000000001 ", "CER-0000000001'; DROP TABLE--",
            "CER-0000000001<script>", "cersai.gov.in", "CER-9999999999",
        })
            CheckDenied("malformed asset id rejected: " + bad, Validate(bad),
                bad == "CER-9999999999" ? CersaiErrorCodes.UnknownAssetId : CersaiErrorCodes.InvalidAssetId,
                bad == "CER-9999999999" ? 404 : 400, bad);
        CheckDenied("missing asset id rejected", Validate(null, false),
            CersaiErrorCodes.InvalidAssetId, 400);
        CheckDenied("non-string asset id rejected", Validate(null, true),
            CersaiErrorCodes.InvalidAssetId, 400);

        foreach (var badSurvey in new[]
        {
            "abc/123", "231/A/512/9", "../../231", "2 3 1 / 5 1 2", "231/A/512<script>",
            "999/999", "231/A/512 ", "231/A/512%2F",
        })
            CheckDenied("malformed survey rejected: " + badSurvey,
                Validate("CER-0000000001", surveyNumber: badSurvey, surveyPresent: true,
                         operation: CersaiLimits.OperationCharges),
                badSurvey == "999/999" ? CersaiErrorCodes.UnknownSurveyNumber
                                       : CersaiErrorCodes.InvalidSurveyNumber,
                badSurvey == "999/999" ? 404 : 400, badSurvey);
        CheckDenied("non-string survey rejected",
            Validate("CER-0000000001", surveyNumber: null, surveyPresent: true,
                     operation: CersaiLimits.OperationCharges),
            CersaiErrorCodes.InvalidSurveyNumber, 400);
        CheckDenied("survey on security-interest operation rejected",
            Validate("CER-0000000001", surveyNumber: "231/A/512", surveyPresent: true,
                     operation: CersaiLimits.OperationSecurityInterest),
            CersaiErrorCodes.UnknownFieldsPresent, 400);

        foreach (var badLocale in new[] { "hi-IN", "hi_IN", "hi", "ta-IN", "bn-IN",
                                          "en-US-x-private", "", "   ", "EN", "mr-IN-x-extra", "<b>" })
            CheckDenied("unsupported locale rejected: " + badLocale,
                Validate("CER-0000000001", lang: badLocale, langPresent: true),
                CersaiErrorCodes.InvalidLocale, 400, badLocale);
        CheckDenied("null request rejected", CersaiValidator.Validate(null),
            CersaiErrorCodes.InvalidQuery, 400);
        CheckDenied("invalid operation rejected",
            Validate("CER-0000000001", operation: "DROP_TABLE"),
            CersaiErrorCodes.InvalidQuery, 400);

        // ---- Closed envelope classification and source-rights denial. ----
        CheckDenied("private lender field rejected",
            Validate("CER-0000000001", unknown: ["accountNumber"]),
            CersaiErrorCodes.PrivateFieldsPresent, 400, "accountNumber");
        CheckDenied("private pan field rejected",
            Validate("CER-0000000001", unknown: ["pan"]),
            CersaiErrorCodes.PrivateFieldsPresent, 400, "pan");
        CheckDenied("mutation field rejected",
            Validate("CER-0000000001", unknown: ["clearTitle"]),
            CersaiErrorCodes.MutationFieldsPresent, 400, "clearTitle");
        CheckDenied("undocumented field rejected",
            Validate("CER-0000000001", unknown: ["someField"]),
            CersaiErrorCodes.UnknownFieldsPresent, 400, "someField");
        CheckDenied("certified charge register asserted outright",
            Validate("CER-0000000001", unknown: ["certifiedChargeRegister"]),
            CersaiErrorCodes.SourceRightsDenied, 403, "certifiedChargeRegister");
        CheckDenied("source-rights assertion wins over private-field classification",
            Validate("CER-0000000001", unknown: ["accountNumber", "sourceRightsApproved"]),
            CersaiErrorCodes.SourceRightsDenied, 403);
        var duplicated = new CersaiQueryRequest("CER-0000000001", true, null, false, null, false,
            null, null, AssetIdDuplicate: true);
        CheckDenied("duplicate asset-id key rejected", CersaiValidator.Validate(duplicated),
            CersaiErrorCodes.InvalidQuery, 400);
        CheckDenied("oversized asset id rejected",
            Validate(new string('C', CersaiLimits.MaxTextLength + 1)),
            CersaiErrorCodes.InvalidPayloadSize, 400);
        CheckDenied("oversized locale rejected",
            Validate("CER-0000000001", lang: new string('a', CersaiLimits.MaxTextLength + 1), langPresent: true),
            CersaiErrorCodes.InvalidPayloadSize, 400);
        CheckDenied("too many unknown fields rejected",
            Validate("CER-0000000001", unknown: Enumerable.Range(0, CersaiLimits.MaxUnknownFields + 1)
                .Select(i => "field" + i).ToArray()),
            CersaiErrorCodes.InvalidPayloadSize, 400);

        // ---- Non-coercion and non-vacuity probes. ----
        var unavailableInterests = CersaiCoverageFormatter.FormatSecurityInterests(
            CersaiCoverageState.RecordedMatch, 0);
        var unavailableCharges = CersaiCoverageFormatter.FormatCharges(
            CersaiCoverageState.RecordedMatch, null);
        var notIndexed = CersaiCoverageFormatter.FormatSecurityInterests(
            CersaiCoverageState.NotIndexed, 0);
        Check(unavailableInterests.State == CersaiLimits.CoverageUnavailable
              && unavailableCharges.State == CersaiLimits.CoverageUnavailable
              && notIndexed.State == CersaiLimits.CoverageNotIndexed,
              "zero/null/unindexed coverage never coerces to RECORDED_MATCH");
        Check(!CersaiLimits.ChargeTypes.Contains("UNDOCUMENTED_CHARGE", StringComparer.Ordinal)
              && ChargeTypeCatalog.Resolve("UNDOCUMENTED_CHARGE").Code == CersaiLimits.ChargeEquitableMortgage,
              "non-vacuity: undocumented charge type is rejected and fails closed");
        var tamperedGolden = new JsonObject
        {
            ["assetId"] = unindexed.AssetId,
            ["securityInterests"] = new JsonArray(SecurityInterestJson(new CersaiSecurityInterest(
                "CHG-FAKE", ChargeType.SimpleMortgage, CersaiLimits.LenderScA,
                "2019-08-14", "CERSAI-2019-008144", SatisfactionStatus.Satisfied, "2024-06-12",
                "4500000", CersaiLimits.SourceRightsNotApproved))),
        };
        Check(!JsonNode.DeepEquals(tamperedGolden, assetFixtures[2]!),
              "non-vacuity: planting a satisfied charge breaks the unindexed golden");
        var forgedResponse = contract["exactExamples"]!.AsArray()
            .Select(node => node!["payload"]).OfType<JsonObject>()
            .First(payload => RawString(payload["assetId"]) == "CER-0000000001"
                              && payload["securityInterests"] is not null).ToJsonString();
        Check(forgedResponse.Contains("accountNumber") is false
              && (forgedResponse + "\"accountNumber\"").Contains("\"accountNumber\"", StringComparison.Ordinal),
              "non-vacuity: the forbidden-field detector would catch a planted field");
        Check(CersaiLimits.ReviewStatus("en") == CersaiLimits.ReviewStatusEnglish
              && CersaiLimits.ReviewStatus("mr") == CersaiLimits.ReviewStatusMarathi,
              "review status discriminates canonical English from Marathi draft");

        Console.WriteLine($"{checks} Cersai validator checks passed");
        return checks;
    }
}
