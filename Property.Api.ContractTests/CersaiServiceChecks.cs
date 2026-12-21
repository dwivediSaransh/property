using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// Focused MHP-NET-088 checks: drive the real application service through the
// real synthetic catalogue adapter and the accepted NET086 exact examples and
// goldens. They prove a structured CERSAI security-interest / charge-register
// preview with closed charge types, anonymized lenders, exact satisfaction
// states, non-color indicators, verbatim statutory disclosures and bounded
// client-safe 400/403/404 envelopes. No HTTP route, identity, provider,
// persistence, live CERSAI portal or client cutover is exercised here
// (NET089 route and NET090 parity remain separate stories).
public static class CersaiServiceChecks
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

        string? repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "CERSAI_SECURITY_INTEREST_PREVIEW_CONTRACT.json")))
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
        static long? Long(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<long>(out var number) ? number : null;
        static bool? Bool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static string[] Strings(JsonArray array) =>
            array.Select(node => node?.GetValue<string>() ?? string.Empty).ToArray();
        static JsonArray StringArray(IEnumerable<string> values) =>
            new(values.Select(value => (JsonNode?)JsonValue.Create(value)).ToArray());

        static IEnumerable<string> WalkStringValues(JsonNode? node)
        {
            if (node is JsonObject obj)
            {
                foreach (var pair in obj)
                    foreach (var value in WalkStringValues(pair.Value)) yield return value;
            }
            else if (node is JsonArray array)
            {
                foreach (var item in array)
                    foreach (var value in WalkStringValues(item)) yield return value;
            }
            else if (node is JsonValue scalar && scalar.TryGetValue<string>(out var text))
                yield return text;
        }

        static IEnumerable<string> WalkKeys(JsonNode? node)
        {
            if (node is JsonObject obj)
            {
                foreach (var pair in obj)
                {
                    yield return pair.Key;
                    foreach (var key in WalkKeys(pair.Value)) yield return key;
                }
            }
            else if (node is JsonArray array)
            {
                foreach (var item in array)
                    foreach (var key in WalkKeys(item)) yield return key;
            }
        }

        JsonObject? Example(string id)
        {
            foreach (var entry in contract["exactExamples"]!.AsArray())
            {
                var example = entry!.AsObject();
                if (RawString(example["id"]) == id) return example;
            }
            return null;
        }
        JsonObject Payload(string id) =>
            Example(id)?["payload"]!.AsObject() ?? throw new InvalidOperationException("Missing example " + id);
        JsonObject Expect(string id) =>
            Example(id)?["expect"]!.AsObject() ?? throw new InvalidOperationException("Missing expect " + id);
        string Op(string id) =>
            RawString(Example(id)?["op"]) ?? CersaiLimits.OperationSecurityInterest;

        // From a decoded request example: a non-string value stays null with its
        // key present so the pure validator rejects it instead of coercing it.
        static CersaiQueryRequest FromQuery(JsonObject query, string operation)
        {
            var allowed = operation == CersaiLimits.OperationSecurityInterest
                ? new[] { "assetId", "lang" }
                : new[] { "assetId", "surveyNumber", "lang" };
            var unknown = query.Select(pair => pair.Key)
                .Where(key => !allowed.Contains(key, StringComparer.Ordinal)).ToArray();
            return new CersaiQueryRequest(
                RawString(query["assetId"]), query.ContainsKey("assetId"),
                RawString(query["surveyNumber"]), query.ContainsKey("surveyNumber"),
                RawString(query["lang"]), query.ContainsKey("lang"),
                operation, unknown);
        }

        static string? DisclosureValue(CersaiDisclosures d, string key) => key switch
        {
            "sarfaesiRegistrationNotice" => d.SarfaesiRegistrationNotice,
            "noCleanEncumbranceNotice" => d.NoCleanEncumbranceNotice,
            "notIndexedFailClosedNotice" => d.NotIndexedFailClosedNotice,
            "noSatisfactionGuaranteeNotice" => d.NoSatisfactionGuaranteeNotice,
            "noPriorityOrEnforceabilityNotice" => d.NoPriorityOrEnforceabilityNotice,
            "drtExclusionNotice" => d.DrtExclusionNotice,
            "strictZeroDefectNotice" => d.StrictZeroDefectNotice,
            "ecScopeNotice" => d.EcScopeNotice,
            "legalAdviceNotice" => d.LegalAdviceNotice,
            "privacyNotice" => d.PrivacyNotice,
            "mandatoryDisclosureNotice" => d.MandatoryDisclosureNotice,
            "noPaymentOrValuationClaim" => d.NoPaymentOrValuationClaim,
            _ => null,
        };

        var legal = contract["legalBoundaryDisclosures"]!.AsObject();
        var gates = Strings(contract["constraints"]!["pendingHumanGates"]!.AsArray());
        var forbidden = Strings(contract["constraints"]!["errorEnvelope"]!["forbidden"]!.AsArray());
        var privateFields = Strings(contract["anonymizedLenderCatalog"]!["forbiddenFields"]!.AsArray());
        var lenderCodes = Strings(contract["anonymizedLenderCatalog"]!["closedCodes"]!.AsArray());
        var assetPattern = RawString(contract["assetId"]!["pattern"])!;
        string[] identityKeys =
        [
            "lenderName", "accountNumber", "ifsc", "pan", "customerId", "loanAccountNumber",
            "branchAddress", "contactNumber", "documentImage", "ownerPhone", "ownerEmail",
            "aadhaar", "governmentId", "echoedInput", "assetIdEcho", "stackTrace", "connectionString"
        ];

        var service = new CersaiPreviewService(new SyntheticCersaiPreviewRead());
        var recordingReader = new RecordingReader(new SyntheticCersaiPreviewRead());
        var recordingService = new CersaiPreviewService(recordingReader);
        var nullService = new CersaiPreviewService(new NullReader());

        void CheckProvenance(
            CersaiProvenance provenance, JsonObject expected, string assetId, string label)
        {
            Check(provenance.Kind == RawString(expected["kind"])
                  && provenance.NotLive == Bool(expected["notLive"])
                  && provenance.SourceRightsStatus == CersaiLimits.SourceRightsNotApproved
                  && RawString(expected["sourceRightsStatus"]) == CersaiLimits.SourceRightsNotApproved,
                  label + " synthetic provenance marker matches contract");
            Check(provenance.Statement.Contains(assetId, StringComparison.Ordinal),
                  label + " re-anchors provenance to the consulted asset");
        }

        void CheckDisclosures(CersaiDisclosures actual, JsonObject expected, string label)
        {
            var matched = true;
            foreach (var pair in expected)
            {
                var value = DisclosureValue(actual, pair.Key);
                if (value is null || value != RawString(pair.Value)) matched = false;
            }
            Check(matched, label + " keeps every expected verbatim legal boundary disclosure");
            Check(actual.SarfaesiRegistrationNotice == RawString(legal["sarfaesiRegistrationNotice"])
                  && actual.LegalAdviceNotice == RawString(legal["legalAdviceNotice"])
                  && actual.NotIndexedFailClosedNotice == RawString(legal["notIndexedFailClosedNotice"]),
                  label + " always carries statutory non-certification, fail-closed and legal-advice disclosure");
        }

        void CheckNoForbidden(CersaiPreviewResult result, string label)
        {
            var document = JsonNode.Parse(JsonSerializer.Serialize(result))!;
            var keys = WalkKeys(document).ToArray();
            Check(keys.All(key => !forbidden.Contains(key, StringComparer.OrdinalIgnoreCase)
                                  && !identityKeys.Contains(key, StringComparer.OrdinalIgnoreCase)
                                  && !privateFields.Contains(key, StringComparer.OrdinalIgnoreCase)),
                  label + " serializes no forbidden/PII response key");
        }

        JsonObject InterestJson(CersaiSecurityInterestEnvelope e)
        {
            var entries = new JsonArray(e.SecurityInterests.Select(item => (JsonNode?)new JsonObject
            {
                ["chargeId"] = JsonValue.Create(item.ChargeId),
                ["chargeType"] = JsonValue.Create(item.ChargeType),
                ["lenderCode"] = JsonValue.Create(item.LenderCode),
                ["registrationDate"] = JsonValue.Create(item.RegistrationDate),
                ["registrationNumber"] = JsonValue.Create(item.RegistrationNumber),
                ["satisfactionStatus"] = JsonValue.Create(item.SatisfactionStatus),
                ["satisfactionDate"] = JsonValue.Create(item.SatisfactionDate),
                ["chargeAmountINR"] = JsonValue.Create(item.ChargeAmountINR),
                ["sourceRightsStatus"] = JsonValue.Create(item.SourceRightsStatus),
            }).ToArray());
            return new JsonObject
            {
                ["assetId"] = JsonValue.Create(e.AssetId),
                ["locale"] = JsonValue.Create(e.Locale),
                ["provenance"] = new JsonObject
                {
                    ["kind"] = JsonValue.Create(e.Provenance.Kind),
                    ["notLive"] = JsonValue.Create(e.Provenance.NotLive),
                    ["sourceRightsStatus"] = JsonValue.Create(e.Provenance.SourceRightsStatus),
                },
                ["coverage"] = new JsonObject
                {
                    ["state"] = JsonValue.Create(e.Coverage.State),
                    ["countLabel"] = JsonValue.Create(e.Coverage.CountLabel),
                    ["notice"] = JsonValue.Create(e.Coverage.Notice),
                },
                ["securityInterests"] = entries,
                ["disclosures"] = new JsonObject(),
                ["pendingHumanGates"] = StringArray(e.PendingHumanGates),
            };
        }

        JsonObject ChargesJson(CersaiChargesEnvelope e)
        {
            var entries = new JsonArray(e.Charges.Select(item => (JsonNode?)new JsonObject
            {
                ["assetId"] = JsonValue.Create(item.AssetId),
                ["surveyNumber"] = JsonValue.Create(item.SurveyNumber),
                ["chargeId"] = JsonValue.Create(item.ChargeId),
                ["chargeType"] = JsonValue.Create(item.ChargeType),
                ["lenderCode"] = JsonValue.Create(item.LenderCode),
                ["registrationDate"] = JsonValue.Create(item.RegistrationDate),
                ["satisfactionStatus"] = JsonValue.Create(item.SatisfactionStatus),
                ["satisfactionDate"] = JsonValue.Create(item.SatisfactionDate),
                ["nonColorIndicator"] = JsonValue.Create(item.NonColorIndicator),
                ["sourceRightsStatus"] = JsonValue.Create(item.SourceRightsStatus),
            }).ToArray());
            return new JsonObject
            {
                ["assetId"] = JsonValue.Create(e.AssetId),
                ["surveyNumber"] = JsonValue.Create(e.SurveyNumber),
                ["locale"] = JsonValue.Create(e.Locale),
                ["provenance"] = new JsonObject
                {
                    ["kind"] = JsonValue.Create(e.Provenance.Kind),
                    ["notLive"] = JsonValue.Create(e.Provenance.NotLive),
                    ["sourceRightsStatus"] = JsonValue.Create(e.Provenance.SourceRightsStatus),
                },
                ["coverage"] = new JsonObject
                {
                    ["state"] = JsonValue.Create(e.Coverage.State),
                    ["countLabel"] = JsonValue.Create(e.Coverage.CountLabel),
                    ["notice"] = JsonValue.Create(e.Coverage.Notice),
                },
                ["charges"] = entries,
                ["disclosures"] = new JsonObject(),
                ["pendingHumanGates"] = StringArray(e.PendingHumanGates),
            };
        }

        void CheckExactGolden(string exampleId, JsonObject actual, JsonObject golden, CersaiDisclosures disclosures)
        {
            var goldenDisclosures = golden["disclosures"]!.AsObject();
            var actualDisclosures = actual["disclosures"]!.AsObject();
            Check(goldenDisclosures.All(pair => DisclosureValue(disclosures, pair.Key) is not null),
                  exampleId + " every golden disclosure key resolves to real contract copy");
            foreach (var pair in goldenDisclosures)
                actualDisclosures[pair.Key] = JsonValue.Create(DisclosureValue(disclosures, pair.Key));
            Check(JsonNode.DeepEquals(actual, golden), exampleId + " exact JSON golden equality");
        }

        async Task CheckSecurityInterests(string exampleId, string requestId)
        {
            var payload = Payload(exampleId);
            var query = Payload(requestId)["query"]!.AsObject();
            var result = await service.GetSecurityInterestsAsync(
                FromQuery(query, CersaiLimits.OperationSecurityInterest), cancellationToken);
            var assetId = RawString(payload["assetId"])!;
            var locale = RawString(payload["locale"])!;

            Check(result.Valid && result.Status == CersaiPreviewService.StatusOk
                  && result.SecurityInterests is not null && result.Charges is null
                  && result.Outcome == CersaiPreviewService.OutcomeSecurityInterest,
                  exampleId + " returns a bounded security-interest envelope");
            var envelope = result.SecurityInterests!;
            Check(envelope.AssetId == assetId && envelope.Locale == locale,
                  exampleId + " echoes only the validated asset id and locale");
            CheckProvenance(envelope.Provenance, payload["provenance"]!.AsObject(), assetId, exampleId);

            var coverage = payload["coverage"]!.AsObject();
            Check(envelope.Coverage.State == RawString(coverage["state"])
                  && envelope.Coverage.CountLabel == RawString(coverage["countLabel"])
                  && envelope.Coverage.Notice == RawString(coverage["notice"]),
                  exampleId + " coverage state/count label/notice match contract");

            var expectedInterests = payload["securityInterests"]!.AsArray();
            Check(envelope.SecurityInterests.Count == expectedInterests.Count,
                  exampleId + " projected security-interest count matches contract");
            for (var i = 0; i < expectedInterests.Count; i++)
            {
                var expected = expectedInterests[i]!.AsObject();
                var actual = envelope.SecurityInterests[i];
                Check(actual.ChargeId == RawString(expected["chargeId"])
                      && actual.ChargeType == RawString(expected["chargeType"])
                      && actual.LenderCode == RawString(expected["lenderCode"])
                      && actual.RegistrationDate == RawString(expected["registrationDate"])
                      && actual.RegistrationNumber == RawString(expected["registrationNumber"])
                      && actual.SatisfactionStatus == RawString(expected["satisfactionStatus"])
                      && actual.SatisfactionDate == RawString(expected["satisfactionDate"])
                      && actual.ChargeAmountINR == RawString(expected["chargeAmountINR"])
                      && actual.SourceRightsStatus == CersaiLimits.SourceRightsNotApproved,
                      $"{exampleId} interest[{i}] all contract fields match verbatim");
                Check(CersaiLimits.ChargeTypes.Contains(actual.ChargeType, StringComparer.Ordinal)
                      && CersaiLimits.SatisfactionStatuses.Contains(actual.SatisfactionStatus, StringComparer.Ordinal)
                      && lenderCodes.Contains(actual.LenderCode, StringComparer.Ordinal),
                      $"{exampleId} interest[{i}] uses only closed charge/lender/satisfaction codes");
            }

            CheckDisclosures(envelope.Disclosures, payload["disclosures"]!.AsObject(), exampleId);
            Check(envelope.PendingHumanGates.SequenceEqual(gates)
                  && Strings(payload["pendingHumanGates"]!.AsArray())
                      .All(gate => envelope.PendingHumanGates.Contains(gate, StringComparer.Ordinal)),
                  exampleId + " carries the full pending human gate list");
            CheckNoForbidden(result, exampleId);
            CheckExactGolden(exampleId, InterestJson(envelope), payload, envelope.Disclosures);
        }

        async Task CheckCharges(string exampleId)
        {
            // The accepted charges response golden is keyed to CER-0000000002
            // with survey 88/412; construct that validated request directly.
            var payload = Payload(exampleId);
            var result = await service.GetChargesAsync(
                new CersaiQueryRequest("CER-0000000002", true, "88/412", true, "en", true,
                    CersaiLimits.OperationCharges), cancellationToken);
            var assetId = RawString(payload["assetId"])!;

            Check(result.Valid && result.Status == CersaiPreviewService.StatusOk
                  && result.Charges is not null && result.SecurityInterests is null
                  && result.Outcome == CersaiPreviewService.OutcomeCharges,
                  exampleId + " returns a bounded charge-register envelope");
            var envelope = result.Charges!;
            Check(envelope.AssetId == assetId && envelope.SurveyNumber == RawString(payload["surveyNumber"])
                  && envelope.Locale == RawString(payload["locale"]),
                  exampleId + " echoes only validated asset id, survey and locale");
            CheckProvenance(envelope.Provenance, payload["provenance"]!.AsObject(), assetId, exampleId);

            var coverage = payload["coverage"]!.AsObject();
            Check(envelope.Coverage.State == RawString(coverage["state"])
                  && envelope.Coverage.CountLabel == RawString(coverage["countLabel"])
                  && envelope.Coverage.Notice == RawString(coverage["notice"]),
                  exampleId + " coverage state/count label/notice match contract");

            var expectedCharges = payload["charges"]!.AsArray();
            Check(envelope.Charges.Count == expectedCharges.Count,
                  exampleId + " projected charge count matches contract");
            for (var i = 0; i < expectedCharges.Count; i++)
            {
                var expected = expectedCharges[i]!.AsObject();
                var actual = envelope.Charges[i];
                Check(actual.AssetId == RawString(expected["assetId"])
                      && actual.SurveyNumber == RawString(expected["surveyNumber"])
                      && actual.ChargeId == RawString(expected["chargeId"])
                      && actual.ChargeType == RawString(expected["chargeType"])
                      && actual.LenderCode == RawString(expected["lenderCode"])
                      && actual.RegistrationDate == RawString(expected["registrationDate"])
                      && actual.SatisfactionStatus == RawString(expected["satisfactionStatus"])
                      && actual.SatisfactionDate == RawString(expected["satisfactionDate"])
                      && actual.NonColorIndicator == RawString(expected["nonColorIndicator"])
                      && actual.SourceRightsStatus == CersaiLimits.SourceRightsNotApproved,
                      $"{exampleId} charge[{i}] all contract fields match verbatim");
                var definition = SatisfactionStatusCatalog.All
                    .First(item => item.Code == actual.SatisfactionStatus);
                Check(actual.NonColorIndicator == definition.Symbol && !definition.ColorAlone
                      && definition.AriaLabel.Length > 0 && SatisfactionStatusCatalog.Indicator(definition.Status).IsClientSafe,
                      $"{exampleId} charge[{i}] non-color indicator matches closed catalog");
            }

            CheckDisclosures(envelope.Disclosures, payload["disclosures"]!.AsObject(), exampleId);
            Check(envelope.PendingHumanGates.SequenceEqual(gates)
                  && Strings(payload["pendingHumanGates"]!.AsArray())
                      .All(gate => envelope.PendingHumanGates.Contains(gate, StringComparer.Ordinal)),
                  exampleId + " carries the full pending human gate list");
            CheckNoForbidden(result, exampleId);
            CheckExactGolden(exampleId, ChargesJson(envelope), payload, envelope.Disclosures);
        }

        async Task<CersaiPreviewResult> Drive(string exampleId) =>
            Op(exampleId) == CersaiLimits.OperationCharges
                ? await service.GetChargesAsync(
                    FromQuery(Payload(exampleId)["query"]!.AsObject(), CersaiLimits.OperationCharges),
                    cancellationToken)
                : await service.GetSecurityInterestsAsync(
                    FromQuery(Payload(exampleId)["query"]!.AsObject(), CersaiLimits.OperationSecurityInterest),
                    cancellationToken);

        async Task CheckReject(string exampleId)
        {
            var query = Payload(exampleId)["query"]!.AsObject();
            var expect = Expect(exampleId);
            var result = await Drive(exampleId);
            Check(!result.Valid && result.Error is not null
                  && result.Error.Code == RawString(expect["errorCode"])
                  && result.Status == Long(expect["status"])
                  && result.SecurityInterests is null && result.Charges is null
                  && result.Outcome == CersaiPreviewService.OutcomeRejected,
                  exampleId + " bounded client-safe rejection with contract code/status");
            var document = JsonNode.Parse(JsonSerializer.Serialize(result))!;
            var values = WalkStringValues(document).ToArray();
            foreach (var pair in query)
            {
                if (!expect["noEcho"]!.GetValue<bool>()) continue;
                // Whole JSON values, not substrings: short locale tokens and
                // JSON literals are never distinctive evidence of an echo.
                var raw = RawString(pair.Value);
                if (raw is null || raw.Length < 6) continue;
                Check(!values.Contains(raw, StringComparer.Ordinal),
                      exampleId + " does not echo supplied " + pair.Key);
            }
            var error = result.Error
                ?? throw new InvalidOperationException(exampleId + " missing error envelope");
            Check(error.ClientSafe && error.Message.Length > 0,
                  exampleId + " error is bounded client-safe copy");
        }

        // Accepted response examples, driven through the real service+adapter.
        await CheckSecurityInterests("cersai-response-active", "cersai-request-active");
        await CheckSecurityInterests("cersai-response-not-indexed", "cersai-request-not-indexed");
        await CheckCharges("charges-response-satisfied-and-partial");

        // Every accepted request example must pass the real service as well.
        foreach (var id in new[]
        {
            "cersai-request-active", "cersai-request-satisfied", "cersai-request-not-indexed",
            "charges-request-active", "charges-request-no-survey"
        })
        {
            var result = await Drive(id);
            Check(Expect(id)["valid"]!.GetValue<bool>() == result.Valid,
                  id + " accepted by the real service");
            Check(result.Error is null, id + " carries no error envelope");
        }

        // Every bounded rejection from the accepted contract.
        foreach (var id in new[]
        {
            "reject-missing-asset-id", "reject-malformed-asset-id", "reject-traversal-asset-id",
            "reject-nonstring-asset-id", "reject-unknown-asset-id", "reject-invalid-locale",
            "reject-private-field", "reject-source-rights-assertion",
            "reject-malformed-survey", "reject-unknown-survey"
        })
            await CheckReject(id);

        // A reader gap for a well-formed allow-listed id is a client-safe 404,
        // never a fabricated or neighbouring fixture. This proves the service
        // actually consults the wired port instead of a hidden catalogue read.
        var missing = await nullService.GetSecurityInterestsAsync(
            new CersaiQueryRequest("CER-0000000001", true, null, false, null, false), cancellationToken);
        Check(!missing.Valid && missing.Status == CersaiPreviewService.StatusNotFound
              && missing.Error?.Code == CersaiErrorCodes.UnknownAssetId
              && missing.SecurityInterests is null && missing.Charges is null,
              "reader gap yields client-safe 404 with no projection");
        var missingCharges = await nullService.GetChargesAsync(
            new CersaiQueryRequest("CER-0000000002", true, null, false, null, false), cancellationToken);
        Check(!missingCharges.Valid
              && missingCharges.Error?.Code == CersaiErrorCodes.UnknownAssetId,
              "charge reader gap yields client-safe 404 with no projection");

        // A survey belonging to another asset never borrows that asset's charge.
        var mismatched = await service.GetChargesAsync(
            new CersaiQueryRequest("CER-0000000001", true, "88/412", true, "en", true), cancellationToken);
        Check(!mismatched.Valid && mismatched.Status == CersaiPreviewService.StatusNotFound
              && mismatched.Error?.Code == CersaiErrorCodes.UnknownSurveyNumber,
              "survey scoped to another asset yields 404, never a neighbouring charge");

        using (var cancelled = new CancellationTokenSource())
        {
            cancelled.Cancel();
            try
            {
                await service.GetSecurityInterestsAsync(
                    new CersaiQueryRequest("CER-0000000001", true, null, false, null, false), cancelled.Token);
                throw new InvalidOperationException("pre-cancelled token was ignored");
            }
            catch (OperationCanceledException)
            {
                Check(true, "service observes a pre-cancelled token");
            }
        }

        // The ports are consulted exactly once with validated inputs, and never
        // for a rejected request. An unused helper is not acceptance.
        recordingReader.Reset();
        await recordingService.GetSecurityInterestsAsync(
            new CersaiQueryRequest("CER-0000000001", true, null, false, "en-IN", true), cancellationToken);
        Check(recordingReader.Calls.SequenceEqual(new[] { "CER-0000000001" }),
              "asset port consulted once with the validated asset id");
        recordingReader.Reset();
        await recordingService.GetChargesAsync(
            new CersaiQueryRequest("CER-0000000002", true, "88/412", true, "mr-IN", true), cancellationToken);
        Check(recordingReader.ChargeCalls.SequenceEqual(new[] { "CER-0000000002|88/412" }),
              "charge port consulted once with validated asset id and survey");
        recordingReader.Reset();
        var rejected = await recordingService.GetSecurityInterestsAsync(
            new CersaiQueryRequest("../CER-0000000001", true, null, false, null, false), cancellationToken);
        Check(rejected.Status == CersaiPreviewService.StatusBadRequest
              && recordingReader.Calls.Count == 0 && recordingReader.ChargeCalls.Count == 0,
              "rejected request never reaches either read port");

        // Non-coercion goldens: unindexed assets fail closed with an empty list,
        // a satisfied charge never becomes a clean-title conclusion, and no
        // private key appears at depth in any projection.
        var notIndexed = await service.GetSecurityInterestsAsync(
            new CersaiQueryRequest("CER-0000000003", true, null, false, null, false), cancellationToken);
        Check(notIndexed.SecurityInterests!.SecurityInterests.Count == 0
              && notIndexed.SecurityInterests.Coverage.State == CersaiLimits.CoverageNotIndexed
              && notIndexed.SecurityInterests.Coverage.CountLabel == CersaiLimits.NotIndexedCountLabel,
              "unindexed asset fails closed with empty interests and NOT_INDEXED coverage");
        var notIndexedCharges = await service.GetChargesAsync(
            new CersaiQueryRequest("CER-0000000003", true, null, false, null, false), cancellationToken);
        Check(notIndexedCharges.Charges!.Charges.Count == 0
              && notIndexedCharges.Charges.Coverage.State == CersaiLimits.CoverageNotIndexed,
              "unindexed charge register fails closed with empty charges and NOT_INDEXED coverage");
        var satisfied = await service.GetSecurityInterestsAsync(
            new CersaiQueryRequest("CER-0000000002", true, null, false, "mr", true), cancellationToken);
        Check(satisfied.SecurityInterests!.SecurityInterests[0].SatisfactionStatus
                  == CersaiLimits.SatisfactionSatisfied
              && satisfied.SecurityInterests.Disclosures.NoSatisfactionGuaranteeNotice
                  == CersaiLimits.NoSatisfactionGuaranteeNotice
              && satisfied.SecurityInterests.Disclosures.StrictZeroDefectNotice
                  == CersaiLimits.StrictZeroDefectNotice
              && satisfied.SecurityInterests.PendingHumanGates.Contains("LEGAL_TITLE_REVIEW"),
              "satisfied charge never becomes a clean-title or no-encumbrance conclusion");
        CheckNoForbidden(notIndexed, "not-indexed response");
        CheckNoForbidden(notIndexedCharges, "not-indexed charge response");
        CheckNoForbidden(satisfied, "satisfied response");
        Check(CersaiLimits.AllowedFixtureIds.All(id =>
                  Regex.IsMatch(id, assetPattern) && id.Length == CersaiLimits.AssetIdLength),
              "accepted fixture allow-list matches the bounded CERSAI asset-id shape");

        Console.WriteLine($"{checks} focused MHP-NET-088 checks passed");
        return checks;
    }

    // Counts real port calls so the check fails closed if the service stops
    // consulting the wired adapters (an unused helper is not acceptance).
    private sealed class RecordingReader(ICersaiPreviewRead inner) : ICersaiPreviewRead
    {
        private readonly List<string> calls = [];
        private readonly List<string> chargeCalls = [];

        public IReadOnlyList<string> Calls => calls;
        public IReadOnlyList<string> ChargeCalls => chargeCalls;

        public void Reset()
        {
            calls.Clear();
            chargeCalls.Clear();
        }

        public ValueTask<CersaiAssetFixture?> GetAssetAsync(
            string assetId, CancellationToken cancellationToken)
        {
            calls.Add(assetId);
            return inner.GetAssetAsync(assetId, cancellationToken);
        }

        public ValueTask<CersaiChargeFixture?> GetChargeRegisterAsync(
            string assetId, string? surveyNumber, CancellationToken cancellationToken)
        {
            chargeCalls.Add(assetId + "|" + (surveyNumber ?? "*"));
            return inner.GetChargeRegisterAsync(assetId, surveyNumber, cancellationToken);
        }
    }

    private sealed class NullReader : ICersaiPreviewRead
    {
        public ValueTask<CersaiAssetFixture?> GetAssetAsync(
            string assetId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult<CersaiAssetFixture?>(null);
        }

        public ValueTask<CersaiChargeFixture?> GetChargeRegisterAsync(
            string assetId, string? surveyNumber, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult<CersaiChargeFixture?>(null);
        }
    }
}
