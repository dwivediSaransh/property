namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic seller-draft
// validation preview (candidate NET046 contract, implemented by MHP-NET-047).
// No transport, identity, HTTP, EF or persistence types belong here. No money is
// computed: the expected price stays integer INR rupees and is never a market
// value, listing fee, registered consideration or title value.

public static class SellerLimits
{
    public const string Contract = "property-seller-draft-preview";
    public const string ContractStory = "MHP-NET-046";

    public const string Currency = "INR";
    public const string MoneyBaseUnit = "RUPEES";
    public const string ExpectedPriceUnit = "INR_RUPEES";
    public const string ExpectedPriceBasis = "NON_BINDING_EXPECTED_PRICE_BOUNDARY";
    public const long MinExpectedPriceRupees = 1;
    public const long MaxExpectedPriceRupees = 1_000_000_000_000;
    public const int MaxLocalityIdLength = 64;
    public const int MaxVillageNameLength = 120;

    public const string AcceptedOutcome = "ACCEPTED_FOR_SYNTHETIC_PREVIEW";
    public const string RejectedOutcome = "REJECTED";

    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";
    public const string ProvenanceStatement =
        "Synthetic local stateless preview only. Every response carries this provenance; no live listing, " +
        "registry, identity, contact, title or ownership source is queried. Declaration fields stay in memory " +
        "for the duration of the request and are not persisted. Missing or unavailable values are reported as " +
        "unavailable or rejected, never coerced to zero or to an arbitrary fixture.";

    public const string FieldRequest = "request";
    public const string FieldPropertyType = "propertyType";
    public const string FieldLocalityId = "localityId";
    public const string FieldVillageName = "villageName";
    public const string FieldSellerRole = "sellerRole";
    public const string FieldSharePhotos = "sharePhotos";
    public const string FieldConsent = "consentToShareContact";
    public const string FieldExpectedPrice = "expectedPrice";

    public const string RoleRequired = "role-required";
    public const string ConsentRequiredState = "consent-required";
    public const string DeclarationPreviewOnly = "declaration-preview-only";
    public const string ListingPublicationUnavailable = "UNAVAILABLE";
    public const string ListingPublicationReason = "FOUNDATION_ONLY";

    public const string OwnerDeclarantLabel = "Declared owner (unverified declaration)";
    public const string AuthorizedRepresentativeLabel = "Authorized representative (unverified declaration)";

    // Exact English canonical copy from the NET046 contract / accepted web catalog.
    public const string RoleRequiredNotice = "No seller role declared yet";
    public const string ConsentRequiredNotice =
        "Consent to share contact details for reciprocal introductions is required.";
    public const string DeclarationPreviewNotice =
        "Declaration preview only; no ownership, authority or title result is produced.";
    public const string OwnershipBoundaryNotice =
        "A seller role declaration and contact consent do not prove ownership or clean title.";
    public const string ZeroDocumentNotice =
        "Title, property, and identity document uploads are never required to list or preview, " +
        "and no file upload control is rendered.";
    public const string PriceBoundaryNotice =
        "Expected price is a non-binding indicative boundary in INR rupees. No listing fee, lock-in, " +
        "registered consideration, ASR/government rate, market median, title value or sale contract is derived.";
    public const string LivePublicationNotice =
        "Listing submissions are not open yet. Your seller role declaration stays in memory only " +
        "and does not prove ownership.";
    public const string LivePublicationMobileNotice =
        "Publishing is unavailable in preview mode. Live listing, market broadcasting, and native " +
        "verification gates remain pending.";
}

public static class SellerErrorCodes
{
    public const string InvalidPropertyType = "INVALID_PROPERTY_TYPE";
    public const string InvalidLocalityId = "INVALID_LOCALITY_ID";
    public const string InvalidVillageName = "INVALID_VILLAGE_NAME";
    public const string InvalidSellerRole = "INVALID_SELLER_ROLE";
    public const string ConsentRequired = "CONSENT_REQUIRED";
    public const string ExpectedPriceRequired = "INVALID_EXPECTED_PRICE_REQUIRED";
    public const string InvalidExpectedPrice = "INVALID_EXPECTED_PRICE";
    public const string ExpectedPriceTooLarge = "INVALID_EXPECTED_PRICE_TOO_LARGE";
    public const string HostileInputRejected = "HOSTILE_INPUT_REJECTED";
    public const string PrivateFieldsPresent = "PRIVATE_FIELDS_PRESENT";
    public const string MutationFieldsPresent = "MUTATION_FIELDS_PRESENT";
    public const string UnknownFieldsPresent = "UNKNOWN_FIELDS_PRESENT";

    // Closed accepted set from constraints.errorCodes. Transport-only codes from
    // later HTTP slices are deliberately not part of this pure validator set.
    public static readonly string[] All =
    [
        InvalidPropertyType, InvalidLocalityId, InvalidVillageName, InvalidSellerRole,
        ConsentRequired, ExpectedPriceRequired, InvalidExpectedPrice, ExpectedPriceTooLarge,
        HostileInputRejected, PrivateFieldsPresent, MutationFieldsPresent, UnknownFieldsPresent,
    ];

