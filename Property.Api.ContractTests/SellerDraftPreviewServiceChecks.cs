using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// Focused MHP-NET-048 checks: drive the real application service through the
// accepted NET046 examples using the real synthetic catalogue adapter. They
// prove the structured evaluation, synthetic provenance, zero-document
// guarantee, UNAVAILABLE live-publication disclosure, ownership boundary view
// and bounded errors on invalid drafts. No HTTP route, identity, persistence,
// file upload, provider or client cutover is exercised here (NET-049/050).
public static class SellerDraftPreviewServiceChecks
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "SELLER_DRAFT_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET046 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "SELLER_DRAFT_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!;

        Check(contract["contract"]?.GetValue<string>() == SellerLimits.Contract,
              "NET046 seller-draft contract identity matches service constants");
        Check(contract["story"]?.GetValue<string>() == SellerLimits.ContractStory,
              "service is bounded to the accepted predecessor contract");

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
        static bool? Bool(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
        static long? Long(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<long>(out var number) ? number : null;
        static string[] UnknownKeys(JsonObject payload, string[] allowed) =>
            payload.Select(pair => pair.Key)
                   .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                   .ToArray();

        JsonNode? Example(string id)
        {
            foreach (var entry in contract["examples"]!.AsArray())
            {
                var example = entry!.AsObject();
                if (example["id"]?.GetValue<string>() == id) return example;
            }
            return null;
        }

        JsonObject? RequestExampleFor(string errorCode)
        {
            foreach (var entry in contract["examples"]!.AsArray())
            {
                var example = entry!.AsObject();
                if (example["direction"]?.GetValue<string>() != "request") continue;
                if (RawString(example["expect"]?["errorCode"]) == errorCode)
                    return example["payload"]!.AsObject();
            }
            return null;
        }

        static SellerDraftRequest FromPayload(JsonObject payload) => new(
            RawString(payload["propertyType"]),
            RawString(payload["localityId"]),
            RawString(payload["villageName"]),
            RawString(payload["sellerRole"]),
            Bool(payload["sharePhotos"]),
            Bool(payload["consentToShareContact"]),
            Long(payload["expectedPrice"]),
            payload["expectedPrice"] is not null,
            UnknownKeys(payload, SellerVocabularies.RequestFields));

        void CheckProvenance(SellerProvenance provenance, string label)
        {
            Check(provenance.Kind == SellerLimits.SyntheticProvenanceKind
                  && provenance.NotLive && provenance.NoSourceRightsClaim
                  && provenance.NoTitleOrOwnershipClaim && provenance.NoCleanTitleGuarantee
                  && provenance.NoListingPublication
                  && provenance.Statement == SellerLimits.ProvenanceStatement,
                  label + " carries full synthetic provenance on every response");
        }

        void CheckGuarantees(SellerDraftPreview evaluation, string label)
        {
            Check(!evaluation.ZeroDocumentGuarantee.DocumentsRequired
                  && !evaluation.ZeroDocumentGuarantee.FileUploadControlRendered
                  && evaluation.ZeroDocumentGuarantee.Notice == SellerLimits.ZeroDocumentNotice,
                  label + " asserts the zero-document listing guarantee");
            Check(evaluation.LiveListingPublication.State == SellerLimits.ListingPublicationUnavailable
                  && evaluation.LiveListingPublication.Reason == SellerLimits.ListingPublicationReason
                  && evaluation.LiveListingPublication.NoPersistence
                  && evaluation.LiveListingPublication.NoMarketBroadcast
                  && evaluation.LiveListingPublication.Notice == SellerLimits.LivePublicationNotice,
                  label + " discloses UNAVAILABLE live listing publication");
            Check(evaluation.OwnershipBoundary.State == SellerLimits.DeclarationPreviewOnly
                  && evaluation.OwnershipBoundary.Notice == SellerLimits.OwnershipBoundaryNotice
                  && evaluation.OwnershipBoundary.RoleLabel.Length > 0,
                  label + " computes an ownership boundary view without claiming title");
            Check(evaluation.ExpectedPrice.Currency == SellerLimits.Currency
                  && evaluation.ExpectedPrice.Unit == SellerLimits.ExpectedPriceUnit
                  && evaluation.ExpectedPrice.Basis == SellerLimits.ExpectedPriceBasis
                  && evaluation.PriceBoundaryNotice == SellerLimits.PriceBoundaryNotice,
                  label + " keeps the non-binding INR price boundary");
        }

        var service = new SellerDraftPreviewService(new SyntheticSellerDraftPreviewRead());

        // Every accepted request example flows through the real service, not a
        // hand-built result. Validity, outcome, error code and provenance are
        // compared against the accepted contract example.
        int requestExamples = 0, acceptedExamples = 0, rejectedExamples = 0;
        foreach (var entry in contract["examples"]!.AsArray())
        {
            var example = entry!.AsObject();
            if (example["direction"]?.GetValue<string>() != "request") continue;
            var id = example["id"]!.GetValue<string>();
            var payload = example["payload"]!.AsObject();
            var expect = example["expect"]!.AsObject();
            var valid = expect["valid"]!.GetValue<bool>();

            var result = await service.EvaluateAsync(FromPayload(payload), cancellationToken);
            Check((result.Evaluation is not null) == valid, id + " service validity matches example");
            Check(result.Error?.Code == RawString(expect["errorCode"]),
                  id + " service error code matches example");
            Check(result.Outcome == (valid ? SellerLimits.AcceptedOutcome : SellerLimits.RejectedOutcome),
                  id + " service outcome matches example");
            CheckProvenance(result.Provenance, id);
            if (result.Error is not null)
            {
                Check(result.Evaluation is null && result.Error.ClientSafe,
                      id + " rejection carries no evaluation and is client-safe");
                Check(result.Error.Message == SellerErrorCodes.ClientMessages[result.Error.Code],
                      id + " rejection message is bounded closed-copy");
                Check(result.Provenance.SourceFixtureId is null,
                      id + " rejection does not claim a fixture");
                rejectedExamples++;
            }
            else
            {
                CheckGuarantees(result.Evaluation!, id);
                acceptedExamples++;
            }
            requestExamples++;
        }
        Check(requestExamples == 13 && acceptedExamples == 2 && rejectedExamples == 11,
              "all 13 request examples exercised (2 accepted, 11 rejected)");

        // The two accepted response examples are golden payloads. Compare every
        // field of the structured evaluation, the boundary views and the exact
        // synthetic fixture id.
        var acceptedGolden = new (string Id, string FixtureId)[]
        {
            ("validate-resp-owner-declarant-valid", "seller-draft-flat-pune-01"),
            ("validate-resp-authorized-representative-valid", "seller-draft-agri-pcmc-01"),
        };
        foreach (var (goldenId, fixtureId) in acceptedGolden)
        {
            var golden = Example(goldenId);
            Check(golden is not null, goldenId + " accepted response example present");
            var expectedEvaluation = golden!["payload"]!["evaluation"]!.AsObject();
            var requestId = goldenId.Replace("validate-resp-", "validate-req-");
            var requestExample = Example(requestId);
            Check(requestExample is not null, requestId + " matching request example present");
            var result = await service.EvaluateAsync(
                FromPayload(requestExample!["payload"]!.AsObject()), cancellationToken);
            Check(result.Evaluation is not null && result.Error is null
                  && result.Outcome == SellerLimits.AcceptedOutcome,
                  goldenId + " service returns an accepted evaluation only");
            var e = result.Evaluation!;
            Check(e.PropertyType == RawString(expectedEvaluation["propertyType"])
                  && e.LocalityId == RawString(expectedEvaluation["localityId"])
                  && e.VillageName == RawString(expectedEvaluation["villageName"])
                  && e.SellerRole == RawString(expectedEvaluation["sellerRole"])
                  && e.RoleLabel == RawString(expectedEvaluation["roleLabel"])
                  && e.SharePhotos == Bool(expectedEvaluation["sharePhotos"]),
                  goldenId + " evaluation fields match the accepted example");
            var price = expectedEvaluation["expectedPrice"]!.AsObject();
            Check(e.ExpectedPrice.AmountInr == Long(price["amountInr"])
                  && e.ExpectedPrice.Currency == RawString(price["currency"])
                  && e.ExpectedPrice.Unit == RawString(price["unit"])
                  && e.ExpectedPrice.Basis == RawString(price["basis"]),
                  goldenId + " INR expected-price projection matches the example");
            var boundary = expectedEvaluation["ownershipBoundary"]!.AsObject();
            Check(e.OwnershipBoundary.State == RawString(boundary["state"])
                  && e.OwnershipBoundary.RoleLabel == RawString(boundary["roleLabel"])
                  && e.OwnershipBoundary.Notice == RawString(boundary["notice"]),
                  goldenId + " ownership boundary view matches the example byte for byte");
            var zeroDoc = expectedEvaluation["zeroDocumentGuarantee"]!.AsObject();
            Check(!e.ZeroDocumentGuarantee.DocumentsRequired
                  && !e.ZeroDocumentGuarantee.FileUploadControlRendered
                  && e.ZeroDocumentGuarantee.Notice == RawString(zeroDoc["notice"]),
                  goldenId + " zero-document guarantee matches the example byte for byte");
            var publication = expectedEvaluation["liveListingPublication"]!.AsObject();
            Check(e.LiveListingPublication.State == RawString(publication["state"])
                  && e.LiveListingPublication.Reason == RawString(publication["reason"])
                  && e.LiveListingPublication.NoPersistence == Bool(publication["noPersistence"])
                  && e.LiveListingPublication.NoMarketBroadcast == Bool(publication["noMarketBroadcast"])
                  && e.LiveListingPublication.Notice == RawString(publication["notice"]),
                  goldenId + " UNAVAILABLE publication disclosure matches the example");
            var provenance = golden["payload"]!["provenance"]!.AsObject();
            Check(result.Provenance.SourceFixtureId == RawString(provenance["sourceFixtureId"])
                  && result.Provenance.SourceFixtureId == fixtureId
                  && result.Provenance.Kind == RawString(provenance["kind"]),
                  goldenId + " provenance fixture id and kind match the example");
        }

        // The rejected response examples are bounded envelopes. Drive the
        // matching invalid request, then verify error code/copy and that no
        // fixture or evaluation leaks into the rejection.
        foreach (var id in new[]
        {
            "validate-resp-role-required", "validate-resp-consent-false", "validate-resp-invalid-shape"
        })
        {
            var golden = Example(id);
            Check(golden is not null, id + " rejected response example present");
            var expectedError = golden!["payload"]!["error"]!.AsObject();
            var code = RawString(expectedError["code"])!;
            var requestPayload = RequestExampleFor(code);
            Check(requestPayload is not null, id + " matching rejected request example found for " + code);
            var result = await service.EvaluateAsync(
                FromPayload(requestPayload!), cancellationToken);
            Check(result.Error is not null && result.Evaluation is null
                  && result.Outcome == SellerLimits.RejectedOutcome,
                  id + " service returns a rejection with no evaluation");
            Check(result.Error!.Code == code
                  && result.Error.Message == RawString(expectedError["message"])
                  && result.Error.ClientSafe == Bool(expectedError["clientSafe"]),
                  id + " error code, canonical message and clientSafe match the example");
            var provenance = golden["payload"]!["provenance"]!.AsObject();
            Check(result.Provenance.SourceFixtureId is null
                  && result.Provenance.Kind == RawString(provenance["kind"])
                  && result.Provenance.NotLive == Bool(provenance["notLive"])
                  && result.Provenance.NoListingPublication == Bool(provenance["noListingPublication"]),
                  id + " rejection provenance is synthetic with no fixture id");
        }

        // A reader with no matching fixture must not weaken the guarantees or
        // invent a substitute record: the evaluation still carries canonical
        // disclosures and null fixture provenance.
        var noFixture = await new SellerDraftPreviewService(new NoFixtureRead())
            .EvaluateAsync(FromPayload(Example("validate-req-owner-declarant-valid")!["payload"]!.AsObject()), cancellationToken);
        Check(noFixture.Evaluation is not null && noFixture.Error is null
              && noFixture.Provenance.SourceFixtureId is null,
              "a reader gap yields a bounded evaluation with no invented fixture");
        CheckGuarantees(noFixture.Evaluation!, "reader-gap evaluation");

        // Guarantees are service-owned, not reader-supplied: two different
        // fixture ids produce identical disclosures for the same draft shape.
        var flat = await service.EvaluateAsync(FromPayload(Example("validate-req-owner-declarant-valid")!["payload"]!.AsObject()), cancellationToken);
        var agri = await service.EvaluateAsync(FromPayload(Example("validate-req-authorized-representative-valid")!["payload"]!.AsObject()), cancellationToken);
        Check(flat.Evaluation!.ZeroDocumentGuarantee == agri.Evaluation!.ZeroDocumentGuarantee
              && flat.Evaluation.LiveListingPublication == agri.Evaluation.LiveListingPublication
              && flat.Evaluation.OwnershipBoundary.State == agri.Evaluation.OwnershipBoundary.State
              && flat.Provenance.SourceFixtureId != agri.Provenance.SourceFixtureId,
              "canonical disclosures are identical across fixtures while provenance differs");

        // Safe errors never echo a rejected value or leak private data.
        var hostile = Example("validate-req-hostile-village")!["payload"]!.AsObject();
        var hostileResult = await service.EvaluateAsync(FromPayload(hostile), cancellationToken);
        Check(hostileResult.Error?.Code == SellerErrorCodes.HostileInputRejected
              && !hostileResult.Error.Message.Contains("script", StringComparison.OrdinalIgnoreCase)
              && !hostileResult.Error.Message.Contains("DROP", StringComparison.Ordinal)
              && hostileResult.Evaluation is null,
              "hostile draft safe error carries no rejected payload echo");
        var privateResult = await service.EvaluateAsync(
            FromPayload(Example("validate-req-private-fields")!["payload"]!.AsObject()), cancellationToken);
        Check(privateResult.Error?.Code == SellerErrorCodes.PrivateFieldsPresent
              && !privateResult.Error.Message.Contains("9876543210", StringComparison.Ordinal)
              && !privateResult.Error.Message.Contains("governmentId", StringComparison.Ordinal),
              "private-field rejection does not echo contact or identity data");

        // Non-vacuity and defensive guards.
        Check(flat.Evaluation is not null && hostileResult.Error is not null
              && flat.Outcome != hostileResult.Outcome,
              "non-vacuity: accepted and rejected responses are distinguishable");
        try { _ = new SellerDraftPreviewService(null!); throw new InvalidOperationException("null reader accepted"); }
        catch (ArgumentNullException) { Check(true, "null read port is rejected at construction"); }
        using (var cancelled = new CancellationTokenSource())
        {
            cancelled.Cancel();
            try
            {
                await service.EvaluateAsync(
                    FromPayload(Example("validate-req-owner-declarant-valid")!["payload"]!.AsObject()),
                    cancelled.Token);
                throw new InvalidOperationException("pre-cancelled token ignored");
            }
            catch (OperationCanceledException) { Check(true, "pre-cancelled token stops evaluation"); }
        }

        return checks;
    }

    private sealed class NoFixtureRead : ISellerDraftPreviewRead
    {
        public ValueTask<SellerDraftPreviewFixture?> FindFixtureAsync(
            SellerDraftPreview draft, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult<SellerDraftPreviewFixture?>(null);
        }
    }
}
