// Reference only: price intelligence must be guarded at the RESOLVER + SERVICE boundary.
using HotChocolate;
using HotChocolate.Authorization;

public sealed class MarketQuery
{
    [Authorize]
    public async Task<SocietyPriceResultDto> SocietyPriceSummaryAsync(
        Guid societyId, int? bhk, string areaBasis, string period,
        [Service] IEntitlementService entitlements,
        [Service] IMarketDataRightsService rights,
        [Service] IMarketAnalyticsService analytics,
        [Service] IUserContext user, CancellationToken ct)
    {
        await entitlements.RequireAsync(user.UserId, "SOCIETY_INTELLIGENCE", ct);
        await rights.RequirePermittedUseAsync(societyId, ct);
        var stats = await analytics.GetEligibleSalesOnlyAsync(societyId, bhk, areaBasis, period, ct);
        // Service must apply minimum sample threshold, source licensing, suppression and freshness.
        // Missing official data must never be filled using asking prices or ASR guidance.
        return stats;
    }
}
