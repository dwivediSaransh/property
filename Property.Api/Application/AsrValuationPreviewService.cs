using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate with the accepted NET091 pure
// validator, confirm the listing through the app-owned read port, re-anchor
// the projection to the fixture actually consulted and compose the bounded
// ASR or stamp-duty envelope. The operation discriminator is owned by this
// service (the two methods fix it), so a caller-supplied discriminator can
// never cross the two envelopes. No I/O beyond the port, no identity,
// provider, persistence, transport, entitlement grant, stamp-duty computation
// or payment capability lives here. Missing ASR is never coerced to INR 0 or
// inferred from asking price; UNAVAILABLE/NOT_INDEXED carry null rate/unit/date.
public sealed class AsrValuationPreviewService
{
    public const int StatusOk = 200;
    public const int StatusBadRequest = 400;
    public const int StatusForbidden = 403;
    public const int StatusNotFound = 404;

    public const string OutcomeAsrValuation = "ASR_VALUATION";
    public const string OutcomeStampDutyGuidance = "STAMP_DUTY_GUIDANCE";
    public const string OutcomeRejected = "REJECTED";

    private readonly IAsrValuationPreviewRead reader;

    public AsrValuationPreviewService(IAsrValuationPreviewRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public ValueTask<AsrValuationPreviewResult> GetAsrValuationAsync(
        AsrValuationQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, AsrValuationLimits.OperationGetAsrValuation, cancellationToken);

    public ValueTask<AsrValuationPreviewResult> GetStampDutyGuidanceAsync(
        AsrValuationQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, AsrValuationLimits.OperationGetStampDutyGuidance, cancellationToken);

    private async ValueTask<AsrValuationPreviewResult> RunAsync(
        AsrValuationQueryRequest? request, string operation, CancellationToken cancellationToken)
    {
        // The service, not the caller, fixes the operation discriminator: the
        // path selects the endpoint and the method fixes the envelope.
        var operative = request is null ? null : request with { Operation = operation };
        var validation = AsrValuationValidator.Validate(operative);
        if (!validation.Valid)
            return Failure(StatusFor(validation.Errors), OutcomeRejected, validation.Errors);

        var query = validation.Query!;
        cancellationToken.ThrowIfCancellationRequested();

        // The port is the authoritative live-fixture existence check. A reader
        // gap is a bounded 404: no projection, no fallback, no echo. The id
        // reaches the port only after strict validation and allow-list membership.
        var fixture = await reader.GetAsync(query.ListingId, cancellationToken);
        if (fixture is null)
            return UnknownResult();

        // The factory composes the projection for the fixed operation and the
        // fixture actually consulted; it refuses to invent NOT_INDEXED and
        // never turns missing coverage into zero.
        var projection = AsrValuationProjectionFactory.Create(
            operation, query.ListingId, query.Locale, fixture.Asr);
        return Ok(projection);
    }

    private static int StatusFor(IReadOnlyList<AsrValuationError> errors) =>
        errors.Any(error => error.Code == AsrValuationErrorCodes.SourceRightsDenied)
            ? StatusForbidden
            : errors.Any(error => error.Code == AsrValuationErrorCodes.UnknownListingId)
                ? StatusNotFound
                : StatusBadRequest;

    private static AsrValuationPreviewResult UnknownResult() =>
        Failure(StatusNotFound, OutcomeRejected,
            [new AsrValuationError(
                AsrValuationErrorCodes.UnknownListingId,
                AsrValuationLimits.FieldListingId,
                AsrValuationErrorCodes.ClientMessages[AsrValuationErrorCodes.UnknownListingId])]);

    private static AsrValuationPreviewResult Ok(AsrValuationProjection projection) =>
        new(true, StatusOk,
            projection.IsStampDutyOperation
                ? OutcomeStampDutyGuidance
                : OutcomeAsrValuation,
            Array.Empty<AsrValuationError>(),
            projection);

    private static AsrValuationPreviewResult Failure(
        int status, string outcome, IReadOnlyList<AsrValuationError> errors) =>
        new(false, status, outcome, errors, null);
}

// Bounded, language-neutral result envelope. A later wire mapper emits only
// contract fields; no fixture statement, rejected value or internal boundary
// marker is serialized here. Extra members keep the outcome, HTTP status and
// the single projection discoverable without a second transport type.
public sealed record AsrValuationPreviewResult(
    bool Valid,
    int Status,
    string Outcome,
    IReadOnlyList<AsrValuationError> Errors,
    AsrValuationProjection? Projection)
{
    public AsrValuationError? Error => Errors.Count == 0 ? null : Errors[0];
}
