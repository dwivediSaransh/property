using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: validate with the accepted NET087 pure
// validator, confirm the asset/charge register through the app-owned read port,
// re-anchor provenance to the fixture actually consulted and compose the
// bounded security-interest / charge-register envelopes. No I/O beyond the
// port, no identity, provider, persistence, transport, entitlement grant or
// live CERSAI search lives here. CERSAI registration never certifies title,
// marketable title, ownership, valuation, charge priority, enforceability or
// freedom from encumbrances.
public sealed class CersaiPreviewService
{
    // Transport-neutral status classes so a later HTTP slice can map bounded
    // outcomes to client-safe 200/400/403/404 without re-deriving them.
    public const int StatusOk = 200;
    public const int StatusBadRequest = 400;
    public const int StatusForbidden = 403;
    public const int StatusNotFound = 404;

    public const string OutcomeSecurityInterest = "SECURITY_INTEREST";
    public const string OutcomeCharges = "CHARGES";
    public const string OutcomeRejected = "REJECTED";

    private readonly ICersaiPreviewRead reader;

    public CersaiPreviewService(ICersaiPreviewRead reader) =>
        this.reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public ValueTask<CersaiPreviewResult> GetSecurityInterestsAsync(
        CersaiQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, CersaiLimits.OperationSecurityInterest, cancellationToken);

    public ValueTask<CersaiPreviewResult> GetChargesAsync(
        CersaiQueryRequest? request, CancellationToken cancellationToken = default) =>
        RunAsync(request, CersaiLimits.OperationCharges, cancellationToken);

    private async ValueTask<CersaiPreviewResult> RunAsync(
        CersaiQueryRequest? request, string operation, CancellationToken cancellationToken)
    {
        // The service, not the caller, fixes the operation discriminator so a
        // supplied value cannot cross the two bounded envelopes.
        var operative = request is null ? null : request with { Operation = operation };
        var validation = CersaiValidator.Validate(operative);
        if (!validation.Valid)
            return CersaiPreviewResult.Failure(
                StatusFor(validation.Errors), OutcomeRejected, validation.Errors);

        var query = validation.Query!;
        cancellationToken.ThrowIfCancellationRequested();

        // Re-anchor provenance to the fixture actually consulted so a skipped
        // reader cannot be mistaken for a completed preview.
        var provenance = Reanchor(CersaiProvenance.Synthetic(), query.AssetId);
        var disclosures = CersaiDisclosures.Create();
        var gates = CersaiLimits.PendingHumanGates;

        if (operation == CersaiLimits.OperationCharges)
        {
            var fixture = await reader.GetChargeRegisterAsync(
                query.AssetId, query.SurveyNumber, cancellationToken);
            if (fixture is null)
                return UnknownResult(query.SurveyNumber is not null);

            // The unindexed fixture carries a null-charge placeholder. It is
            // never projected as a satisfied or clean charge: only rows with a
            // real charge id are emitted, so an unindexed register stays empty.
            var projected = fixture.Charges.Where(item => item.ChargeId is not null).ToArray();
            var coverage = CersaiCoverageFormatter.FormatCharges(fixture.CoverageState, projected.Length);
            var charges = projected.Select(ProjectCharge).ToArray();
            return CersaiPreviewResult.OkCharges(new CersaiChargesEnvelope(
                fixture.AssetId, query.SurveyNumber, query.Locale, provenance, coverage,
                charges, disclosures, gates));
        }

        var asset = await reader.GetAssetAsync(query.AssetId, cancellationToken);
        if (asset is null)
            return UnknownResult(false);

        var interests = asset.SecurityInterests.ToArray();
        var interestCoverage = CersaiCoverageFormatter.FormatSecurityInterests(
            asset.CoverageState, interests.Length);
        var projectedInterests = interests.Select(ProjectSecurityInterest).ToArray();
        return CersaiPreviewResult.OkSecurityInterests(new CersaiSecurityInterestEnvelope(
            asset.AssetId, query.Locale, provenance, interestCoverage, projectedInterests,
            disclosures, gates));
    }

    private static CersaiSecurityInterestWireEntry ProjectSecurityInterest(
        CersaiSecurityInterest item) => new(
            item.ChargeId,
            CersaiWire.Code(item.ChargeType),
            item.LenderCode,
            item.RegistrationDate,
            item.RegistrationNumber,
            CersaiWire.Code(item.SatisfactionStatus),
            item.SatisfactionDate,
            item.ChargeAmountINR,
            item.SourceRightsStatus);

