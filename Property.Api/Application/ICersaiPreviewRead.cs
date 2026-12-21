using Property.Api.Domain;

namespace Property.Api.Application;

// App-owned read port for the local synthetic CERSAI security-interest and
// charge-register preview defined by the accepted NET086 contract. No transport,
// identity, HTTP, EF, provider, persistence or network type crosses this
// boundary. A licensed CERSAI feed or certified charge register would need its
// own reviewed slice and source-rights gates; this port is a bounded synthetic
// projection only.
public interface ICersaiPreviewRead
{
    // Exact ordinal lookup against the immutable synthetic fixture catalogue.
    // Null means the validated asset id has no fixture: no fallback to another
    // asset, no widening into a search and no fabricated substitute. The
    // carrier is an immutable domain snapshot; an adapter never hands out the
    // catalogue table itself.
    ValueTask<CersaiAssetFixture?> GetAssetAsync(
        string assetId, CancellationToken cancellationToken);

    // Exact ordinal lookup of the charge register for one asset id, optionally
    // scoped by an already-validated survey number. Null means no matching
    // registered charge for that pair; it is never coerced into a charge from a
    // neighbouring asset or survey.
    ValueTask<CersaiChargeFixture?> GetChargeRegisterAsync(
        string assetId, string? surveyNumber, CancellationToken cancellationToken);
}

// Immutable snapshot returned by the port. Declared next to the port so the
// accepted NET087 domain file stays frozen; it contains only closed domain
// value types and never I/O or transport. Lists are copied into arrays by the
// adapter so callers cannot mutate catalogue state.
public sealed record CersaiAssetFixture(
    string AssetId,
    AssetCategory AssetCategory,
    string SurveyNumber,
    IReadOnlyList<CersaiSecurityInterest> SecurityInterests,
    CersaiCoverageState CoverageState,
    string SourceRightsStatus);

public sealed record CersaiChargeFixture(
    string AssetId,
    string? SurveyNumber,
    CersaiCoverageState CoverageState,
    IReadOnlyList<CersaiCharge> Charges,
    string SourceRightsStatus);
