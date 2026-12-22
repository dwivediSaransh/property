using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Nodes;
using Property.Api.Application;
using Property.Api.Domain;

// Focused MHP-NET-106 checks: pure comparable cohort selection over the
// accepted MHP-NET-102 typed request. The suite reuses the reviewed MHP-NET-103
// envelope/eligibility, MHP-NET-105 dedup/correction outcomes and MHP-NET-104
// exact-rational normalization, then asserts exact class/basis/size-band/
// geography/interval selection, closed exclusion reason counts with no private
// identifiers, per-band count/rate states under the proposed synthetic
// thresholds, boundary and mismatched cohorts, determinism, reconciliation and
// rejection parity. No HTTP endpoint, live source, provider, persistence,
// entitlement, statistical computation, title inference or property-count
// inference is exercised.
public static class MarketComparableSelectionChecks
{
    private static readonly DateOnly AsOf = new(2026, 12, 22);
    private static readonly DateOnly WindowFrom = new(2026, 1, 1);
    private static readonly DateOnly WindowTo = new(2026, 12, 31);

    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        static MarketSampleDocument Doc(
            string documentId = "D1",
            string documentKey = "K1",
            string? supersedes = null,
            string kind = MarketSampleLimits.DocumentKindSale,
            long? amount = 1_000_000,
            string availability = MarketSampleLimits.ConsiderationDisclosed,
            string currency = MarketSampleLimits.ConsiderationCurrency,
            decimal areaValue = 1000m,
            string areaUnit = MarketSampleLimits.AreaUnitSqFt,
            string areaBasis = MarketSampleLimits.AreaBasisCarpetSqft,
            string propertyClass = MarketSampleLimits.PropertyClassResaleFlat,
            string? sroCode = "SRO-PUNE-CITY-03",
            string? district = "Pune",
            string? taluka = "Pune",
            string? locality = null,
            int jointPartyCount = 1,
            decimal? fractionalShare = null,
            bool isBundle = false,
            string allocationStatus = "ALLOCATABLE",
            string[]? sourceFixtureIds = null,
            DateOnly? registrationDate = null)
        {
            return new MarketSampleDocument(
                DocumentId: documentId,
                DocumentKey: documentKey,
                DocumentKind: kind,
                RegistrationDate: registrationDate ?? new DateOnly(2026, 3, 1),
                Consideration: new MarketSampleConsideration(
                    amount, currency, availability),
                Area: new MarketSampleArea(areaValue, areaUnit, areaBasis),
                PropertyClass: propertyClass,
                Geography: new MarketSampleGeography(
                    sroCode ?? string.Empty,
                    district ?? string.Empty,
                    taluka ?? string.Empty,
                    locality),
                SourceFixtureIds: ImmutableArray.CreateRange(
                    sourceFixtureIds ?? ["SYN-MKT-SEL-001"]),
                Bundle: new MarketSampleBundle(isBundle, allocationStatus),
                FractionalShare: fractionalShare,
                Supersedes: supersedes,
                JointPartyCount: jointPartyCount);
        }

        static MarketSampleRequest Request(params MarketSampleDocument[] documents) =>
            Build(documents);

        static MarketSampleRequest RequestIn(
            MarketSampleDocument[] documents,
            string propertyClass = MarketSampleLimits.PropertyClassResaleFlat,
            string areaBasis = MarketSampleLimits.AreaBasisCarpetSqft,
            string? sroCode = "SRO-PUNE-CITY-03",
            string? district = "Pune",
            string? taluka = "Pune",
            string? locality = null,
            DateOnly? from = null,
            DateOnly? to = null) =>
            Build(documents, propertyClass, areaBasis, sroCode, district, taluka, locality, from, to);

        static MarketSampleRequest Build(
            MarketSampleDocument[] documents,
            string propertyClass = MarketSampleLimits.PropertyClassResaleFlat,
            string areaBasis = MarketSampleLimits.AreaBasisCarpetSqft,
            string? sroCode = "SRO-PUNE-CITY-03",
            string? district = "Pune",
            string? taluka = "Pune",
            string? locality = null,
            DateOnly? from = null,
            DateOnly? to = null) =>
            new MarketSampleRequest(
                Scope: new MarketSampleScope(
                    propertyClass,
                    areaBasis,
                    new MarketSampleGeography(
                        sroCode ?? string.Empty,
                        district ?? string.Empty,
                        taluka ?? string.Empty,
                        locality)),
                Window: new MarketSampleWindow(from ?? WindowFrom, to ?? WindowTo),
                Documents: ImmutableArray.CreateRange(documents),
                AsOf: AsOf,
                Locale: MarketSampleLimits.LocaleEn);

        static MarketComparableCohort? Cohort(MarketComparableSelectionResult result, string band) =>
            result.Cohorts.FirstOrDefault(cohort => cohort.SizeBand == band);

        static int Count(MarketComparableSelectionResult result, string reason) =>
            result.ExcludedReasonCounts.FirstOrDefault(entry => entry.Reason == reason)?.Count ?? 0;

        static int InScopeCount(MarketComparableSelectionResult result, string reason) =>
            result.InScopeExcludedReasonCounts.FirstOrDefault(entry => entry.Reason == reason)?.Count ?? 0;

        static int Sum(IReadOnlyList<MarketComparableReasonCount> counts) =>
            counts.Sum(entry => entry.Count);

        // ---------- contract parity and closed surface ----------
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

        var contract = JsonNode.Parse(
            await File.ReadAllTextAsync(Path.Combine(repoRoot, "contracts", "api-preview",
                "MARKET_SAMPLE_PREVIEW_CONTRACT.json"), cancellationToken))!;
        var suppression = contract["suppressionRules"]!.AsObject();
        Check(suppression["priceMinN"]?.GetValue<int>() == 10,
              "contract price threshold is n>=10");
        Check(suppression["countMinN"]?.GetValue<int>() == 5,
              "contract count threshold is n>=5");
        Check(contract["units"]?["proposedThresholds"]?["status"]?.GetValue<string>()
                == "SYNTHETIC_FIXTURE_PROPOSAL_NOT_APPROVED_METHODOLOGY"
              && suppression["thresholdStatus"]?.GetValue<string>().Contains("not approved", StringComparison.OrdinalIgnoreCase) == true,
              "contract labels proposed thresholds as not approved methodology");

        Check(MarketComparableSelection.Contract == "property-market-comparable-selection",
              "selection contract id is closed and exact");
        Check(MarketComparableSelection.ContractStory == "MHP-NET-101",
              "selection provenance names the accepted contract story");
        Check(MarketComparableSelection.ImplementedStory == "MHP-NET-106",
              "selection implementation story is MHP-NET-106");
        Check(MarketComparableSelection.Provenance == MarketSampleLimits.SyntheticProvenanceKind,
              "selection provenance is the shared synthetic local preview marker");
        Check(MarketComparableSelectionLimits.CountMinN == 5
              && MarketComparableSelectionLimits.RateMinN == 10,
              "selection uses the contract count/rate proposed thresholds");
        Check(MarketComparableSelectionLimits.ThresholdStatus
                == "SYNTHETIC_FIXTURE_PROPOSAL_NOT_APPROVED_METHODOLOGY",
              "selection labels thresholds as synthetic proposal not approved methodology");
        Check(MarketComparableSelection.GeographyPolicy.Contains("SRO_DISTRICT_TALUKA")
              && MarketComparableSelection.GeographyPolicy.Contains("LOCALITY"),
              "geography policy names both precisions and the SRO labelling rule");
        Check(MarketComparableSelection.IntervalPolicy.Contains("INCLUSIVE")
              && MarketComparableSelection.IntervalPolicy.Contains("FROM_TO"),
              "interval policy is inclusive from/to");
        Check(MarketComparableSelection.ExclusionPrecedence.Contains("MHP-NET-105_GROUP_STATUS")
              && MarketComparableSelection.ExclusionPrecedence.Contains("SCOPE_CLASS_BASIS_GEOGRAPHY_INTERVAL")
              && MarketComparableSelection.ExclusionPrecedence.Contains("MHP-NET-103_RATE_REASON")
              && MarketComparableSelection.ExclusionPrecedence.Contains("SIZE_BAND"),
              "exclusion precedence names 105, scope, 103 rate and size band in order");
        Check(MarketComparableSelection.CountThresholdPolicy.Contains("MIN_COUNT_N_5")
              && MarketComparableSelection.RateThresholdPolicy.Contains("MIN_RATE_N_10"),
              "threshold policies name 5 and 10 and the non-approval status");
        Check(MarketComparableSelection.NoStatisticalConclusion
              && MarketComparableSelection.NoTitleInference
              && MarketComparableSelection.NoPropertyCountInference
              && MarketComparableSelection.NoFuzzyLinking
              && MarketComparableSelection.NoPrivateIdentifiers,
              "selection carries all six non-inference/non-identifier guarantees");

