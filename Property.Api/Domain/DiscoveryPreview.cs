namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic discovery preview.
// No transport, identity, provider, EF or persistence types belong here.
// Money is integer INR rupees; an absent amount is null and is never coerced to zero.

public enum DiscoveryVocabulary
{
    Web,
    Mobile,
}

public static class DiscoveryPreviewLimits
{
    public const int PageDefault = 1;
    public const int PageMin = 1;
    public const int PageSizeDefault = 12;
    public const int PageSizeMin = 1;
    public const int PageSizeMax = 24;
    public const long MoneyMinInr = 0;
    public const long MoneyMaxAbsoluteInr = 1_000_000_000_000L;
    public const int ListingIdMaxLength = 64;
    public const int MinCohortSampleN = 10;
    public const string Currency = "INR";
    public const string MoneyUnit = "RUPEES";
    public const string CarpetAreaUnit = "CARPET_SQFT";
    public const string LandAreaUnit = "LAND_SQM";
    public const string AsrUnitPerCarpetSqft = "INR_PER_CARPET_SQFT";
    public const string AsrUnitPerLandSqm = "INR_PER_LAND_SQM";
    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";
    public const string RedactionMarker = "[REDACTED]";
    public const string DefaultLocale = "en";

    // Deterministic detail-only synthetic facts. A fixed preview timestamp keeps
    // responses byte-stable; no wall clock, source or title claim is involved.
    public const string SyntheticCheckedAt = "2026-11-04T09:00:00.000Z";
    public const string SyntheticCoveredPeriod = "Synthetic Q3 window";
    public const string DetailEvidenceLimitation =
        "Synthetic fixture data; not a verified title or ownership record.";
}

public static class DiscoveryPreviewVocabularies
{
    public static readonly string[] CanonicalLocalities = ["pune", "pcmc", "wakad", "hinjawadi"];
    public static readonly string[] WebLocalities = ["pune", "pcmc"];
    public static readonly string[] MobileLocalities = ["wakad", "hinjawadi", "all"];
    public static readonly string[] PropertyTypes = ["apartment", "villa", "plot", "commercial"];
    public static readonly string[] PropertyClasses = ["Residential Apartment", "Commercial Office", "Development Plot"];
    public static readonly string[] AsrUnits = [DiscoveryPreviewLimits.AsrUnitPerCarpetSqft, DiscoveryPreviewLimits.AsrUnitPerLandSqm];
    public static readonly string[] Locales = ["en", "mr"];

    // Only the fixture identifiers demonstrated by the accepted NET-026 contract.
    // Existence here is a bounded local fact, not a persistence or source-rights claim.
    public static readonly string[] KnownSyntheticListingIds =
        ["listing-1", "fixture-pune-flat-01", "fixture-pune-office-02", "fixture-pune-plot-03"];
}

public static class DiscoveryPreviewErrorCodes
{
    public const string InvalidLocality = "INVALID_LOCALITY";
    public const string InvalidPropertyType = "INVALID_PROPERTY_TYPE";
    public const string InvalidPropertyClass = "INVALID_PROPERTY_CLASS";
    public const string InvalidBudgetRange = "INVALID_BUDGET_RANGE";
    public const string InvalidBudgetNonFinite = "INVALID_BUDGET_NON_FINITE";
    public const string InvalidBudgetNegative = "INVALID_BUDGET_NEGATIVE";
    public const string InvalidBudgetTooLarge = "INVALID_BUDGET_TOO_LARGE";
    public const string InvalidPage = "INVALID_PAGE";
    public const string InvalidPageSize = "INVALID_PAGE_SIZE";
    public const string InvalidLocale = "INVALID_LOCALE";
    public const string InvalidListingId = "INVALID_LISTING_ID";
    public const string UnknownListingId = "UNKNOWN_LISTING_ID";

    public static readonly string[] All =
    [
        InvalidLocality, InvalidPropertyType, InvalidPropertyClass, InvalidBudgetRange,
        InvalidBudgetNonFinite, InvalidBudgetNegative, InvalidBudgetTooLarge, InvalidPage,
        InvalidPageSize, InvalidLocale, InvalidListingId, UnknownListingId,
    ];
}

// Canonical {state, amountInr, unit, effectiveDate}. Absent guidance is state-only with
// null amount/unit/date; it is independent of asking price and registered consideration.
public sealed record AsrGuidance(string State, long? AmountInr, string? Unit, string? EffectiveDate)
{
    public const string Available = "AVAILABLE";
    public const string Unavailable = "UNAVAILABLE";
    public const string Suppressed = "SUPPRESSED";

    public static AsrGuidance None(string state = Unavailable) => new(state, null, null, null);
}

public sealed record PreviewProvenance(string Kind, bool NotLive, bool NoSourceRightsClaim, string SourceFixtureId)
{
    public static PreviewProvenance Synthetic(string sourceFixtureId) =>
        new(DiscoveryPreviewLimits.SyntheticProvenanceKind, true, true, sourceFixtureId);
}

// Search/detail public projection. The three money concepts stay independent and
// nullable; a missing value is null, never a false zero or a derived estimate.
public sealed record DiscoveryPreviewItem(
    string Id,
    string Title,
    string? Locality,
    string? PropertyClass,
    long? AskingPrice,
    long? RegistrationConsideration,
    AsrGuidance? AsrGuidance,
    string Coverage,
    PreviewProvenance Provenance);

public sealed record PreviewPagination(int Page, int PageSize, int Total);

public sealed record MarketComparison(string State, long? Value, int? SampleN, string? Reason);

// Synthetic registry-view section of a detail response. ZERO_RECORDED is a bounded
// fixture fact, never a title, ownership or litigation-clearance inference; an
// absent/unassumed source stays UNAVAILABLE with a null count.
public sealed record RegistryTransactions(
    string State,
    int? RecordedTransactions,
    string? CoveredPeriod)
{
    public const string ZeroRecorded = "ZERO_RECORDED";
    public const string Unavailable = "UNAVAILABLE";

    public static RegistryTransactions Synthetic() =>
        new(ZeroRecorded, 0, DiscoveryPreviewLimits.SyntheticCoveredPeriod);

    public static RegistryTransactions None() => new(Unavailable, null, null);
}

// Bounded public detail projection accepted in the NET026 contract. It extends the
// search projection with synthetic evidence sections and keeps the three money
// concepts independent and nullable. No owner contact, private record, title,
// ownership or litigation claim is represented anywhere in this type.
public sealed record DiscoveryPreviewDetail(
    string Id,
    string Title,
    string? Locality,
    string? PropertyClass,
    long? AskingPrice,
    long? RegistrationConsideration,
    AsrGuidance? AsrGuidance,
    string Coverage,
    string State,
    string? CheckedAt,
    string StaffResearchScope,
    string[] EvidenceLimitations,
    RegistryTransactions RegistryTransactions,
    PreviewProvenance Provenance)
{
    public const string StateAvailable = "available";
    public const string StateUnavailable = "unavailable";

    // Compose from the accepted search projection so money semantics and
    // provenance are defined once, not copied into a second business model.
    public static DiscoveryPreviewDetail From(
        DiscoveryPreviewItem item,
        string state,
        string? checkedAt,
        string staffResearchScope,
        string[] evidenceLimitations,
        RegistryTransactions registry) =>
        new(item.Id, item.Title, item.Locality, item.PropertyClass, item.AskingPrice,
            item.RegistrationConsideration, item.AsrGuidance, item.Coverage, state,
            checkedAt, staffResearchScope, evidenceLimitations, registry, item.Provenance);
}
