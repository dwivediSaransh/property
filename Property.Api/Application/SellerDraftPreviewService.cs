using System.Text.Json.Serialization;
using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate with the accepted NET047 pure
// validator, resolve a provenance fixture through the app-owned read port, then
// assemble the deterministic NET046 response envelope. Every disclosure is
// recomputed from canonical constants here so no reader adapter can weaken the
// zero-document guarantee, assert ownership or publish a listing. No I/O,
// identity, provider, persistence or transport concern lives in this service.
public sealed class SellerDraftPreviewService
{
    private readonly ISellerDraftPreviewRead reader;

    public SellerDraftPreviewService(ISellerDraftPreviewRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public async ValueTask<SellerDraftPreviewResult> EvaluateAsync(
        SellerDraftRequest? request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // Validation is never bypassed: an invalid draft yields only a bounded
        // client-safe error and synthetic provenance, with no evaluation.
        var validation = SellerDraftValidator.ValidateDraft(request);
        if (!validation.Valid)
            return SellerDraftPreviewResult.Rejected(FirstError(validation));

        var draft = validation.Preview!;
        cancellationToken.ThrowIfCancellationRequested();
        var fixture = await reader.FindFixtureAsync(draft, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        return SellerDraftPreviewResult.Accepted(
            CanonicalEvaluation(draft), fixture?.SourceFixtureId);
    }

    // The service, not the adapter, computes the ownership boundary view, the
    // zero-document guarantee, the price-boundary notice and the UNAVAILABLE
    // live-publication disclosure. Rebuilding from canonical copy keeps all
    // responses identical for the same validated draft regardless of reader.
    private static SellerDraftPreview CanonicalEvaluation(SellerDraftPreview draft) =>
        draft with
        {
            ExpectedPrice = new SellerExpectedPrice(
                draft.ExpectedPrice.AmountInr, SellerLimits.Currency,
                SellerLimits.ExpectedPriceUnit, SellerLimits.ExpectedPriceBasis),
            PriceBoundaryNotice = SellerLimits.PriceBoundaryNotice,
            OwnershipBoundary = new SellerOwnershipBoundary(
                SellerLimits.DeclarationPreviewOnly, draft.RoleLabel,
                SellerLimits.OwnershipBoundaryNotice),
            ZeroDocumentGuarantee = new SellerZeroDocumentGuarantee(
                false, false, SellerLimits.ZeroDocumentNotice),
            LiveListingPublication = new SellerListingPublication(
                SellerLimits.ListingPublicationUnavailable, SellerLimits.ListingPublicationReason,
                true, true, SellerLimits.LivePublicationNotice),
        };

    // A denied validation always carries at least one closed-code error; the
    // fallback keeps the envelope bounded even for a defensive invariant gap.
    private static SellerEvaluationError FirstError(SellerValidationResult validation) =>
        validation.Errors.Count > 0
            ? validation.Errors[0]
            : new SellerEvaluationError(
                SellerErrorCodes.UnknownFieldsPresent, SellerLimits.FieldRequest,
                SellerErrorCodes.ClientMessages[SellerErrorCodes.UnknownFieldsPresent]);
}

// Exactly the NET046 envelopes: an accepted response carries an evaluation and
// provenance; a rejected response carries one bounded client-safe error and
// provenance. Evaluation and error are mutually exclusive and no rejected
// value, private field or stack detail is ever included.
public sealed record SellerDraftPreviewResult(
    [property: JsonPropertyName("outcome")] string Outcome,
    [property: JsonPropertyName("evaluation")] SellerDraftPreview? Evaluation,
    [property: JsonPropertyName("error")] SellerPreviewError? Error,
    [property: JsonPropertyName("provenance")] SellerProvenance Provenance)
{
    public static SellerDraftPreviewResult Accepted(SellerDraftPreview evaluation, string? fixtureId) =>
        new(SellerLimits.AcceptedOutcome, evaluation, null, SellerProvenance.Synthetic(fixtureId));

    public static SellerDraftPreviewResult Rejected(SellerEvaluationError error) =>
        new(SellerLimits.RejectedOutcome, null,
            new SellerPreviewError(error.Code, error.Message, error.ClientSafe),
            SellerProvenance.Synthetic(null));
}

// Wire error projection: the accepted contract's error object has exactly code,
// message and clientSafe. The validator's internal field name is not on the wire.
public sealed record SellerPreviewError(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("clientSafe")] bool ClientSafe);