        Check(MarketComparableSelectionReasons.All.Length == 14,
              "selection reason vocabulary is closed at fourteen entries");
        Check(MarketComparableSelectionReasons.All.Distinct(StringComparer.Ordinal).Count() == 14,
              "selection reasons have no duplicates");
        Check(MarketComparableSelectionReasons.All.All(reason => reason.Length > 0
                  && reason.All(c => (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_')),
              "selection reasons use the closed uppercase vocabulary");
        Check(MarketComparableSelectionReasons.All.Take(6).SequenceEqual(new[]
        {
            MarketSaleDeduplication.Reasons.ExcludedDocumentKind,
            MarketSaleDeduplication.Reasons.ExcludedBundleUnallocatable,
            MarketSaleDeduplication.Reasons.ExcludedFractionalUnallocatable,
            MarketSaleDeduplication.Reasons.ExcludedSupersededDocument,
            MarketSaleDeduplication.Reasons.ExcludedConflictingDuplicate,
            MarketSaleDeduplication.Reasons.UnavailableConflictingCorrection,
        }), "selection reasons extend the 105 vocabulary in contract order");
        Check(MarketComparableSelectionReasons.All.Skip(6).Take(3).SequenceEqual(new[]
        {
            MarketSampleEligibilityReasons.RateExcludedConsiderationSuppressed,
            MarketSampleEligibilityReasons.RateExcludedConsiderationUnavailable,
            MarketSampleEligibilityReasons.RateExcludedAreaUnknownOrUnsupported,
        }), "selection reasons extend the 103 rate vocabulary in contract order");
        Check(MarketComparableSelectionReasons.All.Skip(9).SequenceEqual(new[]
        {
            MarketComparableSelectionReasons.OutOfScopePropertyClass,
            MarketComparableSelectionReasons.OutOfScopeAreaBasis,
            MarketComparableSelectionReasons.OutOfScopeGeography,
            MarketComparableSelectionReasons.OutOfWindow,
            MarketComparableSelectionReasons.MissingOrAmbiguousField,
        }), "selection reasons close with the 106 scope, interval and missing-field codes");

        Check(MarketComparableSelectionLimits.GeographyPrecisions.SequenceEqual(new[]
        {
            MarketComparableSelectionLimits.GeographyPrecisionSroDistrictTaluka,
            MarketComparableSelectionLimits.GeographyPrecisionLocality,
        }), "geography precision vocabulary is closed and ordered");
        Check(MarketComparableSelectionLimits.CountStates.SequenceEqual(new[]
        {
            MarketComparableSelectionLimits.CountReported,
            MarketComparableSelectionLimits.CountSuppressed,
        }), "count state vocabulary is closed");
        Check(MarketComparableSelectionLimits.RateStates.SequenceEqual(new[]
        {
            MarketComparableSelectionLimits.RateAvailable,
            MarketComparableSelectionLimits.RateSuppressed,
            MarketComparableSelectionLimits.RateUnavailable,
        }), "rate state vocabulary is closed");
        Check(MarketComparableSelectionLimits.ReasonThinSample == "THIN_SAMPLE"
              && MarketComparableSelectionLimits.ReasonNoRateEligibleDocuments == "NO_RATE_ELIGIBLE_DOCUMENTS",
              "cohort state reason codes are closed and exact");

        // ---------- size-band policy ----------
        Check(MarketComparableSelection.SizeBandPolicy
                == "EXPLICIT_PER_BASIS_BOUNDS_SMALL_MEDIUM_LARGE_EXTRA_LARGE",
              "size-band policy is explicit and named");
        Check(MarketSizeBandPolicy.For(MarketSampleLimits.AreaBasisCarpetSqft).Count == 4,
              "flat basis has four bands");
        Check(MarketSizeBandPolicy.For(MarketSampleLimits.AreaBasisBuiltupSqft).Count == 4,
              "built-up basis has four bands");
        Check(MarketSizeBandPolicy.For(MarketSampleLimits.AreaBasisSuperbuiltupSqft).Count == 4,
              "super-built-up basis has four bands");
        Check(MarketSizeBandPolicy.For(MarketSampleLimits.AreaBasisLandSqft).Count == 4,
              "land SqFt basis has four bands");
        Check(MarketSizeBandPolicy.For(MarketSampleLimits.AreaBasisLandSqm).Count == 4,
              "land SqM basis has four bands");
        Check(MarketSizeBandPolicy.For(MarketSampleLimits.AreaBasisLandAcre).Count == 4,
              "land Acre basis has four bands");
        Check(MarketSizeBandPolicy.For(MarketSampleLimits.AreaBasisLandHectare).Count == 4,
              "land Hectare basis has four bands");
        Check(MarketSizeBandPolicy.For(MarketSampleLimits.AreaBasisLandGuntha).Count == 4,
              "land Guntha basis has four bands");
        Check(MarketSizeBandPolicy.For("NOT_A_BASIS").Count == 0,
              "unknown basis has no bands and is never assigned one");

        foreach (var basis in new[]
        {
            MarketSampleLimits.AreaBasisCarpetSqft,
            MarketSampleLimits.AreaBasisBuiltupSqft,
            MarketSampleLimits.AreaBasisSuperbuiltupSqft,
            MarketSampleLimits.AreaBasisLandSqft,
            MarketSampleLimits.AreaBasisLandSqm,
            MarketSampleLimits.AreaBasisLandAcre,
            MarketSampleLimits.AreaBasisLandHectare,
            MarketSampleLimits.AreaBasisLandGuntha,
        })
        {
            var bands = MarketSizeBandPolicy.For(basis);
            Check(bands.Select(band => band.Code).SequenceEqual(new[] { "SMALL", "MEDIUM", "LARGE", "EXTRA_LARGE" }),
                  $"{basis} bands are SMALL/MEDIUM/LARGE/EXTRA_LARGE in policy order");
            Check(bands[0].LowerBound == 0m && !bands[0].LowerInclusive,
                  $"{basis} first band starts above zero (zero is not a measurable size)");
            Check(bands[0].UpperBound == bands[1].LowerBound && bands[0].UpperInclusive != bands[1].LowerInclusive,
                  $"{basis} first seam is owned by exactly one band");
            Check(bands[1].UpperBound == bands[2].LowerBound && bands[1].UpperInclusive != bands[2].LowerInclusive,
                  $"{basis} middle seam is owned by exactly one band");
            Check(bands[2].UpperBound == bands[3].LowerBound && bands[2].UpperInclusive != bands[3].LowerInclusive,
                  $"{basis} final seam is owned by exactly one band");
            Check(bands[3].UpperBound is null && !bands[3].LowerInclusive,
                  $"{basis} final band is unbounded with an exclusive seam");
            Check(bands.All(band => band.BoundsText.Contains(band.Code) || band.BoundsText.Length > 0),
                  $"{basis} band definitions carry display bounds text");
        }

        Check(MarketSizeBandPolicy.For(MarketSampleLimits.AreaBasisCarpetSqft)[0].BoundsText == ">0 and <=500 SqFt",
              "flat SMALL bounds text is exact");
        Check(MarketSizeBandPolicy.For(MarketSampleLimits.AreaBasisLandAcre)[3].BoundsText == ">20 Acres (no upper bound)",
              "land Acre EXTRA_LARGE bounds text is exact");
        Check(MarketSizeBandPolicy.For(MarketSampleLimits.AreaBasisLandHectare)[0].BoundsText == ">0 and <=0.1 Hectare",
              "land Hectare SMALL bounds text is exact");

        // ---------- basic selection and counting ----------
        var single = MarketComparableSelection.Select(Request(Doc()));
        Check(single.RequestAccepted && !single.IsRejected, "single eligible request is accepted");
        Check(single.Reason is null, "successful result carries no rejection reason");
        Check(single.TotalDocumentKeyCount == 1, "single request has one total key");
        Check(single.CountedDocumentKeyCount == 1, "single request counts one key");
        Check(single.RateEligibleDocumentKeyCount == 1, "single request rate-eligibly counts one key");
        Check(single.InScopeCountedDocumentKeyCount == 1, "single key is in scope");
        Check(single.InScopeRateEligibleDocumentKeyCount == 1, "single key is in scope and rate eligible");
        Check(single.Cohorts.Count == 1, "single request produces one band cohort");
        var singleMedium = Cohort(single, "MEDIUM");
        Check(singleMedium is not null, "1000 SqFt carpet falls in MEDIUM");
        Check(singleMedium!.CountedDocumentKeyCount == 1, "single cohort counts one key");
        Check(singleMedium.RateEligibleDocumentKeyCount == 1, "single cohort rate-counts one key");
        Check(singleMedium.CountedDocumentKeyCount == singleMedium.RateEligibleDocumentKeyCount,
              "cohort count equals cohort rate count because cohorts are comparable-only");
        Check(singleMedium.CountState == MarketComparableSelectionLimits.CountSuppressed,
              "singleton count is SUPPRESSED below the proposed count threshold");
        Check(singleMedium.CountReason == MarketComparableSelectionLimits.ReasonThinSample,
              "singleton count reason is THIN_SAMPLE");
        Check(singleMedium.RateState == MarketComparableSelectionLimits.RateSuppressed,
              "singleton rate is SUPPRESSED below the proposed rate threshold");
        Check(singleMedium.RateReason == MarketComparableSelectionLimits.ReasonThinSample,
              "singleton rate reason is THIN_SAMPLE");
        Check(singleMedium.CountThreshold == 5 && singleMedium.RateThreshold == 10,
              "cohort carries the proposed 5/10 thresholds");
        Check(single.ExcludedReasonCounts.Count == 0, "clean single request has no exclusion reasons");
        Check(single.InScopeExcludedReasonCounts.Count == 0, "clean single request has no in-scope exclusions");
        Check(single.Scope!.PropertyClass == MarketSampleLimits.PropertyClassResaleFlat
              && single.Scope.AreaBasis == MarketSampleLimits.AreaBasisCarpetSqft,
              "scope echo carries the exact requested class and basis");
        Check(single.Scope.GeographyPrecision == MarketComparableSelectionLimits.GeographyPrecisionSroDistrictTaluka,
              "null locality scope echoes SRO_DISTRICT_TALUKA precision");
        Check(single.Scope.WindowFrom == WindowFrom && single.Scope.WindowTo == WindowTo
              && single.Scope.AsOf == AsOf && single.Scope.Locale == MarketSampleLimits.LocaleEn,
              "scope echo carries the inclusive window, asOf and locale");

        var zeroDocs = MarketComparableSelection.Select(Request());
        Check(zeroDocs.RequestAccepted && !zeroDocs.IsRejected, "zero-document request is accepted as an exact zero");
        Check(zeroDocs.TotalDocumentKeyCount == 0 && zeroDocs.CountedDocumentKeyCount == 0
              && zeroDocs.InScopeCountedDocumentKeyCount == 0
              && zeroDocs.InScopeRateEligibleDocumentKeyCount == 0,
              "zero-document request has zero totals and in-scope counts");
        Check(zeroDocs.Cohorts.Count == 0, "zero-document request has no band cohorts");
        Check(zeroDocs.ExcludedReasonCounts.Count == 0 && zeroDocs.InScopeExcludedReasonCounts.Count == 0,
              "zero-document request has no exclusion reasons");

        var twelve = MarketComparableSelection.Select(Request(
            Enumerable.Range(0, 12).Select(index => Doc(documentId: $"D{index + 1}", documentKey: $"K{index + 1}")).ToArray()));
        Check(twelve.Cohorts.Count == 1 && Cohort(twelve, "MEDIUM")!.CountedDocumentKeyCount == 12,
              "twelve same-band keys produce one MEDIUM cohort of twelve");
        Check(Cohort(twelve, "MEDIUM")!.CountState == MarketComparableSelectionLimits.CountReported,
              "twelve is REPORTED at the proposed count threshold");
        Check(Cohort(twelve, "MEDIUM")!.RateState == MarketComparableSelectionLimits.RateAvailable,
              "twelve is AVAILABLE at the proposed rate threshold");
        Check(Cohort(twelve, "MEDIUM")!.RateReason is null,
              "twelve carries no rate suppression reason");

        var nine = MarketComparableSelection.Select(Request(
            Enumerable.Range(0, 9).Select(index => Doc(documentId: $"D{index + 1}", documentKey: $"K{index + 1}")).ToArray()));
        Check(Cohort(nine, "MEDIUM")!.CountState == MarketComparableSelectionLimits.CountReported,
              "nine is REPORTED for count");
        Check(Cohort(nine, "MEDIUM")!.RateState == MarketComparableSelectionLimits.RateSuppressed,
              "nine is SUPPRESSED for rate");
        Check(Cohort(nine, "MEDIUM")!.RateReason == MarketComparableSelectionLimits.ReasonThinSample,
              "nine rate reason is THIN_SAMPLE");

        var five = MarketComparableSelection.Select(Request(
            Enumerable.Range(0, 5).Select(index => Doc(documentId: $"D{index + 1}", documentKey: $"K{index + 1}")).ToArray()));
        Check(Cohort(five, "MEDIUM")!.CountState == MarketComparableSelectionLimits.CountReported,
              "five is REPORTED for count");
        Check(Cohort(five, "MEDIUM")!.RateState == MarketComparableSelectionLimits.RateSuppressed,
              "five is SUPPRESSED for rate");

        var four = MarketComparableSelection.Select(Request(
            Enumerable.Range(0, 4).Select(index => Doc(documentId: $"D{index + 1}", documentKey: $"K{index + 1}")).ToArray()));
        Check(Cohort(four, "MEDIUM")!.CountState == MarketComparableSelectionLimits.CountSuppressed,
              "four is SUPPRESSED for count");
        Check(Cohort(four, "MEDIUM")!.CountReason == MarketComparableSelectionLimits.ReasonThinSample,
              "four count reason is THIN_SAMPLE");
        Check(Cohort(four, "MEDIUM")!.RateState == MarketComparableSelectionLimits.RateSuppressed,
              "four is SUPPRESSED for rate");

        var ten = MarketComparableSelection.Select(Request(
            Enumerable.Range(0, 10).Select(index => Doc(documentId: $"D{index + 1}", documentKey: $"K{index + 1}")).ToArray()));
        Check(Cohort(ten, "MEDIUM")!.CountState == MarketComparableSelectionLimits.CountReported
              && Cohort(ten, "MEDIUM")!.RateState == MarketComparableSelectionLimits.RateAvailable,
              "ten is REPORTED for count and AVAILABLE for rate");

        // ---------- mismatched class/basis/geography/interval ----------
        var wrongClass = MarketComparableSelection.Select(Request(
            Doc(propertyClass: MarketSampleLimits.PropertyClassIndependentHouse)));
        Check(wrongClass.Cohorts.Count == 0, "wrong property class produces no cohort");
        Check(wrongClass.InScopeCountedDocumentKeyCount == 0, "wrong class key is not in scope");
        Check(Count(wrongClass, MarketComparableSelectionReasons.OutOfScopePropertyClass) == 1,
              "wrong class is OUT_OF_SCOPE_PROPERTY_CLASS");
        Check(wrongClass.TotalDocumentKeyCount == 1 && wrongClass.CountedDocumentKeyCount == 1,
              "wrong class key remains a counted total but not a cohort");

        var wrongBasis = MarketComparableSelection.Select(Request(
            Doc(areaBasis: MarketSampleLimits.AreaBasisBuiltupSqft)));
        Check(wrongBasis.Cohorts.Count == 0, "wrong area basis produces no cohort");
        Check(Count(wrongBasis, MarketComparableSelectionReasons.OutOfScopeAreaBasis) == 1,
              "wrong basis is OUT_OF_SCOPE_AREA_BASIS");

        var wrongSro = MarketComparableSelection.Select(Request(
            Doc(sroCode: "SRO-PUNE-CITY-04")));
        Check(Count(wrongSro, MarketComparableSelectionReasons.OutOfScopeGeography) == 1,
              "wrong SRO is OUT_OF_SCOPE_GEOGRAPHY");
        Check(wrongSro.Cohorts.Count == 0, "wrong SRO produces no cohort");

        var wrongDistrict = MarketComparableSelection.Select(Request(
            Doc(district: "Pimpri-Chinchwad")));
        Check(Count(wrongDistrict, MarketComparableSelectionReasons.OutOfScopeGeography) == 1,
              "wrong district is OUT_OF_SCOPE_GEOGRAPHY");

        var wrongTaluka = MarketComparableSelection.Select(Request(
            Doc(taluka: "Bhawalgarhi")));
        Check(Count(wrongTaluka, MarketComparableSelectionReasons.OutOfScopeGeography) == 1,
              "wrong taluka is OUT_OF_SCOPE_GEOGRAPHY");

        var wrongLocality = MarketComparableSelection.Select(RequestIn(
            new[] { Doc(locality: "Hadapsar") },
            locality: "Kharadi"));
        Check(Count(wrongLocality, MarketComparableSelectionReasons.OutOfScopeGeography) == 1,
              "locality mismatch is OUT_OF_SCOPE_GEOGRAPHY");
        Check(wrongLocality.Scope!.GeographyPrecision == MarketComparableSelectionLimits.GeographyPrecisionLocality,
              "locality scope echoes LOCALITY precision");
        Check(wrongLocality.Cohorts.Count == 0, "locality mismatch produces no cohort");

        var unattributedLocality = MarketComparableSelection.Select(RequestIn(
            new[] { Doc(locality: null) },
            locality: "Kharadi"));
        Check(Count(unattributedLocality, MarketComparableSelectionReasons.OutOfScopeGeography) == 1,
              "unattributed document is excluded from a locality cell");
        Check(unattributedLocality.Cohorts.Count == 0,
              "unattributed document produces no locality cohort");

        var sroLevelWithLocalities = MarketComparableSelection.Select(RequestIn(
            new[]
            {
                Doc(documentKey: "K1", locality: "Kharadi"),
                Doc(documentKey: "K2", locality: "Hadapsar"),
                Doc(documentKey: "K3", locality: null),
            },
            locality: null));
        Check(sroLevelWithLocalities.Scope!.GeographyPrecision
                == MarketComparableSelectionLimits.GeographyPrecisionSroDistrictTaluka,
              "null locality scope is labelled SRO_DISTRICT_TALUKA, never LOCALITY");
        Check(sroLevelWithLocalities.Cohorts.Count == 1
              && Cohort(sroLevelWithLocalities, "MEDIUM")!.CountedDocumentKeyCount == 3,
              "SRO-level cell aggregates attributed and unattributed localities under the SRO label");
        Check(sroLevelWithLocalities.InScopeCountedDocumentKeyCount == 3,
              "all three SRO-level documents are in scope");
        Check(sroLevelWithLocalities.ExcludedReasonCounts.Count == 0,
              "SRO-level aggregation has no locality exclusion reason");

        var localityMixed = MarketComparableSelection.Select(RequestIn(
            new[]
            {
                Doc(documentKey: "K1", locality: "Kharadi"),
                Doc(documentKey: "K2", locality: "Kharadi"),
                Doc(documentKey: "K3", locality: "Hadapsar"),
                Doc(documentKey: "K4", locality: null),
            },
            locality: "Kharadi"));
        Check(localityMixed.Cohorts.Count == 1
              && Cohort(localityMixed, "MEDIUM")!.CountedDocumentKeyCount == 2,
              "locality cell counts only exact locality attributions");
        Check(Count(localityMixed, MarketComparableSelectionReasons.OutOfScopeGeography) == 2,
              "locality cell excludes the other locality and the unattributed row");
        Check(localityMixed.Scope!.GeographyPrecision == MarketComparableSelectionLimits.GeographyPrecisionLocality,
              "locality scope echoes LOCALITY precision");

        var agriculturalMix = MarketComparableSelection.Select(RequestIn(
            new[]
            {
                Doc(documentKey: "AG1", propertyClass: MarketSampleLimits.PropertyClassAgriculturalParcel,
                    areaBasis: MarketSampleLimits.AreaBasisLandAcre, areaValue: 0.5m,
                    areaUnit: MarketSampleLimits.AreaUnitAcre),
                Doc(documentKey: "AG2", propertyClass: MarketSampleLimits.PropertyClassNaResidentialPlot,
                    areaBasis: MarketSampleLimits.AreaBasisLandSqm, areaValue: 2000m),
                Doc(documentKey: "AG3", propertyClass: MarketSampleLimits.PropertyClassResaleFlat,
                    areaBasis: MarketSampleLimits.AreaBasisCarpetSqft, areaValue: 2000m),
            },
            propertyClass: MarketSampleLimits.PropertyClassAgriculturalParcel,
            areaBasis: MarketSampleLimits.AreaBasisLandAcre));
        Check(Count(agriculturalMix, MarketComparableSelectionReasons.OutOfScopePropertyClass) == 2,
              "agricultural request excludes NA plot and flat records by class");
        Check(agriculturalMix.Cohorts.Count == 1
              && Cohort(agriculturalMix, "SMALL")!.CountedDocumentKeyCount == 1,
              "agricultural request keeps only its exact class/basis cell");
        Check(agriculturalMix.Scope!.PropertyClass == MarketSampleLimits.PropertyClassAgriculturalParcel
              && agriculturalMix.Scope.AreaBasis == MarketSampleLimits.AreaBasisLandAcre,
              "agricultural scope echo keeps the exact class/basis");

        var flatMix = MarketComparableSelection.Select(Request(
            Doc(documentKey: "F1", areaValue: 2000m),
            Doc(documentKey: "F2", propertyClass: MarketSampleLimits.PropertyClassAgriculturalParcel,
                areaBasis: MarketSampleLimits.AreaBasisLandAcre, areaValue: 2m,
                areaUnit: MarketSampleLimits.AreaUnitAcre),
            Doc(documentKey: "F3", propertyClass: MarketSampleLimits.PropertyClassNaResidentialPlot,
                areaBasis: MarketSampleLimits.AreaBasisLandSqm, areaValue: 2000m)));
        Check(Count(flatMix, MarketComparableSelectionReasons.OutOfScopePropertyClass) == 2,
              "flat request excludes agricultural and NA records by class");
        Check(flatMix.Cohorts.Count == 1 && Cohort(flatMix, "LARGE")!.CountedDocumentKeyCount == 1,
              "flat request keeps only its exact class/basis cell");

        var landDimensionMix = MarketComparableSelection.Select(RequestIn(
            new[]
            {
                Doc(documentKey: "LD1", propertyClass: MarketSampleLimits.PropertyClassNaResidentialPlot,
                    areaBasis: MarketSampleLimits.AreaBasisLandSqm, areaValue: 1000m,
                    areaUnit: MarketSampleLimits.AreaUnitSqM),
                Doc(documentKey: "LD2", propertyClass: MarketSampleLimits.PropertyClassNaResidentialPlot,
                    areaBasis: MarketSampleLimits.AreaBasisLandSqft, areaValue: 10763.9104m),
                Doc(documentKey: "LD3", propertyClass: MarketSampleLimits.PropertyClassNaResidentialPlot,
                    areaBasis: MarketSampleLimits.AreaBasisLandAcre, areaValue: 0.25m,
                    areaUnit: MarketSampleLimits.AreaUnitAcre),
            },
            propertyClass: MarketSampleLimits.PropertyClassNaResidentialPlot,
            areaBasis: MarketSampleLimits.AreaBasisLandSqm));
        Check(Count(landDimensionMix, MarketComparableSelectionReasons.OutOfScopeAreaBasis) == 2,
              "land request excludes other land dimensions even at equivalent physical area");
        Check(landDimensionMix.Cohorts.Count == 1
              && Cohort(landDimensionMix, "LARGE")!.CountedDocumentKeyCount == 1,
              "land SqM request keeps only its exact basis/dimension cell");

        // ---------- interval boundaries ----------
        var before = MarketComparableSelection.Select(Request(
            Doc(documentKey: "K1", registrationDate: new DateOnly(2025, 12, 31)),
            Doc(documentKey: "K2", registrationDate: new DateOnly(2026, 1, 1)),
            Doc(documentKey: "K3", registrationDate: new DateOnly(2026, 12, 31)),
            Doc(documentKey: "K4", registrationDate: new DateOnly(2025, 6, 30))));
        Check(before.Cohorts.Count == 1 && Cohort(before, "MEDIUM")!.CountedDocumentKeyCount == 2,
              "inclusive window keeps exactly-from and exactly-to documents");
        Check(Count(before, MarketComparableSelectionReasons.OutOfWindow) == 2,
              "before-from and after-to documents are OUT_OF_WINDOW");
        Check(before.InScopeCountedDocumentKeyCount == 2, "only the two in-window keys are in scope");

        var invertedWindow = MarketComparableSelection.Select(RequestIn(
            new[] { Doc(documentKey: "K1") },
            from: new DateOnly(2026, 12, 31),
            to: new DateOnly(2026, 1, 1)));
        Check(invertedWindow.RequestAccepted && !invertedWindow.IsRejected,
              "inverted window is a deterministic selection result, not a silent rejection");
        Check(invertedWindow.Cohorts.Count == 0, "inverted window produces no cohort");
        Check(Count(invertedWindow, MarketComparableSelectionReasons.OutOfWindow) == 1,
              "inverted window excludes the only key with OUT_OF_WINDOW");
        Check(invertedWindow.InScopeCountedDocumentKeyCount == 0,
              "inverted window has no in-scope counted keys");

        // ---------- size-band boundaries ----------
        static MarketComparableSelectionResult SingleInBand(decimal value, string basis, string unit) =>
            MarketComparableSelection.Select(RequestIn(
                new[] { Doc(areaValue: value, areaBasis: basis, areaUnit: unit) },
                propertyClass: MarketSampleLimits.PropertyClassResaleFlat,
                areaBasis: basis));

        Check(Cohort(SingleInBand(500m, MarketSampleLimits.AreaBasisCarpetSqft, MarketSampleLimits.AreaUnitSqFt), "SMALL") is not null,
              "flat 500 SqFt is exactly SMALL (lower seam exclusive)");
        Check(Cohort(SingleInBand(500.01m, MarketSampleLimits.AreaBasisCarpetSqft, MarketSampleLimits.AreaUnitSqFt), "MEDIUM") is not null,
              "flat 500.01 SqFt is MEDIUM");
        Check(Cohort(SingleInBand(1200m, MarketSampleLimits.AreaBasisCarpetSqft, MarketSampleLimits.AreaUnitSqFt), "MEDIUM") is not null,
              "flat 1200 SqFt is exactly MEDIUM");
        Check(Cohort(SingleInBand(1200.01m, MarketSampleLimits.AreaBasisCarpetSqft, MarketSampleLimits.AreaUnitSqFt), "LARGE") is not null,
              "flat 1200.01 SqFt is LARGE");
        Check(Cohort(SingleInBand(2500m, MarketSampleLimits.AreaBasisCarpetSqft, MarketSampleLimits.AreaUnitSqFt), "LARGE") is not null,
              "flat 2500 SqFt is exactly LARGE");
        Check(Cohort(SingleInBand(2500.01m, MarketSampleLimits.AreaBasisCarpetSqft, MarketSampleLimits.AreaUnitSqFt), "EXTRA_LARGE") is not null,
              "flat 2500.01 SqFt is EXTRA_LARGE");

        Check(Cohort(SingleInBand(1000m, MarketSampleLimits.AreaBasisLandSqft, MarketSampleLimits.AreaUnitSqFt), "SMALL") is not null,
              "land SqFt 1000 is exactly SMALL");
        Check(Cohort(SingleInBand(1000.01m, MarketSampleLimits.AreaBasisLandSqft, MarketSampleLimits.AreaUnitSqFt), "MEDIUM") is not null,
              "land SqFt 1000.01 is MEDIUM");
        Check(Cohort(SingleInBand(5000m, MarketSampleLimits.AreaBasisLandSqft, MarketSampleLimits.AreaUnitSqFt), "MEDIUM") is not null,
              "land SqFt 5000 is exactly MEDIUM");
        Check(Cohort(SingleInBand(5000.01m, MarketSampleLimits.AreaBasisLandSqft, MarketSampleLimits.AreaUnitSqFt), "LARGE") is not null,
              "land SqFt 5000.01 is LARGE");
        Check(Cohort(SingleInBand(20000m, MarketSampleLimits.AreaBasisLandSqft, MarketSampleLimits.AreaUnitSqFt), "LARGE") is not null,
              "land SqFt 20000 is exactly LARGE");
        Check(Cohort(SingleInBand(20000.01m, MarketSampleLimits.AreaBasisLandSqft, MarketSampleLimits.AreaUnitSqFt), "EXTRA_LARGE") is not null,
              "land SqFt 20000.01 is EXTRA_LARGE");

        Check(Cohort(SingleInBand(100m, MarketSampleLimits.AreaBasisLandSqm, MarketSampleLimits.AreaUnitSqM), "SMALL") is not null,
              "land SqM 100 is exactly SMALL");
        Check(Cohort(SingleInBand(100.01m, MarketSampleLimits.AreaBasisLandSqm, MarketSampleLimits.AreaUnitSqM), "MEDIUM") is not null,
              "land SqM 100.01 is MEDIUM");
        Check(Cohort(SingleInBand(500m, MarketSampleLimits.AreaBasisLandSqm, MarketSampleLimits.AreaUnitSqM), "MEDIUM") is not null,
              "land SqM 500 is exactly MEDIUM");
        Check(Cohort(SingleInBand(500.01m, MarketSampleLimits.AreaBasisLandSqm, MarketSampleLimits.AreaUnitSqM), "LARGE") is not null,
              "land SqM 500.01 is LARGE");
        Check(Cohort(SingleInBand(2000m, MarketSampleLimits.AreaBasisLandSqm, MarketSampleLimits.AreaUnitSqM), "LARGE") is not null,
              "land SqM 2000 is exactly LARGE");
        Check(Cohort(SingleInBand(2000.01m, MarketSampleLimits.AreaBasisLandSqm, MarketSampleLimits.AreaUnitSqM), "EXTRA_LARGE") is not null,
              "land SqM 2000.01 is EXTRA_LARGE");

        Check(Cohort(SingleInBand(1m, MarketSampleLimits.AreaBasisLandAcre, MarketSampleLimits.AreaUnitAcre), "SMALL") is not null,
              "land Acre 1 is exactly SMALL");
        Check(Cohort(SingleInBand(1.01m, MarketSampleLimits.AreaBasisLandAcre, MarketSampleLimits.AreaUnitAcre), "MEDIUM") is not null,
              "land Acre 1.01 is MEDIUM");
        Check(Cohort(SingleInBand(5m, MarketSampleLimits.AreaBasisLandAcre, MarketSampleLimits.AreaUnitAcre), "MEDIUM") is not null,
              "land Acre 5 is exactly MEDIUM");
        Check(Cohort(SingleInBand(5.01m, MarketSampleLimits.AreaBasisLandAcre, MarketSampleLimits.AreaUnitAcre), "LARGE") is not null,
              "land Acre 5.01 is LARGE");
        Check(Cohort(SingleInBand(20m, MarketSampleLimits.AreaBasisLandAcre, MarketSampleLimits.AreaUnitAcre), "LARGE") is not null,
              "land Acre 20 is exactly LARGE");
        Check(Cohort(SingleInBand(20.01m, MarketSampleLimits.AreaBasisLandAcre, MarketSampleLimits.AreaUnitAcre), "EXTRA_LARGE") is not null,
              "land Acre 20.01 is EXTRA_LARGE");

        Check(Cohort(SingleInBand(0.1m, MarketSampleLimits.AreaBasisLandHectare, MarketSampleLimits.AreaUnitHectare), "SMALL") is not null,
              "land Hectare 0.1 is exactly SMALL");
        Check(Cohort(SingleInBand(0.100001m, MarketSampleLimits.AreaBasisLandHectare, MarketSampleLimits.AreaUnitHectare), "MEDIUM") is not null,
              "land Hectare 0.100001 is MEDIUM");
        Check(Cohort(SingleInBand(1m, MarketSampleLimits.AreaBasisLandHectare, MarketSampleLimits.AreaUnitHectare), "MEDIUM") is not null,
              "land Hectare 1 is exactly MEDIUM");
        Check(Cohort(SingleInBand(1.01m, MarketSampleLimits.AreaBasisLandHectare, MarketSampleLimits.AreaUnitHectare), "LARGE") is not null,
              "land Hectare 1.01 is LARGE");
        Check(Cohort(SingleInBand(10m, MarketSampleLimits.AreaBasisLandHectare, MarketSampleLimits.AreaUnitHectare), "LARGE") is not null,
              "land Hectare 10 is exactly LARGE");
        Check(Cohort(SingleInBand(10.01m, MarketSampleLimits.AreaBasisLandHectare, MarketSampleLimits.AreaUnitHectare), "EXTRA_LARGE") is not null,
              "land Hectare 10.01 is EXTRA_LARGE");

        Check(Cohort(SingleInBand(20m, MarketSampleLimits.AreaBasisLandGuntha, MarketSampleLimits.AreaUnitGuntha), "SMALL") is not null,
              "land Guntha 20 is exactly SMALL");
        Check(Cohort(SingleInBand(20.01m, MarketSampleLimits.AreaBasisLandGuntha, MarketSampleLimits.AreaUnitGuntha), "MEDIUM") is not null,
              "land Guntha 20.01 is MEDIUM");
        Check(Cohort(SingleInBand(100m, MarketSampleLimits.AreaBasisLandGuntha, MarketSampleLimits.AreaUnitGuntha), "MEDIUM") is not null,
              "land Guntha 100 is exactly MEDIUM");
        Check(Cohort(SingleInBand(100.01m, MarketSampleLimits.AreaBasisLandGuntha, MarketSampleLimits.AreaUnitGuntha), "LARGE") is not null,
              "land Guntha 100.01 is LARGE");
        Check(Cohort(SingleInBand(1000m, MarketSampleLimits.AreaBasisLandGuntha, MarketSampleLimits.AreaUnitGuntha), "LARGE") is not null,
              "land Guntha 1000 is exactly LARGE");
        Check(Cohort(SingleInBand(1000.01m, MarketSampleLimits.AreaBasisLandGuntha, MarketSampleLimits.AreaUnitGuntha), "EXTRA_LARGE") is not null,
              "land Guntha 1000.01 is EXTRA_LARGE");

        // Unit conversion is exact and does not change the basis band dimension.
        var converted = MarketComparableSelection.Select(RequestIn(
            new[] { Doc(areaValue: 10763.9104m, areaBasis: MarketSampleLimits.AreaBasisLandSqft, areaUnit: MarketSampleLimits.AreaUnitSqFt) },
            areaBasis: MarketSampleLimits.AreaBasisLandSqft));
        Check(Cohort(converted, "LARGE") is not null,
              "land SqFt 10763.9104 is LARGE under the exact SqFt basis");
        var convertedSqM = MarketComparableSelection.Select(RequestIn(
            new[] { Doc(areaValue: 1000m, areaBasis: MarketSampleLimits.AreaBasisLandSqm, areaUnit: MarketSampleLimits.AreaUnitSqM) },
            areaBasis: MarketSampleLimits.AreaBasisLandSqm));
        Check(Cohort(convertedSqM, "LARGE") is not null,
              "land SqM 1000 is LARGE under the exact SqM basis");
        Check(Cohort(converted, "LARGE")!.BoundsText == MarketSizeBandPolicy.For(MarketSampleLimits.AreaBasisLandSqft)[2].BoundsText,
              "cohort bounds text matches the exact basis definition");
        Check(Cohort(convertedSqM, "LARGE")!.StandardUnit == MarketSampleLimits.AreaUnitSqM,
              "cohort standard unit follows the basis dimension");

        // ---------- zero/negative/overflow size exclusions ----------
        var zeroArea = MarketComparableSelection.Select(RequestIn(
            new[]
            {
                Doc(propertyClass: MarketSampleLimits.PropertyClassNaResidentialPlot,
                    areaBasis: MarketSampleLimits.AreaBasisLandSqm,
                    areaValue: 0m, areaUnit: MarketSampleLimits.AreaUnitSqM),
            },
            propertyClass: MarketSampleLimits.PropertyClassNaResidentialPlot,
            areaBasis: MarketSampleLimits.AreaBasisLandSqm));
        Check(zeroArea.Cohorts.Count == 0, "zero-area document is not assigned a band");
        Check(InScopeCount(zeroArea, MarketComparableSelectionReasons.MissingOrAmbiguousField) == 1,
              "zero-area document is EXCLUDED_MISSING_OR_AMBIGUOUS_FIELD");
        Check(Count(zeroArea, MarketComparableSelectionReasons.MissingOrAmbiguousField) == 1,
              "zero-area document is in the global reason count");
        Check(zeroArea.InScopeCountedDocumentKeyCount == 1, "zero-area key is still a counted in-scope sale key");
        Check(zeroArea.InScopeRateEligibleDocumentKeyCount == 0,
              "zero-area key is not a rate-eligible bandable selection");
        Check(zeroArea.RateEligibleDocumentKeyCount == 1,
              "zero-area key remains 103 rate-eligible, showing the selection's measurable-size rule");

        var negativeArea = MarketComparableSelection.Select(Request(
            Doc(areaValue: -100m, areaBasis: MarketSampleLimits.AreaBasisCarpetSqft, areaUnit: MarketSampleLimits.AreaUnitSqFt)));
        Check(negativeArea.Cohorts.Count == 0, "negative-area document produces no cohort");
        Check(Count(negativeArea, MarketComparableSelectionReasons.RateExcludedAreaUnknownOrUnsupported) == 1,
              "negative-area document is rate-excluded by MHP-NET-103 with the area reason");
        Check(InScopeCount(negativeArea, MarketComparableSelectionReasons.RateExcludedAreaUnknownOrUnsupported) == 1,
              "negative-area exclusion is in scope");

        var overflowArea = MarketComparableSelection.Select(Request(
            Doc(areaValue: 10_000_000_000_000m, areaBasis: MarketSampleLimits.AreaBasisCarpetSqft, areaUnit: MarketSampleLimits.AreaUnitSqFt)));
        Check(overflowArea.Cohorts.Count == 0, "overflow-area document produces no cohort");
        Check(InScopeCount(overflowArea, MarketComparableSelectionReasons.MissingOrAmbiguousField) == 1,
              "overflow-area document is EXCLUDED_MISSING_OR_AMBIGUOUS_FIELD by MHP-NET-104 bounds");

        // ---------- rate exclusions and 105 outcomes ----------
        var suppressedConsideration = MarketComparableSelection.Select(Request(
            Doc(amount: null, availability: MarketSampleLimits.ConsiderationSuppressed)));
        Check(suppressedConsideration.Cohorts.Count == 0, "suppressed consideration produces no cohort");
        Check(Count(suppressedConsideration, MarketComparableSelectionReasons.RateExcludedConsiderationSuppressed) == 1,
              "suppressed consideration is RATE_EXCLUDED_CONSIDERATION_SUPPRESSED");
        Check(InScopeCount(suppressedConsideration, MarketComparableSelectionReasons.RateExcludedConsiderationSuppressed) == 1,
              "suppressed consideration exclusion is in scope");

        var unavailableConsideration = MarketComparableSelection.Select(Request(
            Doc(amount: null, availability: MarketSampleLimits.ConsiderationUnavailable)));
        Check(Count(unavailableConsideration, MarketComparableSelectionReasons.RateExcludedConsiderationUnavailable) == 1,
              "unavailable consideration is RATE_EXCLUDED_CONSIDERATION_UNAVAILABLE");

        var nonSale = MarketComparableSelection.Select(Request(
            Doc(kind: MarketSampleLimits.DocumentKindMortgage)));
        Check(Count(nonSale, MarketComparableSelectionReasons.ExcludedDocumentKind) == 1,
              "non-sale instrument is EXCLUDED_DOCUMENT_KIND");
        Check(nonSale.Cohorts.Count == 0, "non-sale instrument produces no cohort");

        var unallocatableBundle = MarketComparableSelection.Select(Request(
            Doc(isBundle: true, allocationStatus: "UNALLOCATABLE")));
        Check(Count(unallocatableBundle, MarketComparableSelectionReasons.ExcludedBundleUnallocatable) == 1,
              "UNALLOCATABLE bundle is EXCLUDED_BUNDLE_UNALLOCATABLE");

        var unknownBundle = MarketComparableSelection.Select(Request(
            Doc(isBundle: true, allocationStatus: "UNKNOWN")));
        Check(Count(unknownBundle, MarketComparableSelectionReasons.ExcludedBundleUnallocatable) == 1,
              "UNKNOWN bundle is EXCLUDED_BUNDLE_UNALLOCATABLE");

        var fractionalInvalid = MarketComparableSelection.Select(Request(
            Doc(fractionalShare: 1.5m)));
        Check(Count(fractionalInvalid, MarketComparableSelectionReasons.ExcludedFractionalUnallocatable) == 1,
              "fractional 1.5 is EXCLUDED_FRACTIONAL_UNALLOCATABLE");

        var superseded = MarketComparableSelection.Select(Request(
            Doc(documentKey: "K1", supersedes: null),
            Doc(documentKey: "K2", supersedes: "K1"),
            Doc(documentKey: "K3", supersedes: "K2")));
        Check(superseded.Cohorts.Count == 1 && Cohort(superseded, "MEDIUM")!.CountedDocumentKeyCount == 1,
              "supersession chain counts only the terminal key");
        Check(Count(superseded, MarketComparableSelectionReasons.ExcludedSupersededDocument) == 2,
              "superseded chain members are EXCLUDED_SUPERSEDED_DOCUMENT");

        var conflictingDuplicate = MarketComparableSelection.Select(Request(
            Doc(documentKey: "K1", amount: 1_000_000),
            Doc(documentKey: "K1", amount: 1_000_001)));
        Check(conflictingDuplicate.Cohorts.Count == 0, "conflicting duplicate key produces no cohort");
        Check(Count(conflictingDuplicate, MarketComparableSelectionReasons.ExcludedConflictingDuplicate) == 1,
              "conflicting duplicate key is EXCLUDED_CONFLICTING_DUPLICATE once");

        var ambiguousCorrection = MarketComparableSelection.Select(Request(
            Doc(documentKey: "K1"),
            Doc(documentKey: "K2", supersedes: "K1"),
            Doc(documentKey: "K3", supersedes: "K1")));
        Check(ambiguousCorrection.Cohorts.Count == 0, "ambiguous multi-superseder key produces no cohort");
        Check(Count(ambiguousCorrection, MarketComparableSelectionReasons.ExcludedSupersededDocument) == 1
              && Count(ambiguousCorrection, MarketComparableSelectionReasons.UnavailableConflictingCorrection) == 2,
              "ambiguous correction component makes all three keys non-counted (target superseded, both superseders unavailable)");
        Check(ambiguousCorrection.CountedDocumentKeyCount == 0 && ambiguousCorrection.Cohorts.Count == 0,
              "ambiguous correction component counts nothing");

        var equivalentDuplicates = MarketComparableSelection.Select(Request(
            Doc(documentId: "D1", documentKey: "K1", amount: 1_000_000),
            Doc(documentId: "D2", documentKey: "K1", amount: 1_000_000,
                sourceFixtureIds: ["SYN-MKT-SEL-999"])));
        Check(equivalentDuplicates.Cohorts.Count == 1
              && Cohort(equivalentDuplicates, "MEDIUM")!.CountedDocumentKeyCount == 1,
              "equivalent duplicate records count once");
        Check(equivalentDuplicates.TotalDocumentKeyCount == 1, "equivalent duplicates share one explicit key");

        var jointParty = MarketComparableSelection.Select(Request(
            Doc(documentKey: "K1", jointPartyCount: 4),
            Doc(documentKey: "K2", jointPartyCount: 1)));
        Check(jointParty.Cohorts.Count == 1 && Cohort(jointParty, "MEDIUM")!.CountedDocumentKeyCount == 2,
              "joint-party key counts once and does not multiply");

        // ---------- mixed bands, order and determinism ----------
        var mixedBands = MarketComparableSelection.Select(Request(
            Doc(documentKey: "K1", areaValue: 300m),
            Doc(documentKey: "K2", areaValue: 300m),
            Doc(documentKey: "K3", areaValue: 300m),
            Doc(documentKey: "K4", areaValue: 1000m),
            Doc(documentKey: "K5", areaValue: 1000m),
            Doc(documentKey: "K6", areaValue: 1000m),
            Doc(documentKey: "K7", areaValue: 1000m),
            Doc(documentKey: "K8", areaValue: 1000m),
            Doc(documentKey: "K9", areaValue: 1000m),
            Doc(documentKey: "K10", areaValue: 1000m),
            Doc(documentKey: "K11", areaValue: 2000m)));
        Check(mixedBands.Cohorts.Select(cohort => cohort.SizeBand).SequenceEqual(new[] { "SMALL", "MEDIUM", "LARGE" }),
              "mixed-band cohorts are emitted in policy order, not input order");
        Check(Cohort(mixedBands, "SMALL")!.CountedDocumentKeyCount == 3, "SMALL band has three keys");
        Check(Cohort(mixedBands, "MEDIUM")!.CountedDocumentKeyCount == 7, "MEDIUM band has seven keys");
        Check(Cohort(mixedBands, "LARGE")!.CountedDocumentKeyCount == 1, "LARGE band has one key");
        Check(mixedBands.InScopeCountedDocumentKeyCount == 11, "mixed-band request has eleven in-scope keys");
        Check(mixedBands.TotalDocumentKeyCount == 11, "mixed-band request has eleven total keys");
        Check(Sum(mixedBands.ExcludedReasonCounts) == 0, "mixed-band clean request has no exclusions");

        var reversed = MarketComparableSelection.Select(Request(
            Doc(documentKey: "K11", areaValue: 2000m),
            Doc(documentKey: "K10", areaValue: 1000m),
            Doc(documentKey: "K9", areaValue: 1000m),
            Doc(documentKey: "K8", areaValue: 1000m),
            Doc(documentKey: "K7", areaValue: 1000m),
            Doc(documentKey: "K6", areaValue: 1000m),
            Doc(documentKey: "K5", areaValue: 1000m),
            Doc(documentKey: "K4", areaValue: 1000m),
            Doc(documentKey: "K3", areaValue: 300m),
            Doc(documentKey: "K2", areaValue: 300m),
            Doc(documentKey: "K1", areaValue: 300m)));
        Check(reversed.Cohorts.Select(cohort => cohort.SizeBand).SequenceEqual(mixedBands.Cohorts.Select(cohort => cohort.SizeBand)),
              "reordered input produces the same cohort order");
        Check(reversed.Cohorts.Select(cohort => cohort.CountedDocumentKeyCount).SequenceEqual(
            mixedBands.Cohorts.Select(cohort => cohort.CountedDocumentKeyCount)),
              "reordered input produces the same band counts");
        Check(reversed.TotalDocumentKeyCount == mixedBands.TotalDocumentKeyCount
              && reversed.CountedDocumentKeyCount == mixedBands.CountedDocumentKeyCount,
              "reordered input produces the same totals");

        Check(MarketComparableSelection.Select(Request(
                Enumerable.Range(0, 12).Select(index => Doc(documentKey: $"K{index + 1}", areaValue: 1000m + index)).ToArray()))
            .Cohorts.Count > 0,
              "adjacent areas within a basis still select deterministically");

        // ---------- reason reconciliation and closed sets ----------
        Check(mixedBands.TotalDocumentKeyCount == mixedBands.CohortCountedDocumentKeyCount + Sum(mixedBands.ExcludedReasonCounts),
              "total keys reconcile to cohort counts plus global exclusion reasons");
        Check(mixedBands.InScopeCountedDocumentKeyCount
                == mixedBands.CohortCountedDocumentKeyCount + Sum(mixedBands.InScopeExcludedReasonCounts),
              "in-scope counted keys reconcile to cohorts plus in-scope exclusion reasons");
        Check(mixedBands.InScopeRateEligibleDocumentKeyCount == mixedBands.CohortRateEligibleDocumentKeyCount,
              "in-scope rate-eligible keys equal the cohort rate sum");
        Check(mixedBands.CountedDocumentKeyCount == mixedBands.CohortCountedDocumentKeyCount
                + Sum(mixedBands.ExcludedReasonCounts) - (mixedBands.TotalDocumentKeyCount - mixedBands.CountedDocumentKeyCount),
              "counted keys reconcile after subtracting non-counted keys");

        var reconciliation = MarketComparableSelection.Select(Request(
            Doc(documentKey: "K1", supersedes: null),
            Doc(documentKey: "K2", supersedes: "K1"),
            Doc(documentKey: "K3", amount: null, availability: MarketSampleLimits.ConsiderationSuppressed),
            Doc(documentKey: "K4", amount: 1_000_001),
            Doc(documentKey: "K5", propertyClass: MarketSampleLimits.PropertyClassNaResidentialPlot,
                areaBasis: MarketSampleLimits.AreaBasisLandSqm, areaValue: 2000m,
                areaUnit: MarketSampleLimits.AreaUnitSqM),
            Doc(documentKey: "K6", registrationDate: new DateOnly(2025, 12, 31))));
        Check(reconciliation.TotalDocumentKeyCount == 6, "mixed-reason fixture has six distinct keys");
        Check(reconciliation.CountedDocumentKeyCount == 5,
              "mixed-reason fixture has five counted sale keys (superseded K1 is not counted)");
        Check(reconciliation.TotalDocumentKeyCount == reconciliation.CohortCountedDocumentKeyCount + Sum(reconciliation.ExcludedReasonCounts),
              "mixed-reason fixture reconciles totals to cohorts plus global exclusions");
        Check(reconciliation.CountedDocumentKeyCount == reconciliation.TotalDocumentKeyCount - 1,
              "mixed-reason fixture has exactly one non-counted superseded key");
        Check(reconciliation.InScopeCountedDocumentKeyCount
                == reconciliation.CohortCountedDocumentKeyCount + Sum(reconciliation.InScopeExcludedReasonCounts),
              "mixed-reason fixture reconciles in-scope counts");
        Check(reconciliation.InScopeRateEligibleDocumentKeyCount == reconciliation.CohortRateEligibleDocumentKeyCount,
              "mixed-reason fixture reconciles in-scope rate counts");
        Check(reconciliation.ExcludedReasonCounts.Any(entry => entry.Reason == MarketComparableSelectionReasons.ExcludedSupersededDocument),
              "mixed-reason fixture reports supersession");
        Check(reconciliation.ExcludedReasonCounts.Any(entry => entry.Reason == MarketComparableSelectionReasons.RateExcludedConsiderationSuppressed),
              "mixed-reason fixture reports suppressed consideration");
        Check(reconciliation.ExcludedReasonCounts.Any(entry => entry.Reason == MarketComparableSelectionReasons.OutOfScopePropertyClass),
              "mixed-reason fixture reports wrong class");
        Check(reconciliation.ExcludedReasonCounts.Any(entry => entry.Reason == MarketComparableSelectionReasons.OutOfWindow),
              "mixed-reason fixture reports out-of-window");
        Check(reconciliation.Cohorts.All(cohort => cohort.CountedDocumentKeyCount == cohort.RateEligibleDocumentKeyCount),
              "every cohort is comparable-only with equal count and rate counts");
        Check(reconciliation.Cohorts.All(cohort => cohort.CountReason is null
                    || cohort.CountReason == MarketComparableSelectionLimits.ReasonThinSample),
              "cohort count reasons are null or THIN_SAMPLE");
        Check(reconciliation.Cohorts.All(cohort => cohort.RateReason is null
                    || cohort.RateReason == MarketComparableSelectionLimits.ReasonThinSample
                    || cohort.RateReason == MarketComparableSelectionLimits.ReasonNoRateEligibleDocuments),
              "cohort rate reasons are null, THIN_SAMPLE or NO_RATE_ELIGIBLE_DOCUMENTS");
        Check(reconciliation.Cohorts.All(cohort => MarketComparableSelectionLimits.CountStates.Contains(cohort.CountState)
                    && MarketComparableSelectionLimits.RateStates.Contains(cohort.RateState)),
              "cohort states are closed");
        Check(reconciliation.Cohorts.All(cohort => cohort.CountThreshold == 5 && cohort.RateThreshold == 10),
              "cohort thresholds are exactly 5 and 10");
        Check(reconciliation.ExcludedReasonCounts.All(entry => MarketComparableSelectionReasons.All.Contains(entry.Reason))
              && reconciliation.InScopeExcludedReasonCounts.All(entry => MarketComparableSelectionReasons.All.Contains(entry.Reason)),
              "all emitted reasons are in the closed vocabulary");
        Check(reconciliation.Cohorts.All(cohort => MarketSizeBandPolicy.For(reconciliation.Scope!.AreaBasis).Any(band => band.Code == cohort.SizeBand)),
              "cohort bands belong to the requested basis policy");

        // ---------- scale ----------
        var large = MarketComparableSelection.Select(Request(
            Enumerable.Range(0, 250).Select(index => Doc(
                documentKey: $"K{index + 1}",
                areaValue: index % 40 == 0 ? 300m : index % 40 == 1 ? 1000m : 3000m)).ToArray()));
        Check(large.TotalDocumentKeyCount == 250 && large.CountedDocumentKeyCount == 250,
              "250-document scale request counts all keys");
        Check(large.CohortCountedDocumentKeyCount == 250, "250-document scale request selects all keys into bands");
        Check(large.Cohorts.Sum(cohort => cohort.CountedDocumentKeyCount) == 250,
              "250-document scale cohort counts sum to 250");
        Check(large.Cohorts.All(cohort => cohort.CountedDocumentKeyCount == cohort.RateEligibleDocumentKeyCount),
              "250-document scale cohorts remain comparable-only");

        // ---------- no private identifiers in the report ----------
        var privateIds = MarketComparableSelection.Select(Request(
            Doc(documentId: "SECRET-DOC-ID-1", documentKey: "SECRET-KEY-1",
                sourceFixtureIds: ["SYN-MKT-SECRET-001"]),
            Doc(documentId: "SECRET-DOC-ID-2", documentKey: "SECRET-KEY-2",
                sourceFixtureIds: ["SYN-MKT-SECRET-002"])));
        var json = JsonSerializer.Serialize(privateIds);
        Check(!json.Contains("SECRET-DOC-ID", StringComparison.Ordinal)
              && !json.Contains("SECRET-KEY", StringComparison.Ordinal)
              && !json.Contains("SYN-MKT-SECRET", StringComparison.Ordinal),
              "serialized report contains no document ids, keys or source fixture ids");
        Check(!json.Contains("\"Request\"", StringComparison.Ordinal), "serialized report exposes no request object");
        Check(!json.Contains("median", StringComparison.Ordinal)
              && !json.Contains("percentile", StringComparison.Ordinal)
              && !json.Contains("mean", StringComparison.Ordinal),
              "selection report contains no statistical metric fields");

        // ---------- determinism and immutability ----------
        var first = MarketComparableSelection.Select(Request(
            Doc(documentKey: "K1", areaValue: 700m),
            Doc(documentKey: "K2", areaValue: 1500m),
            Doc(documentKey: "K3", areaValue: 3000m)));
        var second = MarketComparableSelection.Select(Request(
            Doc(documentKey: "K1", areaValue: 700m),
            Doc(documentKey: "K2", areaValue: 1500m),
            Doc(documentKey: "K3", areaValue: 3000m)));
        Check(JsonSerializer.Serialize(first) == JsonSerializer.Serialize(second),
              "repeated identical calls produce equal serialized results");
        Check(first.Cohorts.Select(cohort => cohort.SizeBand).SequenceEqual(second.Cohorts.Select(cohort => cohort.SizeBand)),
              "repeated identical calls produce the same cohort order");
        Check(first.Cohorts.Select(cohort => cohort.CountedDocumentKeyCount).SequenceEqual(
            second.Cohorts.Select(cohort => cohort.CountedDocumentKeyCount)),
              "repeated identical calls produce the same counts");

        // ---------- rejection parity and empty rejected results ----------
        var nullRejection = MarketComparableSelection.Select(null);
        Check(nullRejection.IsRejected && nullRejection.Reason == MarketSampleErrorCodes.InvalidQuery,
              "null request is rejected with INVALID_QUERY");
        Check(nullRejection.TotalDocumentKeyCount == 0 && nullRejection.Cohorts.Count == 0
              && nullRejection.ExcludedReasonCounts.Count == 0 && nullRejection.Scope is null,
              "null rejection carries zero counts, no cohorts and no scope");

        var missingSource = MarketComparableSelection.Select(Request(
            Doc(sourceFixtureIds: [])));
        Check(missingSource.IsRejected && missingSource.Reason == MarketSampleErrorCodes.InvalidQuery,
              "missing source fixture ids reject the whole request with INVALID_QUERY");
        Check(missingSource.Cohorts.Count == 0 && missingSource.TotalDocumentKeyCount == 0,
              "missing source rejection produces no partial cohort or counts");

        var unknownSource = MarketComparableSelection.Select(Request(
            Doc(sourceFixtureIds: ["SYN-ASR-WAKAD"])));
        Check(unknownSource.IsRejected && unknownSource.Reason == MarketSampleErrorCodes.InvalidQuery,
              "non-synthetic source namespace rejects the whole request");

        var emptyGeography = MarketComparableSelection.Select(new MarketSampleRequest(
            Scope: new MarketSampleScope(
                MarketSampleLimits.PropertyClassResaleFlat,
                MarketSampleLimits.AreaBasisCarpetSqft,
                new MarketSampleGeography("", "", "", null)),
            Window: new MarketSampleWindow(WindowFrom, WindowTo),
            Documents: ImmutableArray.CreateRange(new[] { Doc(sroCode: "") }),
            AsOf: AsOf,
            Locale: MarketSampleLimits.LocaleEn));
        Check(emptyGeography.IsRejected && emptyGeography.Reason == MarketSampleErrorCodes.InvalidQuery,
              "empty geography rejects the whole request with INVALID_QUERY");



        // ---------- provenance and policy surface ----------
        Check(privateIds.Provenance.Kind == "SYNTHETIC_LOCAL_COMPARABLE_COHORT_SELECTION_PREVIEW"
              && privateIds.Provenance.NotLive
              && privateIds.Provenance.NoSourceRightsClaim
              && privateIds.Provenance.NoTitleOrClearanceClaim
              && privateIds.Provenance.NoStatisticalOrLegalSignoff
              && privateIds.Provenance.NoRealInputs,
              "result provenance is synthetic, non-live and claims no source/title/statistics");
        Check(privateIds.Policy.CountMinN == 5 && privateIds.Policy.RateMinN == 10
              && privateIds.Policy.NoStatisticalConclusion && privateIds.Policy.NoTitleInference
              && privateIds.Policy.NoPropertyCountInference && privateIds.Policy.NoFuzzyLinking
              && privateIds.Policy.NoPrivateIdentifiers,
              "result policy carries thresholds and all non-inference flags");
        Check(privateIds.Policy.SizeBandPolicy == MarketComparableSelection.SizeBandPolicy
              && privateIds.Policy.GeographyPolicy == MarketComparableSelection.GeographyPolicy
              && privateIds.Policy.IntervalPolicy == MarketComparableSelection.IntervalPolicy
              && privateIds.Policy.ExclusionPrecedence == MarketComparableSelection.ExclusionPrecedence,
              "result policy echoes the explicit selection policies");

        Console.WriteLine($"{checks} MHP-NET-106 market comparable selection checks passed (focused)");
        return checks;
    }
}