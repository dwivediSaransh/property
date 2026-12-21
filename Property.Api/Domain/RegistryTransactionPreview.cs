using System.Text.RegularExpressions;

namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic registered
// deed index (Index II), encumbrance certificate and sub-registrar transaction
// preview (accepted NET061 contract, implemented by MHP-NET-062). No transport,
// identity, HTTP, EF, provider or persistence type belongs here. Every value is
// a bounded synthetic preview marker: no title, ownership, litigation,
// government certification or source-rights conclusion is derived.
public static class RegistryTransactionLimits
{
    public const string Contract = "property-registry-transaction-preview";
    public const string ContractStory = "MHP-NET-061";

    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";

    public const string OperationTransactions = "GET_REGISTRY_TRANSACTIONS";
    public const string OperationEncumbrance = "GET_ENCUMBRANCE_CERTIFICATE";

    // Closed vocabularies from the accepted NET061 contract.
    public const string CoverageRecorded = "RECORDED_COUNT";
    public const string CoverageZero = "ZERO_RECORDED";
    public const string CoverageUnavailable = "UNAVAILABLE";

    public const string EcComplete = "COMPLETE";
    public const string EcPartial = "PARTIAL";
    public const string EcNotAvailable = "NOT_AVAILABLE";

    public const string StatusNil = "NIL_ENCUMBRANCE";
    public const string StatusMortgage = "ACTIVE_MORTGAGE";
    public const string StatusCharge = "CHARGE_REGISTERED";
    public const string StatusUnavailable = "RECORD_UNAVAILABLE";

    public const string DeedSale = "SALE_DEED";
    public const string DeedMortgage = "MORTGAGE_DEED";
    public const string DeedRelease = "RELEASE_DEED";
    public const string DeedLease = "LEASE_DEED";
    public const string DeedCharge = "CHARGE_DEED";

    public const string PartyExecutant = "EXECUTANT";
    public const string PartyClaimant = "CLAIMANT";
    public const string PartyChargeHolder = "CHARGE_HOLDER";

    public const string ConsiderationDisclosed = "DISCLOSED";
    public const string ConsiderationUnavailable = "UNAVAILABLE";
    public const string ConsiderationSuppressed = "SUPPRESSED";
    public const string ConsiderationCurrency = "INR";
    public const string ConsiderationPurpose = "REGISTERED_CONSIDERATION";

    public const string ShapeCircle = "circle";
    public const string ShapeTriangle = "triangle";
    public const string ShapeSquare = "square";
    public const string ShapeQuestion = "question";

    public const string SourceRightsNotApproved = "NOT_APPROVED";
    public const string ReviewStatusEnglish = "canonical-english";
    public const string ReviewStatusMarathi = "draft-pending-human-linguistic-and-legal-review";

    // Bounded boundaries for untrusted scalar input. The HTTP slice must also
    // enforce a body/query size limit before decoding; oversized values never
    // reach a fixture lookup and are never echoed.
    public const int MaxListingIdLength = 64;
    public const int MaxTextLength = 128;
    public const int MaxUnknownFields = 32;

    public const string FieldRequest = "request";
    public const string FieldListingId = "listingId";
    public const string FieldLang = "lang";

    public static readonly string[] SupportedLocales = [LocaleEnglish, LocaleMarathi];
    public const string LocaleEnglish = "en";
    public const string LocaleMarathi = "mr";

    public static readonly string[] CoverageStates = [CoverageRecorded, CoverageZero, CoverageUnavailable];
    public static readonly string[] EcCoverages = [EcComplete, EcPartial, EcNotAvailable];
    public static readonly string[] EncumbranceStatuses =
        [StatusNil, StatusMortgage, StatusCharge, StatusUnavailable];
    public static readonly string[] DeedTypes =
        [DeedSale, DeedMortgage, DeedRelease, DeedLease, DeedCharge];
    public static readonly string[] PartyRoles = [PartyExecutant, PartyClaimant, PartyChargeHolder];
    public static readonly string[] ConsiderationAvailabilities =
        [ConsiderationDisclosed, ConsiderationUnavailable, ConsiderationSuppressed];
    public static readonly string[] IndicatorShapes =
        [ShapeCircle, ShapeTriangle, ShapeSquare, ShapeQuestion];

