using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate with the accepted NET071 pure
// validator, confirm the listing through the app-owned read port, re-anchor
// provenance to the fixture actually consulted and compose the bounded
// record / tribunal envelopes. No I/O beyond the port, no identity, provider,
// persistence, transport, entitlement grant or live court search lives here.
public sealed class CourtRecordPreviewService
{
    // Transport-neutral status class so a later HTTP slice can map the bounded
    // outcomes to client-safe 200/400/403/404 without re-deriving them.
    public const int StatusOk = 200;
    public const int StatusBadRequest = 400;
    public const int StatusForbidden = 403;
    public const int StatusNotFound = 404;

    public const string OutcomeRecords = "RECORDS";
    public const string OutcomeTribunals = "TRIBUNALS";
    public const string OutcomeRejected = "REJECTED";

    private readonly ICourtRecordPreviewRead reader;

    public CourtRecordPreviewService(ICourtRecordPreviewRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public ValueTask<CourtRecordPreviewResult> GetRecordsAsync(
        CourtRecordQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, CourtRecordLimits.OperationRecords, cancellationToken);

    public ValueTask<CourtRecordPreviewResult> GetTribunalsAsync(
        CourtRecordQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, CourtRecordLimits.OperationTribunals, cancellationToken);

    private async ValueTask<CourtRecordPreviewResult> RunAsync(
        CourtRecordQueryRequest? request, string operation, CancellationToken cancellationToken)
    {
        // The service, not the caller, fixes the operation discriminator so a
        // supplied value cannot cross the two bounded envelopes.
        var operative = request is null ? null : request with { Operation = operation };
        var validation = CourtRecordValidator.Validate(operative);
        if (!validation.Valid)
            return CourtRecordPreviewResult.Failure(
                StatusFor(validation.Errors), OutcomeRejected, validation.Errors);

        var query = validation.Query!;
        cancellationToken.ThrowIfCancellationRequested();

        // The port is the authoritative existence check. A reader gap is a
        // bounded unknown-id outcome with no projection, no fallback and no
        // echo of the supplied id. The id reaches the port only after strict
        // validation and allow-list membership.
        var fixture = await reader.GetAsync(query.ListingId, cancellationToken);
        if (fixture is null)
            return UnknownResult();

        // Re-anchor provenance to the fixture actually consulted so a skipped
        // reader cannot be mistaken for a completed preview.
        var seeded = CourtRecordProvenance.Synthetic();
        var provenance = seeded with
        {
            Statement = seeded.Statement + $" Fixture: {fixture.ListingId}."
        };
        var unavailable = fixture.CoverageState == CourtCoverageState.Unavailable;
        var disclosures = Disclosures(query.Locale, unavailable);
        var gates = CourtRecordLimits.PendingHumanGates;

        if (operation == CourtRecordLimits.OperationTribunals)
            return CourtRecordPreviewResult.OkTribunals(new CourtTribunalsEnvelope(
                fixture.ListingId,
                query.Locale,
                provenance,
                CourtScopeLimits.Tribunals,
                CourtScopeLimits.Jurisdictions,
                CourtScopeLimits.Dates,
                CourtScopeLimits.NoCleanLitigationBadge,
                disclosures,
                gates));

        // Coverage is derived only from the fixture's closed state and its
        // bounded count; UNAVAILABLE and ZERO_MATCHES are never coerced into
        // one another or into a clean-litigation result.
        int? count = unavailable ? null : fixture.Records.Count;
        var coverage = CourtCoverageFormatter.Format(
            fixture.CoverageState, count, query.Locale);
        return CourtRecordPreviewResult.OkRecords(new CourtRecordsEnvelope(
            fixture.ListingId,
            query.Locale,
            provenance,
            coverage,
            Records(fixture, query.Locale),
            disclosures,
            gates));
    }

    // Project only catalogued synthetic records. A DRT/unindexed fixture has
    // no projected records, so its exemplar can never become an indexed record
    // on this envelope. Every stay entry carries the domain's non-color
    // indicator (symbol/shape/text/aria, colorAlone=false).
    private static IReadOnlyList<CourtRecordWireEntry> Records(
        CourtFixture fixture, string locale)
    {
        var marathi = locale == CourtRecordLimits.LocaleMarathi;
        return fixture.Records
            .Select(entry =>
            {
                var stay = InterimStayCatalog.Resolve(CourtRecordWire.Code(entry.InterimStay));
                return new CourtRecordWireEntry(
                    entry.Cnr,
                    entry.FilingYear,
                    CourtComplexLabel(entry.CourtComplex, locale),
                    CourtRecordWire.Code(entry.CaseClassification),
                    marathi ? CourtCaseCatalog.Label(entry.CaseClassification, locale) : null,
                    CourtRecordWire.Code(entry.PartyRole),
                    marathi ? PartyRoleCatalog.Label(entry.PartyRole, locale) : null,
                    CourtRecordWire.Code(entry.InterimStay),
                    marathi ? StayLabel(stay.Code) : null,
                    stay.Indicator,
                    entry.HearingStage,
                    entry.SourceRightsStatus);
            })
            .ToArray();
    }

    // The English canonical complex name is the contract value. The single
    // Marathi complex label is transcribed from the accepted NET071 exact
    // example and remains draft-pending human linguistic/legal review like all
    // Marathi copy in this preview; unknown complexes stay on the canonical
    // label instead of inventing legal copy.
    private static string CourtComplexLabel(string complex, string locale) =>
        locale == CourtRecordLimits.LocaleMarathi && complex == "Pune District Court"
            ? "पुणे जिल्हा न्यायालय"
            : complex;

    // Marathi stay wording is draft-pending human linguistic and legal review;
    // only the ACTIVE_STAY literal is fixed by the accepted exact example.
    private static string StayLabel(string code) => code switch
    {
        CourtRecordLimits.StayActive => "तात्पुरता स्थगिती अहवाल",
        CourtRecordLimits.StayNone => "तात्पुरती स्थगिती नोंद नाही",
        _ => "स्थगिती स्थिती उपलब्ध नाही",
    };

    private static CourtDisclosures Disclosures(string locale, bool unavailable) => new(
        CourtRecordLimits.ZeroMatchesNotice,
        CourtRecordLimits.CourtNonClearanceNotice,
        CourtRecordLimits.NoCleanLitigationBadgeNotice,
        CourtRecordLimits.NonExhaustiveScopeNotice,
        CourtRecordLimits.LegalAdviceNotice,
        CourtRecordLimits.PrivacyNotice,
        CourtRecordLimits.EntitlementNotice,
        unavailable ? CourtRecordLimits.UnavailableNotice : null,
        CourtRecordLimits.SyntheticOnlyNotice,
        CourtRecordLimits.ProvenanceOnlyNotice,
        locale == CourtRecordLimits.LocaleMarathi ? CourtRecordLimits.MarathiDraftNotice : null);

    private static int StatusFor(IReadOnlyList<CourtRecordError> errors) =>
        errors.Any(error => error.Code == CourtRecordErrorCodes.SourceRightsDenied)
            ? StatusForbidden
            : errors.Any(error => error.Code == CourtRecordErrorCodes.UnknownListingId)
                ? StatusNotFound
                : StatusBadRequest;

    private static CourtRecordPreviewResult UnknownResult() =>
        CourtRecordPreviewResult.Failure(
            StatusNotFound,
            OutcomeRejected,
            [new CourtRecordError(
                CourtRecordErrorCodes.UnknownListingId,
                CourtRecordLimits.FieldListingId,
                CourtRecordErrorCodes.ClientMessages[CourtRecordErrorCodes.UnknownListingId])]);
}

// Bounded, language-neutral projection envelopes. The wire mapper (a later
// slice) emits only contract fields; no fixture statement, rejected value or
// internal boundary marker is ever serialized here.
public sealed record CourtRecordsEnvelope(
    string ListingId,
    string Locale,
    CourtRecordProvenance Provenance,
    CourtCoverage Coverage,
    IReadOnlyList<CourtRecordWireEntry> Records,
    CourtDisclosures Disclosures,
    IReadOnlyList<string> PendingHumanGates);

public sealed record CourtRecordWireEntry(
    string Cnr,
    int FilingYear,
    string CourtComplex,
    string CaseClassification,
    string? CaseClassificationLabel,
    string PartyRole,
    string? PartyRoleLabel,
    string InterimStay,
    string? InterimStayLabel,
    CourtIndicator InterimStayIndicator,
    string HearingStage,
    string SourceRightsStatus);

public sealed record CourtTribunalsEnvelope(
    string ListingId,
    string Locale,
    CourtRecordProvenance Provenance,
    TribunalScope TribunalScope,
    JurisdictionScope JurisdictionScope,
    DateScope DateScope,
    CourtIndicator NoCleanLitigationBadge,
    CourtDisclosures Disclosures,
    IReadOnlyList<string> PendingHumanGates);

// Legal boundary disclosures are informational only. UnavailableNotice is
// emitted only for genuinely unavailable/unindexed coverage and
// MarathiDraftNotice only for the mr locale, matching the accepted examples.
public sealed record CourtDisclosures(
    string ZeroMatchesNotice,
    string CourtNonClearanceNotice,
    string NoCleanLitigationBadgeNotice,
    string NonExhaustiveScopeNotice,
    string LegalAdviceNotice,
    string PrivacyNotice,
    string EntitlementNotice,
    string? UnavailableNotice,
    string SyntheticOnlyNotice,
    string ProvenanceOnlyNotice,
    string? MarathiDraftNotice);

public sealed record CourtRecordPreviewResult(
    bool Valid,
    int Status,
    string Outcome,
    IReadOnlyList<CourtRecordError> Errors,
    CourtRecordsEnvelope? Records,
    CourtTribunalsEnvelope? Tribunals)
{
    public CourtRecordError? Error => Errors.Count == 0 ? null : Errors[0];

    public static CourtRecordPreviewResult OkRecords(CourtRecordsEnvelope envelope) =>
        new(true, CourtRecordPreviewService.StatusOk,
            CourtRecordPreviewService.OutcomeRecords, [], envelope, null);

    public static CourtRecordPreviewResult OkTribunals(CourtTribunalsEnvelope envelope) =>
        new(true, CourtRecordPreviewService.StatusOk,
            CourtRecordPreviewService.OutcomeTribunals, [], null, envelope);

    public static CourtRecordPreviewResult Failure(
        int status, string outcome, IReadOnlyList<CourtRecordError> errors) =>
        new(false, status, outcome, errors, null, null);
}
