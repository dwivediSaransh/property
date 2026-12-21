using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate with the accepted NET052 pure
// validator, confirm the listing through the app-owned read port, re-anchor
// provenance to the fixture actually consulted and compose the bounded
// evaluation/summary envelope. No I/O beyond the port, no identity, provider,
// persistence, transport or entitlement grant lives here.
public sealed class VerificationTrustPreviewService
{
    public const string OutcomeEvaluated = "EVALUATED";
    public const string OutcomeSummarized = "SUMMARIZED";
    public const string OutcomeRejected = "REJECTED";

    private readonly IVerificationTrustPreviewRead reader;

    public VerificationTrustPreviewService(IVerificationTrustPreviewRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public async ValueTask<VerificationTrustResult> EvaluateAsync(
        VerificationEvaluateRequest? request, CancellationToken cancellationToken = default)
    {
        var validation = VerificationTrustValidator.ValidateEvaluate(request);
        if (!validation.Valid)
            return VerificationTrustResult.Failure(OutcomeRejected, validation.Errors);

        var validated = validation.Preview!;
        cancellationToken.ThrowIfCancellationRequested();

        // The validator admits only the bounded synthetic ids; the port is the
        // authoritative existence check. A reader gap is a bounded unknown-id
        // outcome with no projection, no fallback and no echo of the id.
        var fixture = await reader.GetAsync(validated.ListingId, cancellationToken);
        if (fixture is null)
            return VerificationTrustResult.Failure(OutcomeRejected, [UnknownListingError()]);

        // Re-anchor provenance to the fixture actually consulted. The validator's
        // provisional provenance is replaced so reader integration is observable
        // and a skipped reader cannot be mistaken for a completed evaluation.
        var preview = validated with
        {
            Provenance = VerificationProvenance.Synthetic(fixture.SourceFixtureId),
        };
        return VerificationTrustResult.Evaluated(preview, ToSummary(preview));
    }

    public async ValueTask<VerificationTrustResult> SummarizeAsync(
        VerificationSummaryRequest? request, CancellationToken cancellationToken = default)
    {
        var validation = VerificationTrustValidator.ValidateSummary(request);
        if (!validation.Valid)
            return VerificationTrustResult.Failure(OutcomeRejected, validation.Errors);

        var query = validation.SummaryQuery!;
        cancellationToken.ThrowIfCancellationRequested();
        var fixture = await reader.GetAsync(query.ListingId, cancellationToken);
        if (fixture is null)
            return VerificationTrustResult.Failure(OutcomeRejected, [UnknownListingError()]);

        // A summary is a bounded read-only projection of the fixture snapshot;
        // no client-supplied evidence is accepted and no paid-intelligence field
        // appears. The vocabulary is a view discriminator only, never a right.
        var summary = new VerificationSummary(
            fixture.ListingId,
            fixture.RegistryTransactions,
            fixture.CourtCheck,
            fixture.RorExtract,
            VerificationVocabularies.LegalDisclaimerIds,
            VerificationProvenance.Synthetic(fixture.SourceFixtureId));
        return VerificationTrustResult.Summarized(summary);
    }

    private static VerificationSummary ToSummary(VerificationTrustPreview preview) =>
        new(preview.ListingId, preview.RegistryTransactions, preview.CourtCheck, preview.RorExtract,
            preview.LegalDisclaimers, preview.Provenance);

    private static VerificationEvaluationError UnknownListingError() => new(
        VerificationTrustErrorCodes.UnknownListingId,
        VerificationTrustLimits.FieldListingId,
        VerificationTrustErrorCodes.ClientMessages[VerificationTrustErrorCodes.UnknownListingId]);
}

// Either bounded projections with full synthetic provenance and a stateless
// boundary disclosure, or client-safe errors only. A failure carries no
// evaluation, no summary and no fixture provenance.
public sealed record VerificationTrustResult(
    VerificationTrustPreview? Evaluation,
    VerificationSummary? Summary,
    string Outcome,
    IReadOnlyList<VerificationEvaluationError> Errors,
    VerificationTrustBoundary Boundary)
{
    public bool Valid => Errors.Count == 0;
    public VerificationEvaluationError? Error => Errors.Count == 0 ? null : Errors[0];

    public static VerificationTrustResult Evaluated(
        VerificationTrustPreview evaluation, VerificationSummary summary) =>
        new(evaluation, summary, VerificationTrustPreviewService.OutcomeEvaluated,
            Array.Empty<VerificationEvaluationError>(), VerificationTrustBoundary.Synthetic());

    public static VerificationTrustResult Summarized(VerificationSummary summary) =>
        new(null, summary, VerificationTrustPreviewService.OutcomeSummarized,
            Array.Empty<VerificationEvaluationError>(), VerificationTrustBoundary.Synthetic());

    public static VerificationTrustResult Failure(
        string outcome, IReadOnlyList<VerificationEvaluationError> errors) =>
        new(null, null, outcome, errors, VerificationTrustBoundary.Synthetic());
}
