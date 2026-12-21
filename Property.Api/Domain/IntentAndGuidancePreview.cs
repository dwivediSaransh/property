namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic buyer-intent and
// locality-guidance preview. No transport, identity, provider, EF or persistence
// types belong here. Money is integer INR rupees; an absent amount is null and is
// never coerced to zero, an estimate or an affordability result.

public static class IntentAndGuidanceLimits
{
    public const long MaxSafeBudgetInr = 10_000_000_000L;
    public const int MinCohortSampleN = 10;
    public const int MaxStringLength = 256;
    public const int MaxBudgetRawLength = 32;
    public const int MaxPayloadBytes = 16384;
    public const int LocalityIdMaxLength = 64;

    public const string Currency = "INR";
    public const string BudgetUnit = "INR_RUPEES";
    public const string MedianUnit = "INR_RUPEES_PER_TRANSACTION";
    public const string SampleNUnit = "COUNT_OF_SYNTHETIC_TRANSACTIONS";
    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";
    public const string RedactionMarker = "[REDACTED]";

    public const string DefaultLocale = "en";
    public const string MarathiLocale = "mr";
    public const string CanonicalCatalogReviewStatus = "canonical-english";
    public const string MarathiCatalogReviewStatus = "draft-pending-human-linguistic-and-legal-review";

    public const string SuppressedState = "SUPPRESSED";
    public const string UnavailableState = "UNAVAILABLE";
    public const string CoverageUnavailable = "unavailable";
    public const string BoundaryMode = "synthetic-guest-local";
    public const string PersistenceState = "IN_MEMORY_ONLY";

    public const string BudgetStateMissing = "missing";
    public const string BudgetStateZero = "zero";
    public const string BudgetStateInvalid = "invalid";
    public const string BudgetStateValid = "valid";

    public const string FallbackReason =
        "Requested locale is not supported; fell back to English (en) without persisting a preference.";
}

public static class IntentAndGuidanceErrorCodes
{
    public const string InvalidJson = "INVALID_JSON";
    public const string InvalidPayloadSize = "INVALID_PAYLOAD_SIZE";
    public const string UnknownField = "UNKNOWN_FIELD";
    public const string PrivateFieldsPresent = "PRIVATE_FIELDS_PRESENT";
    public const string InvalidIntentKind = "INVALID_INTENT_KIND";
    public const string InvalidLocality = "INVALID_LOCALITY";
    public const string InvalidPropertyType = "INVALID_PROPERTY_TYPE";
    public const string InvalidConfiguration = "INVALID_CONFIGURATION";
    public const string InvalidTimeline = "INVALID_TIMELINE";
    public const string InvalidBudgetNonFinite = "INVALID_BUDGET_NON_FINITE";
    public const string InvalidBudgetNegative = "INVALID_BUDGET_NEGATIVE";
    public const string InvalidBudgetZero = "INVALID_BUDGET_ZERO";
    public const string InvalidBudgetTooLarge = "INVALID_BUDGET_TOO_LARGE";
    public const string InvalidBudgetRange = "INVALID_BUDGET_RANGE";
    public const string InvalidLocalityId = "INVALID_LOCALITY_ID";
    public const string UnknownLocalityId = "UNKNOWN_LOCALITY_ID";

    public static readonly string[] All =
    [
        InvalidJson, InvalidPayloadSize, UnknownField, PrivateFieldsPresent,
        InvalidIntentKind, InvalidLocality, InvalidPropertyType, InvalidConfiguration,
        InvalidTimeline, InvalidBudgetNonFinite, InvalidBudgetNegative, InvalidBudgetZero,
        InvalidBudgetTooLarge, InvalidBudgetRange, InvalidLocalityId, UnknownLocalityId,
    ];
}

public static class IntentAndGuidanceVocabularies
{
    public static readonly string[] IntentKinds = ["buy", "rent"];
    public static readonly string[] Configurations = ["1-bhk", "2-bhk", "3-bhk-plus", "open-layout"];
    public static readonly string[] Timelines = ["flexible", "0-3-months", "3-6-months", "6-plus-months"];
    public static readonly string[] PropertyTypes = ["apartment", "villa", "plot", "commercial"];
    public static readonly string[] Localities = ["pune", "pcmc"];
    public static readonly string[] Locales = ["en", "mr"];

    public static readonly string[] RequestFields =
    [
        "intentKind", "localityId", "propertyType", "configuration",
        "timeline", "budgetMin", "budgetMax", "lang",
    ];

    public static readonly string[] ForbiddenContactFields =
    [
        "ownerPhone", "ownerEmail", "email", "phone", "mobileNumber", "contactNumber",
        "contactConsent", "contactConsentCollected", "sellerContact",
        "directContactAddress", "ownerName",
    ];

