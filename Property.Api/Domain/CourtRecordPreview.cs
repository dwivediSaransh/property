using System.Text.RegularExpressions;

namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic Court Record
// (eCourts CNR / civil jurisdiction / interim stay) and revenue-tribunal preview
// defined by the accepted NET071 contract and implemented by MHP-NET-072.
// No transport, identity, HTTP, EF, provider or persistence type belongs here.
// Every value is a bounded synthetic preview marker: no litigation clearance,
// title, ownership, government certification or source-rights conclusion is
// derived from a match, a zero result or an unavailable result.
public static class CourtRecordLimits
{
    public const string Contract = "property-court-record-preview";
    public const string ContractStory = "MHP-NET-071";

    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";

    public const string OperationRecords = "GET_COURT_RECORDS";
    public const string OperationTribunals = "GET_COURT_TRIBUNALS";

    // Closed coverage states from the accepted contract. ZERO_MATCHES and
    // UNAVAILABLE are distinct and neither implies clean litigation.
    public const string CoverageRecorded = "RECORDED_MATCHES";
    public const string CoverageZero = "ZERO_MATCHES";
    public const string CoverageUnavailable = "UNAVAILABLE";

    // Closed case-classification catalog (CNR suit/appeal/DRT semantics only).
    public const string CaseCivilSuit = "CIVIL_SUIT";
    public const string CaseCivilAppeal = "CIVIL_APPEAL";
    public const string CaseExecution = "EXECUTION_PROCEEDING";
    public const string CaseDrtOriginal = "DRT_ORIGINAL_APPLICATION";
    public const string CaseDrtAppeal = "DRT_APPEAL";

    // Party identity is reduced to a closed anonymized role code.
    public const string RolePlaintiff = "PLAINTIFF_ROLE";
    public const string RoleDefendant = "DEFENDANT_ROLE";
    public const string RoleApplicant = "APPLICANT_ROLE";
    public const string RoleRespondent = "RESPONDENT_ROLE";

    // Interim stay is a procedural status, never litigation clearance.
    public const string StayActive = "ACTIVE_STAY";
    public const string StayNone = "NO_STAY_REPORTED";
    public const string StayUnavailable = "STAY_STATUS_UNAVAILABLE";

    public const string StagePleadings = "PLEADINGS";
    public const string StageAppealAdmission = "APPEAL_ADMISSION";
    public const string StageNotAssessed = "NOT_ASSESSED";

    public const string ShapeCircle = "circle";
    public const string ShapeTriangle = "triangle";
    public const string SymbolNoBadge = "hollow-ban-circle";
    public const string SymbolStayActive = "solid-exclamation-in-triangle";
    public const string SymbolStayNone = "solid-dash-in-circle";
    public const string SymbolStayUnavailable = "hollow-question-in-circle";

    public const string SourceRightsNotApproved = "NOT_APPROVED";
    public const string ReviewStatusEnglish = "canonical-english";
    public const string ReviewStatusMarathi = "draft-pending-human-linguistic-and-legal-review";

    // Bounded boundaries for untrusted scalar input. The HTTP slice must also
    // enforce a query size limit before decoding; oversized values never reach
    // a fixture lookup and are never echoed.
    public const int MaxListingIdLength = 64;
    public const int MaxTextLength = 128;
    public const int MaxUnknownFields = 32;
    public const int CnrLength = 17;
    public const string CnrPattern = "^[A-Z]{2}[A-Z0-9]{4}[0-9]{7}[0-9]{4}$";

    public const string FieldRequest = "request";
    public const string FieldListingId = "listingId";
    public const string FieldLang = "lang";

    public const string LocaleEnglish = "en";
    public const string LocaleMarathi = "mr";
    public static readonly string[] SupportedLocales = [LocaleEnglish, LocaleMarathi];

