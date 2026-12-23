using System.Collections.Immutable;
using System.Globalization;
using System.Numerics;
using Property.Api.Domain;

namespace Property.Api.Application;

// Pure MHP-NET-104 recorded-area normalization for the accepted synthetic market
// sample shape (NET101 schema, NET102 validator, NET103 classifier). No HTTP,
// DI, persistence, provider, identity, entitlement, deployment or client cutover.
//
// Semantics (see the story acceptance and docs/ANALYTICS_METHODOLOGY.md):
//   * The original value, unit and basis are always retained and the basis never
//     changes: normalization converts units only, never bases, and never compares
//     a carpet area with a plot, super-built-up or land area.
//   * Arithmetic is exact rational (BigInteger numerator/denominator) with the
//     reviewed MaharashtraLandUnits helper for Guntha/SqFt/Acre/Hectare and the
//     exact international-foot definition for SqM (1 sq ft = 0.09290304 m2, so
//     1 SqM = 100000000/9290304 SqFt). No double, no silent truncation.
//   * A fixed 6-decimal half-up rendering is derived from the exact rational for
//     display only; an exact integer is always rendered as an integer and is never
//     rounded to a fractional value (Guntha/SqFt/Acre integer results stay exact).
//   * Rejects missing/unknown area, zero and negative values, basis/unit
//     incompatibility, flat-plot denominator inconsistencies, overflow beyond the
//     shared 1e12 bound, and non-positive flat-plot shares. All messages are
//     constant and client-safe; no input value is echoed.
public static class MarketAreaNormalizationLimits
{
    public const string Contract = "property-market-area-normalization-preview";
    public const string ImplementedStory = "MHP-NET-104";

    // Shared scalar bound from the accepted locale/units contract (NET056).
    public const decimal MaxNormalizedValue = 1_000_000_000_000m;
    public const int DisplayScale = 6;

    public const string MissingArea = "INVALID_AREA_MISSING";
    public const string InvalidUnit = "INVALID_AREA_UNIT";
    public const string InvalidBasis = "INVALID_AREA_BASIS";
    public const string IncompatibleBasisUnit = "INVALID_AREA_BASIS_UNIT";
    public const string NonPositiveValue = "INVALID_AREA_VALUE";
    public const string ZeroArea = "INVALID_AREA_ZERO";
    public const string Overflow = "INVALID_AREA_OVERFLOW";
    public const string InvalidFlatPlot = "INVALID_AREA_FLAT_PLOT";
    public const string FlatPlotDenominatorMismatch = "FLAT_PLOT_DENOMINATOR_MISMATCH";

    public static readonly string[] All =
    [
        MissingArea,
        InvalidUnit,
        InvalidBasis,
        IncompatibleBasisUnit,
        NonPositiveValue,
        ZeroArea,
        Overflow,
        InvalidFlatPlot,
        FlatPlotDenominatorMismatch,
    ];

    public static readonly string[] FlatPlotCodes = [InvalidFlatPlot, FlatPlotDenominatorMismatch];
}

public sealed record MarketAreaFlatPlotShare(
    int Numerator,
    int Denominator,
    string ParentBasis,
    decimal ParentValue,
    string ParentUnit);

public sealed record MarketAreaNormalizationInput(
    decimal Value,
    string Unit,
    string Basis,
    MarketAreaFlatPlotShare? FlatPlot = null);

public sealed record MarketAreaNormalizationError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

public sealed record MarketAreaNormalizedArea(
    string OriginalUnit,
    string OriginalBasis,
    string StandardUnit,
    string NormalizedBasis,
    BigInteger ExactNumerator,
    BigInteger ExactDenominator,
    bool IsInteger,
    decimal DecimalAtScale,
    string DisplayValue,
    bool RetainedOriginalUnitAndBasis);

public sealed record MarketAreaNormalizationProvenance(
    string Kind,
    bool NotLive,
    bool NoSourceRightsClaim,
    bool NoTitleOrClearanceClaim,
    string Statement)
{
    public static MarketAreaNormalizationProvenance Synthetic() => new(
        "SYNTHETIC_LOCAL_AREA_NORMALIZATION_PREVIEW",
        true,
        true,
        true,
        "Pure local synthetic area normalization only. Not production, statistical, legal, title or clearance advice; no real records, PII, source rights, deployment or market recommendation is asserted.");
}