    public static readonly string[] ForbiddenDocumentFields =
    [
        "governmentId", "documentNumber", "documentType", "aadhaar", "pan", "rorExtract", "courtCheck",
    ];

    // Contract 'extra' keys are unknown fields, not private fields: they yield
    // UNKNOWN_FIELD. Only contact/document/consent keys yield PRIVATE_FIELDS_PRESENT.
    public static readonly string[] DisallowedExtraFields =
    [
        "savedSearchName", "alertsEnabled", "pushToken", "userId", "role", "permissions",
    ];

    public static readonly string[] PrivateFields =
        [.. ForbiddenContactFields, .. ForbiddenDocumentFields];
}

// Missing is a stated guest absence and stays valid; zero is an explicit invalid
// property budget. Invalid never reaches a normalized query.
public enum IntentBudgetState
{
    Missing,
    Zero,
    Invalid,
    Valid,
}

public sealed record IntentBudgetRange(long? Min, long? Max);

public sealed record IntentAndGuidanceError(string Code, string Message)
{
    public bool ClientSafe => true;
}

public sealed record IntentAndGuidanceValidationResult<T>(T? Value, IntentAndGuidanceError? Error)
{
    public bool IsValid => Error is null && Value is not null;

    public static IntentAndGuidanceValidationResult<T> Valid(T value) => new(value, null);

    public static IntentAndGuidanceValidationResult<T> Invalid(IntentAndGuidanceError error) => new(default, error);
}

// Safe presentation-only locale resolution. Unsupported input degrades to en with
// explicit metadata; it never selects another locale or changes numeric values.
public sealed record LocaleResolution(
    string Requested,
    string Resolved,
    bool DidFallback,
    string? FallbackReason,
    string CatalogReviewStatus);

public sealed record BuyerIntentPreview(
    string IntentKind,
    string LocalityId,
    string? PropertyType,
    string? Configuration,
    string? Timeline,
    IntentBudgetRange Budget,
    IntentBudgetState BudgetState,
    LocaleResolution Locale);

// Cohort-privacy-safe synthetic guidance. MedianInr is always null in this slice:
// suppressed below the threshold, unavailable without approved live source rights.
// Missing, invalid or negative sampleN is UNAVAILABLE with a null sampleN too.
public sealed record MarketGuidance(string State, int? SampleN, long? MedianInr, string Unit, string Reason)
{
    public const string Suppressed = IntentAndGuidanceLimits.SuppressedState;
    public const string Unavailable = IntentAndGuidanceLimits.UnavailableState;

    public static MarketGuidance SuppressedFor(int sampleN) => new(
        Suppressed,
        sampleN,
        null,
        IntentAndGuidanceLimits.MedianUnit,
        $"Cohort suppressed for privacy; sampleN={sampleN} is below the minimum threshold of " +
        $"{IntentAndGuidanceLimits.MinCohortSampleN}. No numeric median is shown.");

    public static MarketGuidance UnavailableForSample(int sampleN) => new(
        Unavailable,
        sampleN,
        null,
        IntentAndGuidanceLimits.MedianUnit,
        "Cohort meets the minimum sample size but no approved live source rights are active; " +
        "numeric medians remain unavailable.");

    public static MarketGuidance UnavailableNoSample(string reason) => new(
        Unavailable,
        null,
        null,
        IntentAndGuidanceLimits.MedianUnit,
        reason);

    public static MarketGuidance FromSampleN(int? sampleN) =>
        sampleN is null || sampleN < 0
            ? UnavailableNoSample("Cohort sample size is absent or invalid. Unavailable is never zero.")
            : sampleN < IntentAndGuidanceLimits.MinCohortSampleN
                ? SuppressedFor(sampleN.Value)
                : UnavailableForSample(sampleN.Value);
}

public sealed record IntentPreviewProvenance(
    string Kind,
    bool NotLive,
    bool NoSourceRightsClaim,
    bool NoPersistence,
    bool NoContactCollection,
    string[] SourceFixtureIds)
{
    public static IntentPreviewProvenance Synthetic(params string[] sourceFixtureIds) =>
        new(IntentAndGuidanceLimits.SyntheticProvenanceKind, true, true, true, true, sourceFixtureIds);
}

public sealed record IntentPreviewBoundary(
    string Mode,
    string PersistenceState,
    bool SavedSearchPersisted,
    bool ContactConsentCollected,
    bool ContactRequired,
    bool DocumentRequired,
    bool StorageWritesAllowed,
    bool PaidEnabled)
{
    public static IntentPreviewBoundary Synthetic() => new(
        IntentAndGuidanceLimits.BoundaryMode,
        IntentAndGuidanceLimits.PersistenceState,
        false, false, false, false, false, false);
}
