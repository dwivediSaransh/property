using System.Collections.Immutable;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Property.Api.Domain;

// App-owned, language-neutral value types for the closed synthetic registered-
// market sample (accepted MHP-NET-101 contract, implemented by MHP-NET-102).
// No transport, identity, HTTP, EF, provider, persistence, pricing or property
// association type belongs here. Every value is a bounded synthetic preview
// marker: no title, ownership, litigation, encumbrance, tax or clearance
// conclusion is derived, and no real government record, PII or source licence
// is accepted.
public static class MarketSampleLimits
{
    public const string Contract = "property-market-sample-preview";
    public const string ContractStory = "MHP-NET-101";
    public const string ImplementedStory = "MHP-NET-102";
    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";
    public const string Operation = "GET_MARKET_SAMPLE_PREVIEW";
    public const string LocaleEn = "en";
    public const string LocaleMr = "mr";
    public const string DefaultLocale = "en";

    public static readonly string[] SupportedLocales = [LocaleEn, LocaleMr];

    // Closed document kinds. Only SALE_DEED is an eligible sale instrument;
    // the other seven are valid synthetic documents for later exclusion.
    public const string DocumentKindSale = "SALE_DEED";
    public const string DocumentKindMortgage = "MORTGAGE_DEED";
    public const string DocumentKindRelease = "RELEASE_DEED";
    public const string DocumentKindLease = "LEASE_DEED";
    public const string DocumentKindCharge = "CHARGE_DEED";
    public const string DocumentKindGift = "GIFT_DEED";
    public const string DocumentKindPoaExecution = "POA_EXECUTION";
    public const string DocumentKindPartition = "PARTITION_DEED";

    public static readonly string[] DocumentKinds =
    [
        DocumentKindSale,
        DocumentKindMortgage,
        DocumentKindRelease,
        DocumentKindLease,
        DocumentKindCharge,
        DocumentKindGift,
        DocumentKindPoaExecution,
        DocumentKindPartition,
    ];

    public static readonly string[] NonSaleKinds =
    [
        DocumentKindMortgage,
        DocumentKindRelease,
        DocumentKindLease,
        DocumentKindCharge,
        DocumentKindGift,
        DocumentKindPoaExecution,
        DocumentKindPartition,
    ];

    public static readonly string[] EligibleKinds = [DocumentKindSale];

    // Closed property classes, area bases and area units.
    public const string PropertyClassPrimaryFlat = "PRIMARY_FLAT";
    public const string PropertyClassResaleFlat = "RESALE_FLAT";
    public const string PropertyClassIndependentHouse = "INDEPENDENT_HOUSE";
    public const string PropertyClassAgriculturalParcel = "AGRICULTURAL_PARCEL";
    public const string PropertyClassNaResidentialPlot = "NA_RESIDENTIAL_PLOT";
    public const string PropertyClassCommercialUnit = "COMMERCIAL_UNIT";

    public static readonly string[] PropertyClasses =
    [
        PropertyClassPrimaryFlat,
        PropertyClassResaleFlat,
        PropertyClassIndependentHouse,
        PropertyClassAgriculturalParcel,
        PropertyClassNaResidentialPlot,
        PropertyClassCommercialUnit,
    ];

    public const string AreaBasisCarpetSqft = "CARPET_SQFT";
    public const string AreaBasisBuiltupSqft = "BUILTUP_SQFT";
    public const string AreaBasisSuperbuiltupSqft = "SUPERBUILTUP_SQFT";
    public const string AreaBasisLandSqft = "LAND_SQFT";
    public const string AreaBasisLandSqm = "LAND_SQM";
    public const string AreaBasisLandAcre = "LAND_ACRE";
    public const string AreaBasisLandHectare = "LAND_HECTARE";
    public const string AreaBasisLandGuntha = "LAND_GUNTHA";

    public static readonly string[] AreaBases =
    [
        AreaBasisCarpetSqft,
        AreaBasisBuiltupSqft,
        AreaBasisSuperbuiltupSqft,
        AreaBasisLandSqft,
        AreaBasisLandSqm,
        AreaBasisLandAcre,
        AreaBasisLandHectare,
        AreaBasisLandGuntha,
    ];

    public const string AreaUnitSqFt = "SqFt";
    public const string AreaUnitSqM = "SqM";
    public const string AreaUnitAcre = "Acre";
    public const string AreaUnitGuntha = "Guntha";
    public const string AreaUnitHectare = "Hectare";

