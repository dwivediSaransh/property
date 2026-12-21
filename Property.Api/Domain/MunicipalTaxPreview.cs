using System.Text.RegularExpressions;

namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic Municipal
// Property Tax (PMC/PCMC) assessment, challan receipt and dues-breakdown preview
// defined by the accepted NET081 contract and implemented by MHP-NET-082. No
// transport, identity, HTTP, EF, provider or persistence type belongs here.
// A paid challan is a municipal revenue receipt only: it never certifies title,
// ownership, dues clearance or building regularisation.
public static class MunicipalTaxLimits
{
    public const string Contract = "property-municipal-tax-preview";
    public const string ContractStory = "MHP-NET-081";

    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";
    public const string SourceRightsNotApproved = "NOT_APPROVED";

    public const string OperationAssessment = "GET_TAX_ASSESSMENT";
    public const string OperationDues = "GET_TAX_DUES";

    // Closed municipal-authority vocabulary from authorities.enum.
    public const string AuthorityPmc = "PMC";
    public const string AuthorityPcmc = "PCMC";
    public const string AuthorityPmcName = "Pune Municipal Corporation";
    public const string AuthorityPcmcName = "Pimpri-Chinchwad Municipal Corporation";
    public static readonly string[] Authorities = [AuthorityPmc, AuthorityPcmc];

    // Exact synthetic PTIN shape: uppercase PTIN prefix plus eight digits.
    public const string PtinPattern = "^PTIN[0-9]{8}$";
    public const int PtinLength = 12;
    public static readonly string[] AllowedFixtureIds =
        ["PTIN00000001", "PTIN00000002", "PTIN00000003", "PTIN00000004"];

    // Assessment year: 20YY-YY within the bounded accepted range.
    public const string AssessmentYearPattern = "^20[0-9]{2}-[0-9]{2}$";
    public const string AssessmentYearMin = "2020-21";
    public const string AssessmentYearMax = "2026-27";

    // Only en/mr are supported by this API; hi-IN is a documented divergence.
    public const string LocaleEnglish = "en";
    public const string LocaleMarathi = "mr";
    public static readonly string[] SupportedLocales = [LocaleEnglish, LocaleMarathi];

    // Assessment-status catalog codes (civil dues posture only).
    public const string StatusCleared = "CLEARED";
    public const string StatusOverdue = "OVERDUE";
    public const string StatusDisputed = "DISPUTED";
    public const string StatusUnindexed = "UNINDEXED";

    // Non-color indicator alphabet: ASCII tokens and distinct shapes, never
    // a colour-only or emoji status carrier.
    public const string SymbolCheck = "CHECK";
    public const string SymbolAlert = "ALERT";
    public const string SymbolQuestion = "QUESTION";
    public const string SymbolDash = "DASH";
    public const string ShapeCircleCheck = "circle-check";
    public const string ShapeTriangleAlert = "triangle-exclamation";
    public const string ShapeSquareQuestion = "square-question";
    public const string ShapeCircleDashed = "circle-dashed";

    public const string PaymentModeUpi = "UPI";
    public const string PaymentModeOnlineCounter = "ONLINE_COUNTER";
    public const string ReceiptStatusPaid = "PAID";
    public const string CurrencyInr = "INR";

    public static readonly string[] DuesBreakdownFields =
        ["arrearsPrincipalInr", "penaltyInr", "interestInr", "rebateAppliedInr", "totalOutstandingInr", "currency"];
    public static readonly string[] ReceiptHistoryFields =
        ["challanNumber", "receiptDate", "amountPaidInr", "paymentMode", "status", "sourceRightsStatus"];

    // Closed request-envelope limits. Oversized values are rejected before any
    // fixture lookup and are never echoed into a client-safe error envelope.
    public const int MaxTextLength = 128;
    public const int MaxUnknownFields = 32;

    public const string FieldRequest = "request";
    public const string FieldPtin = "ptin";
    public const string FieldAuthority = "authority";
    public const string FieldAssessmentYear = "assessmentYear";
    public const string FieldLang = "lang";

