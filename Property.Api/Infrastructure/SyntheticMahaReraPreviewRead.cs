using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue for the accepted NET076
// MahaRERA examples. Only the three P521 ids approved by the contract exist.
// No live MahaRERA portal connection, certified project document, promoter
// identity, complaint record, appellate order, title opinion or payment data is
// represented. Every value carries sourceRightsStatus NOT_APPROVED. The
// anonymized promoter entity is the only promoter shape ever stored; no name,
// relation, contact detail, government identifier or document image exists.
public sealed class SyntheticMahaReraPreviewRead : IMahaReraPreviewRead
{
    private static readonly IReadOnlyDictionary<string, MahaReraFixture> Fixtures =
        new Dictionary<string, MahaReraFixture>(StringComparer.Ordinal)
        {
            // Registered Pune project with a registration certificate only: the
            // proposed date is in date and no extension was applied for.
            ["P52100000001"] = new(
                "P52100000001",
                MahaCoverageState.RecordedMatch,
                new MahaReraProject(
                    "P52100000001", MahaRegistrationStatus.Registered, "Pune", "PMC · Kothrud",
                    4, "2026-06-30", null, MahaCertificateStatus.RegistrationCertificateIssued,
                    MahaReraLimits.SourceRightsNotApproved, false,
                    MahaComplianceIndicator.RegistrationInDate, false),
                new MahaReraPromoter(
                    "P52100000001", MahaPromoterEntity.Builder,
                    "Self-declared developer, builder, or marketing promoter",
                    "Developer representation declaration does not certify project sanctions, statutory RERA registration, or unencumbered title.",
                    MahaRegistrationStatus.Registered, MahaReraLimits.SourceRightsNotApproved)),
            // Delayed PCMC project: the elapsed proposed date is preserved, no
            // extension is fabricated and no promoter fixture is available.
            ["P52100000002"] = new(
                "P52100000002",
                MahaCoverageState.RecordedMatch,
                new MahaReraProject(
                    "P52100000002", MahaRegistrationStatus.Delayed, "Pune (PCMC)", "PCMC · Wakad",
                    2, "2025-12-31", null, MahaCertificateStatus.CompletionCertificatePending,
                    MahaReraLimits.SourceRightsNotApproved, false,
                    MahaComplianceIndicator.CompletionDateElapsed, false),
                null),
            // Pending-extension Pune project: the extended date is provisional,
            // never a granted extension, title evidence or compliance badge.
            ["P52100000003"] = new(
                "P52100000003",
                MahaCoverageState.RecordedMatch,
                new MahaReraProject(
                    "P52100000003", MahaRegistrationStatus.PendingExtension, "Pune", "PMC · Baner",
                    3, "2025-09-30", "2027-03-31", MahaCertificateStatus.CompletionCertificatePending,
                    MahaReraLimits.SourceRightsNotApproved, true,
                    MahaComplianceIndicator.ExtensionUnderReview, true),
                null),
        };

    public ValueTask<MahaReraFixture?> GetAsync(
        string registrationNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(registrationNumber);
        cancellationToken.ThrowIfCancellationRequested();

        // Exact ordinal lookup. An unmatched id yields null; it never widens
        // into a search or falls back to another fixture. Callers receive the
        // immutable snapshot, never the mutable catalogue table.
        return ValueTask.FromResult(
            Fixtures.TryGetValue(registrationNumber, out var fixture) ? fixture : null);
    }
}