    public static readonly string[] AreaUnits =
    [
        AreaUnitSqFt,
        AreaUnitSqM,
        AreaUnitAcre,
        AreaUnitGuntha,
        AreaUnitHectare,
    ];

    // Consideration availability and the closed INR representation.
    public const string ConsiderationDisclosed = "DISCLOSED";
    public const string ConsiderationUnavailable = "UNAVAILABLE";
    public const string ConsiderationSuppressed = "SUPPRESSED";
    public const string ConsiderationCurrency = "INR";

    public static readonly string[] ConsiderationAvailabilities =
    [
        ConsiderationDisclosed,
        ConsiderationUnavailable,
        ConsiderationSuppressed,
    ];

    public static readonly string[] AllocationStatuses =
    [
        "ALLOCATABLE",
        "UNALLOCATABLE",
        "UNKNOWN",
    ];

    // Output vocabularies from the accepted contract, retained here so later
    // suppression, aggregation and parity slices reuse one closed surface.
    public static readonly string[] CoverageStates =
    [
        "RECORDED_COUNT",
        "ZERO_RECORDED",
        "UNAVAILABLE",
        "PARTIAL",
        "RESTRICTED",
    ];

    public static readonly string[] CountStates = ["REPORTED", "SUPPRESSED", "UNAVAILABLE"];
    public static readonly string[] RateStates = ["AVAILABLE", "SUPPRESSED", "UNAVAILABLE"];
    public static readonly string[] AsrStates = ["AVAILABLE", "UNAVAILABLE", "NOT_INDEXED"];
    public static readonly string[] AskingStates = ["AVAILABLE", "UNAVAILABLE"];
    public static readonly string[] MetricStates = ["AVAILABLE", "THIN", "PARTIAL", "UNAVAILABLE", "RESTRICTED"];

    public static readonly string[] SuppressionReasons =
    [
        "THIN_SAMPLE",
        "NO_ELIGIBLE_DOCUMENTS",
        "COVERAGE_NOT_COMPLETE",
        "COVERAGE_PARTIAL",
        "COVERAGE_RESTRICTED",
    ];

    public static readonly string[] EligibilityReasons =
    [
        "EXCLUDED_DOCUMENT_KIND",
        "EXCLUDED_BUNDLE_UNALLOCATABLE",
        "EXCLUDED_FRACTIONAL_UNALLOCATABLE",
        "EXCLUDED_SUPERSEDED_DOCUMENT",
        "RATE_EXCLUDED_CONSIDERATION_SUPPRESSED",
        "RATE_EXCLUDED_CONSIDERATION_UNAVAILABLE",
        "RATE_EXCLUDED_AREA_UNKNOWN_OR_UNSUPPORTED",
    ];

    public static readonly string[] ExampleClasses = ["positive", "negative", "zero", "missing", "suppressed"];
    public static readonly string[] ExampleDirections = ["response"];
    public static readonly string[] AggregationMetricKinds =
    [
        "SALE_DOCUMENT_COUNT",
        "REGISTERED_RATE",
        "ASR_GUIDANCE",
        "LISTING_ASKING",
    ];

    public static readonly int[] HttpStatuses = [200, 400, 403, 404];

    // Synthetic SRO jurisdiction slots. No live office, registration or source
    // rights are claimed by any of these codes.
    public static readonly string[] SroCodes =
    [
        "SRO-PUNE-HAVELI-01",
        "SRO-PUNE-MULSHI-02",
        "SRO-PUNE-CITY-03",
    ];

    public static readonly string[] PendingHumanGates =
    [
        "G04",
        "G05",
        "G07",
        "IGR_SOURCE_RIGHTS_REVIEW",
        "STATISTICAL_METHODOLOGY_REVIEW",
        "MAHARASHTRA_LEGAL_APPROVAL",
        "MR_LINGUISTIC_REVIEW",
        "TITLE_APPROVAL",
    ];

    // Bounded boundaries for untrusted scalar input. The HTTP slice must also
    // enforce a body/query size limit before decoding; oversized values never
    // reach a fixture lookup and are never echoed.
    public const int MaxTextLength = 128;
    public const int MaxIdentifierLength = 64;
    public const int MaxFixtureIdLength = 128;
    public const int MaxDocuments = 1000;
    public const int MaxFixtureIdsPerDocument = 64;
    public const int MaxSuppliedFieldNames = 256;
    public const int MaxJointPartyCount = 10000;
    public const decimal MaxAreaValue = 1_000_000_000_000m;