    public static readonly string[] RequestFields =
        [FieldPtin, FieldAuthority, FieldAssessmentYear, FieldLang];

    // Request-side private and source-rights fields. Classification always
    // rejects; no rejected key or value is echoed or used to shape a projection.
    public static readonly string[] PrivateFields =
        ["ownerName", "ownerPhone", "ownerEmail", "aadhaar", "pan", "bankAccount", "propertyDeed",
         "phone", "email", "gstin", "address", "documentImage", "governmentId", "aadhaarNumber",
         "directContactAddress", "sellerContact", "contactPhone", "contactEmail", "password", "token",
         "accessToken", "refreshToken", "apiKey", "authorization", "otp"];

    // Asserting a certified municipal record or a paid/source-approved feed is
    // denied outright, before other field classification, with no data/echo.
    public static readonly string[] SourceRightsAssertionFields =
        ["certifiedMunicipalRecord", "certifiedMunicipalRecords", "officialMunicipalFeed",
         "licensedMunicipalData", "governmentVerifiedAssessment", "sourceRightsApproved",
         "certifiedChallan", "certifiedReceipt"];

    // Fields that try to assert a clearance/title/regularisation posture the
    // preview cannot grant. Rejected as an out-of-envelope query.
    public static readonly string[] MutationAssertionFields =
        ["duesCleared", "noDuesCertificate", "clearanceCertificate", "titleCleared", "clearTitle",
         "ownershipVerified", "buildingRegularised", "grantEntitlement", "bypassEntitlement",
         "canViewPaidIntelligence", "entitlement", "permissions", "role", "isAdmin", "approved", "verified"];

    // Response-side forbidden fields from contract.forbiddenFields.
    public static readonly string[] ForbiddenResponseFields =
        ["ownerName", "ownerPhone", "ownerEmail", "aadhaar", "pan", "bankAccount", "propertyDeed",
         "certifiedMunicipalRecord"];

    public static readonly string[] PendingHumanGates =
        ["G04", "G05", "G07", "MUNICIPAL_SOURCE_RIGHTS_REVIEW",
         "LEGAL_TITLE_REVIEW", "MR_LINGUISTIC_REVIEW"];

    public const string ReviewStatusEnglish = "canonical-english";
    public const string ReviewStatusMarathi = "draft-pending-human-linguistic-and-legal-review";

    // Bounded verbatim legal copy from the accepted NET081 contract.
    public const string StatutoryReceiptNotice =
        "Property tax payment is a municipal revenue receipt only; it does not confer legal ownership, title clearance, or building regularisation under the Maharashtra Municipal Corporations Act 1949.";
    public const string TitleNonCertificationNotice =
        "A paid tax receipt or a nil-dues statement is not a title document, an ownership record, or a mutation entry; it does not clear encumbrances or establish a marketable title.";
    public const string BuildingRegularisationNotice =
        "Payment of property tax or compounding of dues does not regularise unauthorised construction, illegal layouts or non-compliant land use under the Maharashtra Municipal Corporations Act 1949 or the Maharashtra Regional and Town Planning Act 1966.";
    public const string UnindexedNotice =
        "UNINDEXED means no local synthetic index match was found; it is not a statement that no property tax is due or that the property is legally compliant.";
    public const string DisputedNotice =
        "A disputed assessment is not a final adjudication; objection, appellate and tribunal outcomes stay outside this local synthetic preview.";
    public const string LegalAdviceNotice =
        "This preview is informational and is not legal advice, a title report, a dues-clearance certificate or a litigation certificate. Marathi copy remains draft-pending human linguistic and legal review; only English canonical notices are committed here.";
    public const string PrivacyNotice =
        "Owner names, phone numbers, email addresses, government identifiers, bank details and direct contact particulars are never collected, stored or returned by this preview. Any human-readable scope is redacted with [REDACTED].";
    public const string EntitlementNotice =
        "Paid intelligence and comparative valuation remain locked by server session and durable app grants. Client headers, URL parameters, local role selection and browser storage never grant access. Revocation clears all restricted preview cards immediately.";
    public const string SyntheticOnlyNotice =
        "All PTINs, assessment years, rateable values, challan numbers, receipt dates and dues amounts in this contract are synthetic fixtures with no live municipal portal connection, certified bill or receipt.";
    public const string ProvenanceOnlyNotice =
        "Citation to EP-PROPERTY-FOUNDATION is provenance only. It does not satisfy, modify or waive any original product gate, source-rights review or human approval.";
    public const string MarathiDraftNotice =
        "Marathi labels and notices are draft-pending human linguistic and legal review; only English canonical notices are approved here.";

