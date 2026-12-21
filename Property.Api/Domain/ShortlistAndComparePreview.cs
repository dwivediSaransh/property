namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic shortlist and
// side-by-side comparison preview. No transport, identity, provider, EF or
// persistence types belong here. Money is integer INR rupees; an absent amount is
// null and is never coerced to zero, a derived figure or another column's fact.
// Existing discovery-preview primitives are reused so money bounds, ASR shape,
// units and synthetic provenance semantics are defined once, not copied here.

public static class ShortlistCompareLimits
{
    public const int MinItems = 1;
    public const int MaxItems = 4;
    public const int ListingIdMaxLength = 64;

    public const string Currency = DiscoveryPreviewLimits.Currency;
    public const string MoneyUnit = "INR_RUPEES";
    public const string SyntheticProvenanceKind = DiscoveryPreviewLimits.SyntheticProvenanceKind;
    public const string RedactionMarker = DiscoveryPreviewLimits.RedactionMarker;

    public const string DefaultLocale = "en";
    public const string MarathiLocale = "mr";
    public const string MarathiCatalogReviewStatus = "draft-pending-human-linguistic-and-legal-review";

    public const string CoverageAvailable = "available";
    public const string CoverageUnavailable = "unavailable";
    public const string VocabularyWeb = "web";
    public const string VocabularyMobile = "mobile";

    public const string BoundaryMode = "synthetic-guest-local";
    public const string PersistenceState = IntentAndGuidanceLimits.PersistenceState;

    public const string PriceBasisIndependence =
        "Asking price, registered consideration and ASR guidance are three independent disclosures " +
        "in integer INR; a null value is 'Unavailable (not zero)' and never implies the state of another basis. " +
        "No title, ownership or litigation claim is made.";
}

public static class ShortlistCompareErrorCodes
{
    public const string InvalidItemCount = "INVALID_COMPARE_ITEM_COUNT";
    public const string DuplicateListingId = "DUPLICATE_LISTING_ID";
    public const string InvalidListingId = "INVALID_LISTING_ID";
    public const string UnknownListingId = "UNKNOWN_LISTING_ID";
    public const string InvalidLocale = "INVALID_LOCALE";
    public const string UnknownField = "UNKNOWN_FIELD";
    public const string PrivateFieldsPresent = "PRIVATE_FIELDS_PRESENT";
    public const string MutationFieldsRejected = "MUTATION_FIELDS_REJECTED";

    public static readonly string[] All =
    [
        InvalidItemCount, DuplicateListingId, InvalidListingId, UnknownListingId,
        InvalidLocale, UnknownField, PrivateFieldsPresent, MutationFieldsRejected,
    ];
}

public static class ShortlistCompareVocabularies
{
    public static readonly string[] RequestFields = ["listingIds", "lang"];
    public static readonly string[] Locales = ["en", "mr"];

    // Bounded synthetic fixture identifiers from the accepted NET036 contract.
    // Membership is a local fact, not persistence or a source-rights claim.
    public static readonly string[] SyntheticFixtureIds =
        ["listing-1", "listing-2", "listing-3", "listing-4", "listing-5"];

    public static readonly string[] WebLocalities = ["pune", "pcmc"];
    public static readonly string[] PropertyTypes = DiscoveryPreviewVocabularies.PropertyTypes;
    public static readonly string[] PropertyClasses = DiscoveryPreviewVocabularies.PropertyClasses;

    // Reuse the accepted ASR unit vocabulary rather than restating its values.
    public static readonly string[] AsrUnits = DiscoveryPreviewVocabularies.AsrUnits;

    // Contact/PII and document keys are rejected before mutation keys, which are
    // rejected before generic unknown keys (see the NET031 precedence pattern).
    public static readonly string[] PrivateFields =
    [
        "ownerPhone", "ownerEmail", "governmentId", "directContactAddress", "sellerContact",
        "ownerName", "aadhaar", "pan", "email", "phone",
    ];

    public static readonly string[] MutationFields =
    [
        "status", "verified", "verification", "price", "askingPrice", "registrationConsideration",
        "asrGuidance", "action", "update", "delete", "save", "publish", "titleClaim",
        "ownershipClaim", "litigationClaim",
    ];
}

public sealed record ShortlistCompareError(string Code, string Message)
{
    public bool ClientSafe => true;
}

public sealed record ShortlistCompareValidationResult<T>(T? Value, ShortlistCompareError? Error)
{
    public bool IsValid => Error is null && Value is not null;

    public static ShortlistCompareValidationResult<T> Valid(T value) => new(value, null);

    public static ShortlistCompareValidationResult<T> Invalid(ShortlistCompareError error) => new(default, error);
}

// Normalized, validated request. Ids stay in caller order and are already known
// synthetic fixtures; no identity, session or persisted shortlist is implied.
public sealed record CompareQuery(IReadOnlyList<string> ListingIds, string Locale);

// Locality carries a vocabulary discriminator so web and mobile ids are never
// silently treated as equivalent.
public sealed record CompareLocality(string Id, string Label, string Vocabulary);

// One comparison column. The three price bases are independent and nullable;
// coverage reports absence rather than fabricating a figure. AsrGuidance and
// PreviewProvenance are the shared discovery-preview value types.
public sealed record CompareColumn(
    string ListingId,
    string Title,
    CompareLocality Locality,
    string PropertyType,
    string? PropertyClass,
    long? AskingPrice,
    long? RegistrationConsideration,
    AsrGuidance? AsrGuidance,
    string Coverage,
    string[] EvidenceLimitations,
    PreviewProvenance Provenance);

public sealed record CompareCrossLocality(string[] LocalitiesCompared, string Note);

public sealed record CompareComparativeNote(string Field, string Unit, string Note);

// Envelope-level provenance; the per-column PreviewProvenance above carries the
// sourceFixtureId for each column.
public sealed record CompareEnvelopeProvenance(
    string Kind,
    bool NotLive,
    bool NoSourceRightsClaim,
    bool NoPersistence,
    string Statement)
{
    public static CompareEnvelopeProvenance Synthetic() => new(
        ShortlistCompareLimits.SyntheticProvenanceKind, true, true, true,
        "Synthetic preview fixtures only; no live listing, registry, title, ownership or litigation data.");
}

// Structured comparison result. Units is a field-keyed map so no consumer can
// read the separate price bases as paise, dollars, percentages or one measure.
public sealed record CompareResponse(
    string Currency,
    IReadOnlyDictionary<string, string> Units,
    CompareColumn[] Columns,
    string PriceBasisIndependence,
    CompareComparativeNote[] ComparativeNotes,
    CompareCrossLocality? CrossLocality,
    CompareEnvelopeProvenance Provenance);

// Explicit read-only/stateless boundary for downstream projection and endpoint
// slices. No shortlist session, contact capture, persistence or paid behavior.
public sealed record CompareBoundary(
    string Mode,
    string PersistenceState,
    bool Stateless,
    bool ReadOnly,
    bool ShortlistSessionPersisted,
    bool ContactCollected,
    bool StorageWritesAllowed,
    bool PaidEnabled)
{
    public static CompareBoundary Synthetic() => new(
        ShortlistCompareLimits.BoundaryMode,
        ShortlistCompareLimits.PersistenceState,
        true, true, false, false, false, false);
}