    // Closed field-name surface. The supplied-field-name signals are transport
    // metadata and are not part of the accepted document schema.
    public const string FieldRequest = "request";
    public const string FieldSuppliedFieldNames = "suppliedFieldNames";
    public const string FieldScope = "scope";
    public const string FieldWindow = "window";
    public const string FieldDocuments = "documents";
    public const string FieldAsOf = "asOf";
    public const string FieldLocale = "locale";

    public const string FieldPropertyClass = "propertyClass";
    public const string FieldAreaBasis = "areaBasis";
    public const string FieldGeography = "geography";
    public const string FieldSroCode = "sroCode";
    public const string FieldDistrict = "district";
    public const string FieldTaluka = "taluka";
    public const string FieldLocality = "locality";

    public const string FieldWindowFrom = "from";
    public const string FieldWindowTo = "to";

    public const string FieldDocumentId = "documentId";
    public const string FieldDocumentKey = "documentKey";
    public const string FieldDocumentKind = "documentKind";
    public const string FieldRegistrationDate = "registrationDate";
    public const string FieldConsideration = "consideration";
    public const string FieldArea = "area";
    public const string FieldSourceFixtureIds = "sourceFixtureIds";
    public const string FieldIsBundle = "isBundle";
    public const string FieldAllocationStatus = "allocationStatus";
    public const string FieldFractionalShare = "fractionalShare";
    public const string FieldSupersedes = "supersedes";
    public const string FieldJointPartyCount = "jointPartyCount";

    public const string FieldAmountInr = "amountInr";
    public const string FieldCurrency = "currency";
    public const string FieldAvailability = "availability";
    public const string FieldValue = "value";
    public const string FieldUnit = "unit";
    public const string FieldBasis = "basis";

    public static string FieldDocumentItem(int index) =>
        "documents[" + index.ToString(CultureInfo.InvariantCulture) + "]";

    public static string FieldDocumentSuppliedFieldNames(int index) =>
        FieldDocumentItem(index) + "." + FieldSuppliedFieldNames;

    public static string FieldDocument(string field, int index) =>
        FieldDocumentItem(index) + "." + field;

    // Closed allowed key sets for the transport-supplied field-name signals.
    public static readonly string[] RequestFields = ["scope", "window", "documents", "asOf", "locale"];
    public static readonly string[] ScopeFields = ["propertyClass", "areaBasis", "geography"];
    public static readonly string[] GeographyFields = ["sroCode", "district", "taluka", "locality"];
    public static readonly string[] WindowFields = ["from", "to"];
    public static readonly string[] DocumentFields =
    [
        "documentId",
        "documentKey",
        "documentKind",
        "registrationDate",
        "consideration",
        "area",
        "propertyClass",
        "geography",
        "sourceFixtureIds",
        "isBundle",
        "allocationStatus",
        "fractionalShare",
        "supersedes",
        "jointPartyCount",
    ];
    public static readonly string[] ConsiderationFields = ["amountInr", "currency", "availability"];
    public static readonly string[] AreaFields = ["value", "unit", "basis"];

    // Closed deny-lists. A private, mutation/entitlement or source-rights key
    // is never accepted, echoed or used to influence a synthetic projection;
    // every such request fails bounded.
    public static readonly string[] PrivateFields =
    [
        "ownerPhone",
        "ownerEmail",
        "ownerName",
        "governmentId",
        "aadhaar",
        "aadhaarNumber",
        "pan",
        "directContactAddress",
        "sellerContact",
        "contactPhone",
        "contactEmail",
        "password",
        "token",
        "accessToken",
        "refreshToken",
        "apiKey",
        "authorization",
        "otp",
    ];

    public static readonly string[] MutationFields =
    [
        "titleVerified",
        "verifiedOwnership",
        "clearTitle",
        "noLitigation",
        "governmentCertified",
        "legalOpinion",
        "grantEntitlement",
        "bypassEntitlement",
        "entitlement",
        "permissions",
        "role",
        "userId",
        "principal",
        "isAdmin",
        "approved",
        "verified",
    ];

