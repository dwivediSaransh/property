namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic inquiry-draft
// and reciprocal-introduction preview (accepted NET041 contract). No transport,
// identity, provider, EF or persistence types belong here. No money is computed:
// any listing amount stays integer INR rupees with null-as-unavailable semantics
// from the accepted DISCOVERY contract.

public static class InquiryLimits
{
    public const string Contract = "property-inquiry-and-introduction-preview";
    public const string ContractStory = "MHP-NET-041";
    public const int MaxMessageLengthCharacters = 1000;
    public const int MaxListingIdLength = 64;
    public const string MessageLengthUnit = "CHARACTERS";
    public const string Currency = "INR";
    public const string MoneyBaseUnit = "RUPEES";

    public const string PreviewValidated = "PREVIEW_VALIDATED";
    public const string Rejected = "REJECTED";

    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";
    public const string ProvenanceStatement =
        "Synthetic local preview only. Every response carries this provenance; no live listing, " +
        "identity, registry, contact, title or ownership source is queried. Missing or unavailable " +
        "data is reported as unavailable, never as zero.";

    public const string LiveSubmissionUnavailable = "UNAVAILABLE";
    public const string UnavailableReason =
        "Inquiry submission is not available yet. No message was sent and no contact details were shared.";
    public const string MobilePreviewReason =
        "Inquiry submission is unavailable in local preview until verified reciprocal-consent and " +
        "backend wiring exist. No network call occurred, no message was sent, and no seller contact is disclosed.";

    public const string ReciprocalConsentRequired = "consent-required";
    public const string ReciprocalAwaitingSeller = "awaiting-seller-reciprocal-opt-in";
    public const string ConsentRequiredNotice =
        "Introductions require explicit buyer opt-in and reciprocal seller consent. No contact details " +
        "are shared without mutual consent, and no title, identity, or property documents are required.";
    public const string AwaitingSellerNotice =
        "Buyer opt-in selected in memory only. Contact details are never disclosed unilaterally; an " +
        "introduction occurs only if the seller also grants reciprocal consent once live service opens.";

    public const string FieldRequest = "request";
    public const string FieldListingId = "listingId";
    public const string FieldMessage = "message";
    public const string FieldConsent = "consentToShareContact";
}

public static class InquiryErrorCodes
{
    public const string ListingRequired = "LISTING_REQUIRED";
    public const string UnknownListingId = "UNKNOWN_LISTING_ID";
    public const string InvalidListingId = "INVALID_LISTING_ID";
    public const string MessageRequired = "MESSAGE_REQUIRED";
    public const string MessageTooLong = "MESSAGE_TOO_LONG";
    public const string MessageContentRejected = "MESSAGE_CONTENT_REJECTED";
    public const string ConsentRequired = "CONSENT_REQUIRED";
    public const string PrivateFieldsPresent = "PRIVATE_FIELDS_PRESENT";
    public const string MutationFieldsRejected = "MUTATION_FIELDS_REJECTED";
    public const string UnknownField = "UNKNOWN_FIELD";
    public const string MalformedJson = "MALFORMED_JSON";
    public const string PayloadTooLarge = "PAYLOAD_TOO_LARGE";

    // Transport-only codes are named here for the closed accepted set but are not
    // produced by the pure domain validator (they belong to the HTTP slice).
    public static readonly string[] All =
    [
        ListingRequired, UnknownListingId, InvalidListingId, MessageRequired, MessageTooLong,
        MessageContentRejected, ConsentRequired, PrivateFieldsPresent, MutationFieldsRejected,
        UnknownField, MalformedJson, PayloadTooLarge,
    ];

    // Exact client-safe copy from the accepted NET041 contract errorCodes map.
    public static readonly IReadOnlyDictionary<string, string> ClientMessages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [ListingRequired] = "Listing is required.",
            [UnknownListingId] = "Listing is not part of the synthetic preview catalog.",
            [InvalidListingId] = "Listing identifier is invalid.",
            [MessageRequired] = "Message is required.",
            [MessageTooLong] = "Message must be 1000 characters or fewer.",
            [MessageContentRejected] = "Message contains disallowed content and was rejected.",
            [ConsentRequired] = "Consent to share contact details is required.",
            [PrivateFieldsPresent] = "Contact or private fields are not accepted in local preview.",
            [MutationFieldsRejected] = "Mutation or delivery fields are not accepted in local preview.",
            [UnknownField] = "Unknown request field.",
            [MalformedJson] = "Malformed JSON request.",
            [PayloadTooLarge] = "Payload exceeds the bounded preview limit.",
        };
}

public static class InquiryVocabularies
{
    public static readonly string[] SyntheticCatalogIds =
        ["listing-1", "listing-2", "listing-3", "listing-4", "listing-5"];

    public static readonly string[] RequestFields =
        [InquiryLimits.FieldListingId, InquiryLimits.FieldMessage, InquiryLimits.FieldConsent];