    public static string ReviewStatus(string locale) =>
        locale == LocaleMarathi ? ReviewStatusMarathi : ReviewStatusEnglish;
}

// Closed error-code set. The seven CONTRACT_CODES are exactly the union of
// operations[].errors in the accepted NET081 contract; the two envelope codes
// follow the accepted NET076/validator idiom for malformed request shape and
// bounded payload size. Messages are constant client-safe copy: no rejected
// value, diagnostic detail or path is ever echoed.
public static class MunicipalTaxErrorCodes
{
    public const string InvalidPtin = "INVALID_PTIN";
    public const string UnknownPtin = "UNKNOWN_PTIN";
    public const string UnsupportedAuthority = "UNSUPPORTED_AUTHORITY";
    public const string InvalidAssessmentYear = "INVALID_ASSESSMENT_YEAR";
    public const string InvalidLocale = "INVALID_LOCALE";
    public const string PrivateFieldsPresent = "PRIVATE_FIELDS_PRESENT";
    public const string SourceRightsDenied = "SOURCE_RIGHTS_DENIED";
    public const string InvalidQuery = "INVALID_QUERY";
    public const string InvalidPayloadSize = "INVALID_PAYLOAD_SIZE";

    public static readonly string[] ContractCodes =
        [InvalidPtin, UnknownPtin, UnsupportedAuthority, InvalidAssessmentYear, InvalidLocale,
         PrivateFieldsPresent, SourceRightsDenied];

    public static readonly string[] All =
        [InvalidPtin, UnknownPtin, UnsupportedAuthority, InvalidAssessmentYear, InvalidLocale,
         PrivateFieldsPresent, SourceRightsDenied, InvalidQuery, InvalidPayloadSize];

    public static readonly IReadOnlyDictionary<string, string> ClientMessages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [InvalidPtin] = "Property tax identifier is malformed or unsupported.",
            [UnknownPtin] = "Property tax identifier is not recognised by this preview.",
            [UnsupportedAuthority] = "Municipal authority is not supported by this preview.",
            [InvalidAssessmentYear] = "Assessment year is malformed or out of range.",
            [InvalidLocale] = "Locale is not supported by this preview.",
            [PrivateFieldsPresent] = "Request contains a private field that is never accepted.",
            [SourceRightsDenied] = "Certified or source-approved municipal records cannot be asserted by this preview.",
            [InvalidQuery] = "Request contains a field or value outside the accepted preview envelope.",
            [InvalidPayloadSize] = "Request exceeds the supported bounded size limit.",
        };
}

public sealed record MunicipalTaxError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

public sealed record MunicipalTaxProvenance(
    string Kind, bool NotLive, string SourceRightsStatus, string Statement)
{
    public static MunicipalTaxProvenance Synthetic() => new(
        MunicipalTaxLimits.SyntheticProvenanceKind, true, MunicipalTaxLimits.SourceRightsNotApproved,
        "Synthetic preview only: no live PMC/PCMC portal, certified bill or receipt, dues-clearance certificate, title opinion or building-regularisation claim.");
}

// Typed enums give the domain a closed authority/status/payment vocabulary;
// wire codes come from MunicipalTaxWire so JSON parity stays exact without
// leaking enum names to consumers.
public enum MunicipalAuthority { Pmc, Pcmc }
public enum AssessmentStatus { Cleared, Overdue, Disputed, Unindexed }
public enum TaxPaymentMode { Upi, OnlineCounter }
public enum TaxReceiptStatus { Paid }

