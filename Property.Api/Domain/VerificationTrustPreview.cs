namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic verification
// trust preview (accepted NET051 contract, implemented by MHP-NET-052). No
// transport, identity, HTTP, EF, provider or persistence type belongs here. No
// title, ownership, litigation-clearance, encumbrance or market-value conclusion
// is derived: every projection stays a bounded synthetic disclosure.

public static class VerificationTrustLimits
{
    public const string Contract = "property-verification-trust-preview";
    public const string ContractStory = "MHP-NET-051";

    public const int MaxListingIdLength = 64;
    public const int MaxBodyBytes = 16384;
    public const int MaxScopeLength = 240;
    public const int MaxExtractKindLength = 120;
    public const int MaxTimestampLength = 40;

    public const string OutcomeEvaluated = "PREVIEW_EVALUATED";
    public const string OutcomeUnavailable = "UNAVAILABLE_COVERAGE";

    public const string RegistryUnavailable = "UNAVAILABLE";
    public const string RegistryZeroRecorded = "ZERO_RECORDED";
    public const string RegistryRecordedCount = "RECORDED_COUNT";

    public const string CourtNoMatchesFound = "NoMatchesFound";
    public const string CourtNotAssessed = "NotAssessed";
    public const string CourtUnavailable = "Unavailable";

    public const string RorExtractMatched = "ExtractMatched";
    public const string RorNotAssessed = "NotAssessed";
    public const string RorUnavailable = "Unavailable";

    public const string EntitlementServerLocked = "server-locked";
    public const string CanonicalVocabularyWeb = "web";
    public const string CanonicalVocabularyMobile = "mobile";

    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";
    public const string ProvenanceStatement =
        "Every evaluation or summary produced by any later implementation of this contract must carry " +
        "explicit synthetic provenance. Missing or unavailable registry coverage is reported as " +
        "UNAVAILABLE with a null count, never as zero.";

    public const string FieldRequest = "request";
    public const string FieldListingId = "listingId";
    public const string FieldVocabulary = "vocabulary";
    public const string FieldRegistryCoverage = "registryCoverage";
    public const string FieldCourtCheck = "courtCheck";
    public const string FieldRorExtract = "rorExtract";
    public const string FieldQuery = "query";
}

// Verbatim English canonical copy from the accepted NET051 contract and its
// accepted web/mobile inspection sources. No client-supplied text is reused.
public static class VerificationTrustNotices
{
    public const string CountUnavailable = "Unavailable";
    public const string CountZero = "0 recorded transactions (covered synthetic period)";

    public const string RegistryZero =
        "Zero transactions were recorded within this covered synthetic period. Zero recorded " +
        "transactions is distinct from unavailable registry coverage, and asking price, registered " +
        "consideration, and ASR guidance remain separate.";
    public const string RegistryUnavailableNotice =
        "Registry transaction coverage is unavailable for this scope. Missing coverage is never " +
        "shown as 0 recorded transactions, and asking price, registered consideration, and ASR " +
        "guidance remain separate.";
    public const string RegistryRecorded =
        "Synthetic registry transaction sample count only; asking price, registered consideration, " +
        "and ASR guidance remain separate.";

    public const string CourtNoMatches =
        "No court records matched this synthetic query scope. Zero matches does not confirm absence " +
        "of litigation, pending disputes, or unindexed filings.";
    public const string CourtNotAssessed =
        "Court records have not been assessed for this listing. Absence of checks does not imply " +
        "litigation clearance.";
    public const string CourtUnavailable =
        "Court record lookup is currently unavailable. Unavailable coverage does not imply absence " +
        "of litigation.";

    public const string RorMatched =
        "A Record of Rights (7/12 or property card) extract reflects revenue mutation entries only. " +
        "An RoR extract alone is not clean title, verified ownership, or encumbrance clearance.";
    public const string RorNotAssessed =
        "Record of Rights (RoR) extracts have not been assessed for this listing. Unassessed records " +
        "do not imply verified ownership or clean title.";
    public const string RorUnavailable =
        "Record of Rights (RoR) extract coverage is currently unavailable. Unavailable revenue records " +
        "do not establish ownership or title status.";

    public const string Entitlement =
        "Paid intelligence and comparative valuation modules are governed by server session and " +
        "durable app grants. Client URL parameters, browser storage, and x-app-slug headers never " +
        "unlock restricted intelligence.";
}