    private static CersaiChargeWireEntry ProjectCharge(CersaiCharge item) => new(
        item.AssetId,
        item.SurveyNumber,
        item.ChargeId,
        item.ChargeType is { } chargeType ? CersaiWire.Code(chargeType) : null,
        item.LenderCode,
        item.RegistrationDate,
        CersaiWire.Code(item.SatisfactionStatus),
        item.SatisfactionDate,
        item.NonColorIndicator,
        item.SourceRightsStatus);

    private static CersaiProvenance Reanchor(CersaiProvenance seeded, string assetId) =>
        seeded with { Statement = seeded.Statement + $" Fixture: {assetId}." };

    private static int StatusFor(IReadOnlyList<CersaiError> errors) =>
        errors.Any(error => error.Code == CersaiErrorCodes.SourceRightsDenied)
            ? StatusForbidden
            : errors.Any(error => error.Code is CersaiErrorCodes.UnknownAssetId
                                      or CersaiErrorCodes.UnknownSurveyNumber)
                ? StatusNotFound
                : StatusBadRequest;

    private static CersaiPreviewResult UnknownResult(bool survey) =>
        CersaiPreviewResult.Failure(
            StatusNotFound,
            OutcomeRejected,
            [new CersaiError(
                survey ? CersaiErrorCodes.UnknownSurveyNumber : CersaiErrorCodes.UnknownAssetId,
                survey ? CersaiLimits.FieldSurveyNumber : CersaiLimits.FieldAssetId,
                CersaiErrorCodes.ClientMessages[survey
                    ? CersaiErrorCodes.UnknownSurveyNumber
                    : CersaiErrorCodes.UnknownAssetId])]);
}

// Bounded, language-neutral projection envelopes. A later wire mapper emits
// only contract fields; no fixture statement, rejected value or internal
// boundary marker is serialized here. Extra indicator codes carry the closed
// non-color symbol so no consumer has to re-derive it.
public sealed record CersaiSecurityInterestEnvelope(
    string AssetId,
    string Locale,
    CersaiProvenance Provenance,
    CersaiCoverage Coverage,
    IReadOnlyList<CersaiSecurityInterestWireEntry> SecurityInterests,
    CersaiDisclosures Disclosures,
    IReadOnlyList<string> PendingHumanGates);

public sealed record CersaiSecurityInterestWireEntry(
    string ChargeId,
    string ChargeType,
    string LenderCode,
    string RegistrationDate,
    string RegistrationNumber,
    string SatisfactionStatus,
    string? SatisfactionDate,
    string ChargeAmountINR,
    string SourceRightsStatus);

public sealed record CersaiChargesEnvelope(
    string AssetId,
    string? SurveyNumber,
    string Locale,
    CersaiProvenance Provenance,
    CersaiCoverage Coverage,
    IReadOnlyList<CersaiChargeWireEntry> Charges,
    CersaiDisclosures Disclosures,
    IReadOnlyList<string> PendingHumanGates);

public sealed record CersaiChargeWireEntry(
    string AssetId,
    string SurveyNumber,
    string? ChargeId,
    string? ChargeType,
    string? LenderCode,
    string? RegistrationDate,
    string SatisfactionStatus,
    string? SatisfactionDate,
    string NonColorIndicator,
    string SourceRightsStatus);

public sealed record CersaiPreviewResult(
    bool Valid,
    int Status,
    string Outcome,
    IReadOnlyList<CersaiError> Errors,
    CersaiSecurityInterestEnvelope? SecurityInterests,
    CersaiChargesEnvelope? Charges)
{
    public CersaiError? Error => Errors.Count == 0 ? null : Errors[0];

    public static CersaiPreviewResult OkSecurityInterests(
        CersaiSecurityInterestEnvelope envelope) =>
        new(true, CersaiPreviewService.StatusOk,
            CersaiPreviewService.OutcomeSecurityInterest, [], envelope, null);

    public static CersaiPreviewResult OkCharges(CersaiChargesEnvelope envelope) =>
        new(true, CersaiPreviewService.StatusOk,
            CersaiPreviewService.OutcomeCharges, [], null, envelope);

    public static CersaiPreviewResult Failure(
        int status, string outcome, IReadOnlyList<CersaiError> errors) =>
        new(false, status, outcome, errors, null, null);
}