    public static readonly string[] CoverageStates = [CoverageRecorded, CoverageZero, CoverageUnavailable];
    public static readonly string[] CaseClassifications =
        [CaseCivilSuit, CaseCivilAppeal, CaseExecution, CaseDrtOriginal, CaseDrtAppeal];
    public static readonly string[] PartyRoleCodes = [RolePlaintiff, RoleDefendant, RoleApplicant, RoleRespondent];
    public static readonly string[] InterimStayCodes = [StayActive, StayNone, StayUnavailable];
    public static readonly string[] HearingStages = [StagePleadings, StageAppealAdmission, StageNotAssessed];
    public static readonly string[] IndicatorShapes = [ShapeCircle, ShapeTriangle];

    public static readonly string[] AllowedFixtureIds =
        ["court-pune-civil-142", "court-pcmc-civil-88", "court-pune-drt-27", "court-pcmc-zero-matches"];

    public static readonly string[] PendingHumanGates =
        ["G04", "G05", "G07", "ECOURTS_SOURCE_RIGHTS_REVIEW", "CERTIFIED_COURT_COPY_REVIEW",
         "ADVOCATE_TITLE_CERTIFICATE_REVIEW", "LEGAL_TITLE_REVIEW", "MR_LINGUISTIC_REVIEW"];

    // Closed deny-list of fields that must never be accepted, echoed or used to
    // influence a projection. The first group mirrors the contract's
    // partyRoleCatalog.forbiddenFields; the rest are boundary-level scalars.
    public static readonly string[] PrivateFields =
        ["partyName", "partyFatherName", "partyAddress", "phone", "email", "aadhaar", "pan",
         "advocateName", "advocateRegistrationNumber", "documentImage", "casePdf",
         "ownerPhone", "ownerEmail", "governmentId", "aadhaarNumber", "directContactAddress",
         "sellerContact", "contactPhone", "contactEmail", "password", "token", "accessToken",
         "refreshToken", "apiKey", "authorization", "otp", "unredactedPartyName"];

    // Fields that try to mutate the preview's legal posture. A caller cannot
    // assert that a record is certified, litigation-free or entitled.
    public static readonly string[] MutationFields =
        ["litigationFree", "courtClearance", "noLitigation", "clearTitle", "verifiedOwnership",
         "titleVerified", "governmentCertified", "legalOpinion", "grantEntitlement",
         "bypassEntitlement", "canViewPaidIntelligence", "entitlement", "permissions", "role",
         "userId", "principal", "isAdmin", "approved", "verified", "verifiedCourtRecord",
         "indexedCourtRecord", "projectDrtExemplar"];

    // Asserting a licensed/certified government court source is denied outright
    // before any unknown-field classification, with no data and no echo.
    public static readonly string[] SourceRightsAssertionFields =
        ["certifiedCourtCopy", "certifiedCopy", "officialEcourtData", "governmentVerifiedCourtData",
         "courtCertified", "sourceRightsApproved"];

    public static readonly string[] ForbiddenResponseFields = PrivateFields;

