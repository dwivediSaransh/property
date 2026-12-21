using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;
using Property.Api.Infrastructure;

// Focused MHP-NET-043 checks: exercise the real inquiry preview service through
// the app-owned read port against every accepted NET041 example, then prove the
// reader is genuinely consulted (including the absent-catalog safe error),
// cancellation is honoured and the envelope keeps exactly the contract fields.
// No HTTP endpoint, persistence, identity or provider is exercised here.
public static class InquiryPreviewServiceChecks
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
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview", "INQUIRY_AND_INTRODUCTION_PREVIEW_CONTRACT.json")))
                dir = dir.Parent;
            repoRoot = dir?.FullName;
        }
        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("NET041 contract not found; set PROPERTY_REPO_ROOT");
        var contractPath = Path.Combine(repoRoot!, "contracts", "api-preview",
            "INQUIRY_AND_INTRODUCTION_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!;
        Check(contract["contract"]?.GetValue<string>() == InquiryLimits.Contract,
              "accepted NET041 inquiry contract loaded by service checks");
        Check(contract["story"]?.GetValue<string>() == InquiryLimits.ContractStory,
              "service checks target the accepted predecessor contract");
        Check(contract["provenance"]!["requiredOnEveryResponse"]!.GetValue<bool>() is true,
              "contract requires provenance on every response");

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

        static string[] UnknownKeys(JsonObject payload, string[] allowed) =>
            payload.Select(pair => pair.Key)
                   .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                   .ToArray();

        var errorMessages = contract["operation"]!["errorCodes"]!.AsObject();
        var requiredFields = contract["operation"]!["responseEnvelope"]!["requiredFields"]!.AsArray()
            .Select(node => node!.GetValue<string>()).ToArray();
        var service = new InquiryPreviewService(new SyntheticInquiryPreviewRead());

        int examplesExercised = 0, acceptedExamples = 0, rejectedExamples = 0;
        InquiryPreviewEvaluation? firstValidEvaluation = null;

        foreach (var entry in contract["examples"]!.AsArray())
        {
            var example = entry!.AsObject();
            var id = example["id"]!.GetValue<string>();
            var requestNode = example["request"]!.AsObject();
            bool? consent = requestNode["consentToShareContact"] is JsonValue consentValue
                && consentValue.TryGetValue<bool>(out var flag) ? flag : null;
            var request = new InquiryDraftRequest(
                RawString(requestNode["listingId"]),
                RawString(requestNode["message"]),
                consent,
                UnknownKeys(requestNode, InquiryVocabularies.RequestFields));

            var evaluation = await service.EvaluateAsync(request, cancellationToken);
            var expected = example["response"]!.AsObject();

            // The planning example 'inquiry-req-valid-no-consent' contradicts its
            // own rule (consent missingOrFalse=CONSENT_REQUIRED) and the accepted
            // web validator. As in MHP-NET-042, the rule wins; that example is
            // still fully checked for all other envelope fields.
            bool contradictory = id == "inquiry-req-valid-no-consent";
            var expectedCodes = expected["validation"]!["errors"]!.AsArray()
                .Select(error => error!["code"]!.GetValue<string>()).ToArray();
            var expectedFields = expected["validation"]!["errors"]!.AsArray()
                .Select(error => error!["field"]!.GetValue<string>()).ToArray();
            var expectedMessages = expected["validation"]!["errors"]!.AsArray()
                .Select(error => error!["message"]!.GetValue<string>()).ToArray();
            var actualCodes = evaluation.Validation.Errors.Select(error => error.Code).ToArray();
            var actualFields = evaluation.Validation.Errors.Select(error => error.Field).ToArray();
            var actualMessages = evaluation.Validation.Errors.Select(error => error.Message).ToArray();

            var provenanceNode = expected["provenance"]!.AsObject();
            Check(evaluation.Provenance.Kind == provenanceNode["kind"]!.GetValue<string>()
                  && evaluation.Provenance.NotLive == provenanceNode["notLive"]!.GetValue<bool>()
                  && evaluation.Provenance.NoSourceRightsClaim == provenanceNode["noSourceRightsClaim"]!.GetValue<bool>()
                  && evaluation.Provenance.NoTitleOrOwnershipClaim == provenanceNode["noTitleOrOwnershipClaim"]!.GetValue<bool>()
                  && evaluation.Provenance.NoContactHarvesting == provenanceNode["noContactHarvesting"]!.GetValue<bool>()
                  && evaluation.Provenance.SourceFixtureId == RawString(provenanceNode["sourceFixtureId"])
                  && evaluation.Provenance.Statement == provenanceNode["statement"]!.GetValue<string>(),
                  id + " full synthetic provenance on every response");

            Check(evaluation.Outcome == (contradictory
                      ? InquiryLimits.Rejected
                      : expected["outcome"]!.GetValue<string>()), id + " outcome");

            var listingNode = expected["listingCheck"]!.AsObject();
            Check(evaluation.ListingCheck.ListingId == listingNode["listingId"]!.GetValue<string>()
                  && evaluation.ListingCheck.InSyntheticCatalog == listingNode["inSyntheticCatalog"]!.GetValue<bool>()
                  && evaluation.ListingCheck.SourceFixtureId == RawString(listingNode["sourceFixtureId"]),
                  id + " listingCheck matches the resolved fixture");

            if (contradictory)
            {
                Check(!evaluation.Validation.Valid
                      && actualCodes.SequenceEqual(new[] { InquiryErrorCodes.ConsentRequired })
                      && actualFields.SequenceEqual(new[] { InquiryLimits.FieldConsent }),
                      id + " false consent rejected per accepted rule");
            }
            else
            {
                Check(evaluation.Validation.Valid == expected["validation"]!["valid"]!.GetValue<bool>(),
                      id + " validation flag");
                Check(actualCodes.SequenceEqual(expectedCodes), id + " ordered error codes");
                Check(actualFields.SequenceEqual(expectedFields), id + " ordered error fields");
                Check(actualMessages.SequenceEqual(expectedMessages), id + " exact client-safe messages");
            }
            foreach (var error in evaluation.Validation.Errors)
                Check(error.ClientSafe && errorMessages[error.Code]?.GetValue<string>() == error.Message,
                      id + " bounded client-safe error for " + error.Code);

            var messageNode = expected["messageEvaluation"]!.AsObject();
            var message = evaluation.MessageEvaluation;
            Check(message.LengthUnit == messageNode["lengthUnit"]!.GetValue<string>()
                  && message.LengthCharacters == messageNode["lengthCharacters"]!.GetValue<int>()
                  && message.TrimmedLengthCharacters == messageNode["trimmedLengthCharacters"]!.GetValue<int>()
                  && message.MaxLengthCharacters == messageNode["maxLengthCharacters"]!.GetValue<int>()
                  && message.RemainingCharacters == messageNode["remainingCharacters"]!.GetValue<int>()
                  && message.TrimmedNonEmpty == messageNode["trimmedNonEmpty"]!.GetValue<bool>()
                  && message.ContentRejected == messageNode["contentRejected"]!.GetValue<bool>(),
                  id + " messageEvaluation");

            var liveNode = expected["liveSubmission"]!.AsObject();
            var live = evaluation.LiveSubmission;
            Check(live.Status == liveNode["status"]!.GetValue<string>()
                  && live.Reason == liveNode["reason"]!.GetValue<string>()
                  && live.MobilePreviewReason == liveNode["mobilePreviewReason"]!.GetValue<string>()
                  && !live.NetworkCallMade && !live.MessageSent && !live.ContactDetailsShared
                  && !live.SellerContactDisclosed && !live.LocaleSelectionUnlocksDelivery,
                  id + " UNAVAILABLE live transmission disclosure with no delivery");

            var reciprocalNode = expected["reciprocalIntroduction"]!.AsObject();
            var reciprocal = evaluation.ReciprocalIntroduction;
            Check(reciprocal.State == reciprocalNode["state"]!.GetValue<string>()
                  && reciprocal.Notice == reciprocalNode["notice"]!.GetValue<string>()
                  && reciprocal.MutualConsentRequired && !reciprocal.SellerContactDisclosed
                  && !reciprocal.SellerResponseGuaranteed && !reciprocal.IntroductionInitiated,
                  id + " reciprocal introduction boundary notice");

            var boundaryNode = expected["boundary"]!.AsObject();
            var boundary = evaluation.Boundary;
            Check(boundary.Stateless == boundaryNode["stateless"]!.GetValue<bool>()
                  && boundary.Persisted == boundaryNode["persisted"]!.GetValue<bool>()
                  && boundary.MessageQueueWrite == boundaryNode["messageQueueWrite"]!.GetValue<bool>()
                  && boundary.TelephonyOrProviderCall == boundaryNode["telephonyOrProviderCall"]!.GetValue<bool>()
                  && boundary.PiiLogged == boundaryNode["piiLogged"]!.GetValue<bool>()
                  && boundary.ContactHarvested == boundaryNode["contactHarvested"]!.GetValue<bool>()
                  && boundary.RuntimeEndpointInThisSlice == boundaryNode["runtimeEndpointInThisSlice"]!.GetValue<bool>(),
                  id + " stateless/no-persistence boundary");

            if (evaluation.Outcome == InquiryLimits.PreviewValidated)
            {
                acceptedExamples++;
                firstValidEvaluation ??= evaluation;
            }
            else rejectedExamples++;
            examplesExercised++;
        }
        Check(examplesExercised == 14, "all 14 NET041 examples exercised through the service");
        Check(acceptedExamples == 1 && rejectedExamples == 13,
              "one validated and thirteen rejected examples (false-consent rejected per rule)");

        // Explicit wire shape: the evaluation serializes to exactly the eight
        // top-level fields the accepted contract requires, nothing more.
        var serialized = JsonSerializer.Serialize(firstValidEvaluation,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        var wireKeys = JsonNode.Parse(serialized)!.AsObject().Select(pair => pair.Key)
            .OrderBy(key => key, StringComparer.Ordinal);
        Check(wireKeys.SequenceEqual(requiredFields.OrderBy(key => key, StringComparer.Ordinal)),
              "evaluation exposes exactly the eight contract response fields");

        static InquiryDraftRequest ValidDraft(string listing = "listing-1") =>
            new(listing, "A valid message body for the preview.", true);

        // Non-vacuity: the reader is the catalogue authority, not decoration.
        // A reader with no fixture must turn an otherwise valid draft into a
        // bounded UNKNOWN_LISTING_ID rejection with no fixture provenance.
        var gapReader = new FixedReader(null);
        var gap = await new InquiryPreviewService(gapReader).EvaluateAsync(ValidDraft(), cancellationToken);
        Check(gap.Outcome == InquiryLimits.Rejected && !gap.Validation.Valid
              && gap.Validation.Errors.Single().Code == InquiryErrorCodes.UnknownListingId
              && gap.Validation.Errors.Single().Field == InquiryLimits.FieldListingId
              && gap.Validation.Errors.Single().Message == InquiryErrorCodes.ClientMessages[InquiryErrorCodes.UnknownListingId],
              "absent catalogue id yields safe UNKNOWN_LISTING_ID rejection");
        Check(!gap.ListingCheck.InSyntheticCatalog && gap.ListingCheck.SourceFixtureId is null
              && gap.Provenance.SourceFixtureId is null
              && gap.Provenance.Kind == InquiryLimits.SyntheticProvenanceKind,
              "absent fixture removes source id from listingCheck and provenance");
        Check(gap.ReciprocalIntroduction.State == InquiryLimits.ReciprocalConsentRequired
              && !gap.ReciprocalIntroduction.IntroductionInitiated,
              "absent catalogue id cannot advance reciprocal introduction");
        Check(gapReader.Calls == 1 && gapReader.LastRequested == "listing-1",
              "reader is consulted with the requested listing id");
        Check(firstValidEvaluation is not null && gap.Outcome != firstValidEvaluation.Outcome
              && gap.Validation.Errors.Count != firstValidEvaluation.Validation.Errors.Count,
              "non-vacuity: present and absent fixtures are distinguishable");

        // A port that returns a different fixture must not be trusted: the
        // service treats a mismatched id as no fixture instead of claiming a
        // substitute record.
        var widened = await new InquiryPreviewService(
            new FixedReader(new InquiryPreviewFixture("listing-2")))
            .EvaluateAsync(ValidDraft("listing-1"), cancellationToken);
        Check(widened.Outcome == InquiryLimits.Rejected
              && widened.Validation.Errors.Single().Code == InquiryErrorCodes.UnknownListingId
              && widened.ListingCheck.SourceFixtureId is null,
              "reader may not substitute a different listing fixture");

        // Cancellation is observed before the port is consulted.
        using (var cancelled = new CancellationTokenSource())
        {
            cancelled.Cancel();
            var counted = new FixedReader(new InquiryPreviewFixture("listing-1"));
            try
            {
                await new InquiryPreviewService(counted).EvaluateAsync(ValidDraft(), cancelled.Token);
                throw new InvalidOperationException("pre-cancelled evaluation was not cancelled");
            }
            catch (OperationCanceledException) { Check(true, "pre-cancelled token aborts evaluation"); }
            Check(counted.Calls == 0, "pre-cancelled token short-circuits the read port");
        }

        // Reader failures propagate rather than silently fabricating a preview.
        try
        {
            await new InquiryPreviewService(new ThrowingReader())
                .EvaluateAsync(ValidDraft(), cancellationToken);
            throw new InvalidOperationException("reader failure was swallowed");
        }
        catch (InvalidOperationException ex) when (ex.Message == "reader failure")
        {
            Check(true, "reader failure propagates without a fabricated evaluation");
        }

        // A null request is a bounded rejection, not an exception.
        var nullEvaluation = await service.EvaluateAsync(null, cancellationToken);
        Check(!nullEvaluation.Validation.Valid
              && nullEvaluation.Validation.Errors.Any(error => error.Code == InquiryErrorCodes.ListingRequired)
              && nullEvaluation.ListingCheck.ListingId == string.Empty
              && nullEvaluation.Provenance.SourceFixtureId is null,
              "null request yields a bounded client-safe rejection");

        return checks;
    }

    private sealed class FixedReader(InquiryPreviewFixture? fixture) : IInquiryPreviewRead
    {
        public int Calls { get; private set; }
        public string? LastRequested { get; private set; }

        public ValueTask<InquiryPreviewFixture?> FindByListingIdAsync(
            string? listingId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Calls++;
            LastRequested = listingId;
            return ValueTask.FromResult(fixture);
        }
    }

    private sealed class ThrowingReader : IInquiryPreviewRead
    {
        public ValueTask<InquiryPreviewFixture?> FindByListingIdAsync(
            string? listingId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            throw new InvalidOperationException("reader failure");
        }
    }
}
