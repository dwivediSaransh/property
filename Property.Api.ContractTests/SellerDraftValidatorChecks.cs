using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-047 checks: exercise the real pure validator and domain types
// against every accepted NET046 request/response example plus explicit positive,
// negative, hostile-input, closed-envelope and boundary cases. No HTTP endpoint,
// identity, persistence, upload or provider is exercised here (NET-048..050).
public static class SellerDraftValidatorChecks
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
        void CheckArray(string[] actual, JsonNode? node, string label)
        {
            var expected = node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();
            Check(actual.SequenceEqual(expected), label);
        }

        Check(contract["contract"]?.GetValue<string>() == SellerLimits.Contract,
              "NET046 seller-draft contract identity matches domain constant");
        Check(contract["story"]?.GetValue<string>() == SellerLimits.ContractStory,
              "contract story is the accepted predecessor MHP-NET-046");
        Check(contract["boundary"]?["noRuntimeEndpoint"]?.GetValue<bool>() is true
              && contract["boundary"]?["runtimeEndpointInThisSlice"]?.GetValue<bool>() is false
              && contract["operation"]?["reservedButNotRegisteredInThisSlice"]?.GetValue<bool>() is true,
              "contract reserves but does not register a runtime endpoint");

        // App-owned constants mirror the contract rather than invent values.
        var units = contract["units"]!.AsObject();
        Check(units["currency"]!.GetValue<string>() == SellerLimits.Currency, "INR currency matches contract");
        Check(units["moneyBaseUnit"]!.GetValue<string>() == SellerLimits.MoneyBaseUnit,
              "RUPEES money base unit matches contract");
        Check(units["expectedPriceUnit"]!.GetValue<string>() == SellerLimits.ExpectedPriceUnit,
              "INR_RUPEES expected-price unit matches contract");
        var priceConstraint = contract["constraints"]!["expectedPrice"]!.AsObject();
        Check(priceConstraint["minValue"]!.GetValue<long>() == SellerLimits.MinExpectedPriceRupees
              && priceConstraint["maxValue"]!.GetValue<long>() == SellerLimits.MaxExpectedPriceRupees,
              "positive INR price boundary matches contract");
        Check(priceConstraint["integerRupees"]!.GetValue<bool>() is true
              && priceConstraint["noPaise"]!.GetValue<bool>() is true
              && priceConstraint["strictlyPositive"]!.GetValue<bool>() is true,
              "integer/no-paise/strictly-positive price rules match contract");

        var envelope = contract["operation"]!["requestEnvelope"]!.AsObject();
        CheckArray(SellerVocabularies.RequestFields, envelope["acceptedKeys"], "closed accepted key set matches contract");
        CheckArray(SellerVocabularies.RequiredFields, envelope["requiredKeys"], "required keys match contract");
        CheckArray(SellerVocabularies.OptionalFields, envelope["optionalKeys"], "optional keys match contract");
        var responseEnvelope = contract["operation"]!["responseEnvelope"]!.AsObject();
        Check(responseEnvelope["acceptedOutcome"]!.GetValue<string>() == SellerLimits.AcceptedOutcome
              && responseEnvelope["rejectedOutcome"]!.GetValue<string>() == SellerLimits.RejectedOutcome,
              "response outcomes match contract");

        var closed = contract["constraints"]!["closedVocabularies"]!.AsObject();
        CheckArray(SellerVocabularies.PropertyTypes, closed["propertyType"], "property-type vocabulary matches contract");
        CheckArray(SellerVocabularies.SellerRoles, closed["sellerRole"], "seller-role vocabulary matches contract");
        CheckArray(SellerVocabularies.Outcomes, closed["outcome"], "outcome vocabulary matches contract");
        CheckArray(SellerVocabularies.OwnershipBoundaryStates, closed["ownershipBoundaryState"],
                   "ownership-boundary states match contract");
        CheckArray(SellerVocabularies.ListingPublicationStates, closed["listingPublicationState"],
                   "listing-publication state matches contract");
        Check(closed["documentUploadRequired"]!.AsArray().Single()!.GetValue<bool>() is false,
              "document upload required=false matches contract");

        var contractCodes = contract["constraints"]!["errorCodes"]!.AsArray()
            .Select(node => node!.GetValue<string>()).OrderBy(code => code, StringComparer.Ordinal).ToArray();
        Check(SellerErrorCodes.All.OrderBy(code => code, StringComparer.Ordinal).SequenceEqual(contractCodes),
              "closed error code set matches contract");
        var rejected = contract["constraints"]!["rejectedFields"]!.AsObject();
        CheckArray(SellerVocabularies.PrivateFields, rejected["private"]!["names"],
                   "private/identity/contact/title deny-list matches contract");
        CheckArray(SellerVocabularies.MutationFields, rejected["mutation"]!["names"],
                   "mutation/publication/verification deny-list matches contract");

        // Canonical guarantees copied into domain constants (no invented copy).
        var guarantees = contract["guarantees"]!.AsObject();
        Check(guarantees["zeroDocument"]!["notice"]!.GetValue<string>() == SellerLimits.ZeroDocumentNotice
              && guarantees["zeroDocument"]!["documentsRequired"]!.GetValue<bool>() is false
              && guarantees["zeroDocument"]!["fileUploadControlRendered"]!.GetValue<bool>() is false,
              "zero-document guarantee matches accepted copy");
        Check(guarantees["ownershipBoundary"]!["notice"]!.GetValue<string>() == SellerLimits.OwnershipBoundaryNotice
              && guarantees["priceBoundary"]!["notice"]!.GetValue<string>() == SellerLimits.PriceBoundaryNotice,
              "ownership-disclaimer and price-boundary notices match accepted copy");
        Check(guarantees["liveListingPublication"]!["state"]!.GetValue<string>() == SellerLimits.ListingPublicationUnavailable
              && guarantees["liveListingPublication"]!["reason"]!.GetValue<string>() == SellerLimits.ListingPublicationReason
              && guarantees["liveListingPublication"]!["noPersistence"]!.GetValue<bool>() is true
              && guarantees["liveListingPublication"]!["noMarketBroadcast"]!.GetValue<bool>() is true
              && guarantees["liveListingPublication"]!["notice"]!.GetValue<string>() == SellerLimits.LivePublicationNotice,
              "UNAVAILABLE listing publication matches accepted copy");
        var provenanceNode = contract["provenance"]!.AsObject();
        Check(provenanceNode["kind"]!.GetValue<string>() == SellerLimits.SyntheticProvenanceKind
              && provenanceNode["statement"]!.GetValue<string>() == SellerLimits.ProvenanceStatement
              && provenanceNode["requiredOnEveryResponse"]!.GetValue<bool>() is true,
              "synthetic provenance factory matches contract");

        SellerDraftRequest BuildRequest(JsonObject payload) => new(
            RawString(payload["propertyType"]),
            RawString(payload["localityId"]),
            RawString(payload["villageName"]),
            RawString(payload["sellerRole"]),
            Bool(payload["sharePhotos"]),
            Bool(payload["consentToShareContact"]),
            Long(payload["expectedPrice"]),
            payload.ContainsKey("expectedPrice"),
            UnknownKeys(payload, SellerVocabularies.RequestFields));

        void CheckErrors(string label, SellerValidationResult result)
        {
            foreach (var error in result.Errors)
            {
                Check(error.ClientSafe && SellerErrorCodes.All.Contains(error.Code, StringComparer.Ordinal),
                      label + " error " + error.Code + " is client-safe and in the closed set");
                Check(error.Message == SellerErrorCodes.ClientMessages[error.Code],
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

        // Every accepted request example drives the real validator.
        var requestsById = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
        int requestExamples = 0, responseExamples = 0, acceptedExamples = 0, rejectedExamples = 0;
        foreach (var entry in contract["examples"]!.AsArray())
        {
            var example = entry!.AsObject();
            var id = example["id"]!.GetValue<string>();
            var direction = example["direction"]!.GetValue<string>();
            var payload = example["payload"]!.AsObject();
            if (direction == "request")
            {
                requestExamples++;
                requestsById[id] = payload;
                var result = SellerDraftValidator.ValidateDraft(BuildRequest(payload));
                var expect = example["expect"]!.AsObject();
                var expectedValid = expect["valid"]!.GetValue<bool>();
                var expectedCode = RawString(expect["errorCode"]);
                Check(result.Valid == expectedValid, id + " validity");
                if (expectedCode is null)
                {
                    Check(result.Errors.Count == 0, id + " has no errors");
                    Check(result.Preview is not null, id + " accepted result carries a normalized preview");
                    acceptedExamples++;
                }
                else
                {
                    Check(result.Errors.Count == 1 && result.Errors[0].Code == expectedCode,
                          id + " exact bounded error code");
                    Check(result.Preview is null, id + " rejected result carries no evaluation");
                    rejectedExamples++;
                }
                Check(result.Outcome == (result.Valid ? SellerLimits.AcceptedOutcome : SellerLimits.RejectedOutcome),
                      id + " outcome");
                CheckErrors(id, result);
            }
            else
            {
                responseExamples++;
                var outcome = payload["outcome"]!.GetValue<string>();
                var provenance = payload["provenance"]!.AsObject();
                var provenanceModel = SellerProvenance.Synthetic(
                    provenance["sourceFixtureId"] is null ? null : provenance["sourceFixtureId"]!.GetValue<string>());
                Check(provenanceModel.Kind == provenance["kind"]!.GetValue<string>()
                      && provenanceModel.NotLive == provenance["notLive"]!.GetValue<bool>()
                      && provenanceModel.NoSourceRightsClaim == provenance["noSourceRightsClaim"]!.GetValue<bool>()
                      && provenanceModel.NoTitleOrOwnershipClaim == provenance["noTitleOrOwnershipClaim"]!.GetValue<bool>()
                      && provenanceModel.NoCleanTitleGuarantee == provenance["noCleanTitleGuarantee"]!.GetValue<bool>()
                      && provenanceModel.NoListingPublication == provenance["noListingPublication"]!.GetValue<bool>(),
                      id + " synthetic provenance object matches accepted response");

                if (payload["error"] is JsonObject errorNode)
                {
                    Check(outcome == SellerLimits.RejectedOutcome, id + " error envelope outcome");
                    var code = errorNode["code"]!.GetValue<string>();
                    Check(SellerErrorCodes.All.Contains(code, StringComparer.Ordinal),
                          id + " error code is in the closed set");
                    Check(errorNode["message"]!.GetValue<string>() == SellerErrorCodes.ClientMessages[code]
                          && errorNode["clientSafe"]!.GetValue<bool>() is true,
                          id + " exact client-safe error envelope");
                    var denied = SellerValidationResult.Denied(
                        [new SellerEvaluationError(code, SellerLimits.FieldRequest, SellerErrorCodes.ClientMessages[code])]);
                    Check(denied.Outcome == SellerLimits.RejectedOutcome && denied.Preview is null,
                          id + " domain denial produces no evaluation");
                }
                else
                {
                    var evaluation = payload["evaluation"]!.AsObject();
                    var pairedId = id.Replace("-resp-", "-req-", StringComparison.Ordinal);
                    Check(requestsById.TryGetValue(pairedId, out var pairedPayload),
                          id + " has matching request example " + pairedId);
                    var result = SellerDraftValidator.ValidateDraft(BuildRequest(pairedPayload!));
                    Check(result.Valid && result.Preview is not null, pairedId + " accepted for evaluation parity");
                    var preview = result.Preview!;
                    var expectedPrice = evaluation["expectedPrice"]!.AsObject();
                    Check(preview.PropertyType == evaluation["propertyType"]!.GetValue<string>()
                          && preview.LocalityId == evaluation["localityId"]!.GetValue<string>()
                          && preview.VillageName == RawString(evaluation["villageName"])
                          && preview.SellerRole == evaluation["sellerRole"]!.GetValue<string>()
                          && preview.RoleLabel == evaluation["roleLabel"]!.GetValue<string>()
                          && preview.SharePhotos == evaluation["sharePhotos"]!.GetValue<bool>(),
                          id + " normalized fields match accepted evaluation");
                    Check(preview.ExpectedPrice.AmountInr == expectedPrice["amountInr"]!.GetValue<long>()
                          && preview.ExpectedPrice.Currency == expectedPrice["currency"]!.GetValue<string>()
                          && preview.ExpectedPrice.Unit == expectedPrice["unit"]!.GetValue<string>()
                          && preview.ExpectedPrice.Basis == expectedPrice["basis"]!.GetValue<string>(),
                          id + " typed INR expected price matches accepted evaluation");
                    Check(preview.PriceBoundaryNotice == evaluation["priceBoundaryNotice"]!.GetValue<string>(),
                          id + " price boundary notice matches accepted copy");
                    var ownership = evaluation["ownershipBoundary"]!.AsObject();
                    Check(preview.OwnershipBoundary.State == ownership["state"]!.GetValue<string>()
                          && preview.OwnershipBoundary.RoleLabel == ownership["roleLabel"]!.GetValue<string>()
                          && preview.OwnershipBoundary.Notice == ownership["notice"]!.GetValue<string>(),
                          id + " ownership boundary matches accepted evaluation");
                    var zeroDoc = evaluation["zeroDocumentGuarantee"]!.AsObject();
                    Check(!preview.ZeroDocumentGuarantee.DocumentsRequired
                          && !preview.ZeroDocumentGuarantee.FileUploadControlRendered
                          && preview.ZeroDocumentGuarantee.Notice == zeroDoc["notice"]!.GetValue<string>(),
                          id + " zero-document guarantee matches accepted evaluation");
                    var live = evaluation["liveListingPublication"]!.AsObject();
                    Check(preview.LiveListingPublication.State == live["state"]!.GetValue<string>()
                          && preview.LiveListingPublication.Reason == live["reason"]!.GetValue<string>()
                          && preview.LiveListingPublication.NoPersistence == live["noPersistence"]!.GetValue<bool>()
                          && preview.LiveListingPublication.NoMarketBroadcast == live["noMarketBroadcast"]!.GetValue<bool>()
                          && preview.LiveListingPublication.Notice == live["notice"]!.GetValue<string>(),
                          id + " UNAVAILABLE publication matches accepted evaluation");
                    var boundary = SellerBoundary.Synthetic();
                    Check(boundary.Stateless && !boundary.Persisted && !boundary.FileUpload
                          && !boundary.MessageQueueWrite && !boundary.ContactHarvested
                          && !boundary.LivePublication && !boundary.RuntimeEndpointInThisSlice,
                          id + " stateless/no-upload/no-publish boundary invariants");
                    acceptedExamples++;
                }
            }
        }
        Check(requestExamples == 13 && responseExamples == 5, "all 18 NET046 examples exercised (13 request, 5 response)");
        Check(acceptedExamples == 4 && rejectedExamples == 11,
              "accepted/rejected request outcomes match example expectations");

        // Explicit positive/negative and boundary cases beyond the examples.
        static SellerDraftRequest ValidDraft(
            string propertyType = "flat-apartment", string localityId = "pune", string? villageName = null,
            string sellerRole = "owner-declarant", bool sharePhotos = false, bool consent = true,
            long expectedPrice = 7_500_000, bool pricePresent = true, IReadOnlyList<string>? unknown = null) =>
            new(propertyType, localityId, villageName, sellerRole, sharePhotos, consent,
                expectedPrice, pricePresent, unknown);

        var atMinimum = SellerDraftValidator.ValidateDraft(ValidDraft(expectedPrice: SellerLimits.MinExpectedPriceRupees));
        var atMaximum = SellerDraftValidator.ValidateDraft(ValidDraft(expectedPrice: SellerLimits.MaxExpectedPriceRupees));
        Check(atMinimum.Valid && atMinimum.Preview!.ExpectedPrice.AmountInr == 1, "price 1 is accepted");
        Check(atMaximum.Valid && atMaximum.Preview!.ExpectedPrice.AmountInr == SellerLimits.MaxExpectedPriceRupees,
              "price at the upper bound is accepted");
        var overMaximum = SellerDraftValidator.ValidateDraft(
            ValidDraft(expectedPrice: SellerLimits.MaxExpectedPriceRupees + 1));
        Check(!overMaximum.Valid && overMaximum.Errors.Single().Code == SellerErrorCodes.ExpectedPriceTooLarge,
              "price above the bound is rejected as INVALID_EXPECTED_PRICE_TOO_LARGE");
        var nonIntegerPrice = SellerDraftValidator.ValidateDraft(
            new SellerDraftRequest("flat-apartment", "pune", null, "owner-declarant", false, true, null, true));
        Check(!nonIntegerPrice.Valid && nonIntegerPrice.Errors.Single().Code == SellerErrorCodes.InvalidExpectedPrice,
              "present non-integer price is rejected as INVALID_EXPECTED_PRICE");
        var absentPrice = SellerDraftValidator.ValidateDraft(
            new SellerDraftRequest("flat-apartment", "pune", null, "owner-declarant", false, true, null, false));
        Check(!absentPrice.Valid && absentPrice.Errors.Single().Code == SellerErrorCodes.ExpectedPriceRequired,
              "absent price is rejected as INVALID_EXPECTED_PRICE_REQUIRED, never rendered as zero");

        foreach (var hostile in new[]
        {
            "<script>alert('x')</script>", "x' OR 1=1--", "../../etc/passwd", "a\u0001b",
            "javascript:alert(1)", "<img src=x onerror=alert(1)>", "%3Cscript%3E", "${jndi:ldap://x}",
        })
        {
            foreach (var (field, request) in new (string, SellerDraftRequest)[]
            {
                ("propertyType", ValidDraft(propertyType: hostile)),
                ("localityId", ValidDraft(localityId: hostile)),
                ("villageName", ValidDraft(villageName: hostile)),
                ("sellerRole", ValidDraft(sellerRole: hostile)),
            })
            {
                var result = SellerDraftValidator.ValidateDraft(request);
                Check(!result.Valid && result.Errors.Single().Code == SellerErrorCodes.HostileInputRejected,
                      "hostile " + field + " is rejected as HOSTILE_INPUT_REJECTED");
                Check(result.Errors.All(e => !e.Message.Contains(hostile, StringComparison.Ordinal)),
                      "hostile " + field + " value is never echoed into an error");
            }
        }

        foreach (var badLocality in new[] { "", "1pune", "p", "pune!", new string('a', SellerLimits.MaxLocalityIdLength + 1) })
        {
            var result = SellerDraftValidator.ValidateDraft(ValidDraft(localityId: badLocality));
            Check(result.Errors.Any(e => e.Code == SellerErrorCodes.InvalidLocalityId),
                  "malformed locality is rejected as INVALID_LOCALITY_ID");
        }
        var badVillage = SellerDraftValidator.ValidateDraft(ValidDraft(villageName: new string('a', SellerLimits.MaxVillageNameLength + 1)));
        Check(badVillage.Errors.Any(e => e.Code == SellerErrorCodes.InvalidVillageName),
              "over-long village name is rejected as INVALID_VILLAGE_NAME");
        foreach (var badRole in new[] { "", "owner_occupant", "builder_developer", "OWNER-DECLARANT" })
        {
            var result = SellerDraftValidator.ValidateDraft(ValidDraft(sellerRole: badRole));
            Check(result.Errors.Any(e => e.Code == SellerErrorCodes.InvalidSellerRole),
                  "non-canonical/mobile-refinement role is rejected as INVALID_SELLER_ROLE");
        }
        foreach (var badType in new[] { "", "farmhouse", "Commercial Office", "plot" })
        {
            var result = SellerDraftValidator.ValidateDraft(ValidDraft(propertyType: badType));
            Check(result.Errors.Any(e => e.Code == SellerErrorCodes.InvalidPropertyType),
                  "non-canonical property type is rejected as INVALID_PROPERTY_TYPE");
        }

        foreach (var field in SellerVocabularies.PrivateFields)
        {
            var result = SellerDraftValidator.ValidateDraft(ValidDraft(unknown: [field]));
            Check(!result.Valid && result.Errors.Single().Code == SellerErrorCodes.PrivateFieldsPresent,
                  "private field " + field + " rejects the closed request");
        }
        foreach (var field in SellerVocabularies.MutationFields)
        {
            var result = SellerDraftValidator.ValidateDraft(ValidDraft(unknown: [field]));
            Check(!result.Valid && result.Errors.Single().Code == SellerErrorCodes.MutationFieldsPresent,
                  "mutation field " + field + " rejects the closed request");
        }
        var unknownField = SellerDraftValidator.ValidateDraft(ValidDraft(unknown: ["currentStep"]));
        Check(!unknownField.Valid && unknownField.Errors.Single().Code == SellerErrorCodes.UnknownFieldsPresent,
              "unknown client-only field is rejected as UNKNOWN_FIELDS_PRESENT");
        var privateWins = SellerDraftValidator.ValidateDraft(ValidDraft(unknown: ["debug", "ownerPhone", "persistDraft"]));
        Check(privateWins.Errors.Single().Code == SellerErrorCodes.PrivateFieldsPresent,
              "private classification wins over mutation and unknown keys");
        var mutationWins = SellerDraftValidator.ValidateDraft(ValidDraft(unknown: ["debug", "publishListing"]));
        Check(mutationWins.Errors.Single().Code == SellerErrorCodes.MutationFieldsPresent,
              "mutation classification wins over unknown keys");

        var nullRequest = SellerDraftValidator.ValidateDraft(null);
        Check(!nullRequest.Valid && nullRequest.Errors.Select(e => e.Code).SequenceEqual(new[]
        {
            SellerErrorCodes.InvalidPropertyType, SellerErrorCodes.InvalidLocalityId,
            SellerErrorCodes.InvalidSellerRole, SellerErrorCodes.ConsentRequired,
            SellerErrorCodes.ExpectedPriceRequired,
        }), "null request returns all required field errors in contract order");
        var falseConsent = SellerDraftValidator.ValidateDraft(ValidDraft(consent: false));
        Check(!falseConsent.Valid && falseConsent.Errors.Single().Code == SellerErrorCodes.ConsentRequired,
              "false consent is rejected as CONSENT_REQUIRED");
        var absentConsent = SellerDraftValidator.ValidateDraft(
            new SellerDraftRequest("flat-apartment", "pune", null, "owner-declarant", false, null, 7_500_000, true));
        Check(!absentConsent.Valid && absentConsent.Errors.Single().Code == SellerErrorCodes.ConsentRequired,
              "missing/non-boolean consent is rejected as CONSENT_REQUIRED");
        var omittedOptional = SellerDraftValidator.ValidateDraft(ValidDraft(villageName: null, sharePhotos: false));
        Check(omittedOptional.Valid && omittedOptional.Preview!.VillageName is null
              && !omittedOptional.Preview.SharePhotos, "omitted village and false sharePhotos remain valid");

        // Non-vacuity: the checks must discriminate distinct outcomes.
        Check(SellerDraftValidator.ValidateDraft(ValidDraft()).Valid
              != SellerDraftValidator.ValidateDraft(ValidDraft(consent: false)).Valid,
              "non-vacuity: consent changes validity");
        Check(unknownField.Errors.Single().Code != privateWins.Errors.Single().Code,
              "non-vacuity: unknown and private classification are distinguishable");
        Check(overMaximum.Errors.Single().Code != absentPrice.Errors.Single().Code,
              "non-vacuity: too-large and absent price errors are distinguishable");
        Check(SellerDraftValidator.ValidateDraft(ValidDraft()).Preview!.OwnershipBoundary.State
              == SellerLimits.DeclarationPreviewOnly,
              "non-vacuity: accepted preview reports declaration-preview-only");

        return checks;
    }
}