public sealed record MarketAreaNormalizationResult(
    bool IsValid,
    ImmutableArray<MarketAreaNormalizationError> Errors,
    MarketAreaNormalizedArea? Normalized,
    MarketAreaNormalizationProvenance Provenance)
{
    public static MarketAreaNormalizationResult Invalid(MarketAreaNormalizationError error) =>
        new(false, ImmutableArray.Create(error), null, MarketAreaNormalizationProvenance.Synthetic());

    public static MarketAreaNormalizationResult Valid(MarketAreaNormalizedArea normalized) =>
        new(true, ImmutableArray<MarketAreaNormalizationError>.Empty, normalized, MarketAreaNormalizationProvenance.Synthetic());
}

public static class MarketAreaNormalizer
{
    // Exact SqFt per unit. Guntha/SqFt/Acre/Hectare reuse the reviewed
    // MaharashtraLandUnits rational; SqM uses the exact international-foot
    // definition (no rounded 10.7639 constant and no double intermediate).
    // Shared scalar bound from the accepted locale/units contract (NET056), as an
    // exact integer so comparisons stay in BigInteger arithmetic.
    private static readonly BigInteger MaxNormalized =
        BigInteger.Parse(MarketAreaNormalizationLimits.MaxNormalizedValue.ToString(CultureInfo.InvariantCulture));

    private static (BigInteger Numerator, BigInteger Denominator) SqFtPerUnit(string unit) => unit switch
    {
        MarketSampleLimits.AreaUnitSqFt => (BigInteger.One, BigInteger.One),
        MarketSampleLimits.AreaUnitSqM => (new BigInteger(100_000_000), new BigInteger(9_290_304)),
        MarketSampleLimits.AreaUnitAcre => MaharashtraLandUnits.SqFtPerUnit(LandUnit.Acre),
        MarketSampleLimits.AreaUnitGuntha => MaharashtraLandUnits.SqFtPerUnit(LandUnit.Guntha),
        MarketSampleLimits.AreaUnitHectare => MaharashtraLandUnits.SqFtPerUnit(LandUnit.Hectare),
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unsupported area unit."),
    };

    // The unit each basis is reported in after normalization. Flat bases are SqFt
    // by definition; every LAND_* basis keeps its own dimension.
    private static string? StandardUnitForBasis(string basis) => basis switch
    {
        MarketSampleLimits.AreaBasisCarpetSqft
            or MarketSampleLimits.AreaBasisBuiltupSqft
            or MarketSampleLimits.AreaBasisSuperbuiltupSqft
            or MarketSampleLimits.AreaBasisLandSqft => MarketSampleLimits.AreaUnitSqFt,
        MarketSampleLimits.AreaBasisLandSqm => MarketSampleLimits.AreaUnitSqM,
        MarketSampleLimits.AreaBasisLandAcre => MarketSampleLimits.AreaUnitAcre,
        MarketSampleLimits.AreaBasisLandHectare => MarketSampleLimits.AreaUnitHectare,
        MarketSampleLimits.AreaBasisLandGuntha => MarketSampleLimits.AreaUnitGuntha,
        _ => null,
    };

    private static bool IsKnownUnit(string? unit) =>
        unit is MarketSampleLimits.AreaUnitSqFt
            or MarketSampleLimits.AreaUnitSqM
            or MarketSampleLimits.AreaUnitAcre
            or MarketSampleLimits.AreaUnitGuntha
            or MarketSampleLimits.AreaUnitHectare;

    private static bool IsKnownBasis(string? basis) =>
        basis is MarketSampleLimits.AreaBasisCarpetSqft
            or MarketSampleLimits.AreaBasisBuiltupSqft
            or MarketSampleLimits.AreaBasisSuperbuiltupSqft
            or MarketSampleLimits.AreaBasisLandSqft
            or MarketSampleLimits.AreaBasisLandSqm
            or MarketSampleLimits.AreaBasisLandAcre
            or MarketSampleLimits.AreaBasisLandHectare
            or MarketSampleLimits.AreaBasisLandGuntha;

    private static bool IsFlatBasis(string basis) =>
        basis is MarketSampleLimits.AreaBasisCarpetSqft
            or MarketSampleLimits.AreaBasisBuiltupSqft
            or MarketSampleLimits.AreaBasisSuperbuiltupSqft;

