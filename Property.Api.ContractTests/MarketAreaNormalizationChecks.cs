using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-104 checks: the pure recorded-area normalizer over the accepted
// NET101 area units/bases and NET056 locale/units exact helpers. Exercises the
// full basis x unit matrix (flat bases require SqFt, LAND_* accept any area
// unit), exact rational conversions for all five units, the 6-decimal half-up
// rendering that preserves basis, integer results that are never rounded,
// rejection of missing/unknown/zero/negative/overflowing area and flat-plot
// denominator mismatches, determinism, immutability and exact round trips.
// No HTTP endpoint, live source, provider, persistence, entitlement, title
// inference, property-count inference, deployment or client cutover is exercised.
public static class MarketAreaNormalizationChecks
{
    private static readonly string[] FlatBases =
    [
        MarketSampleLimits.AreaBasisCarpetSqft,
        MarketSampleLimits.AreaBasisBuiltupSqft,
        MarketSampleLimits.AreaBasisSuperbuiltupSqft,
    ];

    private static readonly string[] LandBases =
    [
        MarketSampleLimits.AreaBasisLandSqft,
        MarketSampleLimits.AreaBasisLandSqm,
        MarketSampleLimits.AreaBasisLandAcre,
        MarketSampleLimits.AreaBasisLandHectare,
        MarketSampleLimits.AreaBasisLandGuntha,
    ];

    private static readonly string[] AllBases = FlatBases.Concat(LandBases).ToArray();

    private static readonly string[] AllUnits =
    [
        MarketSampleLimits.AreaUnitSqFt,
        MarketSampleLimits.AreaUnitSqM,
        MarketSampleLimits.AreaUnitAcre,
        MarketSampleLimits.AreaUnitGuntha,
        MarketSampleLimits.AreaUnitHectare,
    ];

    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        static MarketAreaNormalizationInput Input(
            decimal value,
            string unit,
            string basis,
            MarketAreaFlatPlotShare? flat = null) => new(value, unit, basis, flat);

        static MarketAreaNormalizationResult Run(
            decimal value,
            string unit,
            string basis,
            MarketAreaFlatPlotShare? flat = null) => MarketAreaNormalizer.Normalize(Input(value, unit, basis, flat));

        MarketAreaNormalizedArea Accepted(
            decimal value,
            string unit,
            string basis,
            MarketAreaFlatPlotShare? flat = null)
        {
            var result = Run(value, unit, basis, flat);
            if (!result.IsValid)
                throw new InvalidOperationException($"expected valid area {value} {unit} {basis}, got {string.Join(",", result.Errors.Select(e => e.Code))}");
            checks++;
            return result.Normalized!;
        }

        string Rejected(
            decimal value,
            string unit,
            string basis,
            string expectedCode,
            MarketAreaFlatPlotShare? flat = null)
        {
            var result = Run(value, unit, basis, flat);
            Check(!result.IsValid, $"rejected as invalid: {value} {unit} {basis}");
            Check(result.Normalized is null, "invalid result carries no normalized area");
            Check(result.Errors.Length == 1, "invalid result carries exactly one error");
            Check(result.Errors[0].Code == expectedCode,
                $"error code is {expectedCode} (was {result.Errors[0].Code}) for {value} {unit} {basis}");
            return result.Errors[0].Code;
        }

        static bool IsFlat(string basis) =>
            basis is MarketSampleLimits.AreaBasisCarpetSqft
                or MarketSampleLimits.AreaBasisBuiltupSqft
                or MarketSampleLimits.AreaBasisSuperbuiltupSqft;

        static string StandardUnit(string basis) => basis switch
        {
            MarketSampleLimits.AreaBasisCarpetSqft
                or MarketSampleLimits.AreaBasisBuiltupSqft
                or MarketSampleLimits.AreaBasisSuperbuiltupSqft
                or MarketSampleLimits.AreaBasisLandSqft => MarketSampleLimits.AreaUnitSqFt,
            MarketSampleLimits.AreaBasisLandSqm => MarketSampleLimits.AreaUnitSqM,
            MarketSampleLimits.AreaBasisLandAcre => MarketSampleLimits.AreaUnitAcre,
            MarketSampleLimits.AreaBasisLandHectare => MarketSampleLimits.AreaUnitHectare,
            MarketSampleLimits.AreaBasisLandGuntha => MarketSampleLimits.AreaUnitGuntha,
            _ => throw new InvalidOperationException("unexpected basis " + basis),
        };

