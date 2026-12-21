using System.Text.Json.Serialization;
using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate with the accepted NET042 pure
// validator, resolve the fixture through the app-owned read port, and assemble
// the deterministic NET041 response envelope. No I/O, identity, provider,
// persistence or transport concern lives here.
public sealed class InquiryPreviewService
{
    private readonly IInquiryPreviewRead reader;

    public InquiryPreviewService(IInquiryPreviewRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public async ValueTask<InquiryPreviewEvaluation> EvaluateAsync(
        InquiryDraftRequest? request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var validation = InquiryAndIntroductionValidator.ValidateDraft(request);

        // The read port is the authority for catalogue membership. The same
        // raw identifier is looked up for every request, including rejected
        // drafts, so listingCheck and provenance describe the fixture that
        // actually exists instead of a validation-only assumption.
        var rawListingId = request?.ListingId;
        var fixture = await reader.FindByListingIdAsync(rawListingId, cancellationToken);
        var normalizedListingId = string.IsNullOrWhiteSpace(rawListingId) ? null : rawListingId.Trim();

        // Defensive: a port implementation must never widen an exact lookup.
        // A fixture whose id differs from the requested one is treated as no
        // fixture, so the listing check can never claim a different record.
        if (fixture is not null && !string.Equals(fixture.Id, normalizedListingId, StringComparison.Ordinal))
            fixture = null;

        // Safe error when a listingId is absent from the catalogue: a drift
        // between the validator's closed id set and the reader must never yield
        // PREVIEW_VALIDATED. The client-safe UNKNOWN_LISTING_ID copy is reused
        // and no requested value is echoed into the error message.
        if (fixture is null && validation.Valid)
        {
            validation = InquiryValidationResult.Denied(
                [
                    new InquiryEvaluationError(
                        InquiryErrorCodes.UnknownListingId,
                        InquiryLimits.FieldListingId,
                        InquiryErrorCodes.ClientMessages[InquiryErrorCodes.UnknownListingId])
                ],
                validation.MessageEvaluation,
                ReciprocalIntroduction.For(false));
        }

        var listingCheck = new InquiryListingCheck(
            request?.ListingId ?? string.Empty, fixture is not null, fixture?.Id);
        var outcome = validation.Valid && fixture is not null
            ? InquiryLimits.PreviewValidated
            : InquiryLimits.Rejected;

        return new InquiryPreviewEvaluation(
            InquiryProvenance.Synthetic(fixture?.Id),
            outcome,
            listingCheck,
            new InquiryPreviewValidation(validation.Valid, validation.Errors),
            validation.MessageEvaluation,
            LiveSubmissionDisclosure.Unavailable(),
            validation.ReciprocalIntroduction,
            InquiryBoundary.Synthetic());
    }
}

// The accepted NET041 wire shape for the validation sub-object. Every response
// carries all eight top-level fields; a rejection is an outcome/error inside
// the envelope, never a missing or partially shaped document.
public sealed record InquiryPreviewValidation(
    [property: JsonPropertyName("valid")] bool Valid,
    [property: JsonPropertyName("errors")] IReadOnlyList<InquiryEvaluationError> Errors);

// Deterministic, stateless evaluation envelope. Explicit wire names are
// declared for the later opaque HTTP slice; nested domain records rely on the
// host's camelCase policy and are not mutated by this service.
public sealed record InquiryPreviewEvaluation(
    [property: JsonPropertyName("provenance")] InquiryProvenance Provenance,
    [property: JsonPropertyName("outcome")] string Outcome,
    [property: JsonPropertyName("listingCheck")] InquiryListingCheck ListingCheck,
    [property: JsonPropertyName("validation")] InquiryPreviewValidation Validation,
    [property: JsonPropertyName("messageEvaluation")] InquiryMessageEvaluation MessageEvaluation,
    [property: JsonPropertyName("liveSubmission")] LiveSubmissionDisclosure LiveSubmission,
    [property: JsonPropertyName("reciprocalIntroduction")] ReciprocalIntroduction ReciprocalIntroduction,
    [property: JsonPropertyName("boundary")] InquiryBoundary Boundary);