// Closed code set from constraints.errorCodes. Transport-only codes are defined
// here for contract parity but are not emitted by this pure validation slice
// unless the accepted request shape requires them.
public static class VerificationTrustErrorCodes
{
    public const string InvalidJson = "INVALID_JSON";
    public const string InvalidPayloadSize = "INVALID_PAYLOAD_SIZE";
    public const string InvalidListingId = "INVALID_LISTING_ID";
    public const string UnknownListingId = "UNKNOWN_LISTING_ID";
    public const string InvalidVocabulary = "INVALID_VOCABULARY";
    public const string InvalidRegistryState = "INVALID_REGISTRY_STATE";
    public const string InvalidRegistryCount = "INVALID_REGISTRY_COUNT";
    public const string InvalidRegistryScope = "INVALID_REGISTRY_SCOPE";
    public const string InvalidCourtState = "INVALID_COURT_STATE";
    public const string InvalidRorState = "INVALID_ROR_STATE";
    public const string InvalidRorExtractKind = "INVALID_ROR_EXTRACT_KIND";
    public const string UnknownFieldsPresent = "UNKNOWN_FIELDS_PRESENT";
    public const string PrivateFieldsPresent = "PRIVATE_FIELDS_PRESENT";
    public const string MutationFieldsPresent = "MUTATION_FIELDS_PRESENT";
    public const string EntitlementDenied = "ENTITLEMENT_DENIED";

    public static readonly string[] All =
    [
        InvalidJson, InvalidPayloadSize, InvalidListingId, UnknownListingId, InvalidVocabulary,
        InvalidRegistryState, InvalidRegistryCount, InvalidRegistryScope, InvalidCourtState,
        InvalidRorState, InvalidRorExtractKind, UnknownFieldsPresent, PrivateFieldsPresent,
        MutationFieldsPresent, EntitlementDenied,
    ];

    // Bounded client-safe text only. No rejected value, private detail, stack
    // text, source path or hostile marker is ever echoed into a message.
    public static readonly IReadOnlyDictionary<string, string> ClientMessages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [InvalidJson] = "Request body is not valid JSON.",
            [InvalidPayloadSize] = "Request body exceeds the supported size limit.",
            [InvalidListingId] = "Listing identifier is malformed.",
            [UnknownListingId] = "The requested listing identifier is not available in this preview.",
            [InvalidVocabulary] = "Vocabulary is not supported by this preview.",
            [InvalidRegistryState] = "Registry coverage state is not supported by this preview.",
            [InvalidRegistryCount] = "Registry transaction count must be a non-negative integer, or null when coverage is unavailable.",
            [InvalidRegistryScope] = "Registry scope is outside the accepted bounded synthetic label.",
            [InvalidCourtState] = "Court check state is not supported by this preview.",
            [InvalidRorState] = "Record of Rights extract state is not supported by this preview.",
            [InvalidRorExtractKind] = "Record of Rights extract kind is outside the accepted bounded synthetic label.",
            [UnknownFieldsPresent] = "Request contains a field outside the accepted verification envelope.",
            [PrivateFieldsPresent] = "Private contact, identity or title fields are not accepted by this preview.",
            [MutationFieldsPresent] = "Mutation, false-claim or entitlement fields are not accepted by this preview.",
            [EntitlementDenied] = "Paid intelligence is not available in this preview.",
        };
}

public static class VerificationVocabularies
{
    public static readonly string[] ViewVocabularies =
        [VerificationTrustLimits.CanonicalVocabularyWeb, VerificationTrustLimits.CanonicalVocabularyMobile];
    public static readonly string[] RegistryCoverageStates =
        [VerificationTrustLimits.RegistryUnavailable, VerificationTrustLimits.RegistryZeroRecorded, VerificationTrustLimits.RegistryRecordedCount];
    public static readonly string[] CourtCheckStates =
        [VerificationTrustLimits.CourtNoMatchesFound, VerificationTrustLimits.CourtNotAssessed, VerificationTrustLimits.CourtUnavailable];
    public static readonly string[] RorExtractStates =
        [VerificationTrustLimits.RorExtractMatched, VerificationTrustLimits.RorNotAssessed, VerificationTrustLimits.RorUnavailable];
    public static readonly string[] EntitlementStates =
        [VerificationTrustLimits.EntitlementServerLocked, "simulated-preview", "revoked", "unavailable"];
    public static readonly string[] Outcomes =
        [VerificationTrustLimits.OutcomeEvaluated, VerificationTrustLimits.OutcomeUnavailable];

    public static readonly string[] RequestFields =
        [VerificationTrustLimits.FieldListingId, VerificationTrustLimits.FieldVocabulary,
         VerificationTrustLimits.FieldRegistryCoverage, VerificationTrustLimits.FieldCourtCheck,
         VerificationTrustLimits.FieldRorExtract];
    public static readonly string[] SummaryQueryFields = [VerificationTrustLimits.FieldVocabulary];
    public static readonly string[] SummaryEnvelopeFields =
        [VerificationTrustLimits.FieldListingId, VerificationTrustLimits.FieldQuery];