    // Verbatim bounded legal copy from the accepted NET071 contract. These are
    // informational notices only and never certify litigation status or source rights.
    public const string ZeroMatchesNotice =
        "A synthetic court-index search returning zero matches means only that no record matched the declared query scope. It does not confirm absence of litigation, pending disputes, unindexed filings or clean litigation history. Unassessed or unavailable coverage is not litigation clearance.";
    public const string CourtNonClearanceNotice =
        "Zero court dispute matches does not guarantee litigation clearance. A search of civil court records yielding no matches confirms only that no proceedings matched the declared query scope, and does not guarantee freedom from disputes, pending litigation, or unindexed filings.";
    public const string NoCleanLitigationBadgeNotice =
        "NO CLEAN-LITIGATION BADGE: no clean-litigation badge appears; this preview never certifies clean litigation.";
    public const string NonExhaustiveScopeNotice =
        "The declared civil-court fixture scope is narrow and non-exhaustive. Unindexed courts, tribunals and pending filings remain unverified.";
    public const string LegalAdviceNotice =
        "This preview is informational and is not legal advice, a title report or a litigation certificate. Marathi copy remains draft-pending human linguistic and legal review; only English canonical notices are committed here.";
    public const string PrivacyNotice =
        "Owner phone numbers, email addresses, government identifiers and direct contact particulars are never collected, stored or returned by this preview. Any human-readable scope is redacted with [REDACTED].";
    public const string EntitlementNotice =
        "Paid intelligence and comparative valuation remain locked by server session and durable app grants. Client headers, URL parameters, local role selection and browser storage never grant access. Revocation clears all restricted preview cards immediately.";
    public const string UnavailableNotice =
        "Unavailable, unindexed or source-rights-denied coverage fails closed to UNAVAILABLE with an empty record list and is never represented as zero matches, clean litigation or a certified record.";
    public const string SyntheticOnlyNotice =
        "All CNR numbers, filing years, court complexes, classifications, anonymized roles, stay flags and scope values in this contract are synthetic fixtures with no live eCourts, CIS or DRT connection.";
    public const string ProvenanceOnlyNotice =
        "Citations to EP-21 and EP-41 are provenance only. They do not satisfy, modify or waive any original product gate, source-rights review or human approval.";
    public const string MarathiDraftNotice =
        "Marathi labels and notices are draft-pending human linguistic and legal review; only English canonical notices are approved here.";
    public const string InterimStayNotice =
        "An interim stay is a procedural case status. Its presence, absence or unavailability is not litigation clearance, title evidence, a conclusion on merits or a clean-litigation badge.";

    // Bounded response-label copy from the accepted exact examples.
    public const string RecordedCountLabel = "1 synthetic record matched";
    public const string RecordedCountNotice = "Synthetic civil-court fixture scope only";
    public const string RecordedCountLabelMr = "1 सिंथेटिक नोंद";
    public const string RecordedCountNoticeMr = "केवळ सिंथेटिक दिवाणी न्यायालय कक्ष";
    public const string ZeroCountLabel = "0 matching records in narrow fixture scope";
    public const string ZeroQueryNotice =
        "No court records matched this synthetic query scope. Zero matches does not confirm absence of litigation, pending disputes, or unindexed filings.";
    public const string UnavailableCountLabel = "Coverage unavailable";
    public const string UnavailableQueryNotice =
        "Court record lookup is currently unavailable. Unavailable coverage does not imply absence of litigation.";

    public static string ReviewStatus(string locale) =>
        locale == LocaleMarathi ? ReviewStatusMarathi : ReviewStatusEnglish;
}

// Closed code set from the accepted NET071 constraints section. Messages are
// constant client-safe copy; no rejected value or diagnostic detail is echoed.
public static class CourtRecordErrorCodes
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
            [SourceRightsDenied] = "Licensed, certified or government-verified court data cannot be asserted by this preview.",
        };
}

public sealed record CourtRecordError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

public sealed record CourtRecordProvenance(
    string Kind, bool NotLive, bool SourceRightsApproved, string Statement)
{
    public static CourtRecordProvenance Synthetic() => new(
        CourtRecordLimits.SyntheticProvenanceKind, true, false,
        "Synthetic preview only: no live eCourts/CIS/DRT connection, certified court copy, litigation clearance or title opinion.");
}

// Typed enums give the domain a closed case-status and stay-flag vocabulary;
// the wire codes are supplied by CourtRecordWire so JSON parity stays exact.
public enum CourtCaseType
{
    CivilSuit,
    CivilAppeal,
    ExecutionProceeding,
    DrtOriginalApplication,
    DrtAppeal,
}

public enum AnonymizedPartyRole
{
    PlaintiffRole,
    DefendantRole,
    ApplicantRole,
    RespondentRole,
}

