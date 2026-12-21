using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate with the accepted NET076 pure
// validator, confirm the registration through the app-owned read port,
// re-anchor provenance to the fixture actually consulted and compose the
// bounded project / promoter envelopes. No I/O beyond the port, no identity,
// provider, persistence, transport, entitlement grant or live MahaRERA search
// lives here. RERA registration never certifies title, investment returns,
// financial solvency, possession or unencumbered ownership.
public sealed class MahaReraPreviewService
{
    // Transport-neutral status classes so a later HTTP slice can map the
    // bounded outcomes to client-safe 200/400/403/404 without re-deriving them.
    public const int StatusOk = 200;
    public const int StatusBadRequest = 400;
    public const int StatusForbidden = 403;
    public const int StatusNotFound = 404;

    public const string OutcomeProjects = "PROJECTS";
    public const string OutcomePromoters = "PROMOTERS";
    public const string OutcomeRejected = "REJECTED";

    private readonly IMahaReraPreviewRead reader;

    public MahaReraPreviewService(IMahaReraPreviewRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public ValueTask<MahaReraPreviewResult> GetProjectsAsync(
        MahaReraQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, MahaReraLimits.OperationProjects, cancellationToken);

    public ValueTask<MahaReraPreviewResult> GetPromotersAsync(
        MahaReraQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, MahaReraLimits.OperationPromoters, cancellationToken);

    private async ValueTask<MahaReraPreviewResult> RunAsync(
        MahaReraQueryRequest? request, string operation, CancellationToken cancellationToken)
    {
        // The service, not the caller, fixes the operation discriminator so a
        // supplied value cannot cross the two bounded envelopes.
        var operative = request is null ? null : request with { Operation = operation };
        var validation = MahaReraValidator.Validate(operative);
        if (!validation.Valid)
            return MahaReraPreviewResult.Failure(
                StatusFor(validation.Errors), OutcomeRejected, validation.Errors);

        var query = validation.Query!;
        cancellationToken.ThrowIfCancellationRequested();

        // The port is the authoritative existence check. A reader gap is a
        // bounded unknown-id outcome: no projection, no fallback and no echo
        // of the supplied id. The id reaches the port only after strict
        // validation and allow-list membership.
        var fixture = await reader.GetAsync(query.RegistrationNumber, cancellationToken);
        if (fixture is null)
            return UnknownResult();

        // Re-anchor provenance to the fixture actually consulted so a skipped
        // reader cannot be mistaken for a completed preview.
        var seeded = MahaReraProvenance.Synthetic();
        var provenance = seeded with
        {
            Statement = seeded.Statement + $" Fixture: {fixture.RegistrationNumber}."
        };
        var disclosures = MahaReraDisclosures.Create();
        var gates = MahaReraLimits.PendingHumanGates;
        var registrationNumber = fixture.RegistrationNumber;
        var locale = query.Locale;

        if (operation == MahaReraLimits.OperationPromoters)
        {
            // Absent promoter data fails closed to an empty promoters[] with an
            // UNAVAILABLE coverage; it is never coerced to a verified entity.
            var promoterCount = fixture.Promoter is null ? 0 : 1;
            var coverage = MahaReraCoverageFormatter.FormatPromoters(
                fixture.CoverageState, promoterCount);
            var promoters = fixture.Promoter is null
                ? Array.Empty<MahaReraPromoterWireEntry>()
                : new[] { ProjectPromoter(fixture.Promoter) };
            return MahaReraPreviewResult.OkPromoters(new MahaReraPromotersEnvelope(
                registrationNumber, locale, provenance, coverage, promoters, disclosures, gates));
        }

        // Coverage is derived only from the fixture's closed state and its
        // bounded count; UNAVAILABLE and UNKNOWN are never coerced into a
        // registered, compliant or certified result.
        var projectCount = fixture.Project is null ? 0 : 1;
        var projectCoverage = MahaReraCoverageFormatter.FormatProjects(
            fixture.CoverageState, projectCount, locale);
        var projects = fixture.Project is null
            ? Array.Empty<MahaReraProjectWireEntry>()
            : new[] { ProjectFixture(fixture.Project, locale) };
        return MahaReraPreviewResult.OkProjects(new MahaReraProjectsEnvelope(
            registrationNumber, locale, provenance, projectCoverage, projects, disclosures, gates));
    }

    // Project only catalogued synthetic fixtures. Every projected project
    // carries the registration number, district/locality, bounded nullable
    // building count and dates, and a compliance status indicator backed by
    // the domain catalog's symbol/shape/text/aria with colorAlone=false. A
    // null count or date is preserved as null, never coerced to zero or epoch.
    private static MahaReraProjectWireEntry ProjectFixture(
        MahaReraProject project, string locale)
    {
        var marathi = locale == MahaReraLimits.LocaleMarathi;
        var registration = RegistrationStatusCatalog.All
            .First(item => item.Status == project.RegistrationStatus);
        var certificate = CertificateStatusCatalog.Resolve(MahaReraWire.Code(project.CertificateStatus));
        var compliance = ComplianceIndicatorCatalog.Resolve(
            MahaReraWire.Code(project.ComplianceIndicator));
        return new MahaReraProjectWireEntry(
            project.RegistrationNumber,
            MahaReraWire.Code(project.RegistrationStatus),
            project.District,
            project.Locality,
            project.SanctionedBuildingCount,
            project.ProposedCompletionDate,
            project.ExtendedCompletionDate,
            MahaReraWire.Code(project.CertificateStatus),
            project.SourceRightsStatus,
            project.ExtensionApplicationFiled,
            MahaReraWire.Code(project.ComplianceIndicator),
            project.ExtendedDateProvisional ? true : null,
            marathi ? registration.LabelMr : null,
            marathi ? certificate.LabelMr : null,
            new MahaIndicator(compliance.Symbol, compliance.Shape, compliance.LabelEn,
                compliance.AriaLabel, compliance.ColorAlone),
            new MahaIndicator(certificate.Symbol, certificate.Shape, certificate.LabelEn,
                certificate.AriaLabel, certificate.ColorAlone));
    }

    // Promoter identity is reduced to the closed anonymized entity code from
    // the domain catalog. The self-declaration is informational only and never
    // certifies project sanctions, statutory registration or unencumbered title.
    private static MahaReraPromoterWireEntry ProjectPromoter(MahaReraPromoter promoter) =>
        new(
            promoter.RegistrationNumber,
            MahaReraWire.Code(promoter.PromoterEntity),
            promoter.DeclarationSummary,
            promoter.LegalLimitation,
            MahaReraWire.Code(promoter.RegistrationStatus),
            promoter.SourceRightsStatus);

    private static int StatusFor(IReadOnlyList<MahaReraError> errors) =>
        errors.Any(error => error.Code == MahaReraErrorCodes.SourceRightsDenied)
            ? StatusForbidden
            : errors.Any(error => error.Code == MahaReraErrorCodes.UnknownRegistrationNumber)
                ? StatusNotFound
                : StatusBadRequest;

    private static MahaReraPreviewResult UnknownResult() =>
        MahaReraPreviewResult.Failure(
            StatusNotFound,
            OutcomeRejected,
            [new MahaReraError(
                MahaReraErrorCodes.UnknownRegistrationNumber,
                MahaReraLimits.FieldRegistrationNumber,
                MahaReraErrorCodes.ClientMessages[MahaReraErrorCodes.UnknownRegistrationNumber])]);
}

// Bounded, language-neutral projection envelopes. A later wire mapper emits
// only contract fields; no fixture statement, rejected value or internal
// boundary marker is serialized here. Extra MahaIndicator members carry the
// non-color accessibility symbols so no consumer has to re-derive them.
public sealed record MahaReraProjectsEnvelope(
    string RegistrationNumber,
    string Locale,
    MahaReraProvenance Provenance,
    MahaReraCoverage Coverage,
    IReadOnlyList<MahaReraProjectWireEntry> Projects,
    MahaReraDisclosures Disclosures,
    IReadOnlyList<string> PendingHumanGates);

public sealed record MahaReraProjectWireEntry(
    string RegistrationNumber,
    string RegistrationStatus,
    string District,
    string Locality,
    int? SanctionedBuildingCount,
    string? ProposedCompletionDate,
    string? ExtendedCompletionDate,
    string CertificateStatus,
    string SourceRightsStatus,
    bool ExtensionApplicationFiled,
    string ComplianceIndicator,
    bool? ExtendedDateProvisional,
    string? RegistrationStatusLabel,
    string? CertificateStatusLabel,
    MahaIndicator ComplianceIndicatorIndicator,
    MahaIndicator CertificateStatusIndicator);

public sealed record MahaReraPromotersEnvelope(
    string RegistrationNumber,
    string Locale,
    MahaReraProvenance Provenance,
    MahaReraCoverage Coverage,
    IReadOnlyList<MahaReraPromoterWireEntry> Promoters,
    MahaReraDisclosures Disclosures,
    IReadOnlyList<string> PendingHumanGates);

public sealed record MahaReraPromoterWireEntry(
    string RegistrationNumber,
    string PromoterEntity,
    string DeclarationSummary,
    string LegalLimitation,
    string RegistrationStatus,
    string SourceRightsStatus);

public sealed record MahaReraPreviewResult(
    bool Valid,
    int Status,
    string Outcome,
    IReadOnlyList<MahaReraError> Errors,
    MahaReraProjectsEnvelope? Projects,
    MahaReraPromotersEnvelope? Promoters)
{
    public MahaReraError? Error => Errors.Count == 0 ? null : Errors[0];

    public static MahaReraPreviewResult OkProjects(MahaReraProjectsEnvelope envelope) =>
        new(true, MahaReraPreviewService.StatusOk,
            MahaReraPreviewService.OutcomeProjects, [], envelope, null);

    public static MahaReraPreviewResult OkPromoters(MahaReraPromotersEnvelope envelope) =>
        new(true, MahaReraPreviewService.StatusOk,
            MahaReraPreviewService.OutcomePromoters, [], null, envelope);

    public static MahaReraPreviewResult Failure(
        int status, string outcome, IReadOnlyList<MahaReraError> errors) =>
        new(false, status, outcome, errors, null, null);
}
