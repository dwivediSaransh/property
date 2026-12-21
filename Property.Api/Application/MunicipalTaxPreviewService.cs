using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate with the accepted NET081 pure
// validator, confirm the PTIN through the app-owned read port, verify the
// fixture matches the validated authority/year dimensions, and compose the
// bounded assessment / dues envelopes. No I/O beyond the port, no identity,
// provider, persistence, transport, entitlement grant or live municipal search
// lives here. A paid challan is a municipal revenue receipt only: it never
// certifies title, ownership, dues clearance or building regularisation.
public sealed class MunicipalTaxPreviewService
{
    // Transport-neutral status classes so a later HTTP slice can map the
    // bounded outcomes to client-safe 200/400/403/404 without re-deriving them.
    public const int StatusOk = 200;
    public const int StatusBadRequest = 400;
    public const int StatusForbidden = 403;
    public const int StatusNotFound = 404;

    public const string OutcomeAssessment = "ASSESSMENT";
    public const string OutcomeDues = "DUES";
    public const string OutcomeRejected = "REJECTED";

    private readonly IMunicipalTaxPreviewRead reader;

    public MunicipalTaxPreviewService(IMunicipalTaxPreviewRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public ValueTask<MunicipalTaxPreviewResult> GetAssessmentAsync(
        MunicipalTaxQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, MunicipalTaxLimits.OperationAssessment, cancellationToken);

    public ValueTask<MunicipalTaxPreviewResult> GetDuesAsync(
        MunicipalTaxQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, MunicipalTaxLimits.OperationDues, cancellationToken);

    private async ValueTask<MunicipalTaxPreviewResult> RunAsync(
        MunicipalTaxQueryRequest? request, string operation, CancellationToken cancellationToken)
    {
        // The service, not the caller, fixes the operation discriminator so a
        // supplied value cannot cross the two bounded envelopes.
        var operative = request is null ? null : request with { Operation = operation };
        var validation = MunicipalTaxValidator.Validate(operative);
        if (!validation.Valid)
            return MunicipalTaxPreviewResult.Failure(
                StatusFor(validation.Errors), OutcomeRejected, validation.Errors);

        var query = validation.Query!;
        cancellationToken.ThrowIfCancellationRequested();

        // The port is the authoritative existence check. A reader gap, or a
        // fixture whose authority/year does not match the validated query, is
        // a bounded unknown-id outcome: no projection, no fallback and no echo
        // of the supplied id. The PTIN reaches the port only after strict
        // validation and allow-list membership.
        var fixture = await reader.GetAsync(query.Ptin, cancellationToken);
        if (fixture is null || !MatchesQuery(fixture, query))
            return UnknownResult();

        var assessment = fixture.Assessment;
        var status = AssessmentStatusCatalog.For(assessment.Status);
        var indicator = MunicipalTaxStatusIndicator.From(status);

        // Status-specific notices are surfaced at the top level only for the
        // two states whose contract copy requires an explicit denial of a
        // nil-liability / final-adjudication conclusion.
        var disputedNotice = assessment.Status == AssessmentStatus.Disputed
            ? MunicipalTaxLimits.DisputedNotice : null;
        var unindexedNotice = assessment.Status == AssessmentStatus.Unindexed
            ? MunicipalTaxLimits.UnindexedNotice : null;

        var ptin = fixture.Ptin;
        var authority = MunicipalTaxWire.Code(assessment.Authority);
        var authorityName = MunicipalTaxWire.Name(assessment.Authority);
        var city = fixture.City;
        var locality = fixture.Locality;
        var assessmentYear = assessment.AssessmentYear;
        var assessmentStatus = MunicipalTaxWire.Code(assessment.Status);
        var sourceRightsStatus = MunicipalTaxLimits.SourceRightsNotApproved;
        var provenance = MunicipalTaxLimits.SyntheticProvenanceKind;
        var disclosures = MunicipalTaxDisclosures.Create();

        if (operation == MunicipalTaxLimits.OperationDues)
            return MunicipalTaxPreviewResult.OkDues(new MunicipalTaxDuesEnvelope(
                ptin, authority, authorityName, city, locality, assessmentYear,
                assessmentStatus, indicator, sourceRightsStatus, provenance, disclosures,
                assessment.ObjectionFiled, assessment.ObjectionReference, assessment.Dues,
                disputedNotice, unindexedNotice));

        // Unindexed ARV / dates stay null and are never coerced to zero or to
        // a nil-liability conclusion; receipt history is empty, not invented.
        return MunicipalTaxPreviewResult.OkAssessment(new MunicipalTaxAssessmentEnvelope(
            ptin, authority, authorityName, city, locality, assessmentYear,
            assessmentStatus, indicator, sourceRightsStatus, provenance, disclosures,
            assessment.AnnualRateableValueInr, MunicipalTaxLimits.CurrencyInr,
            assessment.LastBillDate, assessment.LastReceiptDate, assessment.ReceiptHistory,
            disputedNotice, unindexedNotice));
    }

    // The synthetic catalogue is keyed by PTIN only, so the service must not
    // project a record whose authority or assessment year differs from the
    // validated query. A mismatch fails closed as an unknown-id outcome.
    private static bool MatchesQuery(MunicipalTaxFixture fixture, MunicipalTaxQuery query) =>
        string.Equals(fixture.Assessment.Ptin, query.Ptin, StringComparison.Ordinal)
        && fixture.Assessment.Authority == query.Authority
        && string.Equals(fixture.Assessment.AssessmentYear, query.AssessmentYear, StringComparison.Ordinal);

    private static int StatusFor(IReadOnlyList<MunicipalTaxError> errors) =>
        errors.Any(error => error.Code == MunicipalTaxErrorCodes.SourceRightsDenied)
            ? StatusForbidden
            : errors.Any(error => error.Code == MunicipalTaxErrorCodes.UnknownPtin)
                ? StatusNotFound
                : StatusBadRequest;

    private static MunicipalTaxPreviewResult UnknownResult() =>
        MunicipalTaxPreviewResult.Failure(
            StatusNotFound,
            OutcomeRejected,
            [new MunicipalTaxError(
                MunicipalTaxErrorCodes.UnknownPtin,
                MunicipalTaxLimits.FieldPtin,
                MunicipalTaxErrorCodes.ClientMessages[MunicipalTaxErrorCodes.UnknownPtin])]);
}

// Wire-shaped non-color status indicator: a code plus a distinct symbol,
// shape and aria label. Colour is never the sole carrier and no aria label
// asserts a title, ownership or regularisation conclusion.
public sealed record MunicipalTaxStatusIndicator(
    string Code, string Symbol, string Shape, string AriaLabel, bool ColorAlone, string Meaning)
{
    public static MunicipalTaxStatusIndicator From(AssessmentStatusDefinition definition) =>
        new(definition.Code, definition.Symbol, definition.Shape,
            definition.AriaLabel, definition.ColorAlone, definition.Meaning);
}

// Bounded, language-neutral projection envelopes. A later wire mapper emits
// only contract fields; no rejected value or internal marker is serialized here.
public sealed record MunicipalTaxAssessmentEnvelope(
    string Ptin,
    string Authority,
    string AuthorityName,
    string City,
    string Locality,
    string AssessmentYear,
    string AssessmentStatus,
    MunicipalTaxStatusIndicator StatusIndicator,
    string SourceRightsStatus,
    string Provenance,
    MunicipalTaxDisclosures LegalBoundaryDisclosures,
    int? AnnualRateableValueInr,
    string Currency,
    string? LastBillDate,
    string? LastReceiptDate,
    IReadOnlyList<TaxReceipt> ReceiptHistory,
    string? DisputedNotice,
    string? UnindexedNotice);

public sealed record MunicipalTaxDuesEnvelope(
    string Ptin,
    string Authority,
    string AuthorityName,
    string City,
    string Locality,
    string AssessmentYear,
    string AssessmentStatus,
    MunicipalTaxStatusIndicator StatusIndicator,
    string SourceRightsStatus,
    string Provenance,
    MunicipalTaxDisclosures LegalBoundaryDisclosures,
    bool ObjectionFiled,
    string? ObjectionReference,
    DuesBreakdown? DuesBreakdown,
    string? DisputedNotice,
    string? UnindexedNotice);

public sealed record MunicipalTaxPreviewResult(
    bool Valid,
    int Status,
    string Outcome,
    IReadOnlyList<MunicipalTaxError> Errors,
    MunicipalTaxAssessmentEnvelope? Assessment,
    MunicipalTaxDuesEnvelope? Dues)
{
    public MunicipalTaxError? Error => Errors.Count == 0 ? null : Errors[0];

    public static MunicipalTaxPreviewResult OkAssessment(MunicipalTaxAssessmentEnvelope envelope) =>
        new(true, MunicipalTaxPreviewService.StatusOk,
            MunicipalTaxPreviewService.OutcomeAssessment, [], envelope, null);

    public static MunicipalTaxPreviewResult OkDues(MunicipalTaxDuesEnvelope envelope) =>
        new(true, MunicipalTaxPreviewService.StatusOk,
            MunicipalTaxPreviewService.OutcomeDues, [], null, envelope);

    public static MunicipalTaxPreviewResult Failure(
        int status, string outcome, IReadOnlyList<MunicipalTaxError> errors) =>
        new(false, status, outcome, errors, null, null);
}