public enum InterimStayFlag
{
    ActiveStay,
    NoStayReported,
    StayStatusUnavailable,
}

public enum CourtCoverageState
{
    RecordedMatches,
    ZeroMatches,
    Unavailable,
}

public static class CourtRecordWire
{
    public static string Code(CourtCaseType type) => type switch
    {
        CourtCaseType.CivilSuit => CourtRecordLimits.CaseCivilSuit,
        CourtCaseType.CivilAppeal => CourtRecordLimits.CaseCivilAppeal,
        CourtCaseType.ExecutionProceeding => CourtRecordLimits.CaseExecution,
        CourtCaseType.DrtOriginalApplication => CourtRecordLimits.CaseDrtOriginal,
        CourtCaseType.DrtAppeal => CourtRecordLimits.CaseDrtAppeal,
        _ => throw new ArgumentOutOfRangeException(nameof(type)),
    };

    public static string Code(AnonymizedPartyRole role) => role switch
    {
        AnonymizedPartyRole.PlaintiffRole => CourtRecordLimits.RolePlaintiff,
        AnonymizedPartyRole.DefendantRole => CourtRecordLimits.RoleDefendant,
        AnonymizedPartyRole.ApplicantRole => CourtRecordLimits.RoleApplicant,
        AnonymizedPartyRole.RespondentRole => CourtRecordLimits.RoleRespondent,
        _ => throw new ArgumentOutOfRangeException(nameof(role)),
    };

    public static string Code(InterimStayFlag stay) => stay switch
    {
        InterimStayFlag.ActiveStay => CourtRecordLimits.StayActive,
        InterimStayFlag.NoStayReported => CourtRecordLimits.StayNone,
        InterimStayFlag.StayStatusUnavailable => CourtRecordLimits.StayUnavailable,
        _ => throw new ArgumentOutOfRangeException(nameof(stay)),
    };

    public static string Code(CourtCoverageState state) => state switch
    {
        CourtCoverageState.RecordedMatches => CourtRecordLimits.CoverageRecorded,
        CourtCoverageState.ZeroMatches => CourtRecordLimits.CoverageZero,
        CourtCoverageState.Unavailable => CourtRecordLimits.CoverageUnavailable,
        _ => throw new ArgumentOutOfRangeException(nameof(state)),
    };
}

public sealed record CaseClassificationDefinition(
    string Code, CourtCaseType Type, string LabelEn, string LabelMr);

public sealed record PartyRoleDefinition(
    string Code, AnonymizedPartyRole Role, string LabelEn, string LabelMr);

