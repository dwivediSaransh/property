using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// Focused MHP-NET-093 checks: drive the real service through the real
// synthetic catalogue adapter and replay the accepted NET091 exact examples
// and goldens. They prove a bounded synthetic ASR/stamp-duty service with an
// operation discriminator owned by the service, exact golden JSON projections,
// null ratePerUnit/unit/effectiveDate on UNAVAILABLE/NOT_INDEXED, clean null
// reader and cancellation handling, operation isolation, no price inference
// and verbatim LD-04 disclosures. No HTTP route, identity, provider,
// persistence, live IGR e-ASR feed, stamp-duty computation, payment or client
// cutover is exercised here (NET094/095 remain separate stories).
public static class AsrServiceChecks
{
    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Assert(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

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
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "ASR_VALUATION_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

        static long? Long(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<long>(out var number) ? number : null;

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
            RawString(Example(id)?["op"]) ?? throw new InvalidOperationException("Missing op " + id);

        var webOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        JsonObject ProjectionJson(AsrValuationProjection projection) =>
            JsonNode.Parse(JsonSerializer.Serialize(projection, webOptions))!.AsObject();

        // A decoded request example: a non-string value stays null with its key
        // present so the pure validator rejects it instead of coercing it.
        static AsrValuationQueryRequest RequestFromQuery(
            JsonObject query, string method, string path, string? operation = null)
        {
            var allowed = new[] { "listingId", "lang" };
            var unknown = query.Select(pair => pair.Key)
                .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                .ToArray();
            return new AsrValuationQueryRequest(
                RawString(query["listingId"]),
                query.ContainsKey("listingId"),
                RawString(query["lang"]),
                query.ContainsKey("lang"),
                method,
                path,
                operation,
                unknown);
        }

        // A contract response payload reconstructs the same validated query:
        // the path is derived from the operation and the discriminator is omitted
        // so the service owns it.
        static AsrValuationQueryRequest RequestFromResponse(JsonObject payload)
        {
            var operation = RawString(payload["operation"])!;
            var path = operation == AsrValuationLimits.OperationGetStampDutyGuidance
                ? AsrValuationLimits.PathStampDutyGuidance
                : AsrValuationLimits.PathAsrValuation;
            return new AsrValuationQueryRequest(
                RawString(payload["listingId"]),
                true,
                RawString(payload["locale"]),
                true,
                "GET",
                path,
                null,
                null);
        }

        static async Task<AsrValuationPreviewResult> InvokeAsync(
            AsrValuationPreviewService service, JsonObject query, string method, string path,
            string? operation, string op, CancellationToken cancellationToken)
        {
            var request = RequestFromQuery(query, method, path, operation);
            return op == AsrValuationLimits.OperationGetStampDutyGuidance
                ? await service.GetStampDutyGuidanceAsync(request, cancellationToken)
                : await service.GetAsrValuationAsync(request, cancellationToken);
        }

        var adapter = new SyntheticAsrValuationPreviewRead();
                var recordingReader = new RecordingReader(adapter);
                var recordingService = new AsrValuationPreviewService(recordingReader);
                var nullReaderService = new AsrValuationPreviewService(new NullReader());
                var cancellingService = new AsrValuationPreviewService(new CancellingReader(adapter));

                // ---- Adapter: exact immutable fixtures, ordinal and null-safe ----
                Assert(AsrValuationFixture.All.Count == 3, "synthetic adapter exposes exactly three live fixtures");

        var wakad = await adapter.GetAsync(AsrValuationLimits.WakadListingId, cancellationToken);
        Assert(wakad is not null && wakad.ListingId == AsrValuationLimits.WakadListingId
              && wakad.Label == "Wakad residential apartment (synthetic)",
            "adapter returns the exact Wakad fixture snapshot");
        Assert(wakad!.Asr.State == AsrAvailabilityState.AVAILABLE
              && wakad.Asr.RatePerUnit == 6850m
              && wakad.Asr.Unit == AsrGuidanceUnit.INR_PER_CARPET_SQFT
              && wakad.Asr.EffectiveDate == AsrValuationLimits.EffectiveDate
              && wakad.Asr.FiscalYear == AsrValuationLimits.FiscalYear
              && wakad.Asr.ZoneLabel == AsrValuationLimits.WakadZoneLabel
              && wakad.Asr.PropertyCategory == AsrValuationLimits.WakadPropertyCategory
              && wakad.Asr.Purpose == AsrValuationLimits.GuidancePurpose
              && wakad.Asr.Reason is null,
            "adapter Wakad fixture carries 6850 INR_PER_CARPET_SQFT and full AVAILABLE metadata");

        var hinjawadi = await adapter.GetAsync(AsrValuationLimits.HinjawadiListingId, cancellationToken);
        Assert(hinjawadi is not null && hinjawadi.ListingId == AsrValuationLimits.HinjawadiListingId
              && hinjawadi.Label == "Hinjawadi development plot (synthetic)",
            "adapter returns the exact Hinjawadi fixture snapshot");
        Assert(hinjawadi!.Asr.State == AsrAvailabilityState.AVAILABLE
              && hinjawadi.Asr.RatePerUnit == 24500m
              && hinjawadi.Asr.Unit == AsrGuidanceUnit.INR_PER_LAND_SQM
              && hinjawadi.Asr.EffectiveDate == AsrValuationLimits.EffectiveDate
              && hinjawadi.Asr.FiscalYear == AsrValuationLimits.FiscalYear
              && hinjawadi.Asr.ZoneLabel == AsrValuationLimits.HinjawadiZoneLabel
              && hinjawadi.Asr.PropertyCategory == AsrValuationLimits.HinjawadiPropertyCategory
              && hinjawadi.Asr.Purpose == AsrValuationLimits.GuidancePurpose
              && hinjawadi.Asr.Reason is null,
            "adapter Hinjawadi fixture carries 24500 INR_PER_LAND_SQM and full AVAILABLE metadata");

        var missing = await adapter.GetAsync(AsrValuationLimits.MissingCoverageListingId, cancellationToken);
        Assert(missing is not null && missing.ListingId == AsrValuationLimits.MissingCoverageListingId
              && missing.Label == "Missing ASR coverage (synthetic)",
            "adapter returns the exact missing-coverage fixture snapshot");
        Assert(missing!.Asr.State == AsrAvailabilityState.UNAVAILABLE
              && missing.Asr.Reason == AsrValuationLimits.MissingCoverageReason
              && missing.Asr.RatePerUnit is null && missing.Asr.Unit is null
              && missing.Asr.EffectiveDate is null && missing.Asr.FiscalYear is null
              && missing.Asr.ZoneLabel is null && missing.Asr.PropertyCategory is null
              && missing.Asr.Purpose is null,
            "adapter missing-coverage fixture is UNAVAILABLE with exact reason and null rate/unit/date");

        Assert(await adapter.GetAsync("synthetic-not-in-index", cancellationToken) is null,
            "adapter returns null for a well-formed but unrecognised id");
        Assert(await adapter.GetAsync("SYNTHETIC-WAKAD-APARTMENT", cancellationToken) is null,
            "adapter lookup is ordinal/case-sensitive, never case-folded");
        Assert(await adapter.GetAsync("", cancellationToken) is null,
            "adapter returns null for an empty id instead of a default fixture");
        Assert(await adapter.GetAsync("   ", cancellationToken) is null,
            "adapter returns null for a whitespace id instead of trimming");

        try
        {
            _ = await adapter.GetAsync(null!, cancellationToken);
            throw new InvalidOperationException("null listing id was not rejected");
        }
        catch (ArgumentNullException)
        {
            Assert(true, "adapter rejects a null listing id with ArgumentNullException");
        }

        using (var cancelled = new CancellationTokenSource())
        {
            cancelled.Cancel();
            try
            {
                await adapter.GetAsync(AsrValuationLimits.WakadListingId, cancelled.Token);
                throw new InvalidOperationException("pre-cancelled adapter token was ignored");
            }
            catch (OperationCanceledException)
            {
                Assert(true, "adapter observes a pre-cancellation token");
            }
        }

        // ---- Replayed valid request examples through the real service ----
        var validIds = new[] { "asr-request-wakad-valid", "stamp-duty-request-hinjawadi-valid",
            "asr-request-missing-coverage-valid" };
        foreach (var id in validIds)
        {
            var payload = Payload(id);
            var query = payload["query"]!.AsObject();
            var method = RawString(payload["method"])!;
            var path = RawString(payload["path"])!;
            var op = Op(id);
            var result = await InvokeAsync(recordingService, query, method, path, null, op, cancellationToken);
            Assert(result.Valid && result.Status == AsrValuationPreviewService.StatusOk
                  && result.Projection is not null && result.Errors.Count == 0,
                id + " is accepted with a 200 projection");
            Assert(result.Outcome == (op == AsrValuationLimits.OperationGetStampDutyGuidance
                    ? AsrValuationPreviewService.OutcomeStampDutyGuidance
                    : AsrValuationPreviewService.OutcomeAsrValuation),
                id + " returns the service-owned outcome for its operation");
            Assert(result.Projection!.Operation == op,
                id + " projection carries the exact operation discriminator");
            Assert(recordingReader.Calls.SequenceEqual(new[] { RawString(query["listingId"])! }),
                id + " consults the port exactly once with the validated listing id");
            recordingReader.Reset();

            var asr = result.Projection.Asr;
            if (id == "asr-request-missing-coverage-valid")
            {
                Assert(asr.State == AsrAvailabilityState.UNAVAILABLE && asr.RatePerUnit is null
                      && asr.Unit is null && asr.EffectiveDate is null,
                    id + " preserves UNAVAILABLE nulls through the service");
            }
            else if (id == "asr-request-wakad-valid")
            {
                Assert(asr.State == AsrAvailabilityState.AVAILABLE && asr.RatePerUnit == 6850m,
                    id + " returns the Wakad AVAILABLE rate through the service");
            }
            else
            {
                Assert(asr.State == AsrAvailabilityState.AVAILABLE && asr.RatePerUnit == 24500m,
                    id + " returns the Hinjawadi AVAILABLE rate through the service");
                Assert(result.Projection.StampDutyGuidance is not null
                      && result.Projection.StampDutyGuidance.DutyAmount is null
                      && result.Projection.StampDutyGuidance.ComputationPerformed == false,
                    id + " stamp-duty guidance mirrors AVAILABLE with null amount and no computation");
            }
        }

        // ---- Accepted response examples through the real service+adapter ----
        // Five response examples have live fixtures and are compared byte-for-byte
        // with the contract projection. The two NOT_INDEXED examples use a
        // contract-shape-only identifier that the frozen NET092 allow-list does
        // not contain; their state is implemented explicitly through the factory
        // and the service returns a bounded 404 for that id.
        var responseIds = new[] { "asr-response-wakad-available", "asr-response-hinjawadi-available",
            "asr-response-missing-coverage-unavailable", "asr-response-not-indexed-shape",
            "stamp-duty-response-wakad-available", "stamp-duty-response-missing-coverage-unavailable",
            "stamp-duty-response-not-indexed-shape" };
        foreach (var id in responseIds)
        {
            var payload = Payload(id);
            var listingId = RawString(payload["listingId"])!;
            var locale = RawString(payload["locale"])!;
            var op = Op(id);
            var path = op == AsrValuationLimits.OperationGetStampDutyGuidance
                ? AsrValuationLimits.PathStampDutyGuidance
                : AsrValuationLimits.PathAsrValuation;
            if (listingId == AsrValuationLimits.NotIndexedShapeListingId)
                        {
                            var notIndexedResult = await InvokeAsync(recordingService,
                                new JsonObject { ["listingId"] = listingId, ["lang"] = locale },
                                "GET", path, null, op, cancellationToken);
                            Assert(!notIndexedResult.Valid && notIndexedResult.Status == AsrValuationPreviewService.StatusNotFound
                                  && notIndexedResult.Error?.Code == AsrValuationErrorCodes.UnknownListingId
                                  && notIndexedResult.Projection is null,
                                id + " is contract-shape-only: the service returns a bounded 404 with no projection");
                Assert(recordingReader.Calls.Count == 0,
                    id + " rejected lookup never reaches the port");
                recordingReader.Reset();
                continue;
            }

            var result = await InvokeAsync(recordingService,
                new JsonObject { ["listingId"] = listingId, ["lang"] = locale },
                "GET", path, null, op, cancellationToken);
            Assert(result.Valid && result.Status == AsrValuationPreviewService.StatusOk
                  && result.Projection is not null,
                id + " is accepted with a 200 projection through the real service");
            Assert(JsonNode.DeepEquals(ProjectionJson(result.Projection!), payload),
                id + " returns the exact contract golden JSON projection");
            Assert(recordingReader.Calls.SequenceEqual(new[] { listingId }),
                id + " consults the port exactly once with the validated listing id");
            recordingReader.Reset();
        }

        // The NOT_INDEXED contract-shape response is implemented explicitly at
        // the projection factory, not left as a comment: both operations build
        // the full golden payload from NotIndexedShape() with null rate/unit/date.
        var notIndexedAsr = AsrValuationProjectionFactory.Create(
            AsrValuationLimits.OperationGetAsrValuation,
            AsrValuationLimits.NotIndexedShapeListingId, "en",
            AsrValuationFixture.NotIndexedShape());
        Assert(JsonNode.DeepEquals(ProjectionJson(notIndexedAsr),
                Payload("asr-response-not-indexed-shape")),
            "NOT_INDEXED ASR shape builds the exact contract golden (nulls, distinct state)");
        var notIndexedStamp = AsrValuationProjectionFactory.Create(
            AsrValuationLimits.OperationGetStampDutyGuidance,
            AsrValuationLimits.NotIndexedShapeListingId, "mr",
            AsrValuationFixture.NotIndexedShape());
        Assert(JsonNode.DeepEquals(ProjectionJson(notIndexedStamp),
                Payload("stamp-duty-response-not-indexed-shape")),
            "NOT_INDEXED stamp-duty shape builds the exact contract golden with null dutyAmount");

        // ---- Every rejected request example: closed code/status, no echo, no port ----
        var rejectIds = new[] { "reject-missing-listing-id", "reject-malformed-listing-id",
            "reject-oversized-listing-id", "reject-unknown-listing-id", "reject-invalid-locale",
            "reject-unknown-field", "reject-private-field", "reject-mutation-field",
            "reject-source-rights-assertion", "reject-stamp-duty-source-rights-assertion",
            "reject-unsupported-method" };
        foreach (var id in rejectIds)
        {
            var payload = Payload(id);
            var query = payload["query"]!.AsObject();
            var expect = Expect(id);
            var method = RawString(payload["method"])!;
            var path = RawString(payload["path"])!;
            var op = Op(id);
            recordingReader.Reset();
            var result = await InvokeAsync(recordingService, query, method, path, null, op, cancellationToken);
            Assert(!result.Valid && result.Projection is null
                  && result.Outcome == AsrValuationPreviewService.OutcomeRejected,
                id + " is rejected with a bounded failure envelope");
            Assert(result.Error?.Code == RawString(expect["errorCode"])
                  && result.Status == Long(expect["status"]),
                id + " uses the contract error code and HTTP status");
            Assert(result.Errors.Count == 1, id + " returns exactly one bounded error");
            var error = result.Error!;
            Assert(error.ClientSafe && error.Message == AsrValuationErrorCodes.ClientMessages[error.Code],
                id + " error is the closed client-safe copy");
            Assert(new[] { AsrValuationLimits.FieldRequest, AsrValuationLimits.FieldListingId,
                    AsrValuationLimits.FieldLang }.Contains(error.Field, StringComparer.Ordinal),
                id + " error field comes from the closed set");
            Assert(AsrValuationErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                id + " error code is in the closed catalog");
            Assert(recordingReader.Calls.Count == 0,
                id + " rejected request never reaches the read port");
            recordingReader.Reset();

            var document = JsonNode.Parse(JsonSerializer.Serialize(result, webOptions))!;
            var values = WalkStringValues(document).ToArray();
            foreach (var pair in query)
            {
                if (expect["noEcho"]?.GetValue<bool>() != true) continue;
                var raw = RawString(pair.Value);
                if (raw is null || raw.Length < 6) continue;
                Assert(!values.Contains(raw, StringComparer.Ordinal),
                    id + " does not echo supplied " + pair.Key);
            }
            Assert(!WalkKeys(document).Any(key => new[] { "askingPrice", "registeredConsideration",
                    "price", "dutyAmountNonZero", "liveIgreAsr", "officialValuation",
                    "paymentInstruction", "echoedInput", "stackTrace", "connectionString",
                    "credential", "identityNumber", "listingIdEcho", "queryEcho" }.Contains(key,
                        StringComparer.Ordinal)),
                id + " error contains no forbidden/echo key");
        }

        // ---- Goldens: closed enums, fixture fidelity, non-coercion, LD-04 ----
        Assert(Enum.GetNames<AsrGuidanceUnit>().SequenceEqual(
                new[] { "INR_PER_CARPET_SQFT", "INR_PER_LAND_SQM" }),
            "AsrGuidanceUnit is exactly the closed two-value vocabulary");
        Assert(Enum.GetNames<AsrAvailabilityState>().SequenceEqual(
                new[] { "AVAILABLE", "UNAVAILABLE", "NOT_INDEXED" }),
            "AsrAvailabilityState is exactly the closed three-value vocabulary");
        Assert(AsrValuationLimits.AllowedListingIds.SequenceEqual(new[]
        {
            AsrValuationLimits.WakadListingId, AsrValuationLimits.HinjawadiListingId,
            AsrValuationLimits.MissingCoverageListingId,
        }), "live fixture allow-list is exactly the three contract fixtures");

        var wakadProjection = AsrValuationProjectionFactory.Create(
            AsrValuationLimits.OperationGetAsrValuation,
            AsrValuationLimits.WakadListingId, "en",
            AsrValuationFixture.Find(AsrValuationLimits.WakadListingId)!.Asr);
        var hinjawadiProjection = AsrValuationProjectionFactory.Create(
            AsrValuationLimits.OperationGetAsrValuation,
            AsrValuationLimits.HinjawadiListingId, "mr",
            AsrValuationFixture.Find(AsrValuationLimits.HinjawadiListingId)!.Asr);
        var missingProjection = AsrValuationProjectionFactory.Create(
            AsrValuationLimits.OperationGetAsrValuation,
            AsrValuationLimits.MissingCoverageListingId, "en",
            AsrValuationFixture.Find(AsrValuationLimits.MissingCoverageListingId)!.Asr);

        Assert(wakadProjection.Asr.RatePerUnit == 6850m && wakadProjection.Asr.Unit == AsrGuidanceUnit.INR_PER_CARPET_SQFT
              && wakadProjection.Asr.EffectiveDate == AsrValuationLimits.EffectiveDate
              && wakadProjection.Asr.FiscalYear == AsrValuationLimits.FiscalYear
              && wakadProjection.Asr.ZoneLabel == AsrValuationLimits.WakadZoneLabel
              && wakadProjection.Asr.PropertyCategory == AsrValuationLimits.WakadPropertyCategory
              && wakadProjection.Asr.Purpose == AsrValuationLimits.GuidancePurpose
              && wakadProjection.Asr.RatePerUnit != 0m,
            "Wakad golden fixture fidelity with a non-zero rate");
        Assert(hinjawadiProjection.Asr.RatePerUnit == 24500m && hinjawadiProjection.Asr.Unit == AsrGuidanceUnit.INR_PER_LAND_SQM
              && hinjawadiProjection.Asr.EffectiveDate == AsrValuationLimits.EffectiveDate
              && hinjawadiProjection.Asr.FiscalYear == AsrValuationLimits.FiscalYear
              && hinjawadiProjection.Asr.ZoneLabel == AsrValuationLimits.HinjawadiZoneLabel
              && hinjawadiProjection.Asr.PropertyCategory == AsrValuationLimits.HinjawadiPropertyCategory
              && hinjawadiProjection.Asr.Purpose == AsrValuationLimits.GuidancePurpose
              && hinjawadiProjection.Asr.RatePerUnit != 0m,
            "Hinjawadi golden fixture fidelity with a non-zero rate");
        Assert(missingProjection.Asr.State == AsrAvailabilityState.UNAVAILABLE
              && missingProjection.Asr.Reason == AsrValuationLimits.MissingCoverageReason
              && missingProjection.Asr.RatePerUnit is null && missingProjection.Asr.Unit is null
              && missingProjection.Asr.EffectiveDate is null,
            "missing-coverage golden keeps UNAVAILABLE nulls and never zero");
        Assert(!ProjectionJson(missingProjection).ToJsonString().Contains("\"ratePerUnit\":0",
                StringComparison.Ordinal),
            "missing-coverage JSON never emits a zero rate");

        // LD-04 is byte-identical to the contract in both languages and present
        // in every 200; the mapper also carries the exact no-inference notice.
        var ld04 = contract["ld04"]!.AsObject();
        var domainLd04 = AsrLd04.PriceIndependence();
        Assert(RawString(ld04["english"]) == domainLd04.English
              && RawString(ld04["marathi"]) == domainLd04.Marathi,
            "domain LD-04 English and Marathi are byte-identical to the accepted contract");
        Assert(AsrPriceIndependence.PriceIndependence().NoAskingPriceInferenceNotice
                == AsrValuationLimits.NoAskingPriceInferenceNotice,
            "domain price-independence mapper carries the exact no-inference notice");
        foreach (var projection in new[] { wakadProjection, hinjawadiProjection, missingProjection,
            notIndexedAsr, notIndexedStamp })
        {
            var disclosures = projection.Disclosures;
            Assert(disclosures.PriceIndependence.Ld04.English == domainLd04.English
                  && disclosures.PriceIndependence.Ld04.Marathi == domainLd04.Marathi,
                projection.Operation + " carries verbatim LD-04 in both languages");
            Assert(disclosures.PriceIndependence.NoAskingPriceInferenceNotice
                    == AsrValuationLimits.NoAskingPriceInferenceNotice,
                projection.Operation + " carries the no-asking-price-inference notice");
            Assert(projection.PendingHumanGates.SequenceEqual(AsrValuationLimits.PendingHumanGates),
                projection.Operation + " carries the full pending human gate list");
        }

        // ---- Stamp-duty non-coercion: null amount, false computation, no payment ----
        var stampWakad = AsrValuationProjectionFactory.Create(
            AsrValuationLimits.OperationGetStampDutyGuidance,
            AsrValuationLimits.WakadListingId, "en",
            AsrValuationFixture.Find(AsrValuationLimits.WakadListingId)!.Asr);
        var stampMissing = AsrValuationProjectionFactory.Create(
            AsrValuationLimits.OperationGetStampDutyGuidance,
            AsrValuationLimits.MissingCoverageListingId, "en",
            AsrValuationFixture.Find(AsrValuationLimits.MissingCoverageListingId)!.Asr);
        foreach (var projection in new[] { stampWakad, stampMissing, notIndexedStamp })
        {
            var guidance = projection.StampDutyGuidance
                ?? throw new InvalidOperationException("missing stamp guidance");
            Assert(guidance.DutyAmount is null && guidance.ComputationPerformed == false
                  && guidance.State == projection.Asr.State
                  && guidance.Currency == AsrValuationLimits.Currency
                  && guidance.ComputationAuthority == AsrValuationLimits.ComputationAuthority
                  && guidance.Notice == AsrValuationLimits.StampDutyNotice,
                projection.Operation + " carries null dutyAmount, false computation and the exact authority/notice");
            Assert(guidance.IsMirrorOf(projection.Asr), "stamp guidance mirrors the ASR state exactly");
            guidance.Validate();
            Assert(projection.Disclosures.StampDuty is not null
                  && projection.Disclosures.StampDuty.ComputationNotice == AsrValuationLimits.ComputationNotice
                  && projection.Disclosures.StampDuty.PaymentNotice == AsrValuationLimits.PaymentNotice
                  && projection.Disclosures.StampDuty.ComputationAuthority
                      == AsrValuationLimits.ComputationAuthority,
                "stamp disclosures carry computation, payment and authority notices");
            var json = ProjectionJson(projection).ToJsonString();
            Assert(json.Contains("\"dutyAmount\":null", StringComparison.Ordinal)
                  && !json.Contains("\"paymentFacilitated\"", StringComparison.Ordinal),
                "stamp JSON has null dutyAmount and no payment-facilitation key");
        }
        Assert(wakadProjection.Disclosures.StampDuty is null
              && notIndexedAsr.Disclosures.StampDuty is null,
            "ASR projections omit the stamp-duty disclosure block");

        // ---- No price inference: no forbidden keys anywhere in any output ----
        var forbiddenKeys = new HashSet<string>(StringComparer.Ordinal)
        {
            "askingPrice", "registeredConsideration", "price", "dutyAmountNonZero",
            "liveIgreAsr", "officialValuation", "paymentInstruction", "paymentFacilitated",
            "amountEmitted", "echoedInput", "stackTrace", "connectionString", "credential",
            "identityNumber", "listingIdEcho", "queryEcho",
        };
        foreach (var projection in new[]
        {
            wakadProjection, hinjawadiProjection, missingProjection, notIndexedAsr, notIndexedStamp,
            stampWakad, stampMissing,
        })
        {
            Assert(!WalkKeys(ProjectionJson(projection)).Any(key => forbiddenKeys.Contains(key)),
                projection.Operation + " projection contains no forbidden price/live/payment key");
        }

        // ---- Determinism and operation isolation ----
        var repeat = await new AsrValuationPreviewService(adapter)
            .GetAsrValuationAsync(RequestFromResponse(Payload("asr-response-wakad-available")), cancellationToken);
        Assert(JsonNode.DeepEquals(ProjectionJson(repeat.Projection!), ProjectionJson(wakadProjection)),
            "identical validated input yields a deterministic projection");
        var repeat2 = await new AsrValuationPreviewService(adapter)
            .GetAsrValuationAsync(RequestFromResponse(Payload("asr-response-wakad-available")), cancellationToken);
        Assert(JsonNode.DeepEquals(ProjectionJson(repeat.Projection!), ProjectionJson(repeat2.Projection!)),
            "repeated calls produce identical JSON (no per-call mutable state)");

        // The path and the service method own the envelope; a caller-supplied
        // discriminator cannot cross them.
        var cross = await new AsrValuationPreviewService(adapter)
            .GetAsrValuationAsync(RequestFromQuery(
                new JsonObject { ["listingId"] = AsrValuationLimits.WakadListingId, ["lang"] = "en" },
                "GET", AsrValuationLimits.PathAsrValuation,
                AsrValuationLimits.OperationGetStampDutyGuidance), cancellationToken);
        Assert(cross.Valid && cross.Projection!.Operation == AsrValuationLimits.OperationGetAsrValuation
              && cross.Projection.StampDutyGuidance is null,
            "a caller stamp-duty discriminator on the ASR path cannot cross into the stamp envelope");
        var crossStamp = await new AsrValuationPreviewService(adapter)
                    .GetStampDutyGuidanceAsync(RequestFromQuery(
                        new JsonObject { ["listingId"] = AsrValuationLimits.WakadListingId, ["lang"] = "en" },
                        "GET", AsrValuationLimits.PathStampDutyGuidance,
                        AsrValuationLimits.OperationGetAsrValuation), cancellationToken);
                Assert(crossStamp.Valid && crossStamp.Projection!.Operation
                        == AsrValuationLimits.OperationGetStampDutyGuidance
                      && crossStamp.Projection.StampDutyGuidance is not null
                      && crossStamp.Projection.StampDutyGuidance.DutyAmount is null
                      && crossStamp.Projection.Asr.RatePerUnit == 6850m,
                    "an ASR discriminator on the stamp-duty path cannot cross into the ASR envelope");

        // ---- Null reader and cancellation handling ----
        try
        {
            _ = new AsrValuationPreviewService(null!);
            throw new InvalidOperationException("null reader was accepted by the constructor");
        }
        catch (ArgumentNullException)
        {
            Assert(true, "service rejects a null reader with ArgumentNullException");
        }

        var nullReaderResult = await nullReaderService.GetAsrValuationAsync(
            RequestFromQuery(Payload("asr-request-wakad-valid")["query"]!.AsObject(),
                "GET", AsrValuationLimits.PathAsrValuation), cancellationToken);
        Assert(!nullReaderResult.Valid && nullReaderResult.Status == AsrValuationPreviewService.StatusNotFound
              && nullReaderResult.Error?.Code == AsrValuationErrorCodes.UnknownListingId
              && nullReaderResult.Projection is null,
            "null reader yields a bounded 404 with no projection");
        var nullReaderJson = JsonSerializer.Serialize(nullReaderResult, webOptions);
        Assert(!nullReaderJson.Contains(AsrValuationLimits.WakadListingId, StringComparison.Ordinal),
            "reader-gap 404 does not echo the listing id");

        var nullRequestResult = await new AsrValuationPreviewService(adapter)
            .GetAsrValuationAsync(null, cancellationToken);
        Assert(!nullRequestResult.Valid && nullRequestResult.Status == AsrValuationPreviewService.StatusBadRequest
              && nullRequestResult.Error?.Code == AsrValuationErrorCodes.InvalidQuery
              && nullRequestResult.Projection is null,
            "null request is handled cleanly as INVALID_QUERY 400");

        using (var preCancelled = new CancellationTokenSource())
        {
            preCancelled.Cancel();
            recordingReader.Reset();
            try
            {
                await recordingService.GetAsrValuationAsync(
                    RequestFromQuery(Payload("asr-request-wakad-valid")["query"]!.AsObject(),
                        "GET", AsrValuationLimits.PathAsrValuation), preCancelled.Token);
                throw new InvalidOperationException("pre-cancelled service token was ignored");
            }
            catch (OperationCanceledException)
            {
                Assert(true, "service observes a pre-cancellation token before the port");
            }
            Assert(recordingReader.Calls.Count == 0,
                "pre-cancelled request never reaches the read port");
        }

        try
        {
            await cancellingService.GetAsrValuationAsync(
                RequestFromQuery(Payload("asr-request-wakad-valid")["query"]!.AsObject(),
                    "GET", AsrValuationLimits.PathAsrValuation), cancellationToken);
            throw new InvalidOperationException("cancellation inside the port was not observed");
        }
        catch (OperationCanceledException)
        {
            Assert(true, "service propagates cancellation observed inside the port");
        }

        Console.WriteLine($"{checks} focused MHP-NET-093 service checks passed");
        return checks;
    }

    // Records real port calls so a check fails closed if the service stops
    // consulting the wired adapter or consults it for a rejected request.
    private sealed class RecordingReader : IAsrValuationPreviewRead
    {
        private readonly IAsrValuationPreviewRead inner;
        private readonly List<string> calls = [];

        public RecordingReader(IAsrValuationPreviewRead inner) => this.inner = inner;

        public IReadOnlyList<string> Calls => calls;

        public void Reset() => calls.Clear();

        public async ValueTask<AsrValuationFixture?> GetAsync(
            string listingId, CancellationToken cancellationToken)
        {
            calls.Add(listingId);
            return await inner.GetAsync(listingId, cancellationToken);
        }
    }

    private sealed class NullReader : IAsrValuationPreviewRead
    {
        public ValueTask<AsrValuationFixture?> GetAsync(
            string listingId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult<AsrValuationFixture?>(null);
        }
    }

    private sealed class CancellingReader : IAsrValuationPreviewRead
        {
            private readonly IAsrValuationPreviewRead inner;

            public CancellingReader(IAsrValuationPreviewRead inner) => this.inner = inner;

            public async ValueTask<AsrValuationFixture?> GetAsync(
                string listingId, CancellationToken cancellationToken)
            {
                using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                linked.Cancel();
                return await inner.GetAsync(listingId, linked.Token);
            }
        }
}