    public static readonly string[] AllowedFixtureIds =
        ["listing-1", "listing-2", "fixture-pune-flat-01", "fixture-pune-office-02"];

    public static readonly string[] PendingHumanGates =
        ["G04", "G07", "IGR_SOURCE_RIGHTS_REVIEW", "LEGAL_TITLE_REVIEW"];

    // Closed deny-list of fields that must never be accepted, echoed or used to
    // influence a synthetic projection. All such requests fail bounded.
    public static readonly string[] PrivateFields =
        ["ownerPhone", "ownerEmail", "ownerName", "governmentId", "aadhaar", "aadhaarNumber",
         "pan", "directContactAddress", "sellerContact", "contactPhone", "contactEmail",
         "password", "token", "accessToken", "refreshToken", "apiKey", "authorization", "otp",
         "unredactedPartyName"];

    public static readonly string[] MutationFields =
        ["titleVerified", "verifiedOwnership", "clearTitle", "noLitigation", "governmentCertified",
         "legalOpinion", "grantEntitlement", "bypassEntitlement", "canViewPaidIntelligence",
         "entitlement", "permissions", "role", "userId", "principal", "isAdmin", "approved", "verified"];

    public static readonly string[] ForbiddenResponseFields =
        ["titleVerified", "verifiedOwnership", "clearTitle", "noLitigation", "governmentCertified",
         "legalOpinion", "ownerPhone", "ownerEmail", "governmentId", "aadhaar", "pan",
         "directContactAddress", "unredactedPartyName"];

    // Verbatim bounded legal copy from the accepted NET061 contract. These are
    // informational notices only and never certify title or source rights.
    public const string IgrNotice =
        "Maharashtra IGR / e-Search information shown here is an informational synthetic notice only. e-Search outputs and public index extracts are subject to source coverage, lag and access conditions; they are not certified copies, not legal opinions and not guarantees of title.";
    public const string NoTitleGuarantee =
        "The platform provides no title guarantee, ownership verification, litigation clearance or marketable-title certification. Independent legal title search, Sub-Registrar deed search and qualified counsel review remain indispensable.";
    public const string LawfulInspectionNotice =
        "Any future public-register inspection must be lawful (including Registration Act 1908 s.57 for Book I/II indexes) and must suppress personal contact details and identity numbers under applicable data-protection law including DPDP Act 2023.";
    public const string NoResultIsNotNoEncumbrance =
        "No matching EC/deed result in a narrow synthetic window does not mean no encumbrance, no dispute or no unindexed filing.";
    public const string RevenueRecordNotice =
        "Record of Rights (7/12, 8A, property card) and mutation entries are fiscal revenue records; they neither create nor extinguish title and do not certify freedom from encumbrance.";
    public const string UnavailableNotice =
        "Unavailable, stale or suppressed records fail closed to RECORD_UNAVAILABLE/UNAVAILABLE and are never represented as nil, zero or verified.";
    public const string SyntheticOnlyNotice =
        "All SRO names, document numbers, dates, amounts and certificate numbers in this contract are synthetic fixtures with no live government connection.";

    public const string ZeroCountLabel = "0 recorded transactions (covered synthetic period)";
    public const string ZeroNotice =
        "Zero transactions were recorded within this covered synthetic period. Zero recorded transactions is distinct from unavailable registry coverage, and asking price, registered consideration, and ASR guidance remain separate.";
    public const string UnavailableCountLabel = "Unavailable";
    public const string UnavailableCoverageNotice =
        "Registry transaction coverage is unavailable for this scope. Missing coverage is never shown as 0 recorded transactions, and asking price, registered consideration, and ASR guidance remain separate.";

