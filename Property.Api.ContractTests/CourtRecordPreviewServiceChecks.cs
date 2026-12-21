using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// Focused MHP-NET-073 checks: drive the real application service through the
// real synthetic catalogue adapter and the accepted NET071 exact examples and
// goldens. They prove a structured Court Record with CNR case index, court
// complex, hearing stage, non-color interim-stay indicator, tribunal scope,
// verbatim disclosures and a bounded client-safe 404 for unknown ids. No HTTP
// route, identity, provider, persistence, live eCourts/DRT connection or
// client cutover is exercised here (NET074/075 remain separate stories).
public static class CourtRecordPreviewServiceChecks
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "COURT_RECORD_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET071 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "COURT_RECORD_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static long? Long(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<long>(out var number) ? number : null;
        static bool? Bool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static string[] Strings(JsonArray array) =>
            array.Select(node => node?.GetValue<string>() ?? string.Empty).ToArray();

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

        // From a decoded request example: a non-string value stays null with its
        // key present so the pure validator rejects it instead of coercing it.
        static CourtRecordQueryRequest FromQuery(JsonObject query)
        {
            var allowed = new[] { "listingId", "lang" };
            var unknown = query.Select(pair => pair.Key)
                .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                .ToArray();
            return new CourtRecordQueryRequest(
                RawString(query["listingId"]),
                query.ContainsKey("listingId"),
                RawString(query["lang"]),
                query.ContainsKey("lang"),
                null,
                unknown);
        }

        var legal = contract["legalBoundaryDisclosures"]!.AsObject();
        var gates = Strings(contract["constraints"]!["pendingHumanGates"]!.AsArray());
        var forbidden = Strings(contract["constraints"]!["errorEnvelope"]!["forbidden"]!.AsArray());
        var privateFields = Strings(contract["partyRoleCatalog"]!["forbiddenFields"]!.AsArray());
        var cnrPattern = RawString(contract["cnrShape"]!["pattern"])!;
        string[] identityKeys =
        [
            "partyName", "partyFatherName", "partyAddress", "phone", "email", "aadhaar", "pan",
            "advocateName", "advocateRegistrationNumber", "documentImage", "casePdf",
            "ownerName", "ownerPhone", "ownerEmail", "governmentId", "echoedInput", "cnrEcho"
        ];

        var service = new CourtRecordPreviewService(new SyntheticCourtRecordPreviewRead());
        var recordingReader = new RecordingReader(new SyntheticCourtRecordPreviewRead());
        var recordingService = new CourtRecordPreviewService(recordingReader);
        var nullService = new CourtRecordPreviewService(new NullReader());

        string? DisclosureValue(CourtDisclosures d, string key) => key switch
        {
            "zeroMatchesNotice" => d.ZeroMatchesNotice,
            "courtNonClearanceNotice" => d.CourtNonClearanceNotice,
            "noCleanLitigationBadgeNotice" => d.NoCleanLitigationBadgeNotice,
            "nonExhaustiveScopeNotice" => d.NonExhaustiveScopeNotice,
            "legalAdviceNotice" => d.LegalAdviceNotice,
            "privacyNotice" => d.PrivacyNotice,
            "entitlementNotice" => d.EntitlementNotice,
            "unavailableNotice" => d.UnavailableNotice,
            "syntheticOnlyNotice" => d.SyntheticOnlyNotice,
            "provenanceOnlyNotice" => d.ProvenanceOnlyNotice,
            "marathiDraftNotice" => d.MarathiDraftNotice,
            _ => null,
        };

        void CheckProvenance(CourtRecordProvenance provenance, JsonObject expected, string fixture, string label)
        {
            Check(provenance.Kind == RawString(expected["kind"])
                  && provenance.NotLive == Bool(expected["notLive"])
                  && !provenance.SourceRightsApproved
                  && RawString(expected["sourceRightsStatus"]) == CourtRecordLimits.SourceRightsNotApproved,
                  label + " synthetic provenance marker matches contract");
            Check(provenance.Statement.Contains(fixture, StringComparison.Ordinal),
                  label + " re-anchors provenance to the consulted fixture");
        }

        void CheckDisclosures(CourtDisclosures actual, JsonObject expected, string label)
        {
            var matched = true;
            foreach (var pair in expected)
            {
                var value = DisclosureValue(actual, pair.Key);
                if (value is null || value != RawString(pair.Value)) matched = false;
            }
            Check(matched, label + " keeps every expected verbatim legal boundary disclosure");
            Check(actual.NoCleanLitigationBadgeNotice == RawString(legal["noCleanLitigationBadgeNotice"]),
                  label + " always carries the no-clean-litigation-badge notice");
        }

        void CheckNoForbidden(CourtRecordPreviewResult result, string label)
        {
            var document = JsonNode.Parse(JsonSerializer.Serialize(result))!;
            var keys = WalkKeys(document).ToArray();
            Check(keys.All(key => !forbidden.Contains(key, StringComparer.OrdinalIgnoreCase)
                                  && !identityKeys.Contains(key, StringComparer.OrdinalIgnoreCase)
                                  && !privateFields.Contains(key, StringComparer.OrdinalIgnoreCase)),
                  label + " serializes no forbidden/PII response key");
        }

        void CheckIndicator(CourtIndicator indicator, JsonObject expected, string label)
        {
            Check(indicator.Symbol == RawString(expected["symbol"])
                  && indicator.Shape == RawString(expected["shape"])
                  && indicator.TextLabel == RawString(expected["textLabel"])
                  && indicator.AriaLabel == RawString(expected["ariaLabel"])
                  && indicator.ColorAlone == Bool(expected["colorAlone"])
                  && !indicator.ColorAlone
                  && indicator.IsClientSafe
                  && CourtRecordLimits.IndicatorShapes.Contains(indicator.Shape, StringComparer.Ordinal),
                  label + " non-color symbol/shape/text/aria indicator matches contract");
        }

        JsonObject StayCatalog(string code)
        {
            foreach (var entry in contract["interimStayCatalog"]!.AsArray())
                if (RawString(entry!["code"]) == code) return entry!.AsObject();
            throw new InvalidOperationException("Missing interim stay code " + code);
        }

        async Task CheckRecords(string exampleId, string requestId)
        {
            var payload = Payload(exampleId);
            var query = Payload(requestId)["query"]!.AsObject();
            var result = await service.GetRecordsAsync(FromQuery(query), cancellationToken);
            var listingId = RawString(payload["listingId"])!;
            var locale = RawString(payload["locale"])!;

            Check(result.Valid && result.Status == CourtRecordPreviewService.StatusOk
                  && result.Records is not null && result.Tribunals is null
                  && result.Outcome == CourtRecordPreviewService.OutcomeRecords,
                  exampleId + " returns a bounded record envelope");
            var envelope = result.Records!;
            Check(envelope.ListingId == listingId && envelope.Locale == locale,
                  exampleId + " echoes only the validated listing id and locale");
            CheckProvenance(envelope.Provenance, payload["provenance"]!.AsObject(), listingId, exampleId);

            var coverage = payload["coverage"]!.AsObject();
            Check(envelope.Coverage.State == RawString(coverage["state"])
                  && envelope.Coverage.CountLabel == RawString(coverage["countLabel"])
                  && envelope.Coverage.Notice == RawString(coverage["notice"]),
                  exampleId + " coverage state/count label/notice match contract");

            var expectedRecords = payload["records"]!.AsArray();
            Check(envelope.Records.Count == expectedRecords.Count,
                  exampleId + " projected record count matches contract");
            for (var i = 0; i < expectedRecords.Count; i++)
            {
                var expected = expectedRecords[i]!.AsObject();
                var actual = envelope.Records[i];
                Check(actual.Cnr == RawString(expected["cnr"])
                      && actual.FilingYear == Long(expected["filingYear"])
                      && actual.CourtComplex == RawString(expected["courtComplex"]),
                      $"{exampleId} record[{i}] CNR/filing year/court complex match contract");
                Check(Regex.IsMatch(actual.Cnr, cnrPattern)
                      && actual.Cnr.Length == CourtRecordLimits.CnrLength
                      && actual.FilingYear.ToString(System.Globalization.CultureInfo.InvariantCulture)
                          == actual.Cnr[^4..],
                      $"{exampleId} record[{i}] CNR shape and filing-year suffix");
                Check(actual.CaseClassification == RawString(expected["caseClassification"])
                      && actual.PartyRole == RawString(expected["partyRole"])
                      && actual.InterimStay == RawString(expected["interimStay"])
                      && actual.HearingStage == RawString(expected["hearingStage"])
                      && actual.SourceRightsStatus == CourtRecordLimits.SourceRightsNotApproved,
                      $"{exampleId} record[{i}] closed classification/role/stay/stage codes match contract");
                Check((actual.CaseClassificationLabel is null) == !expected.ContainsKey("caseClassificationLabel")
                      && (actual.PartyRoleLabel is null) == !expected.ContainsKey("partyRoleLabel")
                      && (actual.InterimStayLabel is null) == !expected.ContainsKey("interimStayLabel"),
                      $"{exampleId} record[{i}] emits localized labels only for the mr locale");
                if (expected.ContainsKey("caseClassificationLabel"))
                    Check(actual.CaseClassificationLabel == RawString(expected["caseClassificationLabel"]),
                          $"{exampleId} record[{i}] Marathi classification label matches contract");
                if (expected.ContainsKey("partyRoleLabel"))
                    Check(actual.PartyRoleLabel == RawString(expected["partyRoleLabel"]),
                          $"{exampleId} record[{i}] Marathi party-role label matches contract");
                if (expected.ContainsKey("interimStayLabel"))
                    Check(actual.InterimStayLabel == RawString(expected["interimStayLabel"]),
                          $"{exampleId} record[{i}] Marathi interim-stay label matches contract");
                CheckIndicator(actual.InterimStayIndicator, StayCatalog(actual.InterimStay),
                               $"{exampleId} record[{i}]");
            }

            CheckDisclosures(envelope.Disclosures, payload["disclosures"]!.AsObject(), exampleId);
            Check((envelope.Disclosures.UnavailableNotice is not null)
                  == payload["disclosures"]!.AsObject().ContainsKey("unavailableNotice"),
                  exampleId + " emits the unavailable notice only for genuinely unavailable coverage");
            Check(envelope.PendingHumanGates.SequenceEqual(gates)
                  && Strings(payload["pendingHumanGates"]!.AsArray())
                      .All(gate => envelope.PendingHumanGates.Contains(gate, StringComparer.Ordinal)),
                  exampleId + " carries the full pending human gate list");
            CheckNoForbidden(result, exampleId);
        }

        async Task CheckTribunals(string exampleId, string requestId)
        {
            var payload = Payload(exampleId);
            var query = Payload(requestId)["query"]!.AsObject();
            var result = await service.GetTribunalsAsync(FromQuery(query), cancellationToken);
            var listingId = RawString(payload["listingId"])!;
            Check(result.Valid && result.Status == CourtRecordPreviewService.StatusOk
                  && result.Tribunals is not null && result.Records is null
                  && result.Outcome == CourtRecordPreviewService.OutcomeTribunals,
                  exampleId + " returns a bounded tribunal envelope");
            var envelope = result.Tribunals!;
            Check(envelope.ListingId == listingId && envelope.Locale == RawString(payload["locale"]),
                  exampleId + " echoes only the validated listing id and locale");
            CheckProvenance(envelope.Provenance, payload["provenance"]!.AsObject(), listingId, exampleId);

            var expectedTribunals = payload["tribunalScope"]!.AsObject();
            Check(envelope.TribunalScope.IndexedTribunals
                      .SequenceEqual(Strings(expectedTribunals["indexedTribunals"]!.AsArray()))
                  && envelope.TribunalScope.UnindexedTribunals
                      .SequenceEqual(Strings(expectedTribunals["unindexedTribunals"]!.AsArray())),
                  exampleId + " indexed/unindexed tribunal scope matches contract exactly");
            Check(!envelope.TribunalScope.UnindexedTribunals.Contains("Pune District Court", StringComparer.Ordinal)
                  && envelope.TribunalScope.UnindexedTribunals.Contains("Debt Recovery Tribunal", StringComparer.Ordinal)
                  && envelope.TribunalScope.UnindexedTribunals.Contains("Revenue Tribunal", StringComparer.Ordinal),
                  exampleId + " DRT and Revenue Tribunal stay unindexed");
            var expectedJurisdiction = payload["jurisdictionScope"]!.AsObject();
            Check(envelope.JurisdictionScope.CoveredJurisdictions
                      .SequenceEqual(Strings(expectedJurisdiction["coveredJurisdictions"]!.AsArray()))
                  && envelope.JurisdictionScope.ExcludedJurisdictions
                      .SequenceEqual(Strings(expectedJurisdiction["excludedJurisdictions"]!.AsArray())),
                  exampleId + " covered/excluded jurisdiction scope matches contract exactly");
            var expectedDates = payload["dateScope"]!.AsObject();
            Check(envelope.DateScope.CoveredDateWindow == RawString(expectedDates["coveredDateWindow"])
                  && envelope.DateScope.ExcludedDateBoundaries
                      .SequenceEqual(Strings(expectedDates["excludedDateBoundaries"]!.AsArray())),
                  exampleId + " covered date window and exclusions match contract exactly");
            CheckIndicator(envelope.NoCleanLitigationBadge, payload["noCleanLitigationBadge"]!.AsObject(),
                           exampleId + " no-clean-litigation badge");
            CheckDisclosures(envelope.Disclosures, payload["disclosures"]!.AsObject(), exampleId);
            Check(envelope.PendingHumanGates.SequenceEqual(gates)
                  && Strings(payload["pendingHumanGates"]!.AsArray())
                      .All(gate => envelope.PendingHumanGates.Contains(gate, StringComparer.Ordinal)),
                  exampleId + " carries the full pending human gate list");
            CheckNoForbidden(result, exampleId);
        }

        async Task CheckReject(string exampleId)
        {
            var query = Payload(exampleId)["query"]!.AsObject();
            var expect = Expect(exampleId);
            var result = await service.GetRecordsAsync(FromQuery(query), cancellationToken);
            Check(!result.Valid && result.Error is not null
                  && result.Error.Code == RawString(expect["errorCode"])
                  && result.Status == Long(expect["status"])
                  && result.Records is null && result.Tribunals is null
                  && result.Outcome == CourtRecordPreviewService.OutcomeRejected,
                  exampleId + " bounded client-safe rejection with contract code/status");
            var document = JsonNode.Parse(JsonSerializer.Serialize(result))!;
            var values = WalkStringValues(document).ToArray();
            foreach (var pair in query)
            {
                if (!expect["noEcho"]!.GetValue<bool>()) continue;
                // Compare whole JSON string values, not substrings: short
                // locale tokens ("en") and JSON literals ("true") are never
                // distinctive evidence of an echo.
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
        await CheckRecords("records-response-recorded", "records-request-recorded");
        await CheckRecords("records-response-zero-matches", "records-request-zero-matches");
        await CheckRecords("records-response-unavailable-drt", "records-request-unavailable-drt");
        await CheckRecords("records-response-mr", "records-request-mr");
        await CheckTribunals("tribunals-response-pcmc", "tribunals-request-pcmc");

        // Accepted request examples and every bounded rejection from the contract.
        foreach (var id in new[]
        {
            "records-request-recorded", "records-request-zero-matches",
            "records-request-unavailable-drt", "tribunals-request-pcmc", "records-request-mr"
        })
        {
            var result = await service.GetRecordsAsync(
                FromQuery(Payload(id)["query"]!.AsObject()), cancellationToken);
            Check(Expect(id)["valid"]!.GetValue<bool>() == result.Valid,
                  id + " accepted by the real service");
        }
        foreach (var id in new[]
        {
            "reject-malformed-listing-id", "reject-unsupported-locale", "reject-unknown-listing-id",
            "reject-private-field", "reject-wrong-type-listing-id", "reject-source-rights-assertion"
        })
            await CheckReject(id);

        // A reader gap is a client-safe 404, never a fabricated or neighbouring
        // fixture. Cancellation is observed before and during the port call.
        var missing = await nullService.GetRecordsAsync(
            new CourtRecordQueryRequest("court-pune-civil-142", true, null, false), cancellationToken);
        Check(!missing.Valid && missing.Status == CourtRecordPreviewService.StatusNotFound
              && missing.Error?.Code == CourtRecordErrorCodes.UnknownListingId && missing.Records is null,
              "reader gap yields client-safe 404 with no projection");
        using (var cancelled = new CancellationTokenSource())
        {
            cancelled.Cancel();
            try
            {
                await service.GetRecordsAsync(
                    new CourtRecordQueryRequest("court-pune-civil-142", true, null, false),
                    cancelled.Token);
                throw new InvalidOperationException("pre-cancelled token was ignored");
            }
            catch (OperationCanceledException)
            {
                Check(true, "service observes a pre-cancelled token");
            }
        }

        // The port is consulted exactly once with the validated id, and never
        // for a rejected request. This proves the service actually uses the
        // wired adapter instead of a helper that is never called.
        recordingReader.Reset();
        await recordingService.GetRecordsAsync(
            new CourtRecordQueryRequest("court-pune-civil-142", true, "en-IN", true), cancellationToken);
        Check(recordingReader.Calls.SequenceEqual(new[] { "court-pune-civil-142" }),
              "real adapter consulted once with the validated listing id");
        recordingReader.Reset();
        var rejected = await recordingService.GetRecordsAsync(
            new CourtRecordQueryRequest("../../etc/passwd", true, null, false), cancellationToken);
        Check(rejected.Status == CourtRecordPreviewService.StatusBadRequest && recordingReader.Calls.Count == 0,
              "rejected request never reaches the read port");

        // Goldens: DRT exemplar is never projected, zero matches carry the
        // mandatory non-clearance notice, and no private key appears at depth.
        var drt = await service.GetRecordsAsync(
            new CourtRecordQueryRequest("court-pune-drt-27", true, null, false), cancellationToken);
        var drtJson = JsonSerializer.Serialize(drt);
        Check(drt.Records!.Records.Count == 0 && drt.Records.Coverage.State == CourtRecordLimits.CoverageUnavailable
              && !drtJson.Contains("MHDRT000002722024", StringComparison.Ordinal)
              && !drtJson.Contains("DRT_ORIGINAL_APPLICATION", StringComparison.Ordinal),
              "unindexed DRT exemplar is never projected as an indexed record");
        var zero = await service.GetRecordsAsync(
            new CourtRecordQueryRequest("court-pcmc-zero-matches", true, null, false), cancellationToken);
        Check(zero.Records!.Coverage.State == CourtRecordLimits.CoverageZero
              && zero.Records.Records.Count == 0
              && zero.Records.Coverage.Notice == CourtRecordLimits.ZeroQueryNotice,
              "zero matches carries the mandatory non-clearance notice");
        CheckNoForbidden(zero, "zero-matches response");
        CheckNoForbidden(drt, "drt response");

        Console.WriteLine($"{checks} focused MHP-NET-073 checks passed");
        return checks;
    }

    // Counts real port calls so the check fails closed if the service stops
    // consulting the wired adapter (an unused helper is not acceptance).
    private sealed class RecordingReader(ICourtRecordPreviewRead inner) : ICourtRecordPreviewRead
    {
        private readonly List<string> calls = [];

        public IReadOnlyList<string> Calls => calls;

        public void Reset() => calls.Clear();

        public async ValueTask<CourtFixture?> GetAsync(
            string listingId, CancellationToken cancellationToken)
        {
            calls.Add(listingId);
            return await inner.GetAsync(listingId, cancellationToken);
        }
    }

    private sealed class NullReader : ICourtRecordPreviewRead
    {
        public ValueTask<CourtFixture?> GetAsync(
            string listingId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult<CourtFixture?>(null);
        }
    }
}