    // Closed-request classification: contact/identity keys are never accepted,
    // echoed, logged or stored. Their values must never reach a validator message.
    public static readonly string[] PrivateFields =
    [
        "buyerName", "buyerPhone", "buyerEmail", "buyerContact", "phone", "email", "address",
        "contactDetails", "aadhaar", "aadhaarNumber", "pan", "panNumber",
        "sellerContact", "sellerPhone", "sellerEmail",
    ];

    // No request field may request persistence, transmission or provider delivery.
    public static readonly string[] MutationFields =
    [
        "persist", "save", "send", "submit", "notify", "publish", "store", "write",
        "queue", "transmit", "deliver",
    ];

    public static readonly string[] ReciprocalStates =
        [InquiryLimits.ReciprocalConsentRequired, InquiryLimits.ReciprocalAwaitingSeller];

    // Preview-only mobile fixture refinements, never a claimed introduction.
    public static readonly string[] MobileFixtureStates =
        ["not_requested", "pending", "declined", "revoked"];

    public static readonly string[] Outcomes =
        [InquiryLimits.PreviewValidated, InquiryLimits.Rejected];
}

// Client-safe validation error: code and field name only, never the rejected value.
public sealed record InquiryEvaluationError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

// Lengths are UTF-16 code units, matching the accepted web validator: both raw
// and trimmed lengths are measured and either over-limit value is rejected.
public sealed record InquiryMessageEvaluation(
    string LengthUnit,
    int LengthCharacters,
    int TrimmedLengthCharacters,
    int MaxLengthCharacters,
    int RemainingCharacters,
    bool TrimmedNonEmpty,
    bool ContentRejected);

public sealed record InquiryListingCheck(string ListingId, bool InSyntheticCatalog, string? SourceFixtureId);

public sealed record InquiryDraftPreview(string ListingId, string Message, bool ConsentToShareContact);

// Mutual-consent boundary. A normalized valid draft never discloses seller contact
// or initiates an introduction; only an eligible buyer opt-in changes the state.
public sealed record ReciprocalIntroduction(
    string State,
    string Notice,
    bool MutualConsentRequired,
    bool SellerContactDisclosed,
    bool SellerResponseGuaranteed,
    bool IntroductionInitiated)
{
    public static ReciprocalIntroduction For(bool eligible) => eligible
        ? new(
            InquiryLimits.ReciprocalAwaitingSeller,
            InquiryLimits.AwaitingSellerNotice,
            true, false, false, false)
        : new(
            InquiryLimits.ReciprocalConsentRequired,
            InquiryLimits.ConsentRequiredNotice,
            true, false, false, false);
}

// Honest unavailable disclosure: even a fully valid draft sends nothing.
public sealed record LiveSubmissionDisclosure(
    string Status,
    string Reason,
    string MobilePreviewReason,
    bool NetworkCallMade,
    bool MessageSent,
    bool ContactDetailsShared,
    bool SellerContactDisclosed,
    bool LocaleSelectionUnlocksDelivery)
{
    public static LiveSubmissionDisclosure Unavailable() => new(
        InquiryLimits.LiveSubmissionUnavailable,
        InquiryLimits.UnavailableReason,
        InquiryLimits.MobilePreviewReason,
        false, false, false, false, false);
}

public sealed record InquiryBoundary(
    bool Stateless,
    bool Persisted,
    bool MessageQueueWrite,
    bool TelephonyOrProviderCall,
    bool PiiLogged,
    bool ContactHarvested,
    bool RuntimeEndpointInThisSlice)
{
    public static InquiryBoundary Synthetic() => new(true, false, false, false, false, false, false);
}

public sealed record InquiryProvenance(
    string Kind,
    bool NotLive,
    bool NoSourceRightsClaim,
    bool NoTitleOrOwnershipClaim,
    bool NoContactHarvesting,
    string? SourceFixtureId,
    string Statement)
{
    public static InquiryProvenance Synthetic(string? sourceFixtureId) => new(
        InquiryLimits.SyntheticProvenanceKind, true, true, true, true, sourceFixtureId,
        InquiryLimits.ProvenanceStatement);
}

public sealed record InquiryValidationResult(
    bool Valid,
    IReadOnlyList<InquiryEvaluationError> Errors,
    InquiryMessageEvaluation MessageEvaluation,
    ReciprocalIntroduction ReciprocalIntroduction,
    InquiryDraftPreview? Preview)
{
    public string Outcome => Valid ? InquiryLimits.PreviewValidated : InquiryLimits.Rejected;

    public static InquiryValidationResult Accepted(
        InquiryMessageEvaluation evaluation,
        ReciprocalIntroduction reciprocal,
        InquiryDraftPreview preview) =>
        new(true, Array.Empty<InquiryEvaluationError>(), evaluation, reciprocal, preview);

    public static InquiryValidationResult Denied(
        IReadOnlyList<InquiryEvaluationError> errors,
        InquiryMessageEvaluation evaluation,
        ReciprocalIntroduction reciprocal) =>
        new(false, errors, evaluation, reciprocal, null);
}
