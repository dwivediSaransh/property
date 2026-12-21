using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-042 checks: exercise the real pure validator and domain types
// against every accepted NET041 request example plus explicit positive/negative,
// closed-request and boundary cases. No HTTP registration, persistence, identity
// or provider is exercised here (those are NET-043/044).
public static class InquiryAndIntroductionValidatorChecks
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
        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "INQUIRY_AND_INTRODUCTION_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!;
        Check(contract["contract"]?.GetValue<string>() == InquiryLimits.Contract,
              "accepted NET041 inquiry contract loaded");
        Check(contract["story"]?.GetValue<string>() == InquiryLimits.ContractStory,
              "contract story is the accepted predecessor");
        Check(contract["boundary"]?["noRuntimeEndpoint"]?.GetValue<bool>() is true
              && contract["operation"]?["runtimeEndpointInThisSlice"]?.GetValue<bool>() is false,
              "contract declares no runtime endpoint in this slice");

        static string? RawString(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

        static string[] UnknownKeys(JsonObject payload, string[] allowed) =>
            payload.Select(pair => pair.Key)
                   .Where(key => !allowed.Contains(key, StringComparer.Ordinal))
                   .ToArray();

        void CheckArray(string[] actual, JsonNode? node, string label)
        {
            var expected = node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();
            Check(actual.SequenceEqual(expected), label);
        }

        // App-owned constants mirror the accepted contract rather than invent values.
        var units = contract["units"]!.AsObject();
        Check(units["currency"]!.GetValue<string>() == InquiryLimits.Currency, "INR currency matches contract");
        Check(units["moneyBaseUnit"]!.GetValue<string>() == InquiryLimits.MoneyBaseUnit,
              "RUPEES money base unit matches contract");
        Check(units["messageLengthUnit"]!.GetValue<string>() == InquiryLimits.MessageLengthUnit,
              "CHARACTERS message length unit matches contract");
        Check(units["maxMessageLengthCharacters"]!.GetValue<int>() == InquiryLimits.MaxMessageLengthCharacters,
              "1000-character limit matches contract");

        var envelope = contract["operation"]!["requestEnvelope"]!.AsObject();
        CheckArray(InquiryVocabularies.RequestFields, envelope["requiredFields"], "closed request field set");
        CheckArray(InquiryVocabularies.SyntheticCatalogIds, envelope["fields"]!["listingId"]!["catalog"],
                   "five synthetic fixture ids match contract");
        CheckArray(InquiryVocabularies.Outcomes, contract["operation"]!["responseEnvelope"]!["outcomes"],
                   "response outcomes match contract");
        CheckArray(InquiryVocabularies.ReciprocalStates,
                   contract["reciprocalIntroduction"]!["canonicalStates"], "canonical reciprocal states match contract");
        CheckArray(InquiryVocabularies.MobileFixtureStates,
                   contract["reciprocalIntroduction"]!["mobileFixtureStates"], "mobile fixture refinements match contract");
        var rejected = contract["operation"]!["rejectedRequestFields"]!.AsObject();
        CheckArray(InquiryVocabularies.PrivateFields, rejected["contactAndPrivate"]!["fields"],
                   "private/contact field deny-list matches contract");
        CheckArray(InquiryVocabularies.MutationFields, rejected["mutation"]!["fields"],
                   "mutation/delivery field deny-list matches contract");

        var errorMessages = contract["operation"]!["errorCodes"]!.AsObject();
        foreach (var code in InquiryErrorCodes.All)
            Check(errorMessages[code]?.GetValue<string>() == InquiryErrorCodes.ClientMessages[code],
                  "exact client-safe copy matches contract for " + code);

        var validation = contract["operation"]!["validation"]!.AsObject();
        Check(validation["listingId"]!["missing"]!.GetValue<string>() == InquiryErrorCodes.ListingRequired
              && validation["listingId"]!["blank"]!.GetValue<string>() == InquiryErrorCodes.ListingRequired
              && validation["listingId"]!["unknown"]!.GetValue<string>() == InquiryErrorCodes.UnknownListingId
              && validation["listingId"]!["hostile"]!.GetValue<string>() == InquiryErrorCodes.InvalidListingId,
              "listing error classification matches contract");
        Check(validation["message"]!["missing"]!.GetValue<string>() == InquiryErrorCodes.MessageRequired
              && validation["message"]!["blank"]!.GetValue<string>() == InquiryErrorCodes.MessageRequired
              && validation["message"]!["tooLong"]!.GetValue<string>() == InquiryErrorCodes.MessageTooLong
              && validation["message"]!["hostileContent"]!.GetValue<string>() == InquiryErrorCodes.MessageContentRejected,
              "message error classification matches contract");
        Check(validation["consent"]!["missingOrFalse"]!.GetValue<string>() == InquiryErrorCodes.ConsentRequired
              && validation["consent"]!["nonBoolean"]!.GetValue<string>() == InquiryErrorCodes.ConsentRequired,
              "consent error classification matches contract");
        Check(validation["allErrorsReturned"]!.GetValue<bool>() is true
              && validation["clientSafeMessagesOnly"]!.GetValue<bool>() is true,
              "all-errors and client-safe-only flags match contract");

        // Domain factories mirror the honest disclosure/boundary parts of the contract.
        var provenanceNode = contract["provenance"]!.AsObject();
        var provenance = InquiryProvenance.Synthetic("listing-1");
        Check(provenance.Kind == provenanceNode["kind"]!.GetValue<string>()
              && provenance.NotLive == provenanceNode["notLive"]!.GetValue<bool>()
              && provenance.NoSourceRightsClaim == provenanceNode["noSourceRightsClaim"]!.GetValue<bool>()
              && provenance.NoTitleOrOwnershipClaim == provenanceNode["noTitleOrOwnershipClaim"]!.GetValue<bool>()
              && provenance.NoContactHarvesting == provenanceNode["noContactHarvesting"]!.GetValue<bool>()
              && provenance.Statement == provenanceNode["statement"]!.GetValue<string>(),
              "synthetic provenance factory matches contract");
        var liveNode = contract["liveSubmissionDisclosure"]!.AsObject();
        var live = LiveSubmissionDisclosure.Unavailable();
        Check(live.Status == liveNode["status"]!.GetValue<string>()
              && live.Reason == liveNode["reason"]!.GetValue<string>()
              && live.MobilePreviewReason == liveNode["mobilePreviewReason"]!.GetValue<string>()
              && !live.NetworkCallMade && !live.MessageSent && !live.ContactDetailsShared
              && !live.SellerContactDisclosed && !live.LocaleSelectionUnlocksDelivery,
              "UNAVAILABLE live submission factory matches contract with no delivery");
        var reciprocalNode = contract["reciprocalIntroduction"]!.AsObject();
        Check(InquiryLimits.ConsentRequiredNotice ==
                  reciprocalNode["notices"]![InquiryLimits.ReciprocalConsentRequired]!.GetValue<string>()
              && InquiryLimits.AwaitingSellerNotice ==
                  reciprocalNode["notices"]![InquiryLimits.ReciprocalAwaitingSeller]!.GetValue<string>(),
              "reciprocal notices match accepted web/mobile copy");
        var invariants = reciprocalNode["invariants"]!.AsArray().Select(n => n!.GetValue<string>()).ToArray();
        Check(invariants.Contains("mutualConsentRequired=true", StringComparer.Ordinal)
              && invariants.Contains("sellerContactDisclosed=false", StringComparer.Ordinal)
              && invariants.Contains("introductionInitiated=false", StringComparer.Ordinal)
              && invariants.Contains("sellerResponseGuaranteed=false", StringComparer.Ordinal),
              "reciprocal invariants from contract are represented by domain types");

        var observedErrors = new List<InquiryEvaluationError>();
        int examplesExercised = 0, rejectedExamples = 0, acceptedExamples = 0;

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
            var result = InquiryAndIntroductionValidator.ValidateDraft(request);
            var response = example["response"]!.AsObject();
            var errorNodes = response["validation"]!["errors"]!.AsArray();
            var expectedCodes = errorNodes.Select(e => e!["code"]!.GetValue<string>()).ToArray();
            var expectedFields = errorNodes.Select(e => e!["field"]!.GetValue<string>()).ToArray();

            // The accepted contract declares validation.consent.missingOrFalse=CONSENT_REQUIRED
            // and the story acceptance requires rejecting false consent. The planning example
            // 'inquiry-req-valid-no-consent' contradicts both; the rule and acceptance win.
            // That example is still exercised for its message evaluation and reciprocal state.
            if (id == "inquiry-req-valid-no-consent")
            {
                Check(!result.Valid && result.Errors.Select(e => e.Code)
                        .SequenceEqual(new[] { InquiryErrorCodes.ConsentRequired }),
                      id + " false consent rejected per acceptance rule");
            }
            else
            {
                Check(result.Valid == example["valid"]!.GetValue<bool>(), id + " validity");
                Check(result.Errors.Select(e => e.Code).SequenceEqual(expectedCodes),
                      id + " exact ordered error codes");
            }
            Check(result.Errors.Select(e => e.Field).SequenceEqual(expectedFields)
                  || (id == "inquiry-req-valid-no-consent"
                      && result.Errors.Single().Field == InquiryLimits.FieldConsent),
                  id + " error fields");
            Check(result.Outcome == (id == "inquiry-req-valid-no-consent"
                      ? InquiryLimits.Rejected
                      : response["outcome"]!.GetValue<string>()),
                  id + " outcome");
            foreach (var error in result.Errors)
            {
                observedErrors.Add(error);
                Check(error.Message == errorMessages[error.Code]!.GetValue<string>(),
                      id + " bounded client-safe message for " + error.Code);
            }

            var evaluation = response["messageEvaluation"]!.AsObject();
            Check(result.MessageEvaluation.LengthUnit == evaluation["lengthUnit"]!.GetValue<string>(),
                  id + " length unit");
            Check(result.MessageEvaluation.LengthCharacters == evaluation["lengthCharacters"]!.GetValue<int>(),
                  id + " raw length");
            Check(result.MessageEvaluation.TrimmedLengthCharacters ==
                  evaluation["trimmedLengthCharacters"]!.GetValue<int>(), id + " trimmed length");
            Check(result.MessageEvaluation.MaxLengthCharacters == evaluation["maxLengthCharacters"]!.GetValue<int>(),
                  id + " max length");
            Check(result.MessageEvaluation.RemainingCharacters == evaluation["remainingCharacters"]!.GetValue<int>(),
                  id + " remaining characters");
            Check(result.MessageEvaluation.TrimmedNonEmpty == evaluation["trimmedNonEmpty"]!.GetValue<bool>(),
                  id + " trimmed non-empty");
            Check(result.MessageEvaluation.ContentRejected == evaluation["contentRejected"]!.GetValue<bool>(),
                  id + " content rejected");

            var reciprocal = response["reciprocalIntroduction"]!.AsObject();
            Check(result.ReciprocalIntroduction.State == reciprocal["state"]!.GetValue<string>(),
                  id + " reciprocal state");
            Check(result.ReciprocalIntroduction.Notice == reciprocal["notice"]!.GetValue<string>(),
                  id + " reciprocal notice");
            Check(result.ReciprocalIntroduction.MutualConsentRequired
                  && !result.ReciprocalIntroduction.SellerContactDisclosed
                  && !result.ReciprocalIntroduction.SellerResponseGuaranteed
                  && !result.ReciprocalIntroduction.IntroductionInitiated,
                  id + " concealed-contact reciprocal invariants");

            var listingCheck = InquiryAndIntroductionValidator.CheckListing(RawString(requestNode["listingId"]));
            var listingNode = response["listingCheck"]!.AsObject();
            Check(listingCheck.ListingId == listingNode["listingId"]!.GetValue<string>(), id + " listing check id");
            Check(listingCheck.InSyntheticCatalog == listingNode["inSyntheticCatalog"]!.GetValue<bool>(),
                  id + " listing catalog membership");
            Check(listingCheck.SourceFixtureId == RawString(listingNode["sourceFixtureId"]),
                  id + " listing source fixture id");

            var boundaryNode = response["boundary"]!.AsObject();
            var boundary = InquiryBoundary.Synthetic();
            Check(boundary.Stateless == boundaryNode["stateless"]!.GetValue<bool>()
                  && !boundary.Persisted && !boundary.MessageQueueWrite
                  && !boundary.TelephonyOrProviderCall && !boundary.PiiLogged
                  && !boundary.ContactHarvested && !boundary.RuntimeEndpointInThisSlice,
                  id + " stateless/no-persistence boundary invariants");

            if (result.Valid) acceptedExamples++; else rejectedExamples++;
            examplesExercised++;
        }
        Check(examplesExercised == 14, "all 14 NET041 examples exercised");
        Check(acceptedExamples == 1 && rejectedExamples == 13,
              "one accepted and thirteen rejected example outcomes (false-consent example rejected per rule)");

        // Explicit positive/negative and boundary cases beyond the examples.
        static InquiryDraftRequest ValidDraft(string? listing = "listing-1", string? message = "A valid message body for the preview.",
            bool consent = true, IReadOnlyList<string>? unknown = null) =>
            new(listing, message, consent, unknown);

        var atLimit = InquiryAndIntroductionValidator.ValidateDraft(
            ValidDraft(message: new string('x', InquiryLimits.MaxMessageLengthCharacters)));
        Check(atLimit.Valid && atLimit.MessageEvaluation.LengthCharacters == 1000,
              "exactly 1000 characters is accepted");
        var overLimit = InquiryAndIntroductionValidator.ValidateDraft(
            ValidDraft(message: new string('x', InquiryLimits.MaxMessageLengthCharacters + 1)));
        Check(!overLimit.Valid && overLimit.Errors.Single().Code == InquiryErrorCodes.MessageTooLong,
              "1001 characters is rejected as MESSAGE_TOO_LONG");
        var whitespaceMessage = InquiryAndIntroductionValidator.ValidateDraft(ValidDraft(message: "\t \r\n"));
        Check(!whitespaceMessage.Valid && whitespaceMessage.Errors.Any(e => e.Code == InquiryErrorCodes.MessageRequired),
              "control/whitespace-only message is rejected as MESSAGE_REQUIRED");

        foreach (var hostileListing in new[]
        {
            "listing-1' OR 1=1--", "<script>alert(1)</script>", "../../etc/passwd", "listing-1\u0001",
            new string('a', InquiryLimits.MaxListingIdLength + 1),
        })
        {
            var result = InquiryAndIntroductionValidator.ValidateDraft(ValidDraft(listing: hostileListing));
            Check(result.Errors.Any(e => e.Code == InquiryErrorCodes.InvalidListingId),
                  "hostile listing is rejected as INVALID_LISTING_ID");
            Check(result.Errors.All(e => !e.Message.Contains(hostileListing, StringComparison.Ordinal)),
                  "hostile listing value is never echoed into an error");
        }
        foreach (var hostileMessage in new[]
        {
            "<script>alert('x')</script>", "x OR 1=1; DROP TABLE listings;", "a\u0001b",
            "'); DELETE FROM listings;--", "javascript:alert(1)", "<img src=x onerror=alert(1)>",
        })
        {
            var result = InquiryAndIntroductionValidator.ValidateDraft(ValidDraft(message: hostileMessage));
            Check(result.Errors.Any(e => e.Code == InquiryErrorCodes.MessageContentRejected),
                  "hostile message is rejected as MESSAGE_CONTENT_REJECTED");
            Check(result.Errors.All(e => !e.Message.Contains(hostileMessage, StringComparison.Ordinal)),
                  "hostile message value is never echoed into an error");
            Check(result.MessageEvaluation.ContentRejected, "hostile message is flagged contentRejected");
        }

        foreach (var field in InquiryVocabularies.PrivateFields)
        {
            var result = InquiryAndIntroductionValidator.ValidateDraft(ValidDraft(unknown: [field]));
            Check(!result.Valid && result.Errors.Single().Code == InquiryErrorCodes.PrivateFieldsPresent
                  && result.Errors.Single().Field == InquiryLimits.FieldRequest,
                  "private field " + field + " rejects the closed request");
        }
        foreach (var field in InquiryVocabularies.MutationFields)
        {
            var result = InquiryAndIntroductionValidator.ValidateDraft(ValidDraft(unknown: [field]));
            Check(!result.Valid && result.Errors.Single().Code == InquiryErrorCodes.MutationFieldsRejected,
                  "mutation field " + field + " rejects the closed request");
        }
        var extraField = InquiryAndIntroductionValidator.ValidateDraft(ValidDraft(unknown: ["debug"]));
        Check(!extraField.Valid && extraField.Errors.Single().Code == InquiryErrorCodes.UnknownField
              && extraField.Errors.Single().Field == "debug",
              "unknown field is rejected with the offending key but no value");
        var privacyWins = InquiryAndIntroductionValidator.ValidateDraft(
            ValidDraft(unknown: ["x-custom", "buyerPhone", "persist"]));
        Check(privacyWins.Errors.Single().Code == InquiryErrorCodes.PrivateFieldsPresent,
              "private field classification wins over mutation and unknown keys");
        var mutationWins = InquiryAndIntroductionValidator.ValidateDraft(ValidDraft(unknown: ["x-custom", "send"]));
        Check(mutationWins.Errors.Single().Code == InquiryErrorCodes.MutationFieldsRejected,
              "mutation field classification wins over unknown keys");

        var nullRequest = InquiryAndIntroductionValidator.ValidateDraft(null);
        Check(!nullRequest.Valid && nullRequest.Errors.Select(e => e.Code).SequenceEqual(new[]
        {
            InquiryErrorCodes.ListingRequired, InquiryErrorCodes.MessageRequired, InquiryErrorCodes.ConsentRequired,
        }), "null request returns all three field errors in contract order");
        var nonBooleanConsent = InquiryAndIntroductionValidator.ValidateDraft(new InquiryDraftRequest("listing-1", "A valid message body for the preview.", null));
        Check(!nonBooleanConsent.Valid && nonBooleanConsent.Errors.Any(e => e.Code == InquiryErrorCodes.ConsentRequired),
              "missing or non-boolean consent is rejected as CONSENT_REQUIRED");

        var acceptedWithConsent = InquiryAndIntroductionValidator.ValidateDraft(ValidDraft());
        Check(acceptedWithConsent.Valid
              && acceptedWithConsent.ReciprocalIntroduction.State == InquiryLimits.ReciprocalAwaitingSeller
              && acceptedWithConsent.Preview is not null
              && acceptedWithConsent.Preview.ConsentToShareContact,
              "accepted opt-in draft reaches awaiting-seller state with a normalized preview");
        var rejectedWithConsent = InquiryAndIntroductionValidator.ValidateDraft(
            ValidDraft(listing: "listing-99"));
        Check(!rejectedWithConsent.Valid
              && rejectedWithConsent.ReciprocalIntroduction.State == InquiryLimits.ReciprocalConsentRequired
              && rejectedWithConsent.Preview is null,
              "rejected draft with consent stays at consent-required with no preview");

        // Non-vacuity: the checks must discriminate the distinct outcomes.
        Check(InquiryAndIntroductionValidator.ValidateDraft(ValidDraft()).Valid
              != InquiryAndIntroductionValidator.ValidateDraft(ValidDraft(consent: false)).Valid,
              "non-vacuity: consent changes validity");
        Check(extraField.Errors.Single().Code != privacyWins.Errors.Single().Code,
              "non-vacuity: unknown and private fields are distinguishable");
        Check(overLimit.Errors.Single().Code != whitespaceMessage.Errors.First().Code,
              "non-vacuity: too-long and required message errors are distinguishable");

        foreach (var error in observedErrors)
        {
            Check(error.ClientSafe && InquiryErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                  "error " + error.Code + " is client-safe and in the accepted set");
            Check(!error.Message.Contains("Exception", StringComparison.OrdinalIgnoreCase)
                  && !error.Message.Contains("StackTrace", StringComparison.OrdinalIgnoreCase)
                  && !error.Message.Contains("property-api", StringComparison.OrdinalIgnoreCase)
                  && !error.Message.Contains('/') && !error.Message.Contains('\\')
                  && !error.Message.Contains('@') && !error.Message.Contains('\'')
                  && !error.Message.Contains('<') && !error.Message.Contains('>'),
                  "error " + error.Code + " message has no diagnostic, echo or private detail");
        }

        return checks;
    }
}
