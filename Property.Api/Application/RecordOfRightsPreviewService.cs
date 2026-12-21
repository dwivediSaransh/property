using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate with the accepted NET066 pure
// validator, confirm the listing through the app-owned read port, re-anchor
// provenance to the fixture actually consulted and compose the bounded
// extract / mutation envelopes. No I/O beyond the port, no identity, provider,
// persistence, transport or entitlement grant lives here.
public sealed class RecordOfRightsPreviewService
{
    // Transport-neutral status class so a later HTTP slice can map a bounded
    // unknown-id outcome to a client-safe 404 without re-deriving it.
    public const int StatusOk = 200;
    public const int StatusBadRequest = 400;
    public const int StatusNotFound = 404;

    public const string OutcomeExtract = "EXTRACT";
    public const string OutcomeMutations = "MUTATIONS";
    public const string OutcomeRejected = "REJECTED";

    private const string CoverageNotice =
        "Fiscal revenue entries only; no title conclusion.";
    private const string CoverageZeroLabel = "0 synthetic mutation entries";

    private readonly IRecordOfRightsPreviewRead reader;

    public RecordOfRightsPreviewService(IRecordOfRightsPreviewRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public ValueTask<RorServiceResult> GetExtractAsync(
        RecordOfRightsQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, RecordOfRightsLimits.OperationExtract, cancellationToken);

    public ValueTask<RorServiceResult> GetMutationsAsync(
        RecordOfRightsQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, RecordOfRightsLimits.OperationMutations, cancellationToken);

    private async ValueTask<RorServiceResult> RunAsync(
        RecordOfRightsQueryRequest? request, string operation, CancellationToken cancellationToken)
    {
        // The service, not the caller, fixes the operation discriminator so a
        // supplied value cannot cross the two bounded envelopes.
        var operative = request is null ? null : request with { Operation = operation };
        var validation = RecordOfRightsValidator.Validate(operative);
        if (!validation.Valid)
            return RorServiceResult.Failure(
                StatusFor(validation.Errors), OutcomeRejected, validation.Errors);

        var query = validation.Query!;
        cancellationToken.ThrowIfCancellationRequested();

        // The port is the authoritative existence check. A reader gap is a
        // bounded unknown-id outcome with no projection, no fallback and no
        // echo of the id. The id reaches the port only after strict validation.
        var fixture = await reader.GetAsync(query.ListingId, cancellationToken);
        if (fixture is null)
            return UnknownResult();

        // Re-anchor provenance to the fixture actually consulted so a skipped
        // reader cannot be mistaken for a completed preview. The validator's
        // provisional provenance is replaced; the canonical statement is kept.
        var seeded = RecordOfRightsProvenance.Synthetic();
        var provenance = seeded with { Statement = seeded.Statement + $" Fixture: {fixture.ListingId}." };
        var unavailable = fixture.ExtractState == RecordOfRightsLimits.ExtractUnavailable;
        var disclosures = RorDisclosures.Synthetic(unavailable);
        var gates = RecordOfRightsLimits.PendingHumanGates;

        if (operation == RecordOfRightsLimits.OperationMutations)
            return RorServiceResult.OkMutations(new RorMutationsEnvelope(
                fixture.ListingId,
                query.Locale,
                provenance,
                Coverage(fixture, unavailable),
                MutationEntries(fixture),
                disclosures,
                gates));

        return RorServiceResult.OkExtract(new RorExtractEnvelope(
            fixture.ListingId,
            query.Locale,
            provenance,
            ToExtract(fixture, query.Locale, unavailable),
            MutationEntries(fixture) ?? Array.Empty<RorMutationEntry>(),
            disclosures,
            RecordOfRightsLimits.ReviewStatus(query.Locale),
            gates));
    }

    private static RorExtract ToExtract(RorFixture fixture, string locale, bool unavailable)
    {
        var date = unavailable ? null : fixture.ExtractDate;
        var notice = fixture.ExtractDateNotice
            ?? (unavailable
                ? RecordOfRightsLimits.MissingExtractDateNotice
                : RecordOfRightsLimits.ExtractDateNotice);

        // A null, pending or disputed Aakar amount is emitted as a null object;
        // it is never zero and never inferred from another fixture or an asking
        // price. The bounded description is still carried when an amount exists.
        var aakar = fixture.AakarAssessmentInr is null
            ? null
            : new AakarAssessment(
                fixture.AakarAssessmentInr, fixture.AakarPeriod, fixture.AakarDescription);

        return new RorExtract(
            fixture.ExtractState,
            unavailable ? RecordOfRightsLimits.ExtractKindUnavailable : RecordOfRightsLimits.ExtractKindAvailable,
            date,
            fixture.ExtractState,
            notice,
            fixture.SurveyGatNumber,
            fixture.HissaNumber,
            fixture.Village,
            fixture.Taluka,
            fixture.District,
            fixture.CultivableArea,
            fixture.PotKharaba,
            fixture.OccupantRole,
            OccupantRolesCatalog.Label(fixture.OccupantRole, locale),
            aakar);
    }

    private static RorCoverage Coverage(RorFixture fixture, bool unavailable)
    {
        if (unavailable)
            return new RorCoverage(
                RecordOfRightsLimits.CoverageUnavailable,
                CoverageZeroLabel,
                RecordOfRightsLimits.UnavailableNotice);

        var count = fixture.MutationEntries.Count;
        return new RorCoverage(
            count == 0 ? RecordOfRightsLimits.CoverageZero : RecordOfRightsLimits.CoverageRecorded,
            count == 0
                ? CoverageZeroLabel
                : $"{count} synthetic mutation entry{(count == 1 ? string.Empty : "s")}",
            CoverageNotice);
    }

    // Null only for UNAVAILABLE coverage: an unavailable or unindexed register
    // must never be represented as an empty-but-verified list. A zero-recorded
    // but available extract emits an empty (non-null) list instead.
    private static IReadOnlyList<RorMutationEntry>? MutationEntries(RorFixture fixture)
    {
        if (fixture.ExtractState == RecordOfRightsLimits.ExtractUnavailable)
            return null;

        return fixture.MutationEntries
            .Select(entry =>
            {
                var definition = MutationStatusCatalog.Resolve(entry.Status);
                var objection = entry.Status == RecordOfRightsLimits.MutationPencilObjection
                    ? RecordOfRightsLimits.ObjectionNotice
                    : null;
                return new RorMutationEntry(
                    entry.EntryNumber, entry.Status, entry.Summary,
                    objection, definition.Indicator);
            })
            .ToArray();
    }

    private static int StatusFor(IReadOnlyList<RecordOfRightsError> errors) =>
        errors.Any(error => error.Code == RecordOfRightsErrorCodes.UnknownListingId)
            ? StatusNotFound
            : StatusBadRequest;

    private static RorServiceResult UnknownResult() =>
        RorServiceResult.Failure(
            StatusNotFound,
            OutcomeRejected,
            [new RecordOfRightsError(
                RecordOfRightsErrorCodes.UnknownListingId,
                RecordOfRightsLimits.FieldListingId,
                RecordOfRightsErrorCodes.ClientMessages[RecordOfRightsErrorCodes.UnknownListingId])]);
}

// Exact integer/rational cultivable area plus anonymized occupant role and a
// fiscal Aakar assessment. Nested scalars stay null when the source is
// unavailable; no IEEE-754 intermediate or false zero is used.
public sealed record RorExtract(
    string State,
    string ExtractKind,
    string? ExtractDate,
    string ExtractDateStatus,
    string ExtractDateNotice,
    string SurveyGatNumber,
    string HissaNumber,
    string Village,
    string Taluka,
    string District,
    CultivableArea CultivableArea,
    string? PotKharaba,
    string OccupantRole,
    string OccupantRoleLabel,
    AakarAssessment? AakarAssessment);

public sealed record AakarAssessment(long? AmountInr, string? Period, string Description);

public sealed record RorMutationEntry(
    string EntryNumber,
    string Status,
    string Summary,
    string? ObjectionNotice,
    MutationIndicator NonColorIndicator);

public sealed record RorCoverage(string State, string CountLabel, string Notice);

public sealed record RorExtractEnvelope(
    string ListingId,
    string Locale,
    RecordOfRightsProvenance Provenance,
    RorExtract Extract,
    IReadOnlyList<RorMutationEntry> Mutations,
    RorDisclosures Disclosures,
    string ReviewStatus,
    IReadOnlyList<string> PendingHumanGates);

public sealed record RorMutationsEnvelope(
    string ListingId,
    string Locale,
    RecordOfRightsProvenance Provenance,
    RorCoverage Coverage,
    IReadOnlyList<RorMutationEntry>? MutationEntries,
    RorDisclosures Disclosures,
    IReadOnlyList<string> PendingHumanGates);

// Verbatim legal boundary copy from the accepted contract. The unavailable
// notice is present only in unavailable/partial cases; nothing here certifies
// title, source rights or freedom from a pending objection.
public sealed record RorDisclosures(
    string MaharashtraLandRevenueCodeNotice,
    string FiscalLiabilityNotice,
    string NoCleanTitleGuarantee,
    string SurveyBoundaryNotice,
    string AnonymizationNotice,
    string? UnavailableNotice,
    string SyntheticOnlyNotice,
    string ProvenanceOnlyNotice)
{
    // Verbatim wire copy from NET066 legalBoundaryDisclosures. The predecessor
    // domain constant carries a broader "stored, logged or returned" wording;
    // the accepted contract's transport-facing copy is authoritative here.
    // Reconciling the domain constant is a separate NET067-scope follow-up.
    private const string WireAnonymizationNotice =
        "Occupant data is reduced to an anonymized role class. No name, identity number, contact detail or document image is returned, logged or inferred; DPDP Act 2023 data-minimisation applies.";

    public static RorDisclosures Synthetic(bool unavailable) => new(
        RecordOfRightsLimits.MaharashtraLandRevenueCodeNotice,
        RecordOfRightsLimits.FiscalLiabilityNotice,
        RecordOfRightsLimits.NoCleanTitleGuarantee,
        RecordOfRightsLimits.SurveyBoundaryNotice,
        WireAnonymizationNotice,
        unavailable ? RecordOfRightsLimits.UnavailableNotice : null,
        RecordOfRightsLimits.SyntheticOnlyNotice,
        RecordOfRightsLimits.ProvenanceOnlyNotice);
}

// Stateless boundary disclosure: the service reads only its port, retains no
// state, calls no provider and does not cut over any client in this slice.
public sealed record RorBoundary(
    bool Stateless, bool NoPersistence, bool NoProviderCall, bool NoLiveRevenueOffice,
    bool NoClientCutover, bool PiiRedacted)
{
    public static RorBoundary Synthetic() => new(true, true, true, true, true, true);
}

// Either one bounded envelope with full synthetic provenance and a stateless
// boundary disclosure, or client-safe errors only. A failure carries no
// projection, no fixture provenance and no echo of rejected input.
public sealed record RorServiceResult(
    int Status,
    string Outcome,
    RorExtractEnvelope? Extract,
    RorMutationsEnvelope? Mutations,
    IReadOnlyList<RecordOfRightsError> Errors,
    RorBoundary Boundary)
{
    public bool Valid => Errors.Count == 0 && (Extract is not null || Mutations is not null);
    public RecordOfRightsError? Error => Errors.Count == 0 ? null : Errors[0];

    public static RorServiceResult OkExtract(RorExtractEnvelope envelope) =>
        new(RecordOfRightsPreviewService.StatusOk, RecordOfRightsPreviewService.OutcomeExtract,
            envelope, null, Array.Empty<RecordOfRightsError>(), RorBoundary.Synthetic());

    public static RorServiceResult OkMutations(RorMutationsEnvelope envelope) =>
        new(RecordOfRightsPreviewService.StatusOk, RecordOfRightsPreviewService.OutcomeMutations,
            null, envelope, Array.Empty<RecordOfRightsError>(), RorBoundary.Synthetic());

    public static RorServiceResult Failure(
        int status, string outcome, IReadOnlyList<RecordOfRightsError> errors) =>
        new(status, outcome, null, null, errors, RorBoundary.Synthetic());
}
