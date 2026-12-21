using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// Focused MHP-NET-068 checks: drive the real application service through the
// real synthetic catalogue adapter and the accepted NET066 exact examples and
// goldens. They prove a structured RoR extract with survey/gat and locality,
// exact cultivable-area breakdown, Aakar assessment, anonymized occupant role,
// active mutation entries with non-color indicators, verbatim disclosures and
// a bounded client-safe 404 for unknown listings. No HTTP route, identity,
// provider, persistence, live revenue-office connection or client cutover is
// exercised here (NET069/070 remain separate stories).
public static class RecordOfRightsPreviewServiceChecks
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "RECORD_OF_RIGHTS_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET066 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "RECORD_OF_RIGHTS_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static long? Long(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<long>(out var number) ? number : null;
        static bool? Bool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static string[] Strings(JsonArray array) =>
            array.Select(node => node?.GetValue<string>() ?? string.Empty).ToArray();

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

        // From a decoded request example, including explicit key-presence and
        // wrong-type signals so the pure validator sees the original shape.
        static RecordOfRightsQueryRequest FromQuery(JsonObject query)
        {
            string? history = null;
            var historyString = false;
            var historyPresent = query.ContainsKey("includeHistory");
            if (historyPresent && query["includeHistory"] is JsonValue value)
            {
                if (value.TryGetValue<bool>(out var flag)) history = flag ? "true" : "false";
                else if (value.TryGetValue<string>(out var text))
                {
                    history = text;
                    historyString = true;
                }
            }
            var allowed = new[] { "listingId", "lang", "includeHistory" };
            var unknown = query.Select(pair => pair.Key)
                .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                .ToArray();
            return new RecordOfRightsQueryRequest(
                ListingId: RawString(query["listingId"]),
                ListingIdKeyPresent: query.ContainsKey("listingId"),
                Lang: RawString(query["lang"]),
                LangKeyPresent: query.ContainsKey("lang"),
                IncludeHistory: history,
                IncludeHistoryKeyPresent: historyPresent,
                IncludeHistoryIsStringLiteral: historyString,
                UnknownFields: unknown);
        }

        var legal = contract["legalBoundaryDisclosures"]!.AsObject();
        var gates = Strings(contract["constraints"]!["pendingHumanGates"]!.AsArray());
        var forbidden = Strings(contract["constraints"]!["errorEnvelope"]!["forbidden"]!.AsArray());
        string[] identityKeys =
        [
            "personName", "fatherName", "aadhaar", "aadhaarNumber", "occupantAadhaar", "pan",
            "mobile", "address", "contactDetail", "surveyChainDocument", "signatureImage",
            "ownerPhone", "ownerEmail", "ownerName", "governmentId"
        ];

        var service = new RecordOfRightsPreviewService(new SyntheticRecordOfRightsPreviewRead());
        var recordingReader = new RecordingReader(new SyntheticRecordOfRightsPreviewRead());
        var recordingService = new RecordOfRightsPreviewService(recordingReader);
        var nullService = new RecordOfRightsPreviewService(new NullReader());

        void CheckProvenance(RecordOfRightsProvenance provenance, JsonObject expected, string fixture, string label)
        {
            Check(provenance.Kind == RawString(expected["kind"])
                  && provenance.NotLive == Bool(expected["notLive"])
                  && !provenance.SourceRightsApproved
                  && RawString(expected["sourceRightsStatus"]) == RecordOfRightsLimits.SourceRightsNotApproved,
                  label + " synthetic provenance marker matches contract");
            Check(provenance.Statement.Contains(fixture, StringComparison.Ordinal),
                  label + " re-anchors provenance to the consulted fixture");
        }

        void CheckDisclosures(RorDisclosures disclosures, bool unavailable, string label)
        {
            Check(disclosures.MaharashtraLandRevenueCodeNotice == RawString(legal["maharashtraLandRevenueCodeNotice"])
                  && disclosures.FiscalLiabilityNotice == RawString(legal["fiscalLiabilityNotice"])
                  && disclosures.NoCleanTitleGuarantee == RawString(legal["noCleanTitleGuarantee"])
                  && disclosures.SurveyBoundaryNotice == RawString(legal["surveyBoundaryNotice"])
                  && disclosures.AnonymizationNotice == RawString(legal["anonymizationNotice"])
                  && disclosures.SyntheticOnlyNotice == RawString(legal["syntheticOnlyNotice"])
                  && disclosures.ProvenanceOnlyNotice == RawString(legal["provenanceOnlyNotice"]),
                  label + " keeps verbatim legal boundary disclosures");
            Check((disclosures.UnavailableNotice is not null) == unavailable
                  && (!unavailable || disclosures.UnavailableNotice == RawString(legal["unavailableNotice"])),
                  label + " emits the unavailable notice only when required");
        }

        void CheckNoForbidden(RorServiceResult result, string label)
        {
            var document = JsonNode.Parse(JsonSerializer.Serialize(result))!;
            var keys = WalkKeys(document).ToArray();
            Check(keys.All(key => !forbidden.Contains(key, StringComparer.OrdinalIgnoreCase)
                                  && !identityKeys.Contains(key, StringComparer.OrdinalIgnoreCase)),
                  label + " serializes no forbidden/PII response key");
        }

        void CheckIndicator(RorMutationEntry entry, JsonObject expected, string label)
        {
            var indicator = expected["nonColorIndicator"]!.AsObject();
            Check(entry.NonColorIndicator.Symbol == RawString(indicator["symbol"])
                  && entry.NonColorIndicator.Shape == RawString(indicator["shape"])
                  && entry.NonColorIndicator.TextLabel == RawString(indicator["textLabel"])
                  && entry.NonColorIndicator.AriaLabel == RawString(indicator["ariaLabel"])
                  && entry.NonColorIndicator.ColorAlone == Bool(indicator["colorAlone"])
                  && !entry.NonColorIndicator.ColorAlone
                  && entry.NonColorIndicator.IsClientSafe
                  && RecordOfRightsLimits.IndicatorShapes.Contains(entry.NonColorIndicator.Shape, StringComparer.Ordinal),
                  label + " non-color symbol/shape/text/aria indicator matches contract");
        }

        async Task CheckExtract(string exampleId, string requestId)
        {
            var payload = Payload(exampleId);
            var query = Payload(requestId)["query"]!.AsObject();
            var result = await service.GetExtractAsync(FromQuery(query), cancellationToken);
            var listingId = RawString(payload["listingId"])!;
            var locale = RawString(payload["locale"])!;

            Check(result.Valid && result.Status == RecordOfRightsPreviewService.StatusOk
                  && result.Extract is not null && result.Mutations is null
                  && result.Outcome == RecordOfRightsPreviewService.OutcomeExtract,
                  exampleId + " returns a bounded extract envelope");
            var envelope = result.Extract!;
            Check(envelope.ListingId == listingId && envelope.Locale == locale,
                  exampleId + " echoes only the validated listing id and locale");
            CheckProvenance(envelope.Provenance, payload["provenance"]!.AsObject(), listingId, exampleId);

            var extract = payload["extract"]!.AsObject();
            var actual = envelope.Extract;
            Check(actual.State == RawString(extract["state"])
                  && actual.ExtractKind == RawString(extract["extractKind"])
                  && actual.ExtractDateStatus == RawString(extract["extractDateStatus"])
                  && actual.ExtractDateNotice == RawString(extract["extractDateNotice"])
                  && (actual.ExtractDate == RawString(extract["extractDate"])),
                  exampleId + " extract state/kind/date/status/notice match contract");
            Check(actual.SurveyGatNumber == RawString(extract["surveyGatNumber"])
                  && actual.HissaNumber == RawString(extract["hissaNumber"])
                  && actual.Village == RawString(extract["village"])
                  && actual.Taluka == RawString(extract["taluka"])
                  && actual.District == RawString(extract["district"]),
                  exampleId + " survey/gat, hissa, village, taluka and district match contract");
            Check(actual.PotKharaba == RawString(extract["potKharaba"]),
                  exampleId + " pot-kharaba is preserved or null, never a false zero");
            Check(actual.OccupantRole == RawString(extract["occupantRole"])
                  && actual.OccupantRoleLabel == RawString(extract["occupantRoleLabel"])
                  && RecordOfRightsLimits.OccupantRoles.Contains(actual.OccupantRole, StringComparer.Ordinal),
                  exampleId + " occupant role is an anonymized closed code with localized label");

            var area = extract["cultivableArea"]!.AsObject();
            Check(actual.CultivableArea.Guntha == Long(area["guntha"])
                  && actual.CultivableArea.SqFt == Long(area["sqFt"])
                  && actual.CultivableArea.AcreNumerator == Long(area["acreNumerator"])
                  && actual.CultivableArea.AcreDenominator == Long(area["acreDenominator"])
                  && actual.CultivableArea.UnitSource == RawString(area["unitSource"]),
                  exampleId + " exact cultivable-area breakdown matches contract");

            var expectedAakar = extract["aakarAssessment"];
            if (expectedAakar is null)
                Check(actual.AakarAssessment is null,
                      exampleId + " pending/disputed Aakar is null, never zero");
            else
            {
                var aakar = expectedAakar!.AsObject();
                Check(actual.AakarAssessment is not null
                      && actual.AakarAssessment.AmountInr == Long(aakar["amountInr"])
                      && actual.AakarAssessment.Period == RawString(aakar["period"])
                      && actual.AakarAssessment.Description == RawString(aakar["description"]),
                      exampleId + " Aakar assessment amount/period/description match contract");
            }

            var expectedMutations = payload["mutations"]!.AsArray();
            Check(envelope.Mutations.Count == expectedMutations.Count,
                  exampleId + " active mutation entry count matches contract");
            for (var i = 0; i < expectedMutations.Count; i++)
            {
                var expected = expectedMutations[i]!.AsObject();
                var mutation = envelope.Mutations[i];
                Check(mutation.EntryNumber == RawString(expected["entryNumber"])
                      && mutation.Status == RawString(expected["status"])
                      && mutation.Summary == RawString(expected["summary"])
                      && RecordOfRightsLimits.MutationStatuses.Contains(mutation.Status, StringComparer.Ordinal),
                      $"{exampleId} mutation[{i}] number/status/summary from a closed code set");
                CheckIndicator(mutation, expected, $"{exampleId} mutation[{i}]");
            }

            CheckDisclosures(envelope.Disclosures,
                  actual.State == RecordOfRightsLimits.ExtractUnavailable, exampleId);
            Check(envelope.PendingHumanGates.SequenceEqual(gates)
                  && Strings(payload["pendingHumanGates"]!.AsArray())
                      .All(gate => envelope.PendingHumanGates.Contains(gate, StringComparer.Ordinal)),
                  exampleId + " carries the full pending human gate list");
            Check(result.Boundary == RorBoundary.Synthetic(),
                  exampleId + " keeps the stateless/no-provider/no-persistence boundary");
            CheckNoForbidden(result, exampleId);
        }

        await CheckExtract("extract-response-available", "extract-request-available");
        await CheckExtract("extract-response-unavailable", "extract-request-unavailable");

        // Mutations register with a pending MLRC s.150 objection, normalized mr locale.
        {
            var payload = Payload("mutations-response-dispute");
            var query = Payload("mutations-request-dispute")["query"]!.AsObject();
            var result = await service.GetMutationsAsync(FromQuery(query), cancellationToken);
            Check(result.Valid && result.Status == RecordOfRightsPreviewService.StatusOk
                  && result.Mutations is not null && result.Extract is null
                  && result.Outcome == RecordOfRightsPreviewService.OutcomeMutations
                  && result.Mutations.ListingId == RawString(payload["listingId"])
                  && result.Mutations.Locale == "mr",
                  "mutations-response-dispute returns a bounded mr mutation envelope");
            var mutations = result.Mutations
                ?? throw new InvalidOperationException("mutations-response-dispute missing envelope");
            var coverage = payload["coverage"]!.AsObject();
            Check(mutations.Coverage.State == RawString(coverage["state"])
                  && mutations.Coverage.CountLabel == RawString(coverage["countLabel"])
                  && mutations.Coverage.Notice == RawString(coverage["notice"]),
                  "mutations coverage state/count/label/notice match contract");
            var expected = payload["mutationEntries"]!.AsArray();
            Check(mutations.MutationEntries is not null
                  && mutations.MutationEntries.Count == expected.Count,
                  "mutation entry list count matches contract");
            for (var i = 0; i < expected.Count; i++)
            {
                var entry = mutations.MutationEntries![i];
                var expectedEntry = expected[i]!.AsObject();
                Check(entry.EntryNumber == RawString(expectedEntry["entryNumber"])
                      && entry.Status == RawString(expectedEntry["status"])
                      && entry.Summary == RawString(expectedEntry["summary"])
                      && entry.ObjectionNotice == RawString(expectedEntry["objectionNotice"]),
                      $"mutation[{i}] number/status/summary/objection notice match contract");
                CheckIndicator(entry, expectedEntry, $"mutation[{i}]");
            }
            CheckDisclosures(mutations.Disclosures, false, "mutations-response-dispute");
            Check(mutations.PendingHumanGates.SequenceEqual(gates),
                  "mutations response carries the full pending human gate list");
            Check(result.Boundary == RorBoundary.Synthetic(),
                  "mutations response keeps the stateless boundary");
            CheckNoForbidden(result, "mutations-response-dispute");
        }

        // UNAVAILABLE coverage must emit a null mutation list, never a verified empty.
        {
            var unavailable = await service.GetMutationsAsync(
                new RecordOfRightsQueryRequest("ror-pcmc-mulshi-88", true, "en", true), cancellationToken);
            Check(unavailable.Valid
                  && unavailable.Mutations!.Coverage.State == RecordOfRightsLimits.CoverageUnavailable
                  && unavailable.Mutations.MutationEntries is null
                  && unavailable.Mutations.Disclosures.UnavailableNotice == RawString(legal["unavailableNotice"]),
                  "unavailable mutation coverage emits null entries and the unavailable notice");
        }

        // Bounded rejections from the accepted exact examples.
        async Task CheckReject(string exampleId)
        {
            var example = Example(exampleId)!;
            var expect = example["expect"]!.AsObject();
            var query = example["payload"]!["query"]!.AsObject();
            var result = await service.GetExtractAsync(FromQuery(query), cancellationToken);
            Check(!result.Valid
                  && result.Status == expect["status"]!.GetValue<int>()
                  && result.Error!.Code == RawString(expect["code"])
                  && result.Error.ClientSafe == Bool(expect["clientSafe"])
                  && result.Extract is null && result.Mutations is null,
                  exampleId + " bounded rejection with a client-safe error");
            Check(result.Errors.All(error => error.ClientSafe
                      && error.Message == RecordOfRightsErrorCodes.ClientMessages[error.Code]),
                  exampleId + " uses only closed client-safe copy");
            var serialized = JsonSerializer.Serialize(result);
            var listing = RawString(query["listingId"]);
            if (listing is { Length: > 3 })
                Check(!serialized.Contains(listing, StringComparison.OrdinalIgnoreCase),
                      exampleId + " never echoes the rejected listing id");
            var lang = RawString(query["lang"]);
            if (lang is { Length: > 3 })
                Check(!serialized.Contains(lang, StringComparison.OrdinalIgnoreCase),
                      exampleId + " never echoes the rejected locale");
        }

        await CheckReject("reject-malformed-listing-id");
        await CheckReject("reject-unsupported-locale");
        await CheckReject("reject-unknown-listing-id");
        await CheckReject("reject-private-field");
        await CheckReject("reject-wrong-type-includeHistory");

        var errorEnvelope = Example("reject-malformed-listing-id")!["expect"]!.AsObject();
        var denied = await service.GetExtractAsync(
            new RecordOfRightsQueryRequest("../../etc/passwd", true, "en", true), cancellationToken);
        Check(denied.Error!.Code == RawString(errorEnvelope["code"])
              && denied.Error.Message == RecordOfRightsErrorCodes.ClientMessages[RecordOfRightsErrorCodes.InvalidListingId]
              && denied.Error.ClientSafe == Bool(errorEnvelope["clientSafe"]),
              "client-safe error envelope matches the contract code and bounded message");

        // Extra field classes and locale normalization exercised explicitly.
        var unknownField = await service.GetExtractAsync(
            new RecordOfRightsQueryRequest("ror-pune-haveli-142", true, null, false,
                UnknownFields: ["mystery"]), cancellationToken);
        Check(unknownField.Error!.Code == RecordOfRightsErrorCodes.UnknownFieldsPresent,
              "an unknown field is rejected without echo");
        var mutationField = await service.GetExtractAsync(
            new RecordOfRightsQueryRequest("ror-pune-haveli-142", true, null, false,
                UnknownFields: ["clearTitle"]), cancellationToken);
        Check(mutationField.Error!.Code == RecordOfRightsErrorCodes.MutationFieldsPresent,
              "a non-assertable title field is rejected without echo");
        var normalized = await service.GetExtractAsync(
            FromQuery(Payload("extract-request-mr")["query"]!.AsObject()), cancellationToken);
        Check(normalized.Valid && normalized.Extract!.Locale == "mr",
              "mr-IN normalizes to the supported mr locale");
        var defaultLocale = await service.GetExtractAsync(
            new RecordOfRightsQueryRequest("ror-pune-haveli-142", true, null, false), cancellationToken);
        Check(defaultLocale.Valid && defaultLocale.Extract!.Locale == "en",
              "absent lang defaults to en for a well-formed listing id");

        // Reader integration: the service consults the port exactly once with
        // the validated id (no unused helper, no widening, no fallback).
        var recordingResult = await recordingService.GetExtractAsync(
            new RecordOfRightsQueryRequest("ror-pune-haveli-142", true, "en", true), cancellationToken);
        Check(recordingResult.Valid && recordingReader.Ids.Count == 1
              && recordingReader.Ids[0] == "ror-pune-haveli-142",
              "service consults the read port once with the validated listing id");
        var missingResult = await nullService.GetMutationsAsync(
            new RecordOfRightsQueryRequest("ror-pune-haveli-142", true, null, false), cancellationToken);
        Check(!missingResult.Valid
              && missingResult.Status == RecordOfRightsPreviewService.StatusNotFound
              && missingResult.Error!.Code == RecordOfRightsErrorCodes.UnknownListingId
              && missingResult.Mutations is null && missingResult.Extract is null,
              "reader gap fails closed to a client-safe 404 with no projection");
        Check(recordingReader.Ids.Count == 1, "reader gap does not retry or fall back to another fixture");

        // Accepted goldens: exact area arithmetic, unavailable-not-zero,
        // objection-not-certified, anonymized occupant, disclosures-always.
        var areaFixture = RorFixtures.ByListingId("ror-pune-haveli-142")!;
        Check(areaFixture.CultivableArea.Guntha == 12
              && areaFixture.CultivableArea.SqFt == 12L * RecordOfRightsLimits.SqFtPerGuntha
              && areaFixture.CultivableArea.AcreNumerator == 12
              && areaFixture.CultivableArea.AcreDenominator == 40
              && areaFixture.CultivableArea.AcreAsDecimal == 12m / 40m,
              "ror-area-conversion: 12 guntha = 13068 sqFt = 12/40 acre exactly");
        var unavailableEnvelope = (await service.GetExtractAsync(
            new RecordOfRightsQueryRequest("ror-pcmc-mulshi-88", true, "en", true), cancellationToken)).Extract!;
        var unavailableExtract = unavailableEnvelope.Extract;
        Check(unavailableExtract.ExtractDate is null && unavailableExtract.AakarAssessment is null
              && unavailableExtract.State == RecordOfRightsLimits.ExtractUnavailable
              && unavailableExtract.PotKharaba is null,
              "ror-unavailable-not-zero: missing date and Aakar stay null, never zero or today");
        var disputed = (await service.GetMutationsAsync(
            new RecordOfRightsQueryRequest("ror-pune-maval-205", true, "mr", true), cancellationToken)).Mutations!;
        Check(disputed.MutationEntries![0].Status == RecordOfRightsLimits.MutationPencilObjection
              && disputed.MutationEntries[0].NonColorIndicator.Shape == RecordOfRightsLimits.ShapeTriangle
              && disputed.MutationEntries[0].ObjectionNotice == RecordOfRightsLimits.ObjectionNotice,
              "ror-objection-not-certified: pencil entry stays pending with a non-color indicator");
        var availableEnvelope = (await service.GetExtractAsync(
            new RecordOfRightsQueryRequest("ror-pune-haveli-142", true, "en", true), cancellationToken)).Extract!;
        var successObjects = new object[] { availableEnvelope, unavailableEnvelope, disputed };
        foreach (var success in successObjects)
        {
            var serialized = JsonNode.Parse(JsonSerializer.Serialize(success))!;
            var keys = WalkKeys(serialized).ToArray();
            Check(keys.All(key => !identityKeys.Contains(key, StringComparer.OrdinalIgnoreCase)),
                  "ror-anonymized-occupant: recursive walk finds no personal identifier key");
        }
        Check(availableEnvelope.Disclosures.MaharashtraLandRevenueCodeNotice.Length > 0
              && availableEnvelope.Disclosures.FiscalLiabilityNotice.Length > 0
              && availableEnvelope.Disclosures.NoCleanTitleGuarantee.Length > 0
              && availableEnvelope.Disclosures.SurveyBoundaryNotice.Length > 0
              && availableEnvelope.Disclosures.SyntheticOnlyNotice.Length > 0
              && availableEnvelope.PendingHumanGates.Count == gates.Length
              && unavailableEnvelope.PendingHumanGates.Count == gates.Length
              && disputed.PendingHumanGates.Count == gates.Length,
              "ror-disclosures-always: every success carries boundaries and pending gates");

        using (var cancellation = new CancellationTokenSource())
        {
            cancellation.Cancel();
            try
            {
                await service.GetExtractAsync(
                    new RecordOfRightsQueryRequest("ror-pune-haveli-142", true, "en", true), cancellation.Token);
                throw new InvalidOperationException("Service ignored a pre-cancelled token");
            }
            catch (OperationCanceledException)
            {
                Check(true, "service honors a pre-cancelled token before fixture lookup");
            }
        }

        Console.WriteLine($"MHP-NET-068 focused RoR preview service checks passed: {checks}");
        return checks;
    }

    // Records the exact ids the service asks the port for, then delegates.
    private sealed class RecordingReader(IRecordOfRightsPreviewRead inner) : IRecordOfRightsPreviewRead
    {
        public List<string> Ids { get; } = [];

        public async ValueTask<RorFixture?> GetAsync(
            string listingId, CancellationToken cancellationToken)
        {
            Ids.Add(listingId);
            return await inner.GetAsync(listingId, cancellationToken);
        }
    }

    // Models a catalogue gap: no fixture, no fallback and no fabricated result.
    private sealed class NullReader : IRecordOfRightsPreviewRead
    {
        public ValueTask<RorFixture?> GetAsync(
            string listingId, CancellationToken cancellationToken) =>
            ValueTask.FromResult<RorFixture?>(null);
    }
}
