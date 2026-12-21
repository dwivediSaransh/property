using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// Focused MHP-NET-078 checks: drive the real application service through the
// real synthetic catalogue adapter and the accepted NET076 exact examples and
// goldens. They prove a structured MahaRERA project/promoter preview with the
// registration number, promoter entity, completion dates, a non-color
// compliance/certificate indicator, verbatim statutory disclosures and a
// bounded client-safe 404 for unknown ids. No HTTP route, identity, provider,
// persistence, live MahaRERA portal or client cutover is exercised here
// (NET079/080 remain separate stories).
public static class MahaReraPreviewServiceChecks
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "MAHARERA_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET076 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "MAHARERA_PREVIEW_CONTRACT.json");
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
        string Op(string id) =>
            RawString(Example(id)?["op"]) ?? MahaReraLimits.OperationProjects;

        // From a decoded request example: a non-string value stays null with its
        // key present so the pure validator rejects it instead of coercing it.
        static MahaReraQueryRequest FromQuery(JsonObject query)
        {
            var allowed = new[] { "registrationNumber", "lang" };
            var unknown = query.Select(pair => pair.Key)
                .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                .ToArray();
            return new MahaReraQueryRequest(
                RawString(query["registrationNumber"]),
                query.ContainsKey("registrationNumber"),
                RawString(query["lang"]),
                query.ContainsKey("lang"),
                null,
                unknown);
        }

        JsonObject Catalog(string field, string code)
        {
            foreach (var entry in contract[field]!.AsArray())
                if (RawString(entry!["code"]) == code) return entry!.AsObject();
            throw new InvalidOperationException("Missing " + field + " code " + code);
        }

        var legal = contract["legalBoundaryDisclosures"]!.AsObject();
        var gates = Strings(contract["constraints"]!["pendingHumanGates"]!.AsArray());
        var forbidden = Strings(contract["constraints"]!["errorEnvelope"]!["forbidden"]!.AsArray());
        var privateFields = Strings(contract["promoterEntityCatalog"]!["forbiddenFields"]!.AsArray());
        var regPattern = RawString(contract["registrationNumber"]!["pattern"])!;
        string[] identityKeys =
        [
            "promoterName", "promoterFatherName", "directorName", "phone", "email", "aadhaar", "pan",
            "gstin", "address", "documentImage", "certificatePdf", "governmentId", "ownerPhone",
            "ownerEmail", "echoedInput", "registrationNumberEcho", "stackTrace", "connectionString"
        ];

        var service = new MahaReraPreviewService(new SyntheticMahaReraPreviewRead());
        var recordingReader = new RecordingReader(new SyntheticMahaReraPreviewRead());
        var recordingService = new MahaReraPreviewService(recordingReader);
        var nullService = new MahaReraPreviewService(new NullReader());

        string? DisclosureValue(MahaReraDisclosures d, string key) => key switch
        {
            "reraNonCertificationNotice" => d.ReraNonCertificationNotice,
            "noCleanTitleNotice" => d.NoCleanTitleNotice,
            "mandatoryDisclosureNotice" => d.MandatoryDisclosureNotice,
            "unindexedComplaintsNotice" => d.UnindexedComplaintsNotice,
            "developerDeclarationNotice" => d.DeveloperDeclarationNotice,
            "missingDocumentCaveat" => d.MissingDocumentCaveat,
            "zeroMatchesNotice" => d.ZeroMatchesNotice,
            "unavailableNotice" => d.UnavailableNotice,
            "nonExhaustiveScopeNotice" => d.NonExhaustiveScopeNotice,
            "legalAdviceNotice" => d.LegalAdviceNotice,
            "privacyNotice" => d.PrivacyNotice,
            "entitlementNotice" => d.EntitlementNotice,
            "syntheticOnlyNotice" => d.SyntheticOnlyNotice,
            "provenanceOnlyNotice" => d.ProvenanceOnlyNotice,
            "marathiDraftNotice" => d.MarathiDraftNotice,
            _ => null,
        };

        void CheckProvenance(
            MahaReraProvenance provenance, JsonObject expected, string fixture, string label)
        {
            Check(provenance.Kind == RawString(expected["kind"])
                  && provenance.NotLive == Bool(expected["notLive"])
                  && provenance.SourceRightsStatus == MahaReraLimits.SourceRightsNotApproved
                  && RawString(expected["sourceRightsStatus"]) == MahaReraLimits.SourceRightsNotApproved,
                  label + " synthetic provenance marker matches contract");
            Check(provenance.Statement.Contains(fixture, StringComparison.Ordinal),
                  label + " re-anchors provenance to the consulted fixture");
        }

        void CheckDisclosures(MahaReraDisclosures actual, JsonObject expected, string label)
        {
            var matched = true;
            foreach (var pair in expected)
            {
                var value = DisclosureValue(actual, pair.Key);
                if (value is null || value != RawString(pair.Value)) matched = false;
            }
            Check(matched, label + " keeps every expected verbatim legal boundary disclosure");
            Check(actual.ReraNonCertificationNotice == RawString(legal["reraNonCertificationNotice"])
                  && actual.NoCleanTitleNotice == RawString(legal["noCleanTitleNotice"])
                  && actual.UnindexedComplaintsNotice == RawString(legal["unindexedComplaintsNotice"]),
                  label + " always carries statutory non-certification, no-clean-title and complaint disclosure");
        }

        void CheckNoForbidden(MahaReraPreviewResult result, string label)
        {
            var document = JsonNode.Parse(JsonSerializer.Serialize(result))!;
            var keys = WalkKeys(document).ToArray();
            Check(keys.All(key => !forbidden.Contains(key, StringComparer.OrdinalIgnoreCase)
                                  && !identityKeys.Contains(key, StringComparer.OrdinalIgnoreCase)
                                  && !privateFields.Contains(key, StringComparer.OrdinalIgnoreCase)),
                  label + " serializes no forbidden/PII response key");
        }

        void CheckIndicator(MahaIndicator indicator, JsonObject expected, string label)
        {
            Check(indicator.Symbol == RawString(expected["symbol"])
                  && indicator.Shape == RawString(expected["shape"])
                  && indicator.TextLabel == RawString(expected["labelEn"])
                  && indicator.AriaLabel == RawString(expected["ariaLabel"])
                  && indicator.ColorAlone == Bool(expected["colorAlone"])
                  && !indicator.ColorAlone
                  && indicator.IsClientSafe
                  && MahaReraLimits.IndicatorShapes.Contains(indicator.Shape, StringComparer.Ordinal),
                  label + " non-color symbol/shape/text/aria indicator matches contract");
        }

        async Task CheckProjects(string exampleId, string requestId)
        {
            var payload = Payload(exampleId);
            var query = Payload(requestId)["query"]!.AsObject();
            var result = await service.GetProjectsAsync(FromQuery(query), cancellationToken);
            var registrationNumber = RawString(payload["registrationNumber"])!;
            var locale = RawString(payload["locale"])!;

            Check(result.Valid && result.Status == MahaReraPreviewService.StatusOk
                  && result.Projects is not null && result.Promoters is null
                  && result.Outcome == MahaReraPreviewService.OutcomeProjects,
                  exampleId + " returns a bounded project envelope");
            var envelope = result.Projects!;
            Check(envelope.RegistrationNumber == registrationNumber && envelope.Locale == locale,
                  exampleId + " echoes only the validated registration number and locale");
            CheckProvenance(envelope.Provenance, payload["provenance"]!.AsObject(),
                            registrationNumber, exampleId);

            var coverage = payload["coverage"]!.AsObject();
            Check(envelope.Coverage.State == RawString(coverage["state"])
                  && envelope.Coverage.CountLabel == RawString(coverage["countLabel"])
                  && envelope.Coverage.Notice == RawString(coverage["notice"]),
                  exampleId + " coverage state/count label/notice match contract");

            var expectedProjects = payload["projects"]!.AsArray();
            Check(envelope.Projects.Count == expectedProjects.Count,
                  exampleId + " projected project count matches contract");
            for (var i = 0; i < expectedProjects.Count; i++)
            {
                var expected = expectedProjects[i]!.AsObject();
                var actual = envelope.Projects[i];
                Check(actual.RegistrationNumber == RawString(expected["registrationNumber"])
                      && Regex.IsMatch(actual.RegistrationNumber, regPattern)
                      && actual.RegistrationNumber.Length == MahaReraLimits.RegistrationNumberLength,
                      $"{exampleId} project[{i}] registration number matches accepted P521 shape");
                Check(actual.RegistrationStatus == RawString(expected["registrationStatus"])
                      && actual.District == RawString(expected["district"])
                      && actual.Locality == RawString(expected["locality"])
                      && actual.SanctionedBuildingCount == Long(expected["sanctionedBuildingCount"]),
                      $"{exampleId} project[{i}] status/district/locality/count match contract");
                Check(actual.SanctionedBuildingCount is not 0
                      && actual.ProposedCompletionDate == RawString(expected["proposedCompletionDate"])
                      && actual.ExtendedCompletionDate == RawString(expected["extendedCompletionDate"]),
                      $"{exampleId} project[{i}] preserves proposed/extended dates without coercion");
                Check(actual.CertificateStatus == RawString(expected["certificateStatus"])
                      && actual.SourceRightsStatus == MahaReraLimits.SourceRightsNotApproved
                      && actual.ExtensionApplicationFiled == Bool(expected["extensionApplicationFiled"])
                      && actual.ComplianceIndicator == RawString(expected["complianceIndicator"]),
                      $"{exampleId} project[{i}] certificate/source-rights/extension/compliance codes match contract");
                Check((actual.ExtendedDateProvisional == true)
                      == (Bool(expected["extendedDateProvisional"]) == true),
                      $"{exampleId} project[{i}] emits provisional extended date only when granted by contract");
                Check((actual.RegistrationStatusLabel is null) == !expected.ContainsKey("registrationStatusLabel")
                      && (actual.CertificateStatusLabel is null) == !expected.ContainsKey("certificateStatusLabel")
                      && (!expected.ContainsKey("registrationStatusLabel")
                          || actual.RegistrationStatusLabel == RawString(expected["registrationStatusLabel"]))
                      && (!expected.ContainsKey("certificateStatusLabel")
                          || actual.CertificateStatusLabel == RawString(expected["certificateStatusLabel"])),
                      $"{exampleId} project[{i}] emits localized labels only for the mr locale");
                CheckIndicator(actual.ComplianceIndicatorIndicator,
                    Catalog("projectComplianceIndicators", actual.ComplianceIndicator),
                    $"{exampleId} project[{i}] compliance indicator");
                CheckIndicator(actual.CertificateStatusIndicator,
                    Catalog("certificateStatusCatalog", actual.CertificateStatus),
                    $"{exampleId} project[{i}] certificate indicator");
            }

            CheckDisclosures(envelope.Disclosures, payload["disclosures"]!.AsObject(), exampleId);
            Check(envelope.PendingHumanGates.SequenceEqual(gates)
                  && Strings(payload["pendingHumanGates"]!.AsArray())
                      .All(gate => envelope.PendingHumanGates.Contains(gate, StringComparer.Ordinal)),
                  exampleId + " carries the full pending human gate list");
            CheckNoForbidden(result, exampleId);
        }

        async Task CheckPromoters(string exampleId, string requestId)
        {
            var payload = Payload(exampleId);
            var query = Payload(requestId)["query"]!.AsObject();
            var result = await service.GetPromotersAsync(FromQuery(query), cancellationToken);
            var registrationNumber = RawString(payload["registrationNumber"])!;

            Check(result.Valid && result.Status == MahaReraPreviewService.StatusOk
                  && result.Promoters is not null && result.Projects is null
                  && result.Outcome == MahaReraPreviewService.OutcomePromoters,
                  exampleId + " returns a bounded promoter envelope");
            var envelope = result.Promoters!;
            Check(envelope.RegistrationNumber == registrationNumber
                  && envelope.Locale == RawString(payload["locale"]),
                  exampleId + " echoes only the validated registration number and locale");
            CheckProvenance(envelope.Provenance, payload["provenance"]!.AsObject(),
                            registrationNumber, exampleId);

            var coverage = payload["coverage"]!.AsObject();
            Check(envelope.Coverage.State == RawString(coverage["state"])
                  && envelope.Coverage.CountLabel == RawString(coverage["countLabel"])
                  && envelope.Coverage.Notice == RawString(coverage["notice"]),
                  exampleId + " promoter coverage state/count label/notice match contract");

            var expectedPromoters = payload["promoters"]!.AsArray();
            Check(envelope.Promoters.Count == expectedPromoters.Count,
                  exampleId + " projected promoter count matches contract");
            for (var i = 0; i < expectedPromoters.Count; i++)
            {
                var expected = expectedPromoters[i]!.AsObject();
                var actual = envelope.Promoters[i];
                Check(actual.RegistrationNumber == RawString(expected["registrationNumber"])
                      && actual.PromoterEntity == RawString(expected["promoterEntity"])
                      && actual.DeclarationSummary == RawString(expected["declarationSummary"])
                      && actual.LegalLimitation == RawString(expected["legalLimitation"])
                      && actual.RegistrationStatus == RawString(expected["registrationStatus"])
                      && actual.SourceRightsStatus == MahaReraLimits.SourceRightsNotApproved,
                      $"{exampleId} promoter[{i}] anonymized entity and verbatim limitation match contract");
            }

            CheckDisclosures(envelope.Disclosures, payload["disclosures"]!.AsObject(), exampleId);
            Check(envelope.PendingHumanGates.SequenceEqual(gates)
                  && Strings(payload["pendingHumanGates"]!.AsArray())
                      .All(gate => envelope.PendingHumanGates.Contains(gate, StringComparer.Ordinal)),
                  exampleId + " carries the full pending human gate list");
            CheckNoForbidden(result, exampleId);
        }

        async Task<MahaReraPreviewResult> Reject(string exampleId) =>
            Op(exampleId) == MahaReraLimits.OperationPromoters
                ? await service.GetPromotersAsync(
                    FromQuery(Payload(exampleId)["query"]!.AsObject()), cancellationToken)
                : await service.GetProjectsAsync(
                    FromQuery(Payload(exampleId)["query"]!.AsObject()), cancellationToken);

        async Task CheckReject(string exampleId)
        {
            var query = Payload(exampleId)["query"]!.AsObject();
            var expect = Expect(exampleId);
            var result = await Reject(exampleId);
            Check(!result.Valid && result.Error is not null
                  && result.Error.Code == RawString(expect["errorCode"])
                  && result.Status == Long(expect["status"])
                  && result.Projects is null && result.Promoters is null
                  && result.Outcome == MahaReraPreviewService.OutcomeRejected,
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
        await CheckProjects("projects-response-registered", "projects-request-registered");
        await CheckProjects("projects-response-delayed", "projects-request-delayed");
        await CheckProjects("projects-response-pending-extension", "projects-request-pending-extension");
        await CheckProjects("projects-response-mr", "projects-request-mr");
        await CheckPromoters("promoters-response-registered", "promoters-request-registered");

        // Accepted request examples and every bounded rejection from the contract.
        foreach (var id in new[]
        {
            "projects-request-registered", "projects-request-delayed",
            "projects-request-pending-extension", "promoters-request-registered", "projects-request-mr"
        })
        {
            var result = await Reject(id);
            Check(Expect(id)["valid"]!.GetValue<bool>() == result.Valid,
                  id + " accepted by the real service");
        }
        foreach (var id in new[]
        {
            "reject-malformed-registration-number", "reject-short-registration-number",
            "reject-unsupported-locale", "reject-unknown-registration-number",
            "reject-private-field", "reject-wrong-type-registration-number",
            "reject-source-rights-assertion"
        })
            await CheckReject(id);

        // A reader gap is a client-safe 404, never a fabricated or neighbouring
        // fixture. Cancellation is observed before the port call.
        var missing = await nullService.GetProjectsAsync(
            new MahaReraQueryRequest("P52100000001", true, null, false), cancellationToken);
        Check(!missing.Valid && missing.Status == MahaReraPreviewService.StatusNotFound
              && missing.Error?.Code == MahaReraErrorCodes.UnknownRegistrationNumber
              && missing.Projects is null && missing.Promoters is null,
              "reader gap yields client-safe 404 with no projection");
        using (var cancelled = new CancellationTokenSource())
        {
            cancelled.Cancel();
            try
            {
                await service.GetProjectsAsync(
                    new MahaReraQueryRequest("P52100000001", true, null, false),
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
        await recordingService.GetProjectsAsync(
            new MahaReraQueryRequest("P52100000001", true, "en-IN", true), cancellationToken);
        Check(recordingReader.Calls.SequenceEqual(new[] { "P52100000001" }),
              "real adapter consulted once with the validated registration number");
        recordingReader.Reset();
        var rejected = await recordingService.GetProjectsAsync(
            new MahaReraQueryRequest("../../etc/passwd", true, null, false), cancellationToken);
        Check(rejected.Status == MahaReraPreviewService.StatusBadRequest
              && recordingReader.Calls.Count == 0,
              "rejected request never reaches the read port");

        // Goldens: no fixture is ever coerced into a registered/compliant badge,
        // the delayed case keeps an elapsed proposed date with no extension,
        // and no private key appears at depth in any projection.
        var delayed = await service.GetProjectsAsync(
            new MahaReraQueryRequest("P52100000002", true, null, false), cancellationToken);
        Check(delayed.Projects!.Projects[0].RegistrationStatus == MahaReraLimits.StatusDelayed
              && delayed.Projects.Projects[0].ExtendedCompletionDate is null
              && delayed.Projects.Projects[0].ComplianceIndicator
                  == MahaReraLimits.ComplianceCompletionElapsed,
              "delayed project preserves elapsed date and elapsed indicator without a fabricated extension");
        var pending = await service.GetProjectsAsync(
            new MahaReraQueryRequest("P52100000003", true, null, false), cancellationToken);
        Check(pending.Projects!.Projects[0].RegistrationStatus == MahaReraLimits.StatusPendingExtension
              && pending.Projects.Projects[0].ExtendedDateProvisional == true
              && pending.Projects.Projects[0].ComplianceIndicator
                  == MahaReraLimits.ComplianceExtensionReview,
              "pending-extension project marks its extended date provisional, never granted");
        var noPromoter = await service.GetPromotersAsync(
            new MahaReraQueryRequest("P52100000002", true, null, false), cancellationToken);
        Check(noPromoter.Promoters!.Promoters.Count == 0
              && noPromoter.Promoters.Coverage.State == MahaReraLimits.CoverageUnavailable,
              "absent promoter fixture fails closed to UNAVAILABLE with an empty promoters[]");
        CheckNoForbidden(delayed, "delayed response");
        CheckNoForbidden(pending, "pending-extension response");
        CheckNoForbidden(noPromoter, "absent-promoter response");
        Check(Regex.IsMatch(MahaReraLimits.AllowedFixtureIds[0], regPattern)
              && MahaReraLimits.AllowedFixtureIds.All(id => id.Length == 12),
              "accepted fixture allow-list matches the bounded P521 shape");

        Console.WriteLine($"{checks} focused MHP-NET-078 checks passed");
        return checks;
    }

    // Counts real port calls so the check fails closed if the service stops
    // consulting the wired adapter (an unused helper is not acceptance).
    private sealed class RecordingReader(IMahaReraPreviewRead inner) : IMahaReraPreviewRead
    {
        private readonly List<string> calls = [];

        public IReadOnlyList<string> Calls => calls;

        public void Reset() => calls.Clear();

        public async ValueTask<MahaReraFixture?> GetAsync(
            string registrationNumber, CancellationToken cancellationToken)
        {
            calls.Add(registrationNumber);
            return await inner.GetAsync(registrationNumber, cancellationToken);
        }
    }

    private sealed class NullReader : IMahaReraPreviewRead
    {
        public ValueTask<MahaReraFixture?> GetAsync(
            string registrationNumber, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult<MahaReraFixture?>(null);
        }
    }
}
