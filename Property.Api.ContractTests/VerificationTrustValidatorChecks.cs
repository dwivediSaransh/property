using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-052 checks: exercise the real pure validator and domain types
// against every accepted NET051 request/response example plus explicit positive,
// negative, hostile-input, closed-envelope and non-coercion cases. No HTTP
// endpoint, identity, persistence, provider or client cutover is exercised here
// (NET-053 synthetic service, NET-054 route and NET-055 parity are later slices).
public static class VerificationTrustValidatorChecks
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
        void CheckArray(string[] actual, JsonNode? node, string label)
        {
            var expected = node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();
            Check(actual.SequenceEqual(expected), label);
        }
        static IEnumerable<string> AllKeys(JsonNode? node)
        {
            if (node is JsonObject obj)
            {
                foreach (var pair in obj)
                {
                    yield return pair.Key;
                    foreach (var nested in AllKeys(pair.Value)) yield return nested;
                }
            }
            else if (node is JsonArray arr)
            {
                foreach (var item in arr)
                    foreach (var nested in AllKeys(item)) yield return nested;
            }
        }
        void CheckErrors(string label, VerificationValidationResult result)
        {
            foreach (var error in result.Errors)
            {
                Check(error.ClientSafe && VerificationTrustErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                      label + " error " + error.Code + " is client-safe and in the closed set");
                Check(error.Message == VerificationTrustErrorCodes.ClientMessages[error.Code],
                      label + " bounded client-safe message for " + error.Code);
                Check(!error.Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                      && !error.Message.Contains('/') && !error.Message.Contains('\\')
                      && !error.Message.Contains('@') && !error.Message.Contains('\'')
                      && !error.Message.Contains('<') && !error.Message.Contains('>'),
                      label + " error " + error.Code + " message has no diagnostic, echo or private detail");
            }
        }

        // Contract identity, boundary and closed vocabulary parity.
        Check(contract["contract"]?.GetValue<string>() == VerificationTrustLimits.Contract,
              "NET051 contract identity matches domain constant");
        Check(contract["story"]?.GetValue<string>() == VerificationTrustLimits.ContractStory,
              "contract story is the accepted predecessor MHP-NET-051");
        Check(contract["boundary"]?["runtimeEndpointInThisSlice"]?.GetValue<bool>() is false
              && contract["boundary"]?["provenanceOnly"]?.GetValue<bool>() is true,
              "contract reserves no runtime endpoint and stays synthetic-provenance only");
        var boundary = VerificationTrustBoundary.Synthetic();
        Check(boundary.Stateless && !boundary.Persisted && !boundary.RuntimeEndpointInThisSlice
              && !boundary.ProviderCall && !boundary.PiiLogged && !boundary.ExternalNetworkCall,
              "stateless/no-persistence/no-provider/no-PII boundary invariants");

        var canonical = contract["vocabularies"]!["canonical"]!.AsObject();
        CheckArray(VerificationVocabularies.RegistryCoverageStates, canonical["registryCoverage"],
                   "canonical registry coverage states match contract");
        CheckArray(VerificationVocabularies.CourtCheckStates, canonical["courtCheck"],
                   "canonical court check states match contract");
        CheckArray(VerificationVocabularies.RorExtractStates, canonical["rorExtract"],
                   "canonical RoR extract states match contract");
        CheckArray(VerificationVocabularies.ViewVocabularies, canonical["listingVocabulary"],
                   "canonical view vocabulary matches contract");
        CheckArray(VerificationVocabularies.EntitlementStates, canonical["entitlement"],
                   "canonical entitlement states match contract");
        CheckArray(VerificationVocabularies.Outcomes,
                   contract["canonicalModel"]!["VerificationEvaluation"]!["outcome"],
                   "evaluation outcomes match contract");
        CheckArray(VerificationVocabularies.RequestFields,
                   contract["canonicalModel"]!["VerificationEvaluateRequest"]!["required"],
                   "closed evaluate request keys match contract");
        CheckArray(VerificationVocabularies.RequestFields,
                   contract["operations"]![0]!["request"]!["requiredKeys"],
                   "evaluate operation required keys match contract");
        CheckArray(VerificationVocabularies.SummaryQueryFields,
                   contract["operations"]![1]!["allowedQueryParameters"],
                   "summary allowed query parameters match contract");

        var closed = contract["constraints"]!["closedEnvelope"]!.AsObject();
        CheckArray(VerificationVocabularies.PrivateFields, closed["forbiddenPrivateFields"],
                   "private field deny-list matches contract");
        CheckArray(VerificationVocabularies.MutationFields, closed["forbiddenMutationFields"],
                   "mutation field deny-list matches contract");
        var forbiddenResponseFields = closed["forbiddenResponseFields"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        var contractCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(node => node!.GetValue<string>()).OrderBy(code => code, StringComparer.Ordinal).ToArray();
        Check(VerificationTrustErrorCodes.All.OrderBy(code => code, StringComparer.Ordinal)
              .SequenceEqual(contractCodes), "closed error code set matches contract");
        Check(contract["constraints"]!["listingId"]!["maxLength"]!.GetValue<int>()
              == VerificationTrustLimits.MaxListingIdLength, "listing id length bound matches contract");
        Check(contract["constraints"]!["payload"]!["maxBodyBytes"]!.GetValue<int>()
              == VerificationTrustLimits.MaxBodyBytes, "payload size bound matches contract");
        Check(contract["provenance"]!["kind"]!.GetValue<string>() == VerificationTrustLimits.SyntheticProvenanceKind
              && contract["provenance"]!["statement"]!.GetValue<string>() == VerificationTrustLimits.ProvenanceStatement,
              "synthetic provenance factory matches contract");
        Check(contract["serverSessionEntitlement"]!["forcedStateForThisSlice"]!.GetValue<string>()
              == VerificationTrustLimits.EntitlementServerLocked
              && contract["serverSessionEntitlement"]!["canViewPaidIntelligence"]!.GetValue<bool>() is false,
              "server-locked entitlement with no paid intelligence matches contract");
        CheckArray(VerificationVocabularies.LegalDisclaimerIds,
                   new JsonArray(contract["legalDisclaimers"]!.AsArray()
                       .Select(item => (JsonNode?)item!["id"]!.GetValue<string>()).ToArray()),
                   "seven Maharashtra legal disclaimer ids match contract");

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

        void CheckPreview(string id, JsonObject golden, VerificationTrustPreview preview)
        {
            Check(preview.ListingId == golden["listingId"]!.GetValue<string>()
                  && preview.Outcome == golden["outcome"]!.GetValue<string>(),
                  id + " listing id and bounded outcome match golden");
            var reg = golden["registryTransactions"]!.AsObject();
            Check(preview.RegistryTransactions.State == reg["state"]!.GetValue<string>()
                  && preview.RegistryTransactions.RecordedTransactions == Long(reg["recordedTransactions"])
                  && preview.RegistryTransactions.CountLabel == reg["countLabel"]!.GetValue<string>()
                  && preview.RegistryTransactions.Scope == reg["scope"]!.GetValue<string>()
                  && preview.RegistryTransactions.Notice == reg["notice"]!.GetValue<string>(),
                  id + " registry projection matches golden");
            var court = golden["courtCheck"]!.AsObject();
            Check(preview.CourtCheck.State == court["state"]!.GetValue<string>()
                  && preview.CourtCheck.Scope == court["scope"]!.GetValue<string>()
                  && preview.CourtCheck.CheckedAt == RawString(court["checkedAt"])
                  && preview.CourtCheck.BoundaryNotice == court["boundaryNotice"]!.GetValue<string>(),
                  id + " court projection and boundary notice match golden");
            var ror = golden["rorExtract"]!.AsObject();
            Check(preview.RorExtract.State == ror["state"]!.GetValue<string>()
                  && preview.RorExtract.ExtractKind == ror["extractKind"]!.GetValue<string>()
                  && preview.RorExtract.Scope == ror["scope"]!.GetValue<string>()
                  && preview.RorExtract.CheckedAt == RawString(ror["checkedAt"])
                  && preview.RorExtract.BoundaryNotice == ror["boundaryNotice"]!.GetValue<string>(),
                  id + " RoR projection and boundary notice match golden");
            var entitlement = golden["entitlement"]!.AsObject();
            Check(preview.Entitlement.State == entitlement["state"]!.GetValue<string>()
                  && !preview.Entitlement.CanViewPaidIntelligence
                  && entitlement["canViewPaidIntelligence"]!.GetValue<bool>() is false
                  && preview.Entitlement.Notice == entitlement["notice"]!.GetValue<string>(),
                  id + " forced server-locked entitlement matches golden");
            Check(preview.LegalDisclaimers.SequenceEqual(
                      golden["legalDisclaimers"]!.AsArray().Select(item => item!.GetValue<string>())),
                  id + " all seven legal disclaimers in contract order");
            var provenance = golden["provenance"]!.AsObject();
            Check(preview.Provenance.Kind == provenance["kind"]!.GetValue<string>()
                  && preview.Provenance.NotLive == provenance["notLive"]!.GetValue<bool>()
                  && preview.Provenance.NoSourceRightsClaim == provenance["noSourceRightsClaim"]!.GetValue<bool>()
                  && preview.Provenance.NoTitleOrOwnershipClaim == provenance["noTitleOrOwnershipClaim"]!.GetValue<bool>()
                  && preview.Provenance.NoLitigationClearanceClaim == provenance["noLitigationClearanceClaim"]!.GetValue<bool>()
                  && preview.Provenance.NoCourtSearchExhaustivenessClaim == provenance["noCourtSearchExhaustivenessClaim"]!.GetValue<bool>()
                  && preview.Provenance.NoRoRAsTitleClaim == provenance["noRoRAsTitleClaim"]!.GetValue<bool>()
                  && preview.Provenance.Statement == provenance["statement"]!.GetValue<string>()
                  && preview.Provenance.SourceFixtureId == RawString(provenance["sourceFixtureId"]),
                  id + " synthetic provenance matches golden");
        }

        var pairedRequests = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["eval-resp-zero"] = "eval-req-web-zero",
            ["eval-resp-unavailable-not-zero"] = "eval-req-unavailable-with-client-zero",
            ["summary-resp-known"] = "summary-req-known",
        };

        var requestsById = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
        int requestExamples = 0, responseExamples = 0, acceptedExamples = 0, rejectedExamples = 0;
        foreach (var entry in contract["examples"]!.AsArray())
        {
            var example = entry!.AsObject();
            var id = example["id"]!.GetValue<string>();
            var op = example["op"]!.GetValue<string>();
            var direction = example["direction"]!.GetValue<string>();
            var payload = example["payload"]!.AsObject();
            var expect = example["expect"]!.AsObject();
            var expectedValid = expect["valid"]!.GetValue<bool>();
            var expectedCode = RawString(expect["errorCode"]);

            if (direction == "request")
            {
                requestExamples++;
                requestsById[id] = payload;
                var result = op == "summary"
                    ? VerificationTrustValidator.ValidateSummary(BuildSummary(payload))
                    : VerificationTrustValidator.ValidateEvaluate(BuildEvaluate(payload));
                Check(result.Valid == expectedValid, id + " validity");
                if (expectedCode is null)
                {
                    Check(result.Errors.Count == 0, id + " has no errors");
                    if (op == "summary")
                    {
                        Check(result.SummaryQuery is not null && result.Preview is null,
                              id + " accepted summary carries only a normalized query");
                    }
                    else
                    {
                        Check(result.Preview is not null && result.SummaryQuery is null,
                              id + " accepted evaluate carries a normalized preview");
                    }
                    acceptedExamples++;
                }
                else
                {
                    Check(result.Errors.Count == 1 && result.Errors[0].Code == expectedCode,
                          id + " exact bounded error code");
                    Check(result.Preview is null && result.SummaryQuery is null,
                          id + " rejected result carries no projection");
                    rejectedExamples++;
                }
                CheckErrors(id, result);
                continue;
            }

            responseExamples++;
            if (expectedValid)
            {
                Check(!AllKeys(payload).Any(key => forbiddenResponseFields.Contains(key, StringComparer.Ordinal)),
                      id + " golden response carries no forbidden PII or false-claim key");
            }
            if (payload["error"] is JsonObject errorNode)
            {
                var code = errorNode["code"]!.GetValue<string>();
                Check(VerificationTrustErrorCodes.All.Contains(code, StringComparer.Ordinal),
                      id + " error code is in the closed set");
                Check(errorNode["message"]!.GetValue<string>() == VerificationTrustErrorCodes.ClientMessages[code]
                      && errorNode["clientSafe"]!.GetValue<bool>() is true,
                      id + " exact client-safe error envelope");
                var denied = VerificationValidationResult.Denied(
                    [new VerificationEvaluationError(code, VerificationTrustLimits.FieldRequest,
                        VerificationTrustErrorCodes.ClientMessages[code])]);
                Check(!denied.Valid && denied.Preview is null && denied.SummaryQuery is null,
                      id + " domain denial produces no projection");
            }
            else if (id == "summary-resp-private-field-negative")
            {
                var result = VerificationTrustValidator.ValidateSummary(BuildSummary(payload));
                Check(!result.Valid && result.Errors.Single().Code == VerificationTrustErrorCodes.PrivateFieldsPresent,
                      id + " planted private field is rejected by the real summary validator");
            }
            else if (pairedRequests.TryGetValue(id, out var pairedId))
            {
                Check(requestsById.TryGetValue(pairedId, out var pairedPayload),
                      id + " has matching request example " + pairedId);
                if (op == "summary")
                {
                    var result = VerificationTrustValidator.ValidateSummary(BuildSummary(pairedPayload!));
                    Check(result.Valid && result.SummaryQuery is not null, pairedId + " accepted for summary parity");
                    var summary = new VerificationSummary(
                        result.SummaryQuery!.ListingId,
                        new VerificationRegistryCoverage(
                            payload["registryTransactions"]!["state"]!.GetValue<string>(),
                            Long(payload["registryTransactions"]!["recordedTransactions"]),
                            payload["registryTransactions"]!["countLabel"]!.GetValue<string>(),
                            payload["registryTransactions"]!["scope"]!.GetValue<string>(),
                            payload["registryTransactions"]!["notice"]!.GetValue<string>()),
                        new VerificationCourtCheck(
                            payload["courtCheck"]!["state"]!.GetValue<string>(),
                            payload["courtCheck"]!["scope"]!.GetValue<string>(),
                            RawString(payload["courtCheck"]!["checkedAt"]),
                            payload["courtCheck"]!["boundaryNotice"]!.GetValue<string>()),
                        new VerificationRorExtract(
                            payload["rorExtract"]!["state"]!.GetValue<string>(),
                            payload["rorExtract"]!["extractKind"]!.GetValue<string>(),
                            payload["rorExtract"]!["scope"]!.GetValue<string>(),
                            RawString(payload["rorExtract"]!["checkedAt"]),
                            payload["rorExtract"]!["boundaryNotice"]!.GetValue<string>()),
                        payload["legalDisclaimers"]!.AsArray().Select(item => item!.GetValue<string>()).ToArray(),
                        VerificationProvenance.Synthetic(RawString(payload["provenance"]!["sourceFixtureId"])));
                    Check(summary.RegistryTransactions.RecordedTransactions is null
                          && summary.RegistryTransactions.CountLabel == VerificationTrustNotices.CountUnavailable
                          && summary.LegalDisclaimers.Count == 7,
                          id + " typed verification summary represents the golden with null unavailable count");
                }
                else
                {
                    var result = VerificationTrustValidator.ValidateEvaluate(BuildEvaluate(pairedPayload!));
                    Check(result.Valid && result.Preview is not null, pairedId + " accepted for evaluation parity");
                    CheckPreview(id, payload, result.Preview!);
                }
            }
            else if (id == "eval-resp-recorded-count")
            {
                var result = VerificationTrustValidator.ValidateEvaluate(new VerificationEvaluateRequest(
                    "fixture-pune-office-02", "web",
                    new VerificationRegistryCoverageRequest(
                        "RECORDED_COUNT", 14, true, "Mulshi SRO commercial registry index (synthetic sample)"),
                    new VerificationCourtCheckRequest(
                        "NotAssessed", "Commercial unit synthetic record scope", false, null),
                    new VerificationRorExtractRequest(
                        "NotAssessed", "Pending synthetic revenue extract preview",
                        "Commercial unit synthetic record scope", false, null)));
                Check(result.Valid && result.Preview is not null, id + " recorded count request accepted");
                CheckPreview(id, payload, result.Preview!);
            }
        }
        Check(requestExamples == 17 && responseExamples == 7,
              "all 24 NET051 examples exercised (17 request, 7 response)");
        Check(acceptedExamples == 5 && rejectedExamples == 12,
              "accepted/rejected request outcomes match example expectations");

        // Explicit positive/negative and boundary cases beyond the examples.
        static VerificationEvaluateRequest ValidEvaluate(
            string listingId = "listing-1", string vocabulary = "web",
            string registryState = "ZERO_RECORDED", long? count = 0, bool countPresent = true,
            string? registryScope = null, string courtState = "NoMatchesFound", string? courtScope = null,
            string? courtCheckedAt = null, string rorState = "ExtractMatched", string? extractKind = null,
            string? rorScope = null, IReadOnlyList<string>? unknown = null) =>
            new(listingId, vocabulary,
                new VerificationRegistryCoverageRequest(registryState, count, countPresent,
                    registryScope ?? "Synthetic Pune sub-registrar Q3 window (covered preview)"),
                new VerificationCourtCheckRequest(courtState,
                    courtScope ?? "Synthetic Pune district civil-index preview (non-exhaustive)",
                    courtCheckedAt is not null, courtCheckedAt),
                new VerificationRorExtractRequest(rorState, extractKind ?? "Synthetic 7/12",
                    rorScope ?? "Synthetic Pune taluka revenue extract snapshot (non-title)", false, null),
                unknown);

        Check(VerificationTrustValidator.ValidateEvaluate(ValidEvaluate()).Valid,
              "canonical covered-zero request is accepted");
        var nullRequest = VerificationTrustValidator.ValidateEvaluate(null);
        Check(!nullRequest.Valid && nullRequest.Errors.Single().Code == VerificationTrustErrorCodes.InvalidListingId,
              "null evaluate request is rejected with INVALID_LISTING_ID");
        foreach (var badId in new[] { "", "   ", new string('a', VerificationTrustLimits.MaxListingIdLength + 1),
                                      "../secret", "a.b", "x%2Fy" })
        {
            var result = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(listingId: badId));
            Check(!result.Valid && result.Errors.Single().Code == VerificationTrustErrorCodes.InvalidListingId,
                  "malformed listing id is rejected as INVALID_LISTING_ID");
        }
        Check(!VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(listingId: "does-not-exist")).Valid
              && VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(listingId: "does-not-exist"))
                   .Errors.Single().Code == VerificationTrustErrorCodes.UnknownListingId,
              "well-formed unknown listing id is rejected as UNKNOWN_LISTING_ID");
        foreach (var badVocabulary in new[] { "", "tablet", "WEB" })
        {
            var result = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(vocabulary: badVocabulary));
            Check(!result.Valid && result.Errors.Single().Code == VerificationTrustErrorCodes.InvalidVocabulary,
                  "non-canonical vocabulary is rejected as INVALID_VOCABULARY");
        }
        foreach (var badCount in new[] { -1L, long.MinValue })
        {
            var result = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(
                registryState: "RECORDED_COUNT", count: badCount));
            Check(!result.Valid && result.Errors.Single().Code == VerificationTrustErrorCodes.InvalidRegistryCount,
                  "negative registry count is rejected as INVALID_REGISTRY_COUNT");
        }
        var absentCount = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(
            registryState: "RECORDED_COUNT", count: null));
        Check(!absentCount.Valid && absentCount.Errors.Single().Code == VerificationTrustErrorCodes.InvalidRegistryCount,
              "absent count on a counted state is rejected, never rendered as zero");
        var absentKeyCount = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(
            registryState: "ZERO_RECORDED", count: null, countPresent: false));
        Check(!absentKeyCount.Valid && absentKeyCount.Errors.Single().Code == VerificationTrustErrorCodes.InvalidRegistryCount,
              "missing count key is rejected as INVALID_REGISTRY_COUNT");

        foreach (var hostile in new[] { "<script>alert(1)</script>", "x' OR 1=1--", "javascript:alert(1)",
                                        "${jndi:ldap://x}", "<img src=x onerror=alert(1)>" })
        {
            var idResult = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(listingId: hostile));
            Check(!idResult.Valid && idResult.Errors.Single().Code == VerificationTrustErrorCodes.InvalidListingId
                  && idResult.Errors.All(e => !e.Message.Contains(hostile, StringComparison.Ordinal)),
                  "hostile listing id is rejected with bounded code and no echo");
            var scopeResult = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(registryScope: hostile));
            Check(!scopeResult.Valid && scopeResult.Errors.Single().Code == VerificationTrustErrorCodes.InvalidRegistryScope
                  && scopeResult.Errors.All(e => !e.Message.Contains(hostile, StringComparison.Ordinal)),
                  "hostile registry scope is rejected with bounded code and no echo");
            var courtResult = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(courtScope: hostile));
            Check(!courtResult.Valid && courtResult.Errors.Single().Code == VerificationTrustErrorCodes.InvalidCourtState,
                  "hostile court scope is rejected within the closed code set");
            var rorResult = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(
                extractKind: hostile, rorScope: hostile));
            Check(!rorResult.Valid && rorResult.Errors.Single().Code == VerificationTrustErrorCodes.InvalidRorExtractKind,
                  "hostile RoR extract kind is rejected within the closed code set");
        }

        var coercedZero = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(
            registryState: "UNAVAILABLE", count: 50,
            courtState: "Unavailable", rorState: "Unavailable"));
        Check(coercedZero.Valid && coercedZero.Preview!.RegistryTransactions.RecordedTransactions is null
              && coercedZero.Preview.RegistryTransactions.CountLabel == VerificationTrustNotices.CountUnavailable
              && coercedZero.Preview.Outcome == VerificationTrustLimits.OutcomeUnavailable,
              "non-coercion: client count on UNAVAILABLE is emitted as null/Unavailable");
        var noMatches = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(
            courtState: "NoMatchesFound", courtCheckedAt: "2026-11-04T09:00:00.000Z"));
        Check(noMatches.Valid && noMatches.Preview!.CourtCheck.CheckedAt == "2026-11-04T09:00:00.000Z"
              && noMatches.Preview.CourtCheck.BoundaryNotice.Contains("does not confirm absence of litigation", StringComparison.Ordinal),
              "zero court matches carries the not-litigation-clearance boundary");
        var matchedRor = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(rorState: "ExtractMatched"));
        Check(matchedRor.Valid && matchedRor.Preview!.RorExtract.BoundaryNotice.Contains("not clean title", StringComparison.Ordinal),
              "matched 7/12 extract carries the not-clean-title boundary");
        var badTimestamp = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(
            courtState: "NoMatchesFound", courtCheckedAt: "not-a-timestamp"));
        Check(!badTimestamp.Valid && badTimestamp.Errors.Single().Code == VerificationTrustErrorCodes.InvalidCourtState,
              "malformed court timestamp is rejected as INVALID_COURT_STATE");

        foreach (var field in VerificationVocabularies.PrivateFields)
        {
            var result = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(unknown: [field]));
            Check(!result.Valid && result.Errors.Single().Code == VerificationTrustErrorCodes.PrivateFieldsPresent,
                  "private field " + field + " rejects the closed evaluate request");
        }
        foreach (var field in VerificationVocabularies.MutationFields)
        {
            var result = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(unknown: [field]));
            Check(!result.Valid && result.Errors.Single().Code == VerificationTrustErrorCodes.MutationFieldsPresent,
                  "mutation field " + field + " rejects the closed evaluate request");
        }
        var unknownField = VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(unknown: ["unexpectedScore"]));
        Check(!unknownField.Valid && unknownField.Errors.Single().Code == VerificationTrustErrorCodes.UnknownFieldsPresent,
              "unknown client-only field is rejected as UNKNOWN_FIELDS_PRESENT");
        var privateWins = VerificationTrustValidator.ValidateEvaluate(
            ValidEvaluate(unknown: ["debug", "ownerPhone", "grantEntitlement"]));
        Check(privateWins.Errors.Single().Code == VerificationTrustErrorCodes.PrivateFieldsPresent,
              "private classification wins over mutation and unknown keys");
        var mutationWins = VerificationTrustValidator.ValidateEvaluate(
            ValidEvaluate(unknown: ["debug", "cleanTitle"]));
        Check(mutationWins.Errors.Single().Code == VerificationTrustErrorCodes.MutationFieldsPresent,
              "mutation classification wins over unknown keys");
        var forgedSummary = VerificationTrustValidator.ValidateSummary(
            new VerificationSummaryRequest("listing-1", "web", null, ["entitlement"]));
        Check(!forgedSummary.Valid && forgedSummary.Errors.Single().Code == VerificationTrustErrorCodes.UnknownFieldsPresent,
              "summary query cannot assert entitlement");

        // Non-vacuity: the checks must discriminate distinct outcomes.
        Check(VerificationTrustValidator.ValidateEvaluate(ValidEvaluate()).Valid
              != VerificationTrustValidator.ValidateEvaluate(ValidEvaluate(vocabulary: "tablet")).Valid,
              "non-vacuity: vocabulary changes validity");
        Check(unknownField.Errors.Single().Code != privateWins.Errors.Single().Code
              && privateWins.Errors.Single().Code != mutationWins.Errors.Single().Code,
              "non-vacuity: unknown, private and mutation classifications are distinguishable");
        Check(absentCount.Errors.Single().Code != badTimestamp.Errors.Single().Code,
              "non-vacuity: count and court denial codes are distinguishable");
        Check(VerificationTrustValidator.ValidateEvaluate(ValidEvaluate()).Preview!.Entitlement.CanViewPaidIntelligence
              == false && forgedSummary.Valid == false,
              "non-vacuity: entitlement stays locked and forged query stays denied");

        return checks;
    }
}