    public static readonly string[] SourceRightsFields =
    [
        "sourceRights",
        "sourceRightsApproved",
        "sourceRightsStatus",
        "officialRecord",
        "authenticRecord",
        "licensedSource",
    ];

    public static readonly string[] ForbiddenFields = PrivateFields
        .Concat(MutationFields)
        .Distinct(StringComparer.Ordinal)
        .ToArray();

    private static readonly Regex IdentifierPattern = new(
        "^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex FixtureIdPattern = new(
        "^SYN-[A-Za-z0-9][A-Za-z0-9_-]{0,127}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex CalendarDatePattern = new(
        "^\\d{4}-\\d{2}-\\d{2}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex TimestampPattern = new(
        "^\\d{4}-\\d{2}-\\d{2}T\\d{2}:\\d{2}:\\d{2}\\.\\d{3}Z$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static bool IsIdentifier(string? value) =>
        value is not null
        && value.Length <= MaxIdentifierLength
        && IdentifierPattern.IsMatch(value);

    public static bool IsFixtureId(string? value) =>
        value is not null
        && value.Length <= MaxFixtureIdLength
        && FixtureIdPattern.IsMatch(value);

    public static bool IsSyntheticMarketFixture(string? value) =>
        value is not null && IsFixtureId(value) && value.StartsWith("SYN-MKT-", StringComparison.Ordinal);

    public static bool IsCalendarDate(string? value) =>
        value is not null
        && CalendarDatePattern.IsMatch(value)
        && DateOnly.TryParseExact(
            value,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out _);

    public static bool TryParseCalendarDate(string? value, out DateOnly date)
    {
        if (IsCalendarDate(value)
            && DateOnly.TryParseExact(
                value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
        {
            return true;
        }

        date = default;
        return false;
    }

    public static bool IsTimestamp(string? value) =>
        value is not null
        && TimestampPattern.IsMatch(value)
        && DateTimeOffset.TryParseExact(
            value,
            "yyyy-MM-dd'T'HH:mm:ss.fff'Z'",
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out _);

    public static bool TryParseTimestamp(string? value, out DateTimeOffset timestamp)
    {
        if (IsTimestamp(value)
            && DateTimeOffset.TryParseExact(
                value,
                "yyyy-MM-dd'T'HH:mm:ss.fff'Z'",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out timestamp))
        {
            return true;
        }

        timestamp = default;
        return false;
    }

    public static bool IsCompatibleArea(string? basis, string? unit)
    {
        if (basis is null || unit is null)
            return false;

        if (basis is AreaBasisCarpetSqft or AreaBasisBuiltupSqft or AreaBasisSuperbuiltupSqft)
            return unit == AreaUnitSqFt;

        return basis.StartsWith("LAND_", StringComparison.Ordinal)
            && AreaUnits.Contains(unit, StringComparer.Ordinal);
    }

    public static bool IsZeroAllowedBasis(string? basis) =>
        basis is not null && basis.StartsWith("LAND_", StringComparison.Ordinal);

    public static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

    public static bool IsPositiveIntegralAmount(double? amount) =>
        amount.HasValue
        && IsFinite(amount.Value)
        && amount.Value > 0
        && amount.Value == Math.Floor(amount.Value)
        && amount.Value <= long.MaxValue;

    public static bool IsValidFractionalShare(decimal? share) =>
        share.HasValue && share.Value > 0m && share.Value <= 1m;
}

// Closed code set from the accepted MHP-NET-101 contract. Messages are
// constant client-safe copy; no rejected value, diagnostic or path is echoed.
public static class MarketSampleErrorCodes
{
    public const string InvalidQuery = "INVALID_QUERY";
    public const string InvalidIdentifier = "INVALID_IDENTIFIER";
    public const string InvalidPropertyClass = "INVALID_PROPERTY_CLASS";
    public const string InvalidAreaBasis = "INVALID_AREA_BASIS";
    public const string InvalidAreaUnit = "INVALID_AREA_UNIT";
    public const string InvalidConsideration = "INVALID_CONSIDERATION";
    public const string InvalidDate = "INVALID_DATE";
    public const string InvalidCoverage = "INVALID_COVERAGE";
    public const string InvalidFixtureId = "INVALID_FIXTURE_ID";
    public const string UnknownFieldsPresent = "UNKNOWN_FIELDS_PRESENT";
    public const string PrivateFieldsPresent = "PRIVATE_FIELDS_PRESENT";
    public const string MutationFieldsPresent = "MUTATION_FIELDS_PRESENT";
    public const string SourceRightsDenied = "SOURCE_RIGHTS_DENIED";
    public const string UnknownFixtureId = "UNKNOWN_FIXTURE_ID";

    public static readonly string[] All =
    [
        InvalidQuery,
        InvalidIdentifier,
        InvalidPropertyClass,
        InvalidAreaBasis,
        InvalidAreaUnit,
        InvalidConsideration,
        InvalidDate,
        InvalidCoverage,
        InvalidFixtureId,
        UnknownFieldsPresent,
        PrivateFieldsPresent,
        MutationFieldsPresent,
        SourceRightsDenied,
        UnknownFixtureId,
    ];

    public static readonly IReadOnlyDictionary<string, string> ClientMessages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [InvalidQuery] = "Request is outside the accepted synthetic market sample envelope.",
            [InvalidIdentifier] = "Document identifier is malformed or unsupported.",
            [InvalidPropertyClass] = "Property class is not supported by this synthetic preview.",
            [InvalidAreaBasis] = "Area basis is not supported or is incompatible with the area unit.",
            [InvalidAreaUnit] = "Area unit is not supported by this synthetic preview.",
            [InvalidConsideration] = "Consideration is not a finite positive integer when disclosed, or null when unavailable or suppressed.",
            [InvalidDate] = "Date is malformed, impossible, or outside the covered synthetic asOf.",
            [InvalidCoverage] = "Bundle allocation status is not supported.",
            [InvalidFixtureId] = "Fixture identifier is malformed, duplicated or outside the synthetic namespace.",
            [UnknownFieldsPresent] = "Request contains a field outside the accepted synthetic sample envelope.",
            [PrivateFieldsPresent] = "Request contains a private field that is never accepted.",
            [MutationFieldsPresent] = "Request contains a field that cannot be asserted by this preview.",
            [SourceRightsDenied] = "Source-rights assertions are denied by this synthetic preview.",
            [UnknownFixtureId] = "Fixture identifier is well-formed but not a supported synthetic fixture.",
        };
}

public sealed record MarketSampleError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

public sealed record MarketSampleValidationResult(
    bool IsValid,
    MarketSampleRequest? Request,
    ImmutableArray<MarketSampleError> Errors)
{
    public static MarketSampleValidationResult Accepted(MarketSampleRequest request) =>
        new(true, request, ImmutableArray<MarketSampleError>.Empty);

    public static MarketSampleValidationResult Denied(MarketSampleError error) =>
        new(false, null, ImmutableArray.Create(error));
}

public sealed record MarketSampleConsideration(long? AmountInr, string Currency, string Availability)
{
    public static MarketSampleConsideration Disclosed(long amount) =>
        new(amount, MarketSampleLimits.ConsiderationCurrency, MarketSampleLimits.ConsiderationDisclosed);

    public static MarketSampleConsideration Unavailable() =>
        new(null, MarketSampleLimits.ConsiderationCurrency, MarketSampleLimits.ConsiderationUnavailable);

    public static MarketSampleConsideration Suppressed() =>
        new(null, MarketSampleLimits.ConsiderationCurrency, MarketSampleLimits.ConsiderationSuppressed);
}

public sealed record MarketSampleArea(decimal Value, string Unit, string Basis);

public sealed record MarketSampleGeography(string SroCode, string District, string Taluka, string? Locality);

public sealed record MarketSampleBundle(bool IsBundle, string AllocationStatus);

public sealed record MarketSampleDocument(
    string DocumentId,
    string DocumentKey,
    string DocumentKind,
    DateOnly RegistrationDate,
    MarketSampleConsideration Consideration,
    MarketSampleArea Area,
    string PropertyClass,
    MarketSampleGeography Geography,
    ImmutableArray<string> SourceFixtureIds,
    MarketSampleBundle Bundle,
    decimal? FractionalShare,
    string? Supersedes,
    int JointPartyCount);

public sealed record MarketSampleScope(
    string PropertyClass,
    string AreaBasis,
    MarketSampleGeography Geography);

public sealed record MarketSampleWindow(DateOnly From, DateOnly To);

public sealed record MarketSampleRequest(
    MarketSampleScope Scope,
    MarketSampleWindow Window,
    ImmutableArray<MarketSampleDocument> Documents,
    DateOnly AsOf,
    string Locale);