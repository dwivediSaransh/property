using Property.Api.Application;
using Property.Api.Domain;

namespace Property.Api.Infrastructure;

// Clearly synthetic, immutable fixture catalogue adapter for the accepted
// NET086 CERSAI examples. Only the three asset ids and four charge rows
// approved by the contract exist. No live CERSAI portal connection, certified
// charge register, bank source right, real lender, title opinion, priority or
// valuation conclusion, payment or document image is represented. Every row
// carries sourceRightsStatus NOT_APPROVED and is copied into a fresh snapshot.
public sealed class SyntheticCersaiPreviewRead : ICersaiPreviewRead
{
    public ValueTask<CersaiAssetFixture?> GetAssetAsync(
        string assetId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(assetId);
        cancellationToken.ThrowIfCancellationRequested();

        // Exact ordinal lookup against the accepted fixture allow-list. An
        // unmatched id yields null; it never widens into a search or falls back
        // to another asset. SecurityInterests are copied so a caller cannot
        // mutate the frozen catalogue through the returned snapshot.
        var asset = CersaiFixtureCatalog.Asset(assetId);
        if (asset is null)
            return ValueTask.FromResult<CersaiAssetFixture?>(null);

        return ValueTask.FromResult<CersaiAssetFixture?>(new CersaiAssetFixture(
            asset.AssetId, asset.AssetCategory, asset.SurveyNumber,
            asset.SecurityInterests.ToArray(), asset.CoverageState,
            asset.SourceRightsStatus));
    }

    public ValueTask<CersaiChargeFixture?> GetChargeRegisterAsync(
        string assetId, string? surveyNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(assetId);
        cancellationToken.ThrowIfCancellationRequested();

        // The asset must exist first; an unknown asset never yields a charge
        // projection. A survey-scoped lookup with no matching row yields null
        // so the service can return a bounded 404 instead of a neighbour's
        // charge. A present-but-unindexed asset keeps its NOT_INDEXED coverage
        // and is projected by the service as an empty charge list.
        var asset = CersaiFixtureCatalog.Asset(assetId);
        if (asset is null)
            return ValueTask.FromResult<CersaiChargeFixture?>(null);

        var charges = CersaiFixtureCatalog.ChargesFor(assetId, surveyNumber);
        if (charges.Count == 0)
            return ValueTask.FromResult<CersaiChargeFixture?>(null);

        return ValueTask.FromResult<CersaiChargeFixture?>(new CersaiChargeFixture(
            asset.AssetId, surveyNumber, asset.CoverageState, charges.ToArray(),
            asset.SourceRightsStatus));
    }
}