    public static string ReviewStatus(string locale) =>
        locale == LocaleMarathi ? ReviewStatusMarathi : ReviewStatusEnglish;
}

// Closed code set from the accepted NET061 constraints section. Messages are
// constant client-safe copy; no rejected value or diagnostic detail is echoed.
public static class RegistryTransactionErrorCodes
{
    public const string InvalidListingId = "INVALID_LISTING_ID";
    public const string UnknownListingId = "UNKNOWN_LISTING_ID";
    public const string InvalidLocale = "INVALID_LOCALE";
    public const string InvalidQuery = "INVALID_QUERY";
    public const string InvalidJson = "INVALID_JSON";
    public const string InvalidPayloadSize = "INVALID_PAYLOAD_SIZE";
    public const string UnknownFieldsPresent = "UNKNOWN_FIELDS_PRESENT";
    public const string PrivateFieldsPresent = "PRIVATE_FIELDS_PRESENT";
    public const string MutationFieldsPresent = "MUTATION_FIELDS_PRESENT";
    public const string SourceRightsDenied = "SOURCE_RIGHTS_DENIED";

    public static readonly string[] All =
        [InvalidListingId, UnknownListingId, InvalidLocale, InvalidQuery, InvalidJson,
         InvalidPayloadSize, UnknownFieldsPresent, PrivateFieldsPresent, MutationFieldsPresent,
         SourceRightsDenied];

    public static readonly IReadOnlyDictionary<string, string> ClientMessages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [InvalidListingId] = "Listing identifier is malformed or unsupported.",
            [UnknownListingId] = "Listing identifier is not recognised by this preview.",
            [InvalidLocale] = "Locale is not supported by this preview.",
            [InvalidQuery] = "Request contains a field or value outside the accepted preview envelope.",
            [InvalidJson] = "Request body is not well-formed JSON.",
            [InvalidPayloadSize] = "Request exceeds the supported bounded size limit.",
            [UnknownFieldsPresent] = "Request contains a field outside the accepted preview envelope.",
            [PrivateFieldsPresent] = "Request contains a private field that is never accepted.",
            [MutationFieldsPresent] = "Request contains a field that cannot be asserted by this preview.",
            [SourceRightsDenied] = "Licensed, certified or government-verified data cannot be asserted by this preview.",
        };
}

public sealed record RegistryTransactionError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

public sealed record RegistryTransactionProvenance(
    string Kind, bool NotLive, bool SourceRightsApproved, string Statement)
{
    public static RegistryTransactionProvenance Synthetic() => new(
        RegistryTransactionLimits.SyntheticProvenanceKind, true, false,
        "Synthetic preview only: no live Sub-Registrar, IGR/e-Search, certified record, title opinion or legal clearance.");
}

// All party names are role labels, never personal identifiers.
public sealed record RegistryParty(string Role, string DisplayName);

public sealed record RegisteredConsideration(
    long? Amount, string Currency, string Purpose, string Availability, string Notice)
{
    public static RegisteredConsideration Disclosed(long amount) => new(
        amount, RegistryTransactionLimits.ConsiderationCurrency,
        RegistryTransactionLimits.ConsiderationPurpose, RegistryTransactionLimits.ConsiderationDisclosed,
        "Synthetic registered consideration only; separate from asking price and ASR guidance.");

    public static RegisteredConsideration Unavailable(string notice) => new(
        null, RegistryTransactionLimits.ConsiderationCurrency,
        RegistryTransactionLimits.ConsiderationPurpose, RegistryTransactionLimits.ConsiderationUnavailable,
        notice);
}

public sealed record IndexIiDeedEntry(
    string DeedId,
    string DocumentNumber,
    string RegistrationDate,
    string DeedType,
    RegisteredConsideration Consideration,
    IReadOnlyList<RegistryParty> Parties,
    string PropertyReference,
    string SroCode,
    string SourceLabel);