    // Bounded client-safe copy. No rejected value, private data, stack detail or
    // path is ever included. The three codes shown in NET046 response examples
    // use their exact canonical English text; the rest stay equally bounded.
    public static readonly IReadOnlyDictionary<string, string> ClientMessages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [InvalidPropertyType] = "Please select a valid property type.",
            [InvalidLocalityId] = "Locality identifier is invalid.",
            [InvalidVillageName] = "Village name is invalid.",
            [InvalidSellerRole] = "Please select a seller role declaration.",
            [ConsentRequired] = SellerLimits.ConsentRequiredNotice,
            [ExpectedPriceRequired] = "Expected price is required.",
            [InvalidExpectedPrice] = "Expected price must be a positive integer amount in INR rupees.",
            [ExpectedPriceTooLarge] = "Expected price exceeds the allowed preview boundary.",
            [HostileInputRejected] = "The request contains disallowed content and was rejected.",
            [PrivateFieldsPresent] = "Contact, identity, title or document fields are not accepted in local preview.",
            [MutationFieldsPresent] = "Mutation, publication or verification fields are not accepted in local preview.",
            [UnknownFieldsPresent] = "The request contains fields that are not accepted by this preview.",
        };
}

public static class SellerVocabularies
{
    public static readonly string[] PropertyTypes = ["flat-apartment", "agricultural-land"];
    public static readonly string[] SellerRoles = ["owner-declarant", "authorized-representative"];

    public static readonly IReadOnlyDictionary<string, string> RoleLabels =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["owner-declarant"] = SellerLimits.OwnerDeclarantLabel,
            ["authorized-representative"] = SellerLimits.AuthorizedRepresentativeLabel,
        };

    public static readonly string[] Outcomes =
        [SellerLimits.AcceptedOutcome, SellerLimits.RejectedOutcome];
    public static readonly string[] OwnershipBoundaryStates =
        [SellerLimits.RoleRequired, SellerLimits.ConsentRequiredState, SellerLimits.DeclarationPreviewOnly];
    public static readonly string[] ListingPublicationStates = [SellerLimits.ListingPublicationUnavailable];

    // Closed request envelope from operation.requestEnvelope.
    public static readonly string[] RequestFields =
    [
        SellerLimits.FieldPropertyType, SellerLimits.FieldLocalityId, SellerLimits.FieldVillageName,
        SellerLimits.FieldSellerRole, SellerLimits.FieldSharePhotos, SellerLimits.FieldConsent,
        SellerLimits.FieldExpectedPrice,
    ];
    public static readonly string[] RequiredFields =
    [
        SellerLimits.FieldPropertyType, SellerLimits.FieldLocalityId, SellerLimits.FieldSellerRole,
        SellerLimits.FieldConsent, SellerLimits.FieldExpectedPrice,
    ];
    public static readonly string[] OptionalFields =
        [SellerLimits.FieldVillageName, SellerLimits.FieldSharePhotos];

    // Closed-request classification: identity/contact/title keys are never
    // accepted, echoed, logged or stored; mutation keys are rejected before all
    // other unknown keys; any remaining key is unknown.
    public static readonly string[] PrivateFields =
    [
        "ownerPhone", "ownerEmail", "ownerName", "sellerContact", "governmentId",
        "directContactAddress", "titleDeed", "identityDocument", "propertyDocument", "documentUpload",
    ];
    public static readonly string[] MutationFields =
    [
        "publishListing", "persistDraft", "createListing", "uploadDocument", "verifyOwnership",
        "markTitleVerified", "sendContactIntro", "chargeListingFee", "setPriceOverride", "setRoleOverride",
    ];
}

// Client-safe validation error: code, field and bounded message only. The
// rejected value never reaches any of the three.
public sealed record SellerEvaluationError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

public sealed record SellerExpectedPrice(
    long AmountInr, string Currency, string Unit, string Basis);

public sealed record SellerOwnershipBoundary(string State, string RoleLabel, string Notice);

public sealed record SellerZeroDocumentGuarantee(
    bool DocumentsRequired, bool FileUploadControlRendered, string Notice);

public sealed record SellerListingPublication(
    string State, string Reason, bool NoPersistence, bool NoMarketBroadcast, string Notice);

// Normalized accepted preview. Computed only from validated fields; guarantees
// and notices are the exact accepted English copy, never seller-supplied text.
public sealed record SellerDraftPreview(
    string PropertyType,
    string LocalityId,
    string? VillageName,
    string SellerRole,
    string RoleLabel,
    bool SharePhotos,
    SellerExpectedPrice ExpectedPrice,
    string PriceBoundaryNotice,
    SellerOwnershipBoundary OwnershipBoundary,
    SellerZeroDocumentGuarantee ZeroDocumentGuarantee,
    SellerListingPublication LiveListingPublication);

public sealed record SellerProvenance(
    string Kind,
    bool NotLive,
    bool NoSourceRightsClaim,
    bool NoTitleOrOwnershipClaim,
    bool NoCleanTitleGuarantee,
    bool NoListingPublication,
    string? SourceFixtureId,
    string Statement)
{
    public static SellerProvenance Synthetic(string? sourceFixtureId) => new(
        SellerLimits.SyntheticProvenanceKind, true, true, true, true, true, sourceFixtureId,
        SellerLimits.ProvenanceStatement);
}

public sealed record SellerBoundary(
    bool Stateless,
    bool Persisted,
    bool FileUpload,
    bool MessageQueueWrite,
    bool ContactHarvested,
    bool LivePublication,
    bool RuntimeEndpointInThisSlice)
{
    public static SellerBoundary Synthetic() => new(true, false, false, false, false, false, false);
}

public sealed record SellerValidationResult(
    bool Valid,
    IReadOnlyList<SellerEvaluationError> Errors,
    SellerDraftPreview? Preview)
{
    public string Outcome => Valid ? SellerLimits.AcceptedOutcome : SellerLimits.RejectedOutcome;

    public static SellerValidationResult Accepted(SellerDraftPreview preview) =>
        new(true, Array.Empty<SellerEvaluationError>(), preview);

    public static SellerValidationResult Denied(IReadOnlyList<SellerEvaluationError> errors) =>
        new(false, errors, null);
}