public static class MunicipalTaxWire
{
    public static string Code(MunicipalAuthority authority) => authority switch
    {
        MunicipalAuthority.Pmc => MunicipalTaxLimits.AuthorityPmc,
        MunicipalAuthority.Pcmc => MunicipalTaxLimits.AuthorityPcmc,
        _ => throw new ArgumentOutOfRangeException(nameof(authority)),
    };

    public static string Name(MunicipalAuthority authority) => authority switch
    {
        MunicipalAuthority.Pmc => MunicipalTaxLimits.AuthorityPmcName,
        MunicipalAuthority.Pcmc => MunicipalTaxLimits.AuthorityPcmcName,
        _ => throw new ArgumentOutOfRangeException(nameof(authority)),
    };

    public static string Code(AssessmentStatus status) => status switch
    {
        AssessmentStatus.Cleared => MunicipalTaxLimits.StatusCleared,
        AssessmentStatus.Overdue => MunicipalTaxLimits.StatusOverdue,
        AssessmentStatus.Disputed => MunicipalTaxLimits.StatusDisputed,
        AssessmentStatus.Unindexed => MunicipalTaxLimits.StatusUnindexed,
        _ => throw new ArgumentOutOfRangeException(nameof(status)),
    };

    public static string Code(TaxPaymentMode mode) => mode switch
    {
        TaxPaymentMode.Upi => MunicipalTaxLimits.PaymentModeUpi,
        TaxPaymentMode.OnlineCounter => MunicipalTaxLimits.PaymentModeOnlineCounter,
        _ => throw new ArgumentOutOfRangeException(nameof(mode)),
    };

    public static string Code(TaxReceiptStatus status) => status switch
    {
        TaxReceiptStatus.Paid => MunicipalTaxLimits.ReceiptStatusPaid,
        _ => throw new ArgumentOutOfRangeException(nameof(status)),
    };
}

public sealed record AssessmentStatusDefinition(
    string Code, AssessmentStatus Status, string Symbol, string Shape,
    string AriaLabel, string Meaning, bool ColorAlone);

public static class AssessmentStatusCatalog
{
    public static readonly IReadOnlyList<AssessmentStatusDefinition> All =
    [
        new(MunicipalTaxLimits.StatusCleared, AssessmentStatus.Cleared,
            MunicipalTaxLimits.SymbolCheck, MunicipalTaxLimits.ShapeCircleCheck,
            "Cleared: no outstanding dues",
            "All billed instalments are paid and no dues remain in the local synthetic index.", false),
        new(MunicipalTaxLimits.StatusOverdue, AssessmentStatus.Overdue,
            MunicipalTaxLimits.SymbolAlert, MunicipalTaxLimits.ShapeTriangleAlert,
            "Overdue: dues past due date",
            "One or more billed instalments are past their due date in the local synthetic index.", false),
        new(MunicipalTaxLimits.StatusDisputed, AssessmentStatus.Disputed,
            MunicipalTaxLimits.SymbolQuestion, MunicipalTaxLimits.ShapeSquareQuestion,
            "Disputed: assessment under objection",
            "An objection is recorded; the disputed assessment is not a final adjudication.", false),
        new(MunicipalTaxLimits.StatusUnindexed, AssessmentStatus.Unindexed,
            MunicipalTaxLimits.SymbolDash, MunicipalTaxLimits.ShapeCircleDashed,
            "Unindexed: no local index match",
            "No local synthetic index match was found; this is not proof of nil liability.", false),
    ];

    public static AssessmentStatusDefinition For(AssessmentStatus status) =>
        All.First(item => item.Status == status);

    public static AssessmentStatusDefinition Resolve(string? code) =>
        All.FirstOrDefault(item => item.Code == code) ?? All.Last();
}