    public static MarketAreaNormalizationResult Normalize(MarketAreaNormalizationInput? input)
    {
        if (input is null)
            return MarketAreaNormalizationResult.Invalid(Error(MarketAreaNormalizationLimits.MissingArea, "area"));

        if (string.IsNullOrWhiteSpace(input.Unit))
            return MarketAreaNormalizationResult.Invalid(Error(MarketAreaNormalizationLimits.InvalidUnit, "area.unit"));

        if (string.IsNullOrWhiteSpace(input.Basis))
            return MarketAreaNormalizationResult.Invalid(Error(MarketAreaNormalizationLimits.InvalidBasis, "area.basis"));

        if (!IsKnownUnit(input.Unit))
            return MarketAreaNormalizationResult.Invalid(Error(MarketAreaNormalizationLimits.InvalidUnit, "area.unit"));

        if (!IsKnownBasis(input.Basis))
            return MarketAreaNormalizationResult.Invalid(Error(MarketAreaNormalizationLimits.InvalidBasis, "area.basis"));

        if (!MarketSampleLimits.IsCompatibleArea(input.Basis, input.Unit))
            return MarketAreaNormalizationResult.Invalid(
                Error(MarketAreaNormalizationLimits.IncompatibleBasisUnit, "area"));

        if (input.Value < 0m)
            return MarketAreaNormalizationResult.Invalid(Error(MarketAreaNormalizationLimits.NonPositiveValue, "area.value"));

        if (input.Value == 0m)
            return MarketAreaNormalizationResult.Invalid(Error(MarketAreaNormalizationLimits.ZeroArea, "area.value"));

        if (input.FlatPlot is not null && !TryValidateFlatPlot(input, out var flatPlotError))
            return MarketAreaNormalizationResult.Invalid(flatPlotError!);

        if (!TryNormalize(input, out var normalized, out var normalizeError))
            return MarketAreaNormalizationResult.Invalid(normalizeError!);

        return MarketAreaNormalizationResult.Valid(normalized!);
    }

    private static bool TryValidateFlatPlot(MarketAreaNormalizationInput input, out MarketAreaNormalizationError? error)
    {
        error = null;
        var share = input.FlatPlot!;

        if (share.Numerator <= 0 || share.Denominator <= 0 || share.Numerator > share.Denominator)
        {
            error = Error(MarketAreaNormalizationLimits.InvalidFlatPlot, "area.flatPlot");
            return false;
        }

        if (string.IsNullOrWhiteSpace(share.ParentBasis) || string.IsNullOrWhiteSpace(share.ParentUnit)
            || !IsKnownBasis(share.ParentBasis) || !IsKnownUnit(share.ParentUnit)
            || !MarketSampleLimits.IsCompatibleArea(share.ParentBasis, share.ParentUnit)
            || share.ParentValue <= 0m)
        {
            error = Error(MarketAreaNormalizationLimits.InvalidFlatPlot, "area.flatPlot");
            return false;
        }

        // A flat (carpet/built-up/super-built-up) share may never be reconciled
        // against a land parent, and a carpet area may never be presented as a
        // share of a built-up, super-built-up or land area (docs/ANALYTICS_METHODOLOGY.md).
        if (IsFlatBasis(input.Basis) != IsFlatBasis(share.ParentBasis)
            || (input.Basis == MarketSampleLimits.AreaBasisCarpetSqft
                && share.ParentBasis != MarketSampleLimits.AreaBasisCarpetSqft))
        {
            error = Error(MarketAreaNormalizationLimits.FlatPlotDenominatorMismatch, "area.flatPlot");
            return false;
        }

        // Exact reconciliation: recorded value == parent value * numerator / denominator.
        var (recordedNumerator, recordedDenominator) = ToRational(input.Value);
        var (parentNumerator, parentDenominator) = ToRational(share.ParentValue);

        var left = recordedNumerator * share.Denominator * parentDenominator;
        var right = parentNumerator * share.Numerator * recordedDenominator;
        if (left != right)
        {
            error = Error(MarketAreaNormalizationLimits.FlatPlotDenominatorMismatch, "area.flatPlot");
            return false;
        }

        return true;
    }

