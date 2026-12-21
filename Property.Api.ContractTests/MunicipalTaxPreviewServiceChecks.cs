using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// Focused MHP-NET-083 checks: drive the real application service through the
// real synthetic catalogue adapter and the accepted NET081 exact examples and
// goldens. They prove a structured Municipal Property Tax preview with PTIN,
// authority, assessment year, non-color dues-status indicator, rateable value,
// paid challan receipts, outstanding dues breakdown, verbatim statutory
// disclosures and a bounded client-safe 404 for unknown ids. No HTTP route,
// identity, provider, persistence, payment, live portal or client cutover is
// exercised here (later stories own routes and parity).
public static class MunicipalTaxPreviewServiceChecks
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "MUNICIPAL_TAX_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET081 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "MUNICIPAL_TAX_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static long? Long(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<long>(out var number) ? number : null;
        static bool? Bool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static string[] Strings(JsonArray array) =>
            array.Select(node => node?.GetValue<string>() ?? string.Empty).ToArray();
        static string Normalize(string key) =>
            string.IsNullOrEmpty(key) ? key : char.ToLowerInvariant(key[0]) + key[1..];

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

        static string[] TopKeys(JsonNode? node) =>
            node is JsonObject obj ? obj.Select(pair => Normalize(pair.Key)).ToArray() : [];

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
            RawString(Example(id)?["op"]) ?? MunicipalTaxLimits.OperationAssessment;

        // From a decoded request example: a non-string value stays null with
        // its key present so the pure validator rejects it instead of coercing.
        static MunicipalTaxQueryRequest FromQuery(JsonObject query)
        {
            var allowed = new[] { "ptin", "authority", "assessmentYear", "lang" };
            var unknown = query.Select(pair => pair.Key)
                .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                .ToArray();
            return new MunicipalTaxQueryRequest(
                RawString(query["ptin"]), query.ContainsKey("ptin"),
                RawString(query["authority"]), query.ContainsKey("authority"),
                RawString(query["assessmentYear"]), query.ContainsKey("assessmentYear"),
                RawString(query["lang"]), query.ContainsKey("lang"),
                null, unknown);
        }

        JsonObject Catalog(string code)
        {
            foreach (var entry in contract["assessmentStatusCatalog"]!.AsArray())
                if (RawString(entry!["code"]) == code) return entry!.AsObject();
            throw new InvalidOperationException("Missing assessment status code " + code);
        }

        var legal = contract["legalBoundaryDisclosures"]!.AsObject();
        var gates = Strings(contract["constraints"]!["pendingHumanGates"]!.AsArray());
        var forbidden = Strings(contract["forbiddenFields"]!.AsArray());
        var ptinPattern = RawString(contract["ptin"]!["pattern"])!;
        var duesFields = Strings(contract["duesBreakdownFields"]!.AsArray());
        var receiptFields = Strings(contract["receiptHistoryFields"]!.AsArray());
        string[] identityKeys =
        [
            "ownerName", "ownerPhone", "ownerEmail", "aadhaar", "pan", "bankAccount", "propertyDeed",
            "phone", "email", "gstin", "address", "documentImage", "governmentId", "certifiedMunicipalRecord",
            "echoedInput", "stackTrace", "connectionString", "clearanceCertificate", "noDuesCertificate"
        ];

        var service = new MunicipalTaxPreviewService(new SyntheticMunicipalTaxPreviewRead());
        var recordingReader = new RecordingReader(new SyntheticMunicipalTaxPreviewRead());
        var recordingService = new MunicipalTaxPreviewService(recordingReader);
        var nullService = new MunicipalTaxPreviewService(new NullReader());

        string? DisclosureValue(MunicipalTaxDisclosures d, string key) => key switch
        {
            "statutoryReceiptNotice" => d.StatutoryReceiptNotice,
            "titleNonCertificationNotice" => d.TitleNonCertificationNotice,
            "buildingRegularisationNotice" => d.BuildingRegularisationNotice,
            "unindexedNotice" => d.UnindexedNotice,
            "disputedNotice" => d.DisputedNotice,
            "legalAdviceNotice" => d.LegalAdviceNotice,
            "privacyNotice" => d.PrivacyNotice,
            "entitlementNotice" => d.EntitlementNotice,
            "syntheticOnlyNotice" => d.SyntheticOnlyNotice,
            "provenanceOnlyNotice" => d.ProvenanceOnlyNotice,
            "marathiDraftNotice" => d.MarathiDraftNotice,
            _ => null,
        };

        void CheckDisclosures(MunicipalTaxDisclosures actual, JsonObject expected, string label)
        {
            var matched = true;
            foreach (var pair in expected)
            {
                var value = DisclosureValue(actual, pair.Key);
                if (value is null || value != RawString(pair.Value)) matched = false;
            }
            Check(matched, label + " keeps every expected verbatim legal boundary disclosure");
            Check(actual.StatutoryReceiptNotice == RawString(legal["statutoryReceiptNotice"])
                  && actual.TitleNonCertificationNotice == RawString(legal["titleNonCertificationNotice"])
                  && actual.BuildingRegularisationNotice == RawString(legal["buildingRegularisationNotice"]),
                  label + " always carries the statutory receipt, non-title and non-regularisation notices");
            Check(TopKeys(JsonSerializer.SerializeToNode(actual)).OrderBy(k => k)
                      .SequenceEqual(legal.Select(p => p.Key).OrderBy(k => k)),
                  label + " disclosure field set equals the contract exactly");
        }

        void CheckIndicator(
            MunicipalTaxStatusIndicator actual, JsonObject expected, string label)
        {
            var definition = AssessmentStatusCatalog.Resolve(RawString(expected["code"]));
            Check(actual.Code == RawString(expected["code"])
                  && actual.Symbol == RawString(expected["symbol"])
                  && actual.Shape == RawString(expected["shape"])
                  && actual.AriaLabel == RawString(expected["ariaLabel"])
                  && actual.ColorAlone == Bool(expected["colorAlone"])
                  && actual.Meaning == RawString(expected["meaning"]),
                  label + " non-color status indicator matches the contract field for field");
            Check(!actual.ColorAlone
                  && MunicipalTaxIndicator.From(definition).IsClientSafe
                  && new[] { MunicipalTaxLimits.ShapeCircleCheck, MunicipalTaxLimits.ShapeTriangleAlert,
                             MunicipalTaxLimits.ShapeSquareQuestion, MunicipalTaxLimits.ShapeCircleDashed }
                      .Contains(actual.Shape, StringComparer.Ordinal),
                  label + " status indicator is a non-color accessibility shape/symbol/aria carrier");
            Check(TopKeys(JsonSerializer.SerializeToNode(actual)).OrderBy(k => k)
                      .SequenceEqual(new[] { "code", "symbol", "shape", "ariaLabel", "colorAlone", "meaning" }
                          .OrderBy(k => k)),
                  label + " status indicator field set equals the contract exactly");
        }

        void CheckCommon(
            string ptin, string authority, string authorityName, string city, string locality,
            string year, string statusCode, string sourceRights, string provenance,
            JsonObject body, string label)
        {
            Check(ptin == RawString(body["ptin"]) && Regex.IsMatch(ptin, ptinPattern)
                  && ptin.Length == MunicipalTaxLimits.PtinLength,
                  label + " echoes only the validated PTIN in the accepted shape");
            Check(authority == RawString(body["authority"])
                  && authorityName == RawString(body["authorityName"]),
                  label + " authority code and name match the contract");
            Check(city == RawString(body["city"]) && locality == RawString(body["locality"]),
                  label + " city and locality match the contract");
            Check(year == RawString(body["assessmentYear"])
                  && statusCode == RawString(body["assessmentStatus"]),
                  label + " assessment year and status match the contract");
            Check(sourceRights == MunicipalTaxLimits.SourceRightsNotApproved
                  && sourceRights == RawString(body["sourceRightsStatus"]),
                  label + " keeps source-rights NOT_APPROVED");
            Check(provenance == MunicipalTaxLimits.SyntheticProvenanceKind
                  && provenance == RawString(body["provenance"]),
                  label + " keeps synthetic-local preview provenance only");
        }

        void CheckNotices(string? disputed, string? unindexed, JsonObject body, string label)
        {
            Check((disputed is null) == !body.ContainsKey("disputedNotice")
                  && (disputed is null || disputed == RawString(body["disputedNotice"])),
                  label + " emits the disputed-assessment notice only for DISPUTED");
            Check((unindexed is null) == !body.ContainsKey("unindexedNotice")
                  && (unindexed is null || unindexed == RawString(body["unindexedNotice"])),
                  label + " emits the unindexed notice only for UNINDEXED");
        }

        void CheckNoForbidden(MunicipalTaxPreviewResult result, string label)
        {
            var document = JsonNode.Parse(JsonSerializer.Serialize(result))!;
            var keys = WalkKeys(document).ToArray();
            Check(keys.All(key => !forbidden.Contains(key, StringComparer.OrdinalIgnoreCase)
                                  && !identityKeys.Contains(key, StringComparer.OrdinalIgnoreCase)
                                  && !MunicipalTaxLimits.PrivateFields.Contains(key, StringComparer.OrdinalIgnoreCase)
                                  && !MunicipalTaxLimits.MutationAssertionFields.Contains(key, StringComparer.OrdinalIgnoreCase)),
                  label + " serializes no forbidden, private or source-rights-assertion key");
        }

        async Task CheckAssessment(string id)
        {
            var example = Example(id)!;
            var body = example["response"]!["body"]!.AsObject();
            var result = await service.GetAssessmentAsync(
                FromQuery(Payload(id)["query"]!.AsObject()), cancellationToken);
            Check(result.Valid && result.Status == Long(example["response"]!["status"])
                  && result.Outcome == MunicipalTaxPreviewService.OutcomeAssessment
                  && result.Assessment is not null && result.Dues is null && result.Error is null,
                  id + " returns a bounded assessment envelope");
            var envelope = result.Assessment!;
            CheckCommon(envelope.Ptin, envelope.Authority, envelope.AuthorityName, envelope.City,
                envelope.Locality, envelope.AssessmentYear, envelope.AssessmentStatus,
                envelope.SourceRightsStatus, envelope.Provenance, body, id);
            CheckIndicator(envelope.StatusIndicator, body["statusIndicator"]!.AsObject(), id);
            CheckDisclosures(envelope.LegalBoundaryDisclosures, body["legalBoundaryDisclosures"]!.AsObject(), id);
            Check((long?)envelope.AnnualRateableValueInr == Long(body["annualRateableValueInr"])
                  && envelope.Currency == RawString(body["currency"])
                  && envelope.LastBillDate == RawString(body["lastBillDate"])
                  && envelope.LastReceiptDate == RawString(body["lastReceiptDate"]),
                  id + " preserves rateable value, currency and dates without coercion");
            var expectedReceipts = body["receiptHistory"]!.AsArray();
            Check(envelope.ReceiptHistory.Count == expectedReceipts.Count,
                  id + " projected receipt count matches the contract");
            for (var i = 0; i < expectedReceipts.Count; i++)
            {
                var expected = expectedReceipts[i]!.AsObject();
                var actual = envelope.ReceiptHistory[i];
                Check(actual.ChallanNumber == RawString(expected["challanNumber"])
                      && actual.ReceiptDate == RawString(expected["receiptDate"])
                      && (long?)actual.AmountPaidInr == Long(expected["amountPaidInr"])
                      && actual.PaymentMode == RawString(expected["paymentMode"])
                      && actual.Status == RawString(expected["status"])
                      && actual.SourceRightsStatus == MunicipalTaxLimits.SourceRightsNotApproved
                      && actual.SourceRightsStatus == RawString(expected["sourceRightsStatus"]),
                      $"{id} receipt[{i}] challan/date/amount/mode/status match the contract");
                Check(TopKeys(JsonSerializer.SerializeToNode(actual)).OrderBy(k => k)
                          .SequenceEqual(receiptFields.OrderBy(k => k)),
                      $"{id} receipt[{i}] field set equals the contract exactly");
            }
            CheckNotices(envelope.DisputedNotice, envelope.UnindexedNotice, body, id);
            CheckNoForbidden(result, id);
        }

        async Task CheckDues(string id)
        {
            var example = Example(id)!;
            var body = example["response"]!["body"]!.AsObject();
            var result = await service.GetDuesAsync(
                FromQuery(Payload(id)["query"]!.AsObject()), cancellationToken);
            Check(result.Valid && result.Status == Long(example["response"]!["status"])
                  && result.Outcome == MunicipalTaxPreviewService.OutcomeDues
                  && result.Dues is not null && result.Assessment is null && result.Error is null,
                  id + " returns a bounded dues envelope");
            var envelope = result.Dues!;
            CheckCommon(envelope.Ptin, envelope.Authority, envelope.AuthorityName, envelope.City,
                envelope.Locality, envelope.AssessmentYear, envelope.AssessmentStatus,
                envelope.SourceRightsStatus, envelope.Provenance, body, id);
            CheckIndicator(envelope.StatusIndicator, body["statusIndicator"]!.AsObject(), id);
            CheckDisclosures(envelope.LegalBoundaryDisclosures, body["legalBoundaryDisclosures"]!.AsObject(), id);
            Check(envelope.ObjectionFiled == Bool(body["objectionFiled"])
                  && envelope.ObjectionReference == RawString(body["objectionReference"]),
                  id + " objection posture matches the contract without an adjudication claim");
            // An UNINDEXED fixture projects duesBreakdown: null; a JsonValue
            // null is not a JsonObject and must be handled as absent data.
            var expectedDues = body["duesBreakdown"] as JsonObject;
            var dues = envelope.DuesBreakdown;
            Check((dues is null) == (expectedDues is null),
                  id + " preserves unknown-versus-zero dues state");
            if (dues is not null && expectedDues is not null)
            {
                Check((long?)dues.ArrearsPrincipalInr == Long(expectedDues["arrearsPrincipalInr"])
                      && (long?)dues.PenaltyInr == Long(expectedDues["penaltyInr"])
                      && (long?)dues.InterestInr == Long(expectedDues["interestInr"])
                      && (long?)dues.RebateAppliedInr == Long(expectedDues["rebateAppliedInr"])
                      && dues.Currency == RawString(expectedDues["currency"]),
                      id + " dues component fields match the contract");
                Check((long?)dues.TotalOutstandingInr == Long(expectedDues["totalOutstandingInr"])
                      && dues.TotalOutstandingInr
                          == dues.ArrearsPrincipalInr + dues.PenaltyInr + dues.InterestInr - dues.RebateAppliedInr,
                      id + " total outstanding is derived from the component breakdown");
                Check(TopKeys(JsonSerializer.SerializeToNode(dues)).OrderBy(k => k)
                          .SequenceEqual(duesFields.OrderBy(k => k)),
                      id + " dues field set equals the contract exactly");
            }
            CheckNotices(envelope.DisputedNotice, envelope.UnindexedNotice, body, id);
            CheckNoForbidden(result, id);
        }

        async Task<MunicipalTaxPreviewResult> Invoke(string id) =>
            Op(id) == MunicipalTaxLimits.OperationDues
                ? await service.GetDuesAsync(FromQuery(Payload(id)["query"]!.AsObject()), cancellationToken)
                : await service.GetAssessmentAsync(FromQuery(Payload(id)["query"]!.AsObject()), cancellationToken);

        async Task CheckReject(string id)
        {
            var query = Payload(id)["query"]!.AsObject();
            var expect = Expect(id);
            var result = await Invoke(id);
            Check(!result.Valid && result.Error is not null
                  && result.Error.Code == RawString(expect["errorCode"])
                  && result.Status == Long(expect["status"])
                  && result.Assessment is null && result.Dues is null
                  && result.Outcome == MunicipalTaxPreviewService.OutcomeRejected,
                  id + " bounded client-safe rejection with contract code/status");
            var document = JsonNode.Parse(JsonSerializer.Serialize(result))!;
            var values = WalkStringValues(document).ToArray();
            foreach (var pair in query)
            {
                if (!(expect["noEcho"]?.GetValue<bool>() ?? false)) continue;
                var raw = RawString(pair.Value);
                if (raw is null || raw.Length < 6) continue;
                Check(!values.Contains(raw, StringComparer.Ordinal),
                      id + " does not echo supplied " + pair.Key);
            }
            Check(result.Error!.ClientSafe && result.Error.Message.Length > 0,
                  id + " error is bounded client-safe copy");
        }

        // Every accepted response example is driven through the real service
        // and adapter, field for field, against the accepted NET081 contract.
        var responseIds = contract["exactExamples"]!.AsArray()
            .Select(entry => RawString(entry!["id"])!)
            .Where(id => Example(id)!["direction"]?.GetValue<string>() == "response")
            .ToArray();
        Check(responseIds.Length == 10, "all ten accepted response examples are present");
        foreach (var id in responseIds)
        {
            if (Op(id) == MunicipalTaxLimits.OperationDues) await CheckDues(id);
            else await CheckAssessment(id);
            var result = await Invoke(id);
            Check(Expect(id)["valid"]!.GetValue<bool>() == result.Valid,
                  id + " accepted by the real service");
        }

        // Every bounded rejection is exercised, including the client-safe 404.
        var rejectIds = contract["exactExamples"]!.AsArray()
            .Select(entry => RawString(entry!["id"])!)
            .Where(id => Example(id)!["direction"]?.GetValue<string>() == "request")
            .ToArray();
        Check(rejectIds.Length == 10, "all ten rejection examples are present");
        foreach (var id in rejectIds) await CheckReject(id);
        Check(rejectIds.Contains("reject-unknown-ptin")
              && Long(Expect("reject-unknown-ptin")["status"]) == MunicipalTaxPreviewService.StatusNotFound
              && RawString(Expect("reject-unknown-ptin")["errorCode"]) == MunicipalTaxErrorCodes.UnknownPtin,
              "unknown PTIN is a contract-backed client-safe 404 with no echo");

        // A reader gap is a client-safe 404, never a fabricated or neighbouring
        // fixture. Cancellation is observed before the port call.
        var missing = await nullService.GetAssessmentAsync(
            new MunicipalTaxQueryRequest("PTIN00000001", true, "PMC", true, "2025-26", true, null, false), cancellationToken);
        Check(!missing.Valid && missing.Status == MunicipalTaxPreviewService.StatusNotFound
              && missing.Error?.Code == MunicipalTaxErrorCodes.UnknownPtin
              && missing.Assessment is null && missing.Dues is null,
              "reader gap yields client-safe 404 with no projection");
        using (var cancelled = new CancellationTokenSource())
        {
            cancelled.Cancel();
            try
            {
                await service.GetDuesAsync(
                    new MunicipalTaxQueryRequest("PTIN00000001", true, "PMC", true, "2025-26", true, null, false),
                    cancelled.Token);
                throw new InvalidOperationException("pre-cancelled token was ignored");
            }
            catch (OperationCanceledException)
            {
                Check(true, "service observes a pre-cancelled token");
            }
        }

        // The port is consulted exactly once with the validated id, and never
        // for a rejected request. A fixture outside the validated authority or
        // year is rejected rather than projected under mismatched dimensions.
        recordingReader.Reset();
        await recordingService.GetAssessmentAsync(
            new MunicipalTaxQueryRequest("PTIN00000001", true, "PMC", true, "2025-26", true,
                "en-IN", true), cancellationToken);
        Check(recordingReader.Calls.SequenceEqual(new[] { "PTIN00000001" }),
              "real adapter consulted once with the validated PTIN");
        recordingReader.Reset();
        var rejected = await recordingService.GetAssessmentAsync(
            new MunicipalTaxQueryRequest("../../etc/passwd", true, "PMC", true, "2025-26", true, null, false), cancellationToken);
        Check(rejected.Status == MunicipalTaxPreviewService.StatusBadRequest
              && recordingReader.Calls.Count == 0,
              "rejected request never reaches the read port");
        var wrongAuthority = await service.GetAssessmentAsync(
            new MunicipalTaxQueryRequest("PTIN00000001", true, "PCMC", true, "2025-26", true, null, false), cancellationToken);
        Check(!wrongAuthority.Valid && wrongAuthority.Status == MunicipalTaxPreviewService.StatusNotFound
              && wrongAuthority.Assessment is null,
              "fixture/authority mismatch fails closed as 404");
        var wrongYear = await service.GetDuesAsync(
            new MunicipalTaxQueryRequest("PTIN00000002", true, "PCMC", true, "2025-26", true, null, false), cancellationToken);
        Check(!wrongYear.Valid && wrongYear.Status == MunicipalTaxPreviewService.StatusNotFound
              && wrongYear.Dues is null,
              "fixture/assessment-year mismatch fails closed as 404");

        // Goldens.
        Check(MunicipalTaxLimits.AllowedFixtureIds.Length == 4
              && MunicipalTaxLimits.AllowedFixtureIds.All(id =>
                  Regex.IsMatch(id, ptinPattern) && id.Length == MunicipalTaxLimits.PtinLength),
              "golden ptin-shape: every fixture matches the accepted PTIN shape");
        var cleared = await service.GetAssessmentAsync(
            new MunicipalTaxQueryRequest("PTIN00000001", true, "PMC", true, "2025-26", true, null, false), cancellationToken);
        Check(cleared.Assessment!.AnnualRateableValueInr == 480000
              && cleared.Assessment.ReceiptHistory.Count == 2
              && cleared.Assessment.ReceiptHistory.All(r => r.Status == MunicipalTaxLimits.ReceiptStatusPaid)
              && cleared.Assessment.StatusIndicator.Code == MunicipalTaxLimits.StatusCleared,
              "golden cleared-fixture-fidelity: ARV, two paid challans and CLEARED");
        var overdue = await service.GetDuesAsync(
            new MunicipalTaxQueryRequest("PTIN00000002", true, "PCMC", true, "2024-25", true, null, false), cancellationToken);
        Check(overdue.Dues!.DuesBreakdown!.TotalOutstandingInr == 28200
              && overdue.Dues.DuesBreakdown.ArrearsPrincipalInr == 24000
              && overdue.Dues.DuesBreakdown.PenaltyInr == 2400
              && overdue.Dues.DuesBreakdown.InterestInr == 1800,
              "golden overdue-fixture-fidelity: 24000+2400+1800-0 = 28200");
        var disputed = await service.GetDuesAsync(
            new MunicipalTaxQueryRequest("PTIN00000003", true, "PMC", true, "2025-26", true, null, false), cancellationToken);
        Check(disputed.Dues!.ObjectionFiled
              && disputed.Dues.ObjectionReference == "OBJ-PMC-2025-000317"
              && disputed.Dues.DuesBreakdown!.TotalOutstandingInr == 18000
              && disputed.Dues.DisputedNotice == MunicipalTaxLimits.DisputedNotice,
              "golden disputed-fixture-fidelity: objection recorded, no adjudication claim");
        var unindexed = await service.GetAssessmentAsync(
            new MunicipalTaxQueryRequest("PTIN00000004", true, "PCMC", true, "2025-26", true, null, false), cancellationToken);
        Check(unindexed.Assessment!.AnnualRateableValueInr is null
              && unindexed.Assessment.ReceiptHistory.Count == 0
              && unindexed.Assessment.LastBillDate is null
              && unindexed.Assessment.UnindexedNotice == MunicipalTaxLimits.UnindexedNotice,
              "golden unindexed-fixture-fidelity: nulls and empty history deny nil liability");
        var noDues = await service.GetDuesAsync(
            new MunicipalTaxQueryRequest("PTIN00000004", true, "PCMC", true, "2025-26", true, null, false), cancellationToken);
        Check(noDues.Dues!.DuesBreakdown is null,
              "golden unindexed-fixture-fidelity: dues stay null, never zero");
        Check(AssessmentStatusCatalog.All.Count == contract["assessmentStatusCatalog"]!.AsArray().Count
              && AssessmentStatusCatalog.All.All(definition =>
                  definition.Code == Catalog(definition.Code)["code"]?.GetValue<string>()
                  && definition.Symbol == RawString(Catalog(definition.Code)["symbol"])
                  && definition.Shape == RawString(Catalog(definition.Code)["shape"])
                  && definition.AriaLabel == RawString(Catalog(definition.Code)["ariaLabel"])
                  && !definition.ColorAlone
                  && MunicipalTaxIndicator.From(definition).IsClientSafe),
              "golden non-color-status-indicators: closed catalog parity and client-safe carriers");
        Check(gates.SequenceEqual(MunicipalTaxLimits.PendingHumanGates)
              && gates.Contains("MUNICIPAL_SOURCE_RIGHTS_REVIEW")
              && gates.Contains("LEGAL_TITLE_REVIEW"),
              "golden provenance-only-epic: all human gates remain pending and unwaived");
        var locales = contract["locales"]!["allowedAfterNormalization"]!.AsArray()
            .Select(node => node?.GetValue<string>()).ToArray();
        Check(locales.Contains(MunicipalTaxLimits.LocaleEnglish)
              && locales.Contains(MunicipalTaxLimits.LocaleMarathi)
              && !locales.Contains("hi-IN"),
              "golden locale-normalization: en/mr allowed, hi-IN rejected");

        Console.WriteLine($"{checks} focused MHP-NET-083 checks passed");
        return checks;
    }

    // Counts real port calls so the check fails closed if the service stops
    // consulting the wired adapter (an unused helper is not acceptance).
    private sealed class RecordingReader(IMunicipalTaxPreviewRead inner) : IMunicipalTaxPreviewRead
    {
        private readonly List<string> calls = [];

        public IReadOnlyList<string> Calls => calls;

        public void Reset() => calls.Clear();

        public async ValueTask<MunicipalTaxFixture?> GetAsync(
            string ptin, CancellationToken cancellationToken)
        {
            calls.Add(ptin);
            return await inner.GetAsync(ptin, cancellationToken);
        }
    }

    private sealed class NullReader : IMunicipalTaxPreviewRead
    {
        public ValueTask<MunicipalTaxFixture?> GetAsync(
            string ptin, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult<MunicipalTaxFixture?>(null);
        }
    }
}