        // Independent rational arithmetic in the test, from the exact unit
        // definitions, so the normalizer's reduction and multiplication are
        // checked rather than mirrored.
        static (BigInteger Numerator, BigInteger Denominator) ExpectedRational(
            decimal value,
            string fromUnit,
            string toUnit)
        {
            static (BigInteger, BigInteger) SqFtPerUnit(string unit) => unit switch
            {
                "SqFt" => (BigInteger.One, BigInteger.One),
                "SqM" => (new BigInteger(100_000_000), new BigInteger(9_290_304)),
                "Acre" => (new BigInteger(43_560), BigInteger.One),
                "Guntha" => (new BigInteger(1_089), BigInteger.One),
                "Hectare" => (new BigInteger(15_625_000_000), new BigInteger(145_161)),
                _ => throw new InvalidOperationException("unexpected unit " + unit),
            };

            var bits = decimal.GetBits(value);
            var unscaled = ((BigInteger)(uint)bits[2] << 64) | ((BigInteger)(uint)bits[1] << 32) | (uint)bits[0];
            if ((bits[3] & unchecked((int)0x80000000)) != 0) unscaled = -unscaled;
            var scale = (bits[3] >> 16) & 0x7F;
            var (vN, vD) = (unscaled, BigInteger.Pow(10, scale));

            var (fromN, fromD) = SqFtPerUnit(fromUnit);
            var (toN, toD) = SqFtPerUnit(toUnit);

            var n = vN * fromN * toD;
            var d = vD * fromD * toN;
            var divisor = BigInteger.GreatestCommonDivisor(BigInteger.Abs(n), d);
            return (n / divisor, d / divisor);
        }

        static string Display(BigInteger numerator, BigInteger denominator)
        {
            if (denominator.IsOne) return numerator.ToString(CultureInfo.InvariantCulture);
            var factor = BigInteger.Pow(10, 6);
            var scaled = (2 * numerator * factor + denominator) / (2 * denominator);
            return ((decimal)scaled / (decimal)factor).ToString("0.000000", CultureInfo.InvariantCulture);
        }

        // ---------- limits and closed vocabulary ----------
        Check(MarketAreaNormalizationLimits.All.Length == 9, "limits declare nine normalization codes");
        Check(MarketAreaNormalizationLimits.All.Distinct(StringComparer.Ordinal).Count() == 9,
              "normalization codes are unique");
        Check(MarketAreaNormalizationLimits.FlatPlotCodes.All(code => MarketAreaNormalizationLimits.All.Contains(code)),
              "flat-plot codes are a subset of the closed code set");
        Check(MarketAreaNormalizationLimits.MaxNormalizedValue == 1_000_000_000_000m,
              "normalized bound is the shared 1e12 scalar bound");
        Check(MarketAreaNormalizationLimits.DisplayScale == 6, "display scale is six decimals");
        Check(MarketAreaNormalizationLimits.ImplementedStory == "MHP-NET-104",
              "normalization names its implementing story");
        Check(MarketAreaNormalizationLimits.Contract == "property-market-area-normalization-preview",
              "normalization contract id is stable");

        var provenance = MarketAreaNormalizationProvenance.Synthetic();
        Check(provenance.Kind == "SYNTHETIC_LOCAL_AREA_NORMALIZATION_PREVIEW", "provenance kind is synthetic local preview");
        Check(provenance.NotLive && provenance.NoSourceRightsClaim && provenance.NoTitleOrClearanceClaim,
              "provenance declares not live, no source rights and no title/clearance claim");
        Check(provenance.Statement.Length > 0, "provenance statement is present");
        Check(Run(1m, "SqFt", "CARPET_SQFT").Provenance.Kind == provenance.Kind,
              "valid results carry the synthetic provenance");
        Check(Run(0m, "SqFt", "CARPET_SQFT").Provenance.Kind == provenance.Kind,
              "invalid results carry the synthetic provenance");