    private static bool TryNormalize(
        MarketAreaNormalizationInput input,
        out MarketAreaNormalizedArea? normalized,
        out MarketAreaNormalizationError? error)
    {
        normalized = null;
        error = null;

        var standardUnit = StandardUnitForBasis(input.Basis);
        if (standardUnit is null)
        {
            error = Error(MarketAreaNormalizationLimits.InvalidBasis, "area.basis");
            return false;
        }

        var (valueNumerator, valueDenominator) = ToRational(input.Value);
        if (valueNumerator > MaxNormalized * valueDenominator)
        {
            error = Error(MarketAreaNormalizationLimits.Overflow, "area.value");
            return false;
        }

        var (fromNumerator, fromDenominator) = SqFtPerUnit(input.Unit);
        var (toNumerator, toDenominator) = SqFtPerUnit(standardUnit);

        var exactNumerator = valueNumerator * fromNumerator * toDenominator;
        var exactDenominator = valueDenominator * fromDenominator * toNumerator;
        (exactNumerator, exactDenominator) = Reduce(exactNumerator, exactDenominator);

        if (exactNumerator > MaxNormalized * exactDenominator)
        {
            error = Error(MarketAreaNormalizationLimits.Overflow, "area.value");
            return false;
        }

        var (decimalAtScale, displayValue, isInteger) = Render(exactNumerator, exactDenominator);
        normalized = new MarketAreaNormalizedArea(
            OriginalUnit: input.Unit,
            OriginalBasis: input.Basis,
            StandardUnit: standardUnit,
            NormalizedBasis: input.Basis,
            ExactNumerator: exactNumerator,
            ExactDenominator: exactDenominator,
            IsInteger: isInteger,
            DecimalAtScale: decimalAtScale,
            DisplayValue: displayValue,
            RetainedOriginalUnitAndBasis: true);
        return true;
    }

    private static (decimal DecimalAtScale, string DisplayValue, bool IsInteger) Render(
        BigInteger numerator,
        BigInteger denominator)
    {
        if (denominator.IsOne)
            return ((decimal)numerator, numerator.ToString(CultureInfo.InvariantCulture), true);

        var factor = BigInteger.Pow(10, MarketAreaNormalizationLimits.DisplayScale);
        // Half-up at the display scale, derived from the exact rational.
        var scaled = (2 * numerator * factor + denominator) / (2 * denominator);
        var value = (decimal)scaled / (decimal)factor;
        return (value, value.ToString("0.000000", CultureInfo.InvariantCulture), false);
    }

    private static (BigInteger Numerator, BigInteger Denominator) ToRational(decimal value)
    {
        var bits = decimal.GetBits(value);
        var unscaled = ((BigInteger)(uint)bits[2] << 64) | ((BigInteger)(uint)bits[1] << 32) | (uint)bits[0];
        if ((bits[3] & unchecked((int)0x80000000)) != 0)
            unscaled = -unscaled;
        var scale = (bits[3] >> 16) & 0x7F;
        return (unscaled, BigInteger.Pow(10, scale));
    }

    private static (BigInteger Numerator, BigInteger Denominator) Reduce(BigInteger numerator, BigInteger denominator)
    {
        if (denominator.Sign < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        var divisor = BigInteger.GreatestCommonDivisor(BigInteger.Abs(numerator), denominator);
        if (divisor.IsZero)
            return (BigInteger.Zero, BigInteger.One);

        return (numerator / divisor, denominator / divisor);
    }

    private static MarketAreaNormalizationError Error(string code, string field) =>
        new(code, field, code switch
        {
            MarketAreaNormalizationLimits.MissingArea => "Area is required.",
            MarketAreaNormalizationLimits.InvalidUnit => "Area unit is not supported by this preview.",
            MarketAreaNormalizationLimits.InvalidBasis => "Area basis is not supported by this preview.",
            MarketAreaNormalizationLimits.IncompatibleBasisUnit => "Area basis is not compatible with the area unit.",
            MarketAreaNormalizationLimits.NonPositiveValue => "Area must be a positive number.",
            MarketAreaNormalizationLimits.ZeroArea => "Area must be greater than zero.",
            MarketAreaNormalizationLimits.Overflow => "Area is outside the supported normalized range.",
            MarketAreaNormalizationLimits.InvalidFlatPlot => "The flat plot share is incomplete or invalid.",
            MarketAreaNormalizationLimits.FlatPlotDenominatorMismatch => "The flat plot share does not reconcile with the recorded area.",
            _ => "Area is not normalized.",
        });
}