// Non-color accessibility indicator: color is never the sole status carrier.
public sealed record CourtIndicator(
    string Symbol, string Shape, string TextLabel, string AriaLabel, bool ColorAlone)
{
    public bool IsClientSafe =>
        !ColorAlone
        && CourtRecordLimits.IndicatorShapes.Contains(Shape, StringComparer.Ordinal)
        && !AriaLabel.Contains("clear litigation", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("clean title", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("certified record", StringComparison.OrdinalIgnoreCase);
}

public sealed record InterimStayDefinition(string Code, InterimStayFlag Flag, CourtIndicator Indicator, string Notice);

public static class CourtCaseCatalog
{
    public static readonly IReadOnlyList<CaseClassificationDefinition> All =
    [
        new(CourtRecordLimits.CaseCivilSuit, CourtCaseType.CivilSuit, "Civil Suit", "दीवाणी वाद"),
        new(CourtRecordLimits.CaseCivilAppeal, CourtCaseType.CivilAppeal, "Civil Appeal", "दीवाणी अपील"),
        new(CourtRecordLimits.CaseExecution, CourtCaseType.ExecutionProceeding, "Execution Proceeding", "अंमलबजावणी कार्यवाही"),
        new(CourtRecordLimits.CaseDrtOriginal, CourtCaseType.DrtOriginalApplication,
            "DRT Original Application", "डीआरटी मूळ अर्ज"),
        new(CourtRecordLimits.CaseDrtAppeal, CourtCaseType.DrtAppeal, "DRT Appeal", "डीआरटी अपील"),
    ];

    public static string Label(CourtCaseType type, string locale) =>
        locale == CourtRecordLimits.LocaleMarathi
            ? All.First(item => item.Type == type).LabelMr
            : All.First(item => item.Type == type).LabelEn;
}

public static class PartyRoleCatalog
{
    public static readonly IReadOnlyList<PartyRoleDefinition> All =
    [
        new(CourtRecordLimits.RolePlaintiff, AnonymizedPartyRole.PlaintiffRole,
            "Plaintiff (role only)", "वादी (केवळ भूमिका)"),
        new(CourtRecordLimits.RoleDefendant, AnonymizedPartyRole.DefendantRole,
            "Defendant (role only)", "प्रतिवादी (केवळ भूमिका)"),
        new(CourtRecordLimits.RoleApplicant, AnonymizedPartyRole.ApplicantRole,
            "Applicant (role only)", "अर्जदार (केवळ भूमिका)"),
        new(CourtRecordLimits.RoleRespondent, AnonymizedPartyRole.RespondentRole,
            "Respondent (role only)", "प्रत्युत्तरवादी (केवळ भूमिका)"),
    ];

    public static string Label(AnonymizedPartyRole role, string locale) =>
        locale == CourtRecordLimits.LocaleMarathi
            ? All.First(item => item.Role == role).LabelMr
            : All.First(item => item.Role == role).LabelEn;
}

public static class InterimStayCatalog
{
    public static readonly IReadOnlyDictionary<string, InterimStayDefinition> Catalog =
        new Dictionary<string, InterimStayDefinition>(StringComparer.Ordinal)
        {
            [CourtRecordLimits.StayActive] = new(
                CourtRecordLimits.StayActive, InterimStayFlag.ActiveStay,
                new CourtIndicator(CourtRecordLimits.SymbolStayActive, CourtRecordLimits.ShapeTriangle,
                    "Interim stay reported", "Interim stay reported - procedural case status only", false),
                CourtRecordLimits.InterimStayNotice),
            [CourtRecordLimits.StayNone] = new(
                CourtRecordLimits.StayNone, InterimStayFlag.NoStayReported,
                new CourtIndicator(CourtRecordLimits.SymbolStayNone, CourtRecordLimits.ShapeCircle,
                    "No interim stay reported", "No interim stay reported - not litigation clearance", false),
                CourtRecordLimits.InterimStayNotice),
            [CourtRecordLimits.StayUnavailable] = new(
                CourtRecordLimits.StayUnavailable, InterimStayFlag.StayStatusUnavailable,
                new CourtIndicator(CourtRecordLimits.SymbolStayUnavailable, CourtRecordLimits.ShapeCircle,
                    "Interim stay status unavailable", "Interim stay status unavailable - no conclusion inferred", false),
                CourtRecordLimits.InterimStayNotice),
        };

    // Fail closed: any unknown/absent code becomes STAY_STATUS_UNAVAILABLE.
    // A stay flag is never resolved to a "clean" or clearance value.
    public static InterimStayDefinition Resolve(string? code) =>
        code is not null && Catalog.ContainsKey(code)
            ? Catalog[code]
            : Catalog[CourtRecordLimits.StayUnavailable];
}

// Bounded, read-only scope vocabulary reused verbatim from the accepted
// NET071 contract and the mobile boundary panel (MHP-MOB-053).
public sealed record TribunalScope(
    IReadOnlyList<string> IndexedTribunals, IReadOnlyList<string> UnindexedTribunals);

public sealed record JurisdictionScope(
    IReadOnlyList<string> CoveredJurisdictions, IReadOnlyList<string> ExcludedJurisdictions);

public sealed record DateScope(string CoveredDateWindow, IReadOnlyList<string> ExcludedDateBoundaries);

public static class CourtScopeLimits
{
    public static readonly TribunalScope Tribunals = new(
        ["Pune District Court"],
        ["High Court of Bombay", "NCLT", "Debt Recovery Tribunal", "Revenue Tribunal",
         "MahaRERA", "Consumer Disputes", "Arbitration"]);

    public static readonly JurisdictionScope Jurisdictions = new(
        ["PMC"], ["PCMC", "Pune Rural", "Cantonment", "Haveli"]);

    public static readonly DateScope Dates = new(
        "2024-01-01 to 2026-09-30", ["prior to 2024-01-01", "after 2026-09-30"]);

    public static readonly CourtIndicator NoCleanLitigationBadge = new(
        CourtRecordLimits.SymbolNoBadge, CourtRecordLimits.ShapeCircle,
        "NO CLEAN-LITIGATION BADGE",
        "No clean-litigation badge appears; zero matches never certifies clean litigation", false);
}

public sealed record CourtRecordEntry(
    string Cnr,
    int FilingYear,
    string CourtComplex,
    CourtCaseType CaseClassification,
    AnonymizedPartyRole PartyRole,
    InterimStayFlag InterimStay,
    string HearingStage,
    string SourceRightsStatus);

public sealed record CourtFixture(
    string ListingId,
    CourtCoverageState CoverageState,
    string District,
    string CourtComplex,
    bool Indexed,
    IReadOnlyList<CourtRecordEntry> Records,
    string? Notice);

public sealed record CourtCoverage(string State, string CountLabel, string Notice);

public static class CourtCoverageFormatter
{
    // Non-coercion: a null or negative count forces UNAVAILABLE. ZERO_MATCHES
    // is emitted only with the mandatory zero-match notice; UNAVAILABLE never
    // becomes zero, indexed or clean litigation.
    public static CourtCoverage Format(CourtCoverageState state, int? count, string? locale = null)
    {
        var marathi = locale == CourtRecordLimits.LocaleMarathi;
        return state switch
        {
            CourtCoverageState.Unavailable => new CourtCoverage(
                CourtRecordLimits.CoverageUnavailable, CourtRecordLimits.UnavailableCountLabel,
                CourtRecordLimits.UnavailableQueryNotice),
            CourtCoverageState.ZeroMatches => new CourtCoverage(
                CourtRecordLimits.CoverageZero, CourtRecordLimits.ZeroCountLabel,
                CourtRecordLimits.ZeroQueryNotice),
            CourtCoverageState.RecordedMatches when count is > 0 => new CourtCoverage(
                CourtRecordLimits.CoverageRecorded,
                marathi ? CourtRecordLimits.RecordedCountLabelMr : CourtRecordLimits.RecordedCountLabel,
                marathi ? CourtRecordLimits.RecordedCountNoticeMr : CourtRecordLimits.RecordedCountNotice),
            _ => new CourtCoverage(
                CourtRecordLimits.CoverageUnavailable, CourtRecordLimits.UnavailableCountLabel,
                CourtRecordLimits.UnavailableQueryNotice),
        };
    }
}

// Validated request produced only by the pure validator. A rejected request
// never yields a query, and the listing id is echoed only after it has passed
// the strict allow-list/pattern check.
public sealed record CourtRecordQuery(
    string ListingId, string Locale, string Operation, CourtRecordProvenance Provenance);

public sealed record CourtRecordValidationResult(
    bool Valid, IReadOnlyList<CourtRecordError> Errors, CourtRecordQuery? Query)
{
    public static CourtRecordValidationResult Accepted(CourtRecordQuery query) =>
        new(true, Array.Empty<CourtRecordError>(), query);

    public static CourtRecordValidationResult Denied(IReadOnlyList<CourtRecordError> errors) =>
        new(false, errors, null);
}