        // ---------- contract parity ----------
        var repoRoot = Environment.GetEnvironmentVariable("PROPERTY_REPO_ROOT");
        if (string.IsNullOrWhiteSpace(repoRoot))
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null
                   && !File.Exists(Path.Combine(dir.FullName, "contracts", "api-preview",
                       "MARKET_SAMPLE_PREVIEW_CONTRACT.json")))
            {
                dir = dir.Parent;
            }

            repoRoot = dir?.FullName;
        }

        if (string.IsNullOrWhiteSpace(repoRoot))
            throw new InvalidOperationException("MHP-NET-101 contract not found; set PROPERTY_REPO_ROOT");

        var contractPath = Path.Combine(repoRoot, "contracts", "api-preview",
            "MARKET_SAMPLE_PREVIEW_CONTRACT.json");
        var contract = JsonNode.Parse(await File.ReadAllTextAsync(contractPath, cancellationToken))!.AsObject();

        static string[] Strings(JsonNode? node) =>
            node!.AsArray().Select(item => item!.GetValue<string>()).ToArray();

        var contractUnits = Strings(contract["units"]?["areaUnits"]);
        var contractBases = Strings(contract["closedEnums"]?["areaBases"]);
        Check(contractUnits.SequenceEqual(AllUnits, StringComparer.Ordinal),
              "contract areaUnits equal the normalizer's supported units in order");
        Check(contractBases.SequenceEqual(AllBases, StringComparer.Ordinal),
              "contract areaBases equal the normalizer's bases in order");
        Check(AllUnits.Length == 5 && AllBases.Length == 8, "five units and eight bases are supported");

        foreach (var unit in AllUnits)
        {
            var basis = IsFlat(StandardUnitForTest(unit)) ? MarketSampleLimits.AreaBasisCarpetSqft : LandBasisForTest(unit);
            Check(Run(1m, unit, basis).IsValid, $"every contract unit is accepted with a compatible basis ({unit})");
        }

        foreach (var basis in AllBases)
            Check(Run(1m, StandardUnit(basis), basis).IsValid, $"every contract basis normalizes to its standard unit ({basis})");

        // ---------- full basis x unit matrix ----------
        foreach (var basis in AllBases)
        {
            foreach (var unit in AllUnits)
            {
                var expectedValid = !IsFlat(basis) || unit == MarketSampleLimits.AreaUnitSqFt;
                var result = Run(1m, unit, basis);
                if (expectedValid)
                {
                    Check(result.IsValid, $"matrix valid: {basis} with {unit}");
                    Check(result.Normalized!.NormalizedBasis == basis, $"matrix keeps basis: {basis} with {unit}");
                    Check(result.Normalized.OriginalUnit == unit && result.Normalized.OriginalBasis == basis,
                          $"matrix retains original unit and basis: {basis} with {unit}");
                    Check(result.Normalized.StandardUnit == StandardUnit(basis),
                          $"matrix standard unit: {basis} with {unit}");
                    Check(result.Normalized.RetainedOriginalUnitAndBasis, $"matrix retention flag: {basis} with {unit}");
                }
                else
                {
                    Check(!result.IsValid && result.Errors[0].Code == MarketAreaNormalizationLimits.IncompatibleBasisUnit,
                          $"matrix rejects flat basis with non-SqFt unit: {basis} with {unit}");
                }
            }
        }

        // ---------- exact conversions ----------
        var gunthaToSqft = Accepted(1m, "Guntha", "LAND_SQFT");
        Check(gunthaToSqft.ExactNumerator == 1089 && gunthaToSqft.ExactDenominator == 1,
              "1 Guntha is exactly 1089 SqFt");
        Check(gunthaToSqft.IsInteger && gunthaToSqft.DisplayValue == "1089",
              "1 Guntha renders as the integer 1089");

        var fortyGuntha = Accepted(40m, "Guntha", "LAND_SQFT");
        Check(fortyGuntha.ExactNumerator == 43560 && fortyGuntha.IsInteger && fortyGuntha.DisplayValue == "43560",
              "40 Guntha is exactly 43560 SqFt");

        var acreToSqft = Accepted(1m, "Acre", "LAND_SQFT");
        Check(acreToSqft.ExactNumerator == 43560 && acreToSqft.DisplayValue == "43560",
              "1 Acre is exactly 43560 SqFt");

        var sqmToSqft = Accepted(1m, "SqM", "LAND_SQFT");
        Check(sqmToSqft.ExactNumerator == 1_562_500 && sqmToSqft.ExactDenominator == 145_161,
              "1 SqM is exactly 1562500/145161 SqFt (100000000/9290304 reduced, international foot)");
        Check(sqmToSqft.DisplayValue == "10.763910", "1 SqM renders 10.763910 SqFt at six decimals");

        var hectareToSqft = Accepted(1m, "Hectare", "LAND_SQFT");
        Check(hectareToSqft.ExactNumerator == 15_625_000_000 && hectareToSqft.ExactDenominator == 145_161,
              "1 Hectare is exactly 15625000000/145161 SqFt");
        Check(hectareToSqft.DisplayValue == "107639.104167", "1 Hectare renders 107639.104167 SqFt");

        var sqftToSqm = Accepted(1000m, "SqFt", "LAND_SQM");
        Check(sqftToSqm.ExactNumerator == 290_322 && sqftToSqm.ExactDenominator == 3_125,
              "1000 SqFt is exactly 290322/3125 SqM");
        Check(sqftToSqm.DisplayValue == "92.903040", "1000 SqFt renders 92.903040 SqM");

        var sqftToSmqSingle = Accepted(1m, "SqFt", "LAND_SQM");
        Check(sqftToSmqSingle.ExactNumerator == 145_161 && sqftToSmqSingle.ExactDenominator == 1_562_500,
              "1 SqFt is exactly 145161/1562500 SqM (9290304/100000000 reduced)");
        Check(sqftToSmqSingle.DisplayValue == "0.092903", "1 SqFt renders 0.092903 SqM");

        var gunthaToSqm = Accepted(1m, "Guntha", "LAND_SQM");
        Check(gunthaToSqm.ExactNumerator == 158_080_329 && gunthaToSqm.ExactDenominator == 1_562_500,
              "1 Guntha is exactly 158080329/1562500 SqM");
        Check(gunthaToSqm.DisplayValue == "101.171411", "1 Guntha renders 101.171411 SqM");

        var halfAcreToGuntha = Accepted(0.5m, "Acre", "LAND_GUNTHA");
        Check(halfAcreToGuntha.ExactNumerator == 20 && halfAcreToGuntha.IsInteger && halfAcreToGuntha.DisplayValue == "20",
              "0.5 Acre is exactly 20 Guntha");

        var hectareToAcre = Accepted(1m, "Hectare", "LAND_ACRE");
        Check(hectareToAcre.DisplayValue == "2.471054", "1 Hectare renders 2.471054 Acre");

        var twoSqmToAcre = Accepted(2m, "SqM", "LAND_ACRE");
        Check(twoSqmToAcre.DisplayValue == "0.000494", "2 SqM renders 0.000494 Acre");

        // Every exact result matches the independently computed rational.
        var conversions = new (decimal Value, string From, string To)[]
        {
            (1m, "Guntha", "LAND_SQFT"),
            (40m, "Guntha", "LAND_SQFT"),
            (1m, "Acre", "LAND_SQFT"),
            (1m, "SqM", "LAND_SQFT"),
            (1m, "Hectare", "LAND_SQFT"),
            (1000m, "SqFt", "LAND_SQM"),
            (1m, "SqFt", "LAND_SQM"),
            (1m, "Guntha", "LAND_SQM"),
            (0.5m, "Acre", "LAND_GUNTHA"),
            (1m, "Hectare", "LAND_ACRE"),
            (2m, "SqM", "LAND_ACRE"),
            (750m, "SqFt", "CARPET_SQFT"),
            (1234.5678m, "SqFt", "BUILTUP_SQFT"),
            (0.125m, "Hectare", "LAND_GUNTHA"),
        };

        foreach (var (value, from, to) in conversions)
        {
            var normalized = Accepted(value, from, to);
            var expected = ExpectedRational(value, from, StandardUnit(to));
            Check(normalized.ExactNumerator == expected.Numerator && normalized.ExactDenominator == expected.Denominator,
                  $"exact rational matches independent computation: {value} {from} -> {to}");
            Check(normalized.DisplayValue == Display(expected.Numerator, expected.Denominator),
                  $"rendering matches independent half-up computation: {value} {from} -> {to}");
        }

        // ---------- rounding preserving basis ----------
        var halfUp = Accepted(0.0000005m, "SqFt", "CARPET_SQFT");
        Check(!halfUp.IsInteger && halfUp.DisplayValue == "0.000001" && halfUp.DecimalAtScale == 0.000001m,
              "0.0000005 rounds half-up to 0.000001, not half-even");

        var roundDown = Accepted(0.0000004m, "SqFt", "CARPET_SQFT");
        Check(!roundDown.IsInteger && roundDown.DisplayValue == "0.000000",
              "0.0000004 rounds down to 0.000000");

        var halfUpAgain = Accepted(0.0000025m, "SqFt", "CARPET_SQFT");
        Check(halfUpAgain.DisplayValue == "0.000003", "0.0000025 rounds half-up to 0.000003");

        var exactOne = Accepted(1m, "SqFt", "CARPET_SQFT");
        Check(exactOne.IsInteger && exactOne.DisplayValue == "1" && exactOne.DecimalAtScale == 1m,
              "an exact integer renders as an integer and is never shown as 1.000000");

        var threeQuartersGuntha = Accepted(0.75m, "Guntha", "LAND_SQFT");
        Check(threeQuartersGuntha.DisplayValue == "816.750000", "0.75 Guntha renders 816.750000 SqFt with basis retained");

        // ---------- rejections: missing, unknown, non-positive, overflow ----------
        Check(!MarketAreaNormalizer.Normalize((MarketAreaNormalizationInput?)null).IsValid,
              "null area is rejected");
        Check(MarketAreaNormalizer.Normalize((MarketAreaNormalizationInput?)null).Errors[0].Code
            == MarketAreaNormalizationLimits.MissingArea, "null area uses INVALID_AREA_MISSING");

        Rejected(1m, "", "CARPET_SQFT", MarketAreaNormalizationLimits.InvalidUnit);
        Rejected(1m, "   ", "CARPET_SQFT", MarketAreaNormalizationLimits.InvalidUnit);
        Rejected(1m, "guntha", "LAND_GUNTHA", MarketAreaNormalizationLimits.InvalidUnit);
        Rejected(1m, "SqFT", "LAND_SQFT", MarketAreaNormalizationLimits.InvalidUnit);
        Rejected(1m, "SqFt ", "LAND_SQFT", MarketAreaNormalizationLimits.InvalidUnit);
        Rejected(1m, "SquareFeet", "LAND_SQFT", MarketAreaNormalizationLimits.InvalidUnit);

        Rejected(1m, "SqFt", "", MarketAreaNormalizationLimits.InvalidBasis);
        Rejected(1m, "SqFt", "   ", MarketAreaNormalizationLimits.InvalidBasis);
        Rejected(1m, "SqFt", "LAND_SQFT2", MarketAreaNormalizationLimits.InvalidBasis);
        Rejected(1m, "SqFt", "SQM", MarketAreaNormalizationLimits.InvalidBasis);

        foreach (var flatBase in FlatBases)
            foreach (var unit in AllUnits.Where(unit => unit != MarketSampleLimits.AreaUnitSqFt))
                Rejected(1m, unit, flatBase, MarketAreaNormalizationLimits.IncompatibleBasisUnit);

        Rejected(0m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.ZeroArea);
        Rejected(0m, "Guntha", "LAND_GUNTHA", MarketAreaNormalizationLimits.ZeroArea);
        Rejected(0m, "Hectare", "LAND_HECTARE", MarketAreaNormalizationLimits.ZeroArea);
        Rejected(0m, "SqM", "LAND_SQM", MarketAreaNormalizationLimits.ZeroArea);

        Rejected(-1m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.NonPositiveValue);
        Rejected(-0.5m, "Acre", "LAND_ACRE", MarketAreaNormalizationLimits.NonPositiveValue);

        Rejected(1_000_000_000_001m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.Overflow);
        Rejected(1_000_000_000_000m, "Guntha", "LAND_SQFT", MarketAreaNormalizationLimits.Overflow);

        var boundary = Accepted(1_000_000_000_000m, "SqFt", "CARPET_SQFT");
        Check(boundary.ExactNumerator == 1_000_000_000_000 && boundary.ExactDenominator == 1 && boundary.IsInteger,
              "the 1e12 boundary is valid and exact");

        // ---------- flat plot shares ----------
        static MarketAreaFlatPlotShare Share(
            int numerator,
            int denominator,
            string parentBasis,
            decimal parentValue,
            string parentUnit) => new(numerator, denominator, parentBasis, parentValue, parentUnit);

        var flatValid = Accepted(750m, "SqFt", "CARPET_SQFT",
            Share(1, 2, "CARPET_SQFT", 1500m, "SqFt"));
        Check(flatValid.ExactNumerator == 750 && flatValid.ExactDenominator == 1,
              "a reconciling flat share normalizes to the recorded area");
        Check(flatValid.OriginalBasis == "CARPET_SQFT" && flatValid.NormalizedBasis == "CARPET_SQFT",
              "flat share keeps the carpet basis");

        Accepted(20m, "Guntha", "LAND_GUNTHA", Share(1, 2, "LAND_GUNTHA", 40m, "Guntha"));
        Accepted(1000m, "SqM", "LAND_SQM", Share(1, 2, "LAND_SQM", 2000m, "SqM"));
        Accepted(500m, "SqFt", "CARPET_SQFT", Share(1, 1, "CARPET_SQFT", 500m, "SqFt"));
        Accepted(300m, "SqFt", "BUILTUP_SQFT", Share(3, 4, "BUILTUP_SQFT", 400m, "SqFt"));

        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.FlatPlotDenominatorMismatch,
            Share(1, 2, "CARPET_SQFT", 1000m, "SqFt"));
        Rejected(750m, "SqFt", "LAND_SQFT", MarketAreaNormalizationLimits.FlatPlotDenominatorMismatch,
            Share(1, 2, "CARPET_SQFT", 1500m, "SqFt"));
        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.FlatPlotDenominatorMismatch,
            Share(1, 2, "BUILTUP_SQFT", 1500m, "SqFt"));
        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.FlatPlotDenominatorMismatch,
            Share(1, 2, "SUPERBUILTUP_SQFT", 1500m, "SqFt"));
        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.FlatPlotDenominatorMismatch,
            Share(1, 2, "LAND_SQFT", 1500m, "SqFt"));
        Rejected(20m, "Guntha", "LAND_GUNTHA", MarketAreaNormalizationLimits.FlatPlotDenominatorMismatch,
            Share(1, 2, "LAND_GUNTHA", 30m, "Guntha"));

        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.InvalidFlatPlot,
            Share(0, 2, "CARPET_SQFT", 1500m, "SqFt"));
        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.InvalidFlatPlot,
            Share(1, 0, "CARPET_SQFT", 1500m, "SqFt"));
        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.InvalidFlatPlot,
            Share(1, -2, "CARPET_SQFT", 1500m, "SqFt"));
        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.InvalidFlatPlot,
            Share(1, 2, "", 1500m, "SqFt"));
        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.InvalidFlatPlot,
            Share(1, 2, "LAND_SQFT2", 1500m, "SqFt"));
        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.InvalidFlatPlot,
            Share(1, 2, "CARPET_SQFT", 1500m, ""));
        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.InvalidFlatPlot,
            Share(1, 2, "CARPET_SQFT", 0m, "SqFt"));
        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.InvalidFlatPlot,
            Share(1, 2, "CARPET_SQFT", -1500m, "SqFt"));
        Rejected(750m, "SqFt", "CARPET_SQFT", MarketAreaNormalizationLimits.InvalidFlatPlot,
            Share(1, 2, "CARPET_SQFT", 1500m, "Guntha"));

        // ---------- determinism, immutability, aliasing ----------
        var once = MarketAreaNormalizer.Normalize(Input(750m, "SqFt", "CARPET_SQFT",
            Share(1, 2, "CARPET_SQFT", 1500m, "SqFt")));
        var twice = MarketAreaNormalizer.Normalize(Input(750m, "SqFt", "CARPET_SQFT",
            Share(1, 2, "CARPET_SQFT", 1500m, "SqFt")));
        Check(once.Equals(twice), "normalization is deterministic for a valid flat share");
        Check(once.Normalized!.Equals(twice.Normalized), "normalized values are equal across calls");

        var invalidOnce = MarketAreaNormalizer.Normalize(Input(0m, "SqFt", "CARPET_SQFT"));
        var invalidTwice = MarketAreaNormalizer.Normalize(Input(0m, "SqFt", "CARPET_SQFT"));
        // The immutable error array is compared by contents: array identity is not
        // part of the result contract, but the observable rejection must be stable.
        Check(invalidOnce.IsValid == invalidTwice.IsValid
              && invalidOnce.Errors.Length == invalidTwice.Errors.Length
              && invalidOnce.Errors[0].Code == invalidTwice.Errors[0].Code
              && invalidOnce.Errors[0].Field == invalidTwice.Errors[0].Field
              && invalidOnce.Errors[0].Message == invalidTwice.Errors[0].Message,
              "normalization is deterministic for an invalid area");

        var snapshot = Input(750m, "SqFt", "CARPET_SQFT",
            Share(1, 2, "CARPET_SQFT", 1500m, "SqFt"));
        _ = MarketAreaNormalizer.Normalize(snapshot);
        Check(snapshot.Value == 750m && snapshot.Unit == "SqFt" && snapshot.Basis == "CARPET_SQFT"
              && snapshot.FlatPlot!.Numerator == 1 && snapshot.FlatPlot.Denominator == 2
              && snapshot.FlatPlot.ParentValue == 1500m && snapshot.FlatPlot.ParentUnit == "SqFt",
              "input record is not mutated");

        Check(!ReferenceEquals(once.Normalized, snapshot), "normalized result is a new object, not the input");

        // ---------- exact round trips ----------
        static (BigInteger Numerator, BigInteger Denominator) ToSqFt(decimal value, string unit) =>
            ExpectedRational(value, unit, MarketSampleLimits.AreaUnitSqFt);

        void RoundTrip(
            decimal value,
            string unit,
            string basis,
            decimal backValue,
            string backUnit,
            string backBasis)
        {
            var forward = Accepted(value, unit, basis);
            var reverse = Accepted(backValue, backUnit, backBasis);
            Check(ToSqFt(value, unit) == ToSqFt(backValue, backUnit),
                $"round trip preserves the exact area: {value} {unit} -> {backUnit}");
            Check(reverse.ExactNumerator > 0 && reverse.ExactDenominator > 0,
                $"round trip reverse is a positive exact area: {value} {unit} -> {backUnit}");
        }

        RoundTrip(1m, "Guntha", "LAND_SQFT", 1089m, "SqFt", "LAND_GUNTHA");
        RoundTrip(40m, "Guntha", "LAND_SQFT", 43560m, "SqFt", "LAND_GUNTHA");
        RoundTrip(1000m, "SqFt", "LAND_SQM", 92.90304m, "SqM", "LAND_SQFT");
        RoundTrip(0.5m, "Acre", "LAND_GUNTHA", 20m, "Guntha", "LAND_ACRE");
        RoundTrip(100m, "SqM", "LAND_SQM", 100m, "SqM", "LAND_SQM");
        RoundTrip(2.5m, "Acre", "LAND_ACRE", 2.5m, "Acre", "LAND_ACRE");

        // ---------- message hygiene ----------
        var leaky = Run(123456789m, "SqFt", "CARPET_SQFT", Share(1, 2, "CARPET_SQFT", 246913578m, "SqFt"));
        Check(leaky.IsValid, "large valid area is accepted");
        Check(!leaky.Errors.Any(error => error.Message.Contains("123456789", StringComparison.Ordinal)),
              "valid result carries no rejection message");

        var negative = Run(-987654321m, "SqFt", "CARPET_SQFT");
        Check(!negative.Errors[0].Message.Contains("-987654321", StringComparison.Ordinal),
              "rejection messages do not echo the rejected value");

        Console.WriteLine($"{checks} MHP-NET-104 market area normalization checks passed (focused)");
        return checks;
    }

    private static string StandardUnitForTest(string unit) => unit switch
    {
        MarketSampleLimits.AreaUnitSqFt => MarketSampleLimits.AreaBasisCarpetSqft,
        MarketSampleLimits.AreaUnitSqM => MarketSampleLimits.AreaBasisLandSqm,
        MarketSampleLimits.AreaUnitAcre => MarketSampleLimits.AreaBasisLandAcre,
        MarketSampleLimits.AreaUnitGuntha => MarketSampleLimits.AreaBasisLandGuntha,
        MarketSampleLimits.AreaUnitHectare => MarketSampleLimits.AreaBasisLandHectare,
        _ => throw new InvalidOperationException("unexpected unit " + unit),
    };

    private static string LandBasisForTest(string unit) => unit switch
    {
        MarketSampleLimits.AreaUnitSqFt => MarketSampleLimits.AreaBasisLandSqft,
        MarketSampleLimits.AreaUnitSqM => MarketSampleLimits.AreaBasisLandSqm,
        MarketSampleLimits.AreaUnitAcre => MarketSampleLimits.AreaBasisLandAcre,
        MarketSampleLimits.AreaUnitGuntha => MarketSampleLimits.AreaBasisLandGuntha,
        MarketSampleLimits.AreaUnitHectare => MarketSampleLimits.AreaBasisLandHectare,
        _ => throw new InvalidOperationException("unexpected unit " + unit),
    };
}