// Non-color accessibility indicator: color is never the sole status carrier.
public sealed record EncumbranceIndicator(
    string Symbol, string Shape, string TextLabel, string AriaLabel, bool ColorAlone)
{
    public bool IsClientSafe =>
        !ColorAlone
        && RegistryTransactionLimits.IndicatorShapes.Contains(Shape, StringComparer.Ordinal)
        && !AriaLabel.Contains("clear title", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("verified ownership", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("no litigation", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("title guaranteed", StringComparison.OrdinalIgnoreCase);
}

// Catalog entries are the verbatim accepted NET061 indicator/explanation copy.
public sealed record EncumbranceStatusDefinition(
    string Status, EncumbranceIndicator Indicator, string Explanation, string[] AllowedCoverage);

public static class EncumbranceIndicators
{
    public static readonly IReadOnlyDictionary<string, EncumbranceStatusDefinition> Catalog =
        new Dictionary<string, EncumbranceStatusDefinition>(StringComparer.Ordinal)
        {
            [RegistryTransactionLimits.StatusNil] = new(
                RegistryTransactionLimits.StatusNil,
                new EncumbranceIndicator("NIL", RegistryTransactionLimits.ShapeCircle,
                    "No EC entry in covered window",
                    "Encumbrance status: no entry found in the covered synthetic window; this is not a title guarantee.",
                    false),
                "No encumbrance entry was found in the covered synthetic EC window only. It does not establish clean title, absence of unindexed charges or freedom from litigation.",
                [RegistryTransactionLimits.EcComplete]),
            [RegistryTransactionLimits.StatusMortgage] = new(
                RegistryTransactionLimits.StatusMortgage,
                new EncumbranceIndicator("MORT", RegistryTransactionLimits.ShapeTriangle,
                    "Mortgage entry recorded",
                    "Encumbrance status: a mortgage entry is recorded in the covered synthetic window.",
                    false),
                "A synthetic mortgage observation is recorded with its own deed id and date. No discharge is inferred without an explicit release record.",
                [RegistryTransactionLimits.EcComplete, RegistryTransactionLimits.EcPartial]),
            [RegistryTransactionLimits.StatusCharge] = new(
                RegistryTransactionLimits.StatusCharge,
                new EncumbranceIndicator("CHG", RegistryTransactionLimits.ShapeSquare,
                    "Charge registered",
                    "Encumbrance status: a registered charge is present in the covered synthetic window.",
                    false),
                "A synthetic registered charge entry is present. The platform does not certify its discharge, priority or enforceability.",
                [RegistryTransactionLimits.EcComplete, RegistryTransactionLimits.EcPartial]),
            [RegistryTransactionLimits.StatusUnavailable] = new(
                RegistryTransactionLimits.StatusUnavailable,
                new EncumbranceIndicator("NA", RegistryTransactionLimits.ShapeQuestion,
                    "EC record unavailable",
                    "Encumbrance status: record unavailable; no conclusion can be drawn from missing data.",
                    false),
                "The covered synthetic EC source is unavailable, partial or offline. Missing, stale or suppressed records are never rendered as nil encumbrance or zero.",
                [RegistryTransactionLimits.EcNotAvailable, RegistryTransactionLimits.EcPartial]),
        };

    // Fail closed: NIL_ENCUMBRANCE requires COMPLETE coverage; missing/partial
    // source never becomes nil, zero or a title conclusion.
    public static EncumbranceStatusDefinition Resolve(string? status, string? coverage)
    {
        var key = status is not null && Catalog.ContainsKey(status) ? status : RegistryTransactionLimits.StatusUnavailable;
        var definition = Catalog[key];
        if (coverage is null || !definition.AllowedCoverage.Contains(coverage, StringComparer.Ordinal))
            return Catalog[RegistryTransactionLimits.StatusUnavailable];
        return definition;
    }
}

public sealed record SroJurisdiction(
    string SroCode, string SroOfficeName, string District, string Taluka, string State,
    string Book, string JurisdictionNotice, string SourceRightsStatus);

public static class SroFixtures
{
    public static readonly IReadOnlyList<SroJurisdiction> All =
    [
        new("SRO-PUNE-HAVELI-01", "Haveli Sub-Registrar Office No. 1 (synthetic)", "Pune", "Haveli",
            "Maharashtra", "Book I / Index II (synthetic)",
            "Synthetic jurisdiction slot only; no live Sub-Registrar or IGR connection.",
            RegistryTransactionLimits.SourceRightsNotApproved),
        new("SRO-PUNE-MULSHI-02", "Mulshi Taluka Joint Sub-Registrar (synthetic)", "Pune", "Mulshi",
            "Maharashtra", "Book I / Index II (synthetic)",
            "Synthetic fixture; incomplete digitisation is represented as PARTIAL coverage, never as zero entries.",
            RegistryTransactionLimits.SourceRightsNotApproved),
        new("SRO-PUNE-CITY-03", "Pune City Sub-Registrar Office No. 3 (synthetic)", "Pune", "Pune City",
            "Maharashtra", "Book I / Index II (synthetic)",
            "Synthetic fixture; confidentiality-restricted slots must fail closed to RECORD_UNAVAILABLE.",
            RegistryTransactionLimits.SourceRightsNotApproved),
    ];

    public static SroJurisdiction? ByCode(string? code) =>
        code is null ? null : All.FirstOrDefault(item => item.SroCode == code);
}

public sealed record RegistryCoverage(
    string State, string CountLabel, string Notice, int? RecordedTransactions,
    string? WindowFrom, string? WindowTo, string AsOf);

public static class RegistryCoverageFormatter
{
    // Non-coercion: a null, negative or non-finite count forces UNAVAILABLE.
    // ZERO_RECORDED is emitted only for a covered window with an exact zero.
    public static RegistryCoverage Format(string declaredState, int? recorded, string? from = null, string? to = null)
    {
        var asOf = "2026-11-25T00:00:00.000Z";
        if (recorded is null || recorded < 0)
            return new RegistryCoverage(RegistryTransactionLimits.CoverageUnavailable,
                RegistryTransactionLimits.UnavailableCountLabel,
                RegistryTransactionLimits.UnavailableCoverageNotice, null, null, null, asOf);

        if (recorded == 0 && declaredState == RegistryTransactionLimits.CoverageZero)
            return new RegistryCoverage(RegistryTransactionLimits.CoverageZero,
                RegistryTransactionLimits.ZeroCountLabel, RegistryTransactionLimits.ZeroNotice,
                0, from, to, asOf);

        return new RegistryCoverage(RegistryTransactionLimits.CoverageRecorded,
            recorded.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)
            + " recorded transactions (synthetic sample)",
            "Synthetic registry transaction sample count only; asking price, registered consideration, and ASR guidance remain separate.",
            recorded, from, to, asOf);
    }
}

// Validated request produced only by the pure validator. A rejected request
// never yields a query, and the listing id is echoed only after it has passed
// the strict allow-list/pattern check.
public sealed record RegistryTransactionQuery(
    string ListingId, string Locale, string Operation, RegistryTransactionProvenance Provenance);

public sealed record RegistryTransactionValidationResult(
    bool Valid, IReadOnlyList<RegistryTransactionError> Errors, RegistryTransactionQuery? Query)
{
    public static RegistryTransactionValidationResult Accepted(RegistryTransactionQuery query) =>
        new(true, Array.Empty<RegistryTransactionError>(), query);

    public static RegistryTransactionValidationResult Denied(IReadOnlyList<RegistryTransactionError> errors) =>
        new(false, errors, null);
}
