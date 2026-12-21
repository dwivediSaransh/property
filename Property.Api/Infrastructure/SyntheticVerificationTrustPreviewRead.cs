using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue for the accepted NET051
// verification-trust examples. Only the five ids approved by the contract
// exist. No live registry, court, revenue record, owner contact, title report,
// source-rights claim or payment data is represented. The fixture table is
// static readonly and is never handed to a caller.
public sealed class SyntheticVerificationTrustPreviewRead : IVerificationTrustPreviewRead
{
    private static readonly VerificationTrustFixture[] Fixtures =
    [
        new("listing-1", "listing-1",
            UnavailableRegistry("Synthetic PCMC registry coverage unavailable"),
            Court(VerificationTrustLimits.CourtNotAssessed,
                "Synthetic Pune civil-index preview (not assessed)", null),
            Ror(VerificationTrustLimits.RorNotAssessed, "Pending synthetic revenue extract preview",
                "Synthetic Pune taluka preview (not assessed)", null)),
        new("listing-2", "listing-2",
            UnavailableRegistry("Synthetic Pune registry coverage unavailable"),
            Court(VerificationTrustLimits.CourtNotAssessed,
                "Synthetic Pune civil-index preview (not assessed)", null),
            Ror(VerificationTrustLimits.RorNotAssessed, "Pending synthetic revenue extract preview",
                "Synthetic Pune taluka preview (not assessed)", null)),
        new("listing-3", "listing-3",
            UnavailableRegistry("Synthetic PCMC registry coverage unavailable"),
            Court(VerificationTrustLimits.CourtUnavailable,
                "Synthetic PCMC plot court coverage unavailable", null),
            Ror(VerificationTrustLimits.RorUnavailable, "Unavailable",
                "Synthetic PCMC revenue extract coverage unavailable", null)),
        new("fixture-pune-flat-01", "fixture-pune-flat-01",
            ZeroRegistry("Haveli SRO Sub-District 2 registration index (Residential Carpet basis)"),
            Court(VerificationTrustLimits.CourtNotAssessed,
                "Pune & PCMC physical observation preview", null),
            Ror(VerificationTrustLimits.RorNotAssessed, "7/12 extract unassessed",
                "Development plot demarcation scope", null)),
        new("fixture-pune-office-02", "fixture-pune-office-02",
            CountedRegistry("Mulshi SRO commercial registry index (synthetic sample)", 14),
            Court(VerificationTrustLimits.CourtNotAssessed,
                "Commercial unit synthetic record scope", null),
            Ror(VerificationTrustLimits.RorNotAssessed, "Pending synthetic revenue extract preview",
                "Commercial unit synthetic record scope", null)),
    ];

    public ValueTask<VerificationTrustFixture?> GetAsync(
        string listingId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(listingId);
        cancellationToken.ThrowIfCancellationRequested();

        // Exact ordinal id lookup. An unmatched id yields null; it never widens
        // into a search or falls back to another fixture. Callers receive the
        // immutable projection only, never the stored fixture table.
        var fixture = Array.Find(Fixtures,
            item => string.Equals(item.ListingId, listingId, StringComparison.Ordinal));
        return ValueTask.FromResult(fixture);
    }

    // UNAVAILABLE always carries a null count and the 'Unavailable' label; it is
    // never rendered as the literal string "0 recorded transactions". ZERO and
    // counted states keep their distinct bounded labels and notices.
    private static VerificationRegistryCoverage UnavailableRegistry(string scope) =>
        new(VerificationTrustLimits.RegistryUnavailable, null,
            VerificationTrustNotices.CountUnavailable, scope,
            VerificationTrustNotices.RegistryUnavailableNotice);

    private static VerificationRegistryCoverage ZeroRegistry(string scope) =>
        new(VerificationTrustLimits.RegistryZeroRecorded, 0,
            VerificationTrustNotices.CountZero, scope, VerificationTrustNotices.RegistryZero);

    private static VerificationRegistryCoverage CountedRegistry(string scope, long count) =>
        new(VerificationTrustLimits.RegistryRecordedCount, count,
            $"{count} recorded transactions (synthetic sample)", scope,
            VerificationTrustNotices.RegistryRecorded);

    private static VerificationCourtCheck Court(string state, string scope, string? checkedAt) =>
        new(state, scope, checkedAt, state switch
        {
            VerificationTrustLimits.CourtNoMatchesFound => VerificationTrustNotices.CourtNoMatches,
            VerificationTrustLimits.CourtNotAssessed => VerificationTrustNotices.CourtNotAssessed,
            _ => VerificationTrustNotices.CourtUnavailable,
        });

    private static VerificationRorExtract Ror(
        string state, string extractKind, string scope, string? checkedAt) =>
        new(state, extractKind, scope, checkedAt, state switch
        {
            VerificationTrustLimits.RorExtractMatched => VerificationTrustNotices.RorMatched,
            VerificationTrustLimits.RorNotAssessed => VerificationTrustNotices.RorNotAssessed,
            _ => VerificationTrustNotices.RorUnavailable,
        });
}
