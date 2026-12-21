using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate with the accepted NET061 pure
// validator, confirm the listing through the app-owned read port, re-anchor
// provenance to the fixture actually consulted and compose the bounded
// transactions / encumbrance envelopes. No I/O beyond the port, no identity,
// provider, persistence, transport or entitlement grant lives here.
public sealed class RegistryTransactionPreviewService
{
    // Transport-neutral status class so the later HTTP slice can map a bounded
    // unknown-id outcome to a client-safe 404 without re-deriving it.
    public const int StatusOk = 200;
    public const int StatusBadRequest = 400;
    public const int StatusNotFound = 404;

    public const string OutcomeTransactions = "TRANSACTIONS";
    public const string OutcomeEncumbrance = "ENCUMBRANCE";
    public const string OutcomeRejected = "REJECTED";

    private readonly IRegistryTransactionPreviewRead reader;

    public RegistryTransactionPreviewService(IRegistryTransactionPreviewRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public ValueTask<RegistryTransactionServiceResult> GetTransactionsAsync(
        RegistryTransactionQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, RegistryTransactionLimits.OperationTransactions, cancellationToken);

    public ValueTask<RegistryTransactionServiceResult> GetEncumbranceAsync(
        RegistryTransactionQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, RegistryTransactionLimits.OperationEncumbrance, cancellationToken);

    private async ValueTask<RegistryTransactionServiceResult> RunAsync(
        RegistryTransactionQueryRequest? request, string operation, CancellationToken cancellationToken)
    {
        // The service, not the caller, fixes the operation discriminator so a
        // supplied value cannot cross the two bounded envelopes.
        var operative = request is null ? null : request with { Operation = operation };
        var validation = RegistryTransactionValidator.Validate(operative);
        if (!validation.Valid)
            return RegistryTransactionServiceResult.Failure(
                StatusFor(validation.Errors), OutcomeRejected, validation.Errors);

        var query = validation.Query!;
        cancellationToken.ThrowIfCancellationRequested();

        // The port is the authoritative existence check. A reader gap is a
        // bounded unknown-id outcome with no projection, no fallback and no
        // echo of the id. The id reaches the port only after strict validation.
        var fixture = await reader.GetAsync(query.ListingId, cancellationToken);
        if (fixture is null)
            return UnknownResult();

        // An unresolved SRO slot makes the fixture unusable; fail closed to the
        // same client-safe unknown-id outcome rather than emit jurisdictionless
        // transaction data. Fixture codes are trusted and all resolve in practice.
        var sro = SroFixtures.ByCode(fixture.SroCode);
        if (sro is null)
            return UnknownResult();

        // Re-anchor provenance to the fixture actually consulted so a skipped
        // reader cannot be mistaken for a completed preview. The validator's
        // provisional provenance is replaced; the canonical statement is kept.
        var seeded = RegistryTransactionProvenance.Synthetic();
        var provenance = seeded with { Statement = seeded.Statement + $" Fixture: {fixture.SourceFixtureId}." };
        var unavailable = fixture.EcCoverage == RegistryTransactionLimits.EcNotAvailable
            || fixture.CoverageState == RegistryTransactionLimits.CoverageUnavailable;
        var disclosures = RegistryTransactionDisclosures.Synthetic(unavailable);

        if (operation == RegistryTransactionLimits.OperationEncumbrance)
            return RegistryTransactionServiceResult.OkEncumbrance(
                new EncumbranceEnvelope(
                    fixture.ListingId,
                    query.Locale,
                    provenance,
                    ToEncumbrance(fixture),
                    new RegistryTransactionEcCertificate(
                        fixture.EcCertificateNumber,
                        fixture.EcPeriodFrom,
                        fixture.EcPeriodTo,
                        sro,
                        fixture.EcCoverage),
                    ToConsiderationAmounts(fixture),
                    RegistryTransactionLimits.ReviewStatus(query.Locale),
                    disclosures,
                    RegistryTransactionLimits.PendingHumanGates));

        var coverage = RegistryCoverageFormatter.Format(
            fixture.CoverageState, fixture.RecordedTransactions, fixture.WindowFrom, fixture.WindowTo);
        return RegistryTransactionServiceResult.OkTransactions(
            new RegistryTransactionsEnvelope(
                fixture.ListingId,
                query.Locale,
                provenance,
                coverage,
                sro,
                fixture.Transactions,
                disclosures,
                RegistryTransactionLimits.PendingHumanGates));
    }

    private static RegistryTransactionEncumbrance ToEncumbrance(RegistryTransactionFixture fixture)
    {
        // Fail closed: NIL_ENCUMBRANCE requires COMPLETE coverage; a partial or
        // missing source can never become nil, zero or a title conclusion.
        var definition = EncumbranceIndicators.Resolve(fixture.EncumbranceStatus, fixture.EcCoverage);
        return new RegistryTransactionEncumbrance(
            definition.Status, definition.Indicator, definition.Explanation);
    }

    private static IReadOnlyList<ConsiderationAmountEntry> ToConsiderationAmounts(
        RegistryTransactionFixture fixture)
    {
        // No deed records means no disclosed registered consideration. Emit one
        // bounded unavailable entry with a null amount; zero is never substituted.
        if (fixture.Transactions.Count == 0)
            return
            [
                new ConsiderationAmountEntry(
                    null,
                    null,
                    RegistryTransactionLimits.ConsiderationCurrency,
                    RegistryTransactionLimits.ConsiderationPurpose,
                    RegistryTransactionLimits.ConsiderationUnavailable,
                    "Consideration unavailable for this listing; missing consideration is never zero.")
            ];

        return fixture.Transactions
            .Select(entry => new ConsiderationAmountEntry(
                entry.DeedId,
                entry.Consideration.Amount,
                entry.Consideration.Currency,
                entry.Consideration.Purpose,
                entry.Consideration.Availability,
                entry.Consideration.Notice))
            .ToArray();
    }

    private static int StatusFor(IReadOnlyList<RegistryTransactionError> errors) =>
        errors.Any(error => error.Code == RegistryTransactionErrorCodes.UnknownListingId)
            ? StatusNotFound
            : StatusBadRequest;

    private static RegistryTransactionServiceResult UnknownResult() =>
        RegistryTransactionServiceResult.Failure(
            StatusNotFound,
            OutcomeRejected,
            [new RegistryTransactionError(
                RegistryTransactionErrorCodes.UnknownListingId,
                RegistryTransactionLimits.FieldListingId,
                RegistryTransactionErrorCodes.ClientMessages[RegistryTransactionErrorCodes.UnknownListingId])]);
}

// Bounded Index II deed-history projection. The nested synthetic window of the
// wire contract is a transport mapping for the later HTTP slice; this envelope
// keeps the domain coverage record with explicit from/to/as-of scalars.
public sealed record RegistryTransactionsEnvelope(
    string ListingId,
    string Locale,
    RegistryTransactionProvenance Provenance,
    RegistryCoverage Coverage,
    SroJurisdiction SroJurisdiction,
    IReadOnlyList<IndexIiDeedEntry> Transactions,
    RegistryTransactionDisclosures Disclosures,
    IReadOnlyList<string> PendingHumanGates);

// Bounded encumbrance-certificate projection. Every status carries a non-color
// indicator (symbol, shape, text label and aria label with colorAlone=false).
public sealed record RegistryTransactionEncumbrance(
    string Status, EncumbranceIndicator Indicator, string Explanation);

public sealed record RegistryTransactionEcCertificate(
    string? CertificateNumber,
    string? PeriodFrom,
    string? PeriodTo,
    SroJurisdiction SroJurisdiction,
    string Coverage);

public sealed record ConsiderationAmountEntry(
    string? DeedId,
    long? Amount,
    string Currency,
    string Purpose,
    string Availability,
    string Notice);

public sealed record EncumbranceEnvelope(
    string ListingId,
    string Locale,
    RegistryTransactionProvenance Provenance,
    RegistryTransactionEncumbrance Encumbrance,
    RegistryTransactionEcCertificate EcCertificate,
    IReadOnlyList<ConsiderationAmountEntry> ConsiderationAmounts,
    string ReviewStatus,
    RegistryTransactionDisclosures Disclosures,
    IReadOnlyList<string> PendingHumanGates);

// Verbatim legal boundary copy from the accepted contract. The unavailable
// notice is present only in unavailable/partial cases; nothing here certifies
// title, source rights or freedom from encumbrance.
public sealed record RegistryTransactionDisclosures(
    string MaharashtraIgrESearchNotice,
    string NoTitleGuarantee,
    string NoResultIsNotNoEncumbrance,
    string? UnavailableNotice,
    string SyntheticOnlyNotice)
{
    public static RegistryTransactionDisclosures Synthetic(bool unavailable) => new(
        RegistryTransactionLimits.IgrNotice,
        RegistryTransactionLimits.NoTitleGuarantee,
        RegistryTransactionLimits.NoResultIsNotNoEncumbrance,
        unavailable ? RegistryTransactionLimits.UnavailableNotice : null,
        RegistryTransactionLimits.SyntheticOnlyNotice);
}

// Stateless boundary disclosure: the service reads only its port, retains no
// state, calls no provider and does not cut over any client in this slice.
public sealed record RegistryTransactionBoundary(
    bool Stateless, bool NoPersistence, bool NoProviderCall, bool NoLiveRegistry,
    bool NoClientCutover, bool PiiRedacted)
{
    public static RegistryTransactionBoundary Synthetic() => new(true, true, true, true, true, true);
}

// Either one bounded envelope with full synthetic provenance and a stateless
// boundary disclosure, or client-safe errors only. A failure carries no
// projection, no fixture provenance and no echo of rejected input.
public sealed record RegistryTransactionServiceResult(
    int Status,
    string Outcome,
    RegistryTransactionsEnvelope? Transactions,
    EncumbranceEnvelope? Encumbrance,
    IReadOnlyList<RegistryTransactionError> Errors,
    RegistryTransactionBoundary Boundary)
{
    public bool Valid => Errors.Count == 0 && (Transactions is not null || Encumbrance is not null);
    public RegistryTransactionError? Error => Errors.Count == 0 ? null : Errors[0];

    public static RegistryTransactionServiceResult OkTransactions(RegistryTransactionsEnvelope envelope) =>
        new(RegistryTransactionPreviewService.StatusOk, RegistryTransactionPreviewService.OutcomeTransactions,
            envelope, null, Array.Empty<RegistryTransactionError>(), RegistryTransactionBoundary.Synthetic());

    public static RegistryTransactionServiceResult OkEncumbrance(EncumbranceEnvelope envelope) =>
        new(RegistryTransactionPreviewService.StatusOk, RegistryTransactionPreviewService.OutcomeEncumbrance,
            null, envelope, Array.Empty<RegistryTransactionError>(), RegistryTransactionBoundary.Synthetic());

    public static RegistryTransactionServiceResult Failure(
        int status, string outcome, IReadOnlyList<RegistryTransactionError> errors) =>
        new(status, outcome, null, null, errors, RegistryTransactionBoundary.Synthetic());
}