    // Exact closed deny-lists from constraints.closedEnvelope.
    public static readonly string[] PrivateFields =
        ["ownerPhone", "ownerEmail", "ownerName", "governmentId", "aadhaar", "pan",
         "directContactAddress", "sellerContact", "contactPhone", "contactEmail"];
    public static readonly string[] MutationFields =
        ["titleVerified", "cleanTitle", "marketableTitle", "litigationCleared", "courtClearance",
         "litigationFree", "encumbranceFree", "ownershipConfirmed", "verifiedOwnership",
         "grantEntitlement", "bypassEntitlement", "canViewPaidIntelligence", "entitlement",
         "permissions", "role", "userId", "principal", "x-entitlement"];

    public static readonly string[] KnownSyntheticListingIds =
        ["listing-1", "listing-2", "listing-3", "fixture-pune-flat-01", "fixture-pune-office-02"];
    public static readonly string[] LegalDisclaimerIds =
        ["LD-01", "LD-02", "LD-03", "LD-04", "LD-05", "LD-06", "LD-07"];
}

// Client-safe validation error: closed code, field and bounded message only.
public sealed record VerificationEvaluationError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

// Normalized registry projection. UNAVAILABLE always carries a null count and
// the 'Unavailable' label regardless of any client-supplied count.
public sealed record VerificationRegistryCoverage(
    string State, long? RecordedTransactions, string CountLabel, string Scope, string Notice);

public sealed record VerificationCourtCheck(
    string State, string Scope, string? CheckedAt, string BoundaryNotice);

public sealed record VerificationRorExtract(
    string State, string ExtractKind, string Scope, string? CheckedAt, string BoundaryNotice);

public sealed record VerificationEntitlement(string State, bool CanViewPaidIntelligence, string Notice)
{
    public static VerificationEntitlement Synthetic() => new(
        VerificationTrustLimits.EntitlementServerLocked, false, VerificationTrustNotices.Entitlement);
}

public sealed record VerificationProvenance(
    string Kind,
    bool NotLive,
    bool NoSourceRightsClaim,
    bool NoTitleOrOwnershipClaim,
    bool NoLitigationClearanceClaim,
    bool NoCourtSearchExhaustivenessClaim,
    bool NoRoRAsTitleClaim,
    string Statement,
    string? SourceFixtureId)
{
    public static VerificationProvenance Synthetic(string? sourceFixtureId) => new(
        VerificationTrustLimits.SyntheticProvenanceKind, true, true, true, true, true, true,
        VerificationTrustLimits.ProvenanceStatement, sourceFixtureId);
}

public sealed record VerificationTrustPreview(
    string ListingId,
    string Outcome,
    VerificationRegistryCoverage RegistryTransactions,
    VerificationCourtCheck CourtCheck,
    VerificationRorExtract RorExtract,
    VerificationEntitlement Entitlement,
    IReadOnlyList<string> LegalDisclaimers,
    VerificationProvenance Provenance);

public sealed record VerificationSummary(
    string ListingId,
    VerificationRegistryCoverage RegistryTransactions,
    VerificationCourtCheck CourtCheck,
    VerificationRorExtract RorExtract,
    IReadOnlyList<string> LegalDisclaimers,
    VerificationProvenance Provenance);

public sealed record VerificationSummaryQuery(string ListingId, string? Vocabulary);

public sealed record VerificationTrustBoundary(
    bool Stateless,
    bool Persisted,
    bool RuntimeEndpointInThisSlice,
    bool ProviderCall,
    bool PiiLogged,
    bool ExternalNetworkCall)
{
    public static VerificationTrustBoundary Synthetic() => new(true, false, false, false, false, false);
}

public sealed record VerificationValidationResult(
    bool Valid,
    IReadOnlyList<VerificationEvaluationError> Errors,
    VerificationTrustPreview? Preview,
    VerificationSummaryQuery? SummaryQuery)
{
    public static VerificationValidationResult Evaluated(VerificationTrustPreview preview) =>
        new(true, Array.Empty<VerificationEvaluationError>(), preview, null);

    public static VerificationValidationResult SummaryAccepted(VerificationSummaryQuery query) =>
        new(true, Array.Empty<VerificationEvaluationError>(), null, query);

    public static VerificationValidationResult Denied(IReadOnlyList<VerificationEvaluationError> errors) =>
        new(false, errors, null, null);
}
