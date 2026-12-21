using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// Focused MHP-NET-053 checks: drive the real application service through the
// accepted NET051 examples using the real synthetic catalogue adapter. They
// prove the structured evaluation, synthetic provenance, explicit non-guarantee
// of title, unavailable-vs-zero-recorded distinction, legal boundary copy and
// bounded errors on unknown listings. No HTTP route, identity, entitlement
// grant, persistence, provider or client cutover is exercised here (NET-054/055).
public static class VerificationTrustPreviewServiceChecks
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "VERIFICATION_TRUST_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET051 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "VERIFICATION_TRUST_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static long? Long(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<long>(out var number) ? number : null;
        static string[] UnknownKeys(JsonObject payload, string[] allowed) =>
            payload.Select(pair => pair.Key)
                   .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                   .ToArray();

        static bool? Bool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;

        JsonObject? Example(string id)
        {
            foreach (var entry in contract["examples"]!.AsArray())
            {
                var example = entry!.AsObject();
                if (example["id"]?.GetValue<string>() == id) return example;
            }
            return null;
        }

        VerificationRegistryCoverageRequest? BuildRegistry(JsonObject? node) =>
            node is null ? null : new VerificationRegistryCoverageRequest(
                RawString(node["state"]), Long(node["recordedTransactions"]),
                node.ContainsKey("recordedTransactions"), RawString(node["scope"]));
        VerificationCourtCheckRequest? BuildCourt(JsonObject? node) =>
            node is null ? null : new VerificationCourtCheckRequest(
                RawString(node["state"]), RawString(node["scope"]),
                node.ContainsKey("checkedAt"), RawString(node["checkedAt"]));
        VerificationRorExtractRequest? BuildRor(JsonObject? node) =>
            node is null ? null : new VerificationRorExtractRequest(
                RawString(node["state"]), RawString(node["extractKind"]), RawString(node["scope"]),
                node.ContainsKey("checkedAt"), RawString(node["checkedAt"]));
        VerificationEvaluateRequest BuildEvaluate(JsonObject payload) => new(
            RawString(payload["listingId"]), RawString(payload["vocabulary"]),
            BuildRegistry(payload["registryCoverage"] as JsonObject),
            BuildCourt(payload["courtCheck"] as JsonObject),
            BuildRor(payload["rorExtract"] as JsonObject),
            UnknownKeys(payload, VerificationVocabularies.RequestFields));
        VerificationSummaryRequest BuildSummary(JsonObject payload)
        {
            var query = payload["query"] as JsonObject;
            return new VerificationSummaryRequest(
                RawString(payload["listingId"]),
                query is null ? null : RawString(query["vocabulary"]),
                UnknownKeys(payload, VerificationVocabularies.SummaryEnvelopeFields),
                query is null ? null : UnknownKeys(query, VerificationVocabularies.SummaryQueryFields));
        }

        void CheckProvenance(VerificationProvenance provenance, string label)
        {
            Check(provenance.Kind == VerificationTrustLimits.SyntheticProvenanceKind
                  && provenance.NotLive && provenance.NoSourceRightsClaim
                  && provenance.NoTitleOrOwnershipClaim && provenance.NoLitigationClearanceClaim
                  && provenance.NoCourtSearchExhaustivenessClaim && provenance.NoRoRAsTitleClaim
                  && provenance.Statement == VerificationTrustLimits.ProvenanceStatement,
                  label + " carries full synthetic provenance with explicit non-guarantee of title");
        }

        void CheckBoundary(VerificationTrustResult result, string label)
        {
            var boundary = result.Boundary;
            Check(boundary == VerificationTrustBoundary.Synthetic()
                  && boundary.Stateless && !boundary.Persisted && !boundary.RuntimeEndpointInThisSlice
                  && !boundary.ProviderCall && !boundary.PiiLogged && !boundary.ExternalNetworkCall,
                  label + " keeps the stateless/no-provider/no-persistence boundary disclosure");
        }

        void CheckEvaluationGolden(string id, JsonObject golden, VerificationTrustResult result)
        {
            var e = result.Evaluation!;
            var expected = golden["payload"]!.AsObject();
            Check(e.ListingId == expected["listingId"]!.GetValue<string>()
                  && e.Outcome == expected["outcome"]!.GetValue<string>(),
                  id + " listing id and bounded outcome match golden");
            var reg = expected["registryTransactions"]!.AsObject();
            Check(e.RegistryTransactions.State == reg["state"]!.GetValue<string>()
                  && e.RegistryTransactions.RecordedTransactions == Long(reg["recordedTransactions"])
                  && e.RegistryTransactions.CountLabel == reg["countLabel"]!.GetValue<string>()
                  && e.RegistryTransactions.Scope == reg["scope"]!.GetValue<string>()
                  && e.RegistryTransactions.Notice == reg["notice"]!.GetValue<string>(),
                  id + " registry projection keeps available vs zero vs unavailable distinct");
            var court = expected["courtCheck"]!.AsObject();
            Check(e.CourtCheck.State == court["state"]!.GetValue<string>()
                  && e.CourtCheck.Scope == court["scope"]!.GetValue<string>()
                  && e.CourtCheck.CheckedAt == RawString(court["checkedAt"])
                  && e.CourtCheck.BoundaryNotice == court["boundaryNotice"]!.GetValue<string>(),
                  id + " court projection and boundary notice match golden");
            var ror = expected["rorExtract"]!.AsObject();
            Check(e.RorExtract.State == ror["state"]!.GetValue<string>()
                  && e.RorExtract.ExtractKind == ror["extractKind"]!.GetValue<string>()
                  && e.RorExtract.Scope == ror["scope"]!.GetValue<string>()
                  && e.RorExtract.CheckedAt == RawString(ror["checkedAt"])
                  && e.RorExtract.BoundaryNotice == ror["boundaryNotice"]!.GetValue<string>(),
                  id + " RoR projection and boundary notice match golden");
            var entitlement = expected["entitlement"]!.AsObject();
            Check(e.Entitlement.State == entitlement["state"]!.GetValue<string>()
                  && !e.Entitlement.CanViewPaidIntelligence
                  && entitlement["canViewPaidIntelligence"]!.GetValue<bool>() is false
                  && e.Entitlement.Notice == entitlement["notice"]!.GetValue<string>(),
                  id + " forced server-locked entitlement matches golden");
            Check(e.LegalDisclaimers.SequenceEqual(
                      expected["legalDisclaimers"]!.AsArray().Select(item => item!.GetValue<string>())),
                  id + " all seven legal disclaimers in contract order");
            var provenance = expected["provenance"]!.AsObject();
            Check(e.Provenance.Kind == provenance["kind"]!.GetValue<string>()
                  && e.Provenance.NotLive == provenance["notLive"]!.GetValue<bool>()
                  && e.Provenance.NoTitleOrOwnershipClaim == provenance["noTitleOrOwnershipClaim"]!.GetValue<bool>()
                  && e.Provenance.NoLitigationClearanceClaim == provenance["noLitigationClearanceClaim"]!.GetValue<bool>()
                  && e.Provenance.NoRoRAsTitleClaim == provenance["noRoRAsTitleClaim"]!.GetValue<bool>()
                  && e.Provenance.Statement == provenance["statement"]!.GetValue<string>()
                  && e.Provenance.SourceFixtureId == RawString(provenance["sourceFixtureId"]),
                  id + " synthetic provenance fixture id and non-guarantee flags match golden");
            Check(result.Summary is not null
                  && result.Summary.ListingId == e.ListingId
                  && result.Summary.RegistryTransactions == e.RegistryTransactions
                  && result.Summary.CourtCheck == e.CourtCheck
                  && result.Summary.RorExtract == e.RorExtract
                  && result.Summary.LegalDisclaimers.SequenceEqual(e.LegalDisclaimers)
                  && result.Summary.Provenance == e.Provenance,
                  id + " structured summary mirrors the evaluated projection without paid fields");
        }

        void CheckSafeError(string label, VerificationTrustResult result, string? expectedCode)
        {
            Check(!result.Valid && result.Evaluation is null && result.Summary is null
                  && result.Error is not null && result.Error.ClientSafe
                  && result.Error.Code == expectedCode
                  && result.Error.Message == VerificationTrustErrorCodes.ClientMessages[result.Error.Code],
                  label + " bounded client-safe error with no projection");
            Check(!result.Error!.Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                  && !result.Error.Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                  && !result.Error.Message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                  && !result.Error.Message.Contains('/') && !result.Error.Message.Contains('\\')
                  && !result.Error.Message.Contains('@') && !result.Error.Message.Contains('\''),
                  label + " error message carries no diagnostic, path or echo");
            Check(result.Outcome == VerificationTrustPreviewService.OutcomeRejected,
                  label + " rejection never reaches an evaluated or summarized outcome");
        }

        Check(contract["contract"]?.GetValue<string>() == VerificationTrustLimits.Contract
              && contract["story"]?.GetValue<string>() == VerificationTrustLimits.ContractStory,
              "service is bounded to the accepted predecessor NET051 contract");

        var service = new VerificationTrustPreviewService(new SyntheticVerificationTrustPreviewRead());

        // Every accepted request example flows through the real service and the
        // real synthetic adapter, not a hand-built result.
        int requestExamples = 0, acceptedExamples = 0, rejectedExamples = 0;
        foreach (var entry in contract["examples"]!.AsArray())
        {
            var example = entry!.AsObject();
            if (example["direction"]?.GetValue<string>() != "request") continue;
            var id = example["id"]!.GetValue<string>();
            var op = example["op"]!.GetValue<string>();
            var payload = example["payload"]!.AsObject();
            var expect = example["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();
            var expectedCode = RawString(expect["errorCode"]);

            var result = op == "summary"
                ? await service.SummarizeAsync(BuildSummary(payload), cancellationToken)
                : await service.EvaluateAsync(BuildEvaluate(payload), cancellationToken);
            Check(result.Valid == valid, id + " service validity matches example");
            Check(result.Error?.Code == expectedCode, id + " service error code matches example");
            CheckBoundary(result, id);
            if (valid)
            {
                Check((op == "evaluate" ? result.Evaluation is not null : result.Summary is not null)
                      && result.Error is null,
                      id + " accepted operation carries only its bounded projection");
                Check(op == "evaluate"
                        ? result.Outcome == VerificationTrustPreviewService.OutcomeEvaluated
                        : result.Outcome == VerificationTrustPreviewService.OutcomeSummarized,
                      id + " accepted outcome matches the operation");
                CheckProvenance(op == "evaluate"
                        ? result.Evaluation!.Provenance
                        : result.Summary!.Provenance,
                    id);
                acceptedExamples++;
            }
            else
            {
                CheckSafeError(id, result, expectedCode);
                rejectedExamples++;
            }
            requestExamples++;
        }
        Check(requestExamples == 17 && acceptedExamples == 5 && rejectedExamples == 12,
              "all 17 request examples exercised through the service (5 accepted, 12 rejected)");

        // Golden response examples compared field by field against the real service.
        var evaluationGoldens = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["eval-resp-zero"] = "eval-req-web-zero",
            ["eval-resp-unavailable-not-zero"] = "eval-req-unavailable-with-client-zero",
            ["eval-resp-recorded-count"] = "fixture-pune-office-02",
        };
        foreach (var (goldenId, requestId) in evaluationGoldens)
        {
            var golden = Example(goldenId);
            Check(golden is not null, goldenId + " golden response present");
            VerificationEvaluateRequest request;
            if (requestId == "fixture-pune-office-02")
            {
                // The recorded-count golden has no paired request example in the
                // contract; construct the declared evidence it describes.
                request = new VerificationEvaluateRequest(
                    "fixture-pune-office-02", "web",
                    new VerificationRegistryCoverageRequest(
                        "RECORDED_COUNT", 14, true, "Mulshi SRO commercial registry index (synthetic sample)"),
                    new VerificationCourtCheckRequest(
                        "NotAssessed", "Commercial unit synthetic record scope", false, null),
                    new VerificationRorExtractRequest(
                        "NotAssessed", "Pending synthetic revenue extract preview",
                        "Commercial unit synthetic record scope", false, null));
            }
            else
            {
                var requestExample = Example(requestId);
                Check(requestExample is not null, requestId + " matching request example present");
                request = BuildEvaluate(requestExample!["payload"]!.AsObject());
            }
            var result = await service.EvaluateAsync(request, cancellationToken);
            Check(result.Valid && result.Evaluation is not null, goldenId + " service accepts the paired request");
            CheckEvaluationGolden(goldenId, golden!, result);
            CheckBoundary(result, goldenId);
        }

        var summaryGolden = Example("summary-resp-known");
        Check(summaryGolden is not null, "summary-resp-known golden present");
        var summaryRequest = Example("summary-req-known");
        Check(summaryRequest is not null, "summary-req-known paired request present");
        var summaryResult = await service.SummarizeAsync(
            BuildSummary(summaryRequest!["payload"]!.AsObject()), cancellationToken);
        Check(summaryResult.Valid && summaryResult.Summary is not null, "summary service accepts the known request");
        var expectedSummary = summaryGolden!["payload"]!.AsObject();
        Check(summaryResult.Summary!.ListingId == expectedSummary["listingId"]!.GetValue<string>()
              && summaryResult.Summary.RegistryTransactions.State
                 == expectedSummary["registryTransactions"]!["state"]!.GetValue<string>()
              && summaryResult.Summary.RegistryTransactions.RecordedTransactions
                 == Long(expectedSummary["registryTransactions"]!["recordedTransactions"])
              && summaryResult.Summary.RegistryTransactions.CountLabel
                 == expectedSummary["registryTransactions"]!["countLabel"]!.GetValue<string>()
              && summaryResult.Summary.LegalDisclaimers.Count == 7
              && summaryResult.Summary.Provenance.SourceFixtureId
                 == RawString(expectedSummary["provenance"]!["sourceFixtureId"]),
              "summary-resp-known bounded projection matches golden with null unavailable count");
        CheckProvenance(summaryResult.Summary.Provenance, "summary-resp-known");
        CheckBoundary(summaryResult, "summary-resp-known");

        // Bounded error goldens and the planted private-field negative golden.
        foreach (var id in new[] { "eval-resp-error", "summary-resp-error" })
        {
            var golden = Example(id);
            Check(golden is not null, id + " error golden present");
            var expectedError = golden!["payload"]!["error"]!.AsObject();
            var code = RawString(expectedError["code"])!;
            var paired = contract["examples"]!.AsArray()
                .Select(entry => entry!.AsObject())
                .First(example => example["direction"]?.GetValue<string>() == "request"
                    && RawString(example["expect"]?["errorCode"]) == code);
            var payload = paired["payload"]!.AsObject();
            var result = paired["op"]?.GetValue<string>() == "summary"
                ? await service.SummarizeAsync(BuildSummary(payload), cancellationToken)
                : await service.EvaluateAsync(BuildEvaluate(payload), cancellationToken);
            CheckSafeError(id, result, code);
            Check(result.Error!.Message == RawString(expectedError["message"])
                  && result.Error.ClientSafe == Bool(expectedError["clientSafe"]),
                  id + " exact bounded client-safe error envelope matches golden");
        }
        var privateNegative = Example("summary-resp-private-field-negative");
        Check(privateNegative is not null, "summary-resp-private-field-negative golden present");
        var privateResult = await service.SummarizeAsync(
            BuildSummary(privateNegative!["payload"]!.AsObject()), cancellationToken);
        CheckSafeError("summary-resp-private-field-negative", privateResult,
            VerificationTrustErrorCodes.PrivateFieldsPresent);

        // Unavailable vs zero-recorded stays distinct even against a client-supplied
        // count, and legal boundary copy is never phrased as title or clearance.
        var coerced = await service.EvaluateAsync(new VerificationEvaluateRequest(
            "listing-3", "web",
            new VerificationRegistryCoverageRequest(
                "UNAVAILABLE", 50, true, "Synthetic PCMC registry coverage unavailable"),
            new VerificationCourtCheckRequest("Unavailable", "Synthetic PCMC plot court coverage unavailable", false, null),
            new VerificationRorExtractRequest("Unavailable", "Unavailable",
                "Synthetic PCMC revenue extract coverage unavailable", false, null)), cancellationToken);
        Check(coerced.Valid && coerced.Evaluation!.Outcome == VerificationTrustLimits.OutcomeUnavailable
              && coerced.Evaluation.RegistryTransactions.RecordedTransactions is null
              && coerced.Evaluation.RegistryTransactions.CountLabel == VerificationTrustNotices.CountUnavailable,
              "UNAVAILABLE with client count 50 emits null/Unavailable and unavailable outcome, never zero");
        var coveredZero = await service.EvaluateAsync(new VerificationEvaluateRequest(
            "listing-1", "web",
            new VerificationRegistryCoverageRequest("ZERO_RECORDED", 0, true, "covered synthetic period"),
            new VerificationCourtCheckRequest("NoMatchesFound", "synthetic civil index", false, null),
            new VerificationRorExtractRequest("ExtractMatched", "Synthetic 7/12",
                "synthetic taluka", false, null)), cancellationToken);
        Check(coveredZero.Valid && coveredZero.Evaluation!.RegistryTransactions.RecordedTransactions == 0
              && coveredZero.Evaluation.RegistryTransactions.CountLabel == VerificationTrustNotices.CountZero
              && coveredZero.Evaluation.RegistryTransactions.CountLabel != VerificationTrustNotices.CountUnavailable
              && coveredZero.Evaluation.CourtCheck.BoundaryNotice.Contains(
                  "does not confirm absence of litigation", StringComparison.Ordinal)
              && coveredZero.Evaluation.RorExtract.BoundaryNotice.Contains(
                  "not clean title", StringComparison.Ordinal),
              "ZERO_RECORDED emits an explicit zero with distinct label and non-title/non-clearance notices");

        // A reader with no matching fixture must not weaken guarantees, invent a
        // substitute or echo the requested id: it is a bounded unknown-listing error.
        var validRequest = BuildEvaluate(Example("eval-req-web-zero")!["payload"]!.AsObject());
        var noFixture = await new VerificationTrustPreviewService(new NoFixtureRead())
            .EvaluateAsync(validRequest, cancellationToken);
        CheckSafeError("reader-gap evaluate", noFixture, VerificationTrustErrorCodes.UnknownListingId);
        var noFixtureSummary = await new VerificationTrustPreviewService(new NoFixtureRead())
            .SummarizeAsync(BuildSummary(Example("summary-req-known")!["payload"]!.AsObject()), cancellationToken);
        CheckSafeError("reader-gap summary", noFixtureSummary, VerificationTrustErrorCodes.UnknownListingId);

        // Reader integration is observable: identical declared evidence against two
        // fixtures keeps identical legal disclosures but a distinct source id.
        var declared = new VerificationEvaluateRequest(
            "listing-1", "web",
            new VerificationRegistryCoverageRequest("ZERO_RECORDED", 0, true, "covered synthetic period"),
            new VerificationCourtCheckRequest("NotAssessed", "synthetic civil index", false, null),
            new VerificationRorExtractRequest("NotAssessed", "Synthetic 7/12", "synthetic taluka", false, null));
        var otherDeclared = declared with { ListingId = "fixture-pune-office-02" };
        var first = await service.EvaluateAsync(declared, cancellationToken);
        var second = await service.EvaluateAsync(otherDeclared, cancellationToken);
        Check(first.Valid && second.Valid
              && first.Evaluation!.LegalDisclaimers.SequenceEqual(second.Evaluation!.LegalDisclaimers)
              && first.Evaluation.Entitlement == second.Evaluation.Entitlement
              && first.Evaluation.Provenance.SourceFixtureId == "listing-1"
              && second.Evaluation.Provenance.SourceFixtureId == "fixture-pune-office-02",
              "disclosures are service-owned across fixtures while reader-sourced provenance differs");

        // Defensive guards and non-vacuity.
        try { _ = new VerificationTrustPreviewService(null!); throw new InvalidOperationException("null reader accepted"); }
        catch (ArgumentNullException) { Check(true, "null read port is rejected at construction"); }
        using (var cancelled = new CancellationTokenSource())
        {
            cancelled.Cancel();
            try
            {
                await service.EvaluateAsync(validRequest, cancelled.Token);
                throw new InvalidOperationException("pre-cancelled token ignored");
            }
            catch (OperationCanceledException) { Check(true, "pre-cancelled token stops evaluation"); }
            try
            {
                await service.SummarizeAsync(
                    BuildSummary(Example("summary-req-known")!["payload"]!.AsObject()), cancelled.Token);
                throw new InvalidOperationException("pre-cancelled token ignored");
            }
            catch (OperationCanceledException) { Check(true, "pre-cancelled token stops summary"); }
        }
        Check(first.Valid != noFixture.Valid && coveredZero.Evaluation!.Outcome != coerced.Evaluation!.Outcome,
              "non-vacuity: reader gap and unavailable/zero outcomes are distinguishable");

        return checks;
    }

    // No-fixture port for the reader-gap negative proof: a validated id with no
    // catalogue projection behaves exactly like an unknown listing.
    private sealed class NoFixtureRead : IVerificationTrustPreviewRead
    {
        public ValueTask<VerificationTrustFixture?> GetAsync(
            string listingId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult<VerificationTrustFixture?>(null);
        }
    }
}
