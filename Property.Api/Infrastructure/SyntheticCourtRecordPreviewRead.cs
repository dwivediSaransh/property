using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue for the accepted NET071
// Court Record examples. Only the ids approved by the contract exist. No live
// eCourts/CIS/DRT connection, certified court copy, CNR registry, tribunal
// order, litigation clearance, title opinion or payment data is represented.
// Every value carries the domain's synthetic provenance and
// sourceRightsStatus NOT_APPROVED. The DRT exemplar is deliberately NOT in the
// projected Records list: DRT is unindexed and fails closed to UNAVAILABLE.
public sealed class SyntheticCourtRecordPreviewRead : ICourtRecordPreviewRead
{
    private static readonly IReadOnlyDictionary<string, CourtFixture> Fixtures =
        new Dictionary<string, CourtFixture>(StringComparer.Ordinal)
        {
            ["court-pune-civil-142"] = new(
                "court-pune-civil-142",
                CourtCoverageState.RecordedMatches,
                "Pune",
                "Pune District Court",
                true,
                [
                    new CourtRecordEntry(
                        "MHPN0000123452024", 2024, "Pune District Court",
                        CourtCaseType.CivilSuit, AnonymizedPartyRole.PlaintiffRole,
                        InterimStayFlag.ActiveStay, CourtRecordLimits.StagePleadings,
                        CourtRecordLimits.SourceRightsNotApproved),
                ],
                null),
            ["court-pcmc-civil-88"] = new(
                "court-pcmc-civil-88",
                CourtCoverageState.RecordedMatches,
                "Pune (PCMC)",
                "Pimpri-Chinchwad (PCMC) Civil Court",
                true,
                [
                    new CourtRecordEntry(
                        "MHPC0000088002025", 2025, "Pimpri-Chinchwad (PCMC) Civil Court",
                        CourtCaseType.CivilAppeal, AnonymizedPartyRole.RespondentRole,
                        InterimStayFlag.NoStayReported, CourtRecordLimits.StageAppealAdmission,
                        CourtRecordLimits.SourceRightsNotApproved),
                ],
                null),
            // UNAVAILABLE is a distinct closed coverage state. The exemplar is
            // never projected as an indexed or certified record; the notice is
            // informational only and no CNR is emitted for this fixture.
            ["court-pune-drt-27"] = new(
                "court-pune-drt-27",
                CourtCoverageState.Unavailable,
                "Pune",
                "Debt Recovery Tribunal (DRT)",
                false,
                [],
                "Debt Recovery Tribunal is unindexed in the declared mobile boundary scope. "
                + "The CNR/case metadata is a synthetic exemplar only and is never projected "
                + "as an indexed or certified record."),
            ["court-pcmc-zero-matches"] = new(
                "court-pcmc-zero-matches",
                CourtCoverageState.ZeroMatches,
                "Pune (PCMC)",
                "Pimpri-Chinchwad (PCMC) Civil Court",
                true,
                [],
                CourtRecordLimits.ZeroQueryNotice),
        };

    public ValueTask<CourtFixture?> GetAsync(
        string listingId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(listingId);
        cancellationToken.ThrowIfCancellationRequested();

        // Exact ordinal lookup. An unmatched id yields null; it never widens
        // into a search or falls back to another fixture. Callers receive the
        // immutable record, never the catalogue table.
        return ValueTask.FromResult(
            Fixtures.TryGetValue(listingId, out var fixture) ? fixture : null);
    }
}