// Non-color accessibility indicator: a shape + ASCII symbol + aria label carry
// the status; colour is never the sole carrier and no aria label may assert a
// title, ownership or regularisation conclusion.
public sealed record MunicipalTaxIndicator(
    string Symbol, string Shape, string AriaLabel, bool ColorAlone)
{
    public bool IsClientSafe =>
        !ColorAlone
        && new[] { MunicipalTaxLimits.ShapeCircleCheck, MunicipalTaxLimits.ShapeTriangleAlert,
                   MunicipalTaxLimits.ShapeSquareQuestion, MunicipalTaxLimits.ShapeCircleDashed }
            .Contains(Shape, StringComparer.Ordinal)
        && !string.IsNullOrWhiteSpace(Symbol)
        && !string.IsNullOrWhiteSpace(AriaLabel)
        && !AriaLabel.Contains("title", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("ownership", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("regularis", StringComparison.OrdinalIgnoreCase);

    public static MunicipalTaxIndicator From(AssessmentStatusDefinition definition) =>
        new(definition.Symbol, definition.Shape, definition.AriaLabel, definition.ColorAlone);
}

// Bounded synthetic domain records. Nullable values preserve the contract's
// "unknown versus zero" distinction: an unindexed ARV/dues/date is null, never
// coerced to 0 or to a nil-liability conclusion.
public sealed record TaxReceipt(
    string ChallanNumber, string ReceiptDate, int AmountPaidInr, string PaymentMode,
    string Status, string SourceRightsStatus);

public sealed record DuesBreakdown(
    int ArrearsPrincipalInr, int PenaltyInr, int InterestInr, int RebateAppliedInr,
    int TotalOutstandingInr, string Currency)
{
    public static DuesBreakdown From(int arrears, int penalty, int interest, int rebate) =>
        new(arrears, penalty, interest, rebate,
            arrears + penalty + interest - rebate, MunicipalTaxLimits.CurrencyInr);
}

public sealed record TaxAssessment(
    string Ptin, MunicipalAuthority Authority, string AssessmentYear,
    AssessmentStatus Status, bool ObjectionFiled, string? ObjectionReference,
    string? LastBillDate, string? LastReceiptDate, int? AnnualRateableValueInr,
    IReadOnlyList<TaxReceipt> ReceiptHistory, DuesBreakdown? Dues);

public sealed record MunicipalTaxDisclosures(
    string StatutoryReceiptNotice, string TitleNonCertificationNotice,
    string BuildingRegularisationNotice, string UnindexedNotice, string DisputedNotice,
    string LegalAdviceNotice, string PrivacyNotice, string EntitlementNotice,
    string SyntheticOnlyNotice, string ProvenanceOnlyNotice, string MarathiDraftNotice)
{
    public static MunicipalTaxDisclosures Create() => new(
        MunicipalTaxLimits.StatutoryReceiptNotice,
        MunicipalTaxLimits.TitleNonCertificationNotice,
        MunicipalTaxLimits.BuildingRegularisationNotice,
        MunicipalTaxLimits.UnindexedNotice,
        MunicipalTaxLimits.DisputedNotice,
        MunicipalTaxLimits.LegalAdviceNotice,
        MunicipalTaxLimits.PrivacyNotice,
        MunicipalTaxLimits.EntitlementNotice,
        MunicipalTaxLimits.SyntheticOnlyNotice,
        MunicipalTaxLimits.ProvenanceOnlyNotice,
        MunicipalTaxLimits.MarathiDraftNotice);
}

// Validated request produced only by the pure validator. A rejected request
// never yields a query; the PTIN is echoed only after the strict allow-list and
// pattern checks have passed.
public sealed record MunicipalTaxQuery(
    string Ptin, MunicipalAuthority Authority, string AssessmentYear, string Locale,
    string Operation, MunicipalTaxProvenance Provenance);

public sealed record MunicipalTaxValidationResult(
    bool Valid, IReadOnlyList<MunicipalTaxError> Errors, MunicipalTaxQuery? Query)
{
    public static MunicipalTaxValidationResult Accepted(MunicipalTaxQuery query) =>
        new(true, Array.Empty<MunicipalTaxError>(), query);

    public static MunicipalTaxValidationResult Denied(IReadOnlyList<MunicipalTaxError> errors) =>
        new(false, errors, null);
}
