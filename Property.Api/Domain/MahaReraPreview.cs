using System.Text.RegularExpressions;

namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic MahaRERA
// project registration / promoter / compliance preview defined by the accepted
// NET076 contract and implemented by MHP-NET-077. No transport, identity, HTTP,
// EF, provider or persistence type belongs here. Every value is a bounded
// synthetic preview marker: RERA registration never certifies title, investment
// returns, financial solvency, possession or unencumbered ownership.
public static class MahaReraLimits
{
    public const string Contract = "property-maharera-preview";
    public const string ContractStory = "MHP-NET-076";

    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";
    public const string SourceRightsNotApproved = "NOT_APPROVED";

    public const string OperationProjects = "GET_MAHARERA_PROJECTS";
    public const string OperationPromoters = "GET_MAHARERA_PROMOTERS";

    // Closed coverage states. UNKNOWN and UNAVAILABLE are distinct and neither
    // implies an absent registration, a delayed project or a clean record.
    public const string CoverageRecorded = "RECORDED_MATCH";
    public const string CoverageUnknown = "UNKNOWN";
    public const string CoverageUnavailable = "UNAVAILABLE";

    // Registration status catalog (civil registration posture only).
    public const string StatusRegistered = "REGISTERED";
    public const string StatusDelayed = "DELAYED";
    public const string StatusPendingExtension = "PENDING_EXTENSION";

    // Certificate status catalog (statutory certificate facts only).
    public const string CertificateRegistrationIssued = "REGISTRATION_CERTIFICATE_ISSUED";
    public const string CertificateCompletionIssued = "COMPLETION_CERTIFICATE_ISSUED";
    public const string CertificateCompletionPending = "COMPLETION_CERTIFICATE_PENDING";
    public const string CertificateUnavailable = "CERTIFICATE_STATUS_UNAVAILABLE";

    // Anonymized promoter entity catalog: no personal identity is ever carried.
    public const string PromoterBuilder = "PROMOTER_ENTITY_BUILDER";
    public const string PromoterUnavailable = "PROMOTER_ENTITY_UNAVAILABLE";

    // Non-color compliance indicator catalog.
    public const string ComplianceRegistrationInDate = "REGISTRATION_IN_DATE";
    public const string ComplianceCompletionElapsed = "COMPLETION_DATE_ELAPSED";
    public const string ComplianceExtensionReview = "EXTENSION_UNDER_REVIEW";

    public const string ShapeCircle = "circle";
    public const string ShapeTriangle = "triangle";
    public const string SymbolCheckCircle = "solid-check-in-circle";
    public const string SymbolClockCircle = "hollow-clock-in-circle";
    public const string SymbolQuestionCircle = "hollow-question-in-circle";
    public const string SymbolExclamationTriangle = "solid-exclamation-in-triangle";

    public const string ReviewStatusEnglish = "canonical-english";
    public const string ReviewStatusMarathi = "draft-pending-human-linguistic-and-legal-review";

    // Strict bounded scalar limits. The HTTP slice must enforce a size bound
    // before decoding; oversized values never reach a fixture lookup and are
    // never echoed in a client-safe error envelope.
    public const int RegistrationNumberLength = 12;
    public const int MaxTextLength = 128;
    public const int MaxUnknownFields = 32;
    public const string RegistrationPattern = "^P521[0-9]{8}$";

    public const string FieldRequest = "request";
    public const string FieldRegistrationNumber = "registrationNumber";
    public const string FieldLang = "lang";

    public const string LocaleEnglish = "en";
    public const string LocaleMarathi = "mr";
    public static readonly string[] SupportedLocales = [LocaleEnglish, LocaleMarathi];

    // Accepted synthetic fixture allow-list from the NET076 contract.
    public static readonly string[] AllowedFixtureIds =
        ["P52100000001", "P52100000002", "P52100000003"];

    public static readonly string[] CoverageStates =
        [CoverageRecorded, CoverageUnknown, CoverageUnavailable];

    public static readonly string[] RegistrationStatuses =
        [StatusRegistered, StatusDelayed, StatusPendingExtension];

    public static readonly string[] CertificateStatuses =
        [CertificateRegistrationIssued, CertificateCompletionIssued,
         CertificateCompletionPending, CertificateUnavailable];

    public static readonly string[] PromoterEntities = [PromoterBuilder, PromoterUnavailable];

    public static readonly string[] ComplianceIndicators =
        [ComplianceRegistrationInDate, ComplianceCompletionElapsed, ComplianceExtensionReview];

    public static readonly string[] IndicatorShapes = [ShapeCircle, ShapeTriangle];

    public static readonly string[] PendingHumanGates =
        ["G04", "G05", "G07", "MAHARERA_SOURCE_RIGHTS_REVIEW",
         "CERTIFIED_PROJECT_DOCUMENT_REVIEW", "LEGAL_TITLE_REVIEW", "MR_LINGUISTIC_REVIEW"];

    // Closed deny-list from promoterEntityCatalog.forbiddenFields plus boundary
    // scalars. Classification always rejects; no key is ever echoed or used to
    // influence a projection.
    public static readonly string[] PrivateFields =
        ["promoterName", "promoterFatherName", "directorName", "phone", "email",
         "aadhaar", "pan", "gstin", "address", "documentImage", "certificatePdf",
         "ownerPhone", "ownerEmail", "governmentId", "aadhaarNumber", "directContactAddress",
         "sellerContact", "contactPhone", "contactEmail", "password", "token", "accessToken",
         "refreshToken", "apiKey", "authorization", "otp"];

    // Fields that try to mutate the preview's legal/certification posture or
    // bypass the server-session entitlement boundary.
    public static readonly string[] MutationFields =
        ["certifiedProject", "certifiedTitle", "clearTitle", "noEncumbrance", "titleVerified",
         "verifiedOwnership", "governmentCertified", "registeredProject", "compliantProject",
         "investmentGrade", "financialSolvent", "legalOpinion", "grantEntitlement",
         "bypassEntitlement", "canViewPaidIntelligence", "entitlement", "permissions", "role",
         "userId", "principal", "isAdmin", "approved", "verified"];

    // Asserting a licensed MahaRERA feed or certified project document is denied
    // outright before any other field classification, with no data and no echo.
    public static readonly string[] SourceRightsAssertionFields =
        ["certifiedProjectDocument", "certifiedProjectDocuments", "officialMahaReraFeed",
         "licensedMahaReraData", "governmentVerifiedProjectData", "certificateDocumentApproved",
         "sourceRightsApproved", "certifiedCompletionCertificate"];

    public static readonly string[] ForbiddenResponseFields = PrivateFields;

    // Bounded verbatim legal copy from the accepted NET076 contract.
    public const string ReraNonCertificationNotice =
        "MahaRERA project registration is a statutory registration under the Real Estate (Regulation and Development) Act, 2016. It does NOT certify title, investment returns, or financial solvency.";
    public const string NoCleanTitleNotice =
        "No clean-title, encumbrance-free, or marketable-title conclusion is granted by a registration number or certificate status in this preview.";
    public const string MandatoryDisclosureNotice =
        "Mandatory statutory disclosure: Legal disclaimers cannot be bypassed, dismissed, or hidden in accordance with Maharashtra property disclosure requirements.";
    public const string UnindexedComplaintsNotice =
        "MahaRERA Appellate Tribunal & Real Estate Regulatory complaints unindexed";
    public const string DeveloperDeclarationNotice =
        "Developer representation declaration does not certify project sanctions, statutory RERA registration, or unencumbered title.";
    public const string MissingDocumentCaveat =
        "Missing document caveat: Missing or unattached documents (e.g. Occupancy Certificate, Commencement Certificate, or prior title deeds chain) do not constitute zero defects or debt-free title under RERA or Transfer of Property Act 1882.";
    public const string ZeroMatchesNotice =
        "A synthetic MahaRERA lookup returning no project means only that no fixture matched the declared scope. It does not confirm absence of a registration, complaint, project delay or title defect.";
    public const string UnavailableNotice =
        "Unavailable, unindexed or source-rights-denied project coverage fails closed to UNAVAILABLE with an empty projects[] and is never represented as registered, compliant or certified.";
    public const string NonExhaustiveScopeNotice =
        "The declared synthetic MahaRERA fixture scope is narrow and non-exhaustive. Unindexed complaints, appellate orders and uncertified project records remain unverified.";
    public const string LegalAdviceNotice =
        "This preview is informational and is not legal advice, a title report or a litigation certificate. Marathi copy remains draft-pending human linguistic and legal review; only English canonical notices are committed here.";
    public const string PrivacyNotice =
        "Owner and promoter phone numbers, email addresses, government identifiers and direct contact particulars are never collected, stored or returned by this preview. Any human-readable scope is redacted with [REDACTED].";
    public const string EntitlementNotice =
        "Paid intelligence and comparative valuation remain locked by server session and durable app grants. Client headers, URL parameters, local role selection and browser storage never grant access. Revocation clears all restricted preview cards immediately.";
    public const string SyntheticOnlyNotice =
        "All MahaRERA registration numbers, promoter entities, sanctioned building counts, completion dates and certificate statuses in this contract are synthetic fixtures with no live MahaRERA portal connection or certified project document.";
    public const string ProvenanceOnlyNotice =
        "Citations to EP-20 and EP-41 are provenance only. They do not satisfy, modify or waive any original product gate, source-rights review or human approval.";
    public const string MarathiDraftNotice =
        "Marathi labels and notices are draft-pending human linguistic and legal review; only English canonical notices are approved here.";
    public const string CertificateStatusNotice =
        "A registration or completion certificate status is a statutory certificate fact only. Its presence, absence or unavailability is never promoted to title evidence, investment-return assurance, financial solvency or a clean-compliance badge.";
    public const string CompletionDateNotice =
        "Proposed and extended completion dates are bounded synthetic fixture values. An elapsed proposed date with no granted extension is reported as DELAYED; a pending extension is reported as PENDING_EXTENSION with a provisional extended date. Neither state certifies possession, compliance or title.";
    public const string SanctionedCountNotice =
        "Sanctioned building count is a bounded synthetic integer from the fixture only. A missing or unavailable count is null and is never coerced to 0; 0 is never inferred as no construction.";
    public const string AnonymizationNotice =
        "Promoter identity is reduced to a closed anonymized entity code. No name, relation, address, contact detail, government identifier, director identity or document image is returned, logged or inferred; DPDP Act 2023 data-minimisation applies.";

    // Bounded response labels from the accepted exact examples.
    public const string RecordedCountLabel = "1 synthetic project matched";
    public const string RecordedCountNotice = "Synthetic MahaRERA project fixture scope only";
    public const string RecordedCountLabelMr = "1 सिंथेटिक प्रकल्प";
    public const string RecordedCountNoticeMr = "केवळ सिंथेटिक महारERA प्रकल्प कक्ष";
    public const string PromoterCountLabel = "1 synthetic promoter matched";
    public const string PromoterCountNotice = "Synthetic MahaRERA promoter fixture scope only";
    public const string UnknownCountLabel = "No matching project in narrow fixture scope";
    public const string UnavailableCountLabel = "Coverage unavailable";

    public static string ReviewStatus(string locale) =>
        locale == LocaleMarathi ? ReviewStatusMarathi : ReviewStatusEnglish;
}

// Closed code set from the accepted NET076 constraints. Messages are constant
// client-safe copy; no rejected value or diagnostic detail is ever echoed.
public static class MahaReraErrorCodes
{
    public const string InvalidRegistrationNumber = "INVALID_REGISTRATION_NUMBER";
    public const string UnknownRegistrationNumber = "UNKNOWN_REGISTRATION_NUMBER";
    public const string InvalidLocale = "INVALID_LOCALE";
    public const string InvalidQuery = "INVALID_QUERY";
    public const string InvalidJson = "INVALID_JSON";
    public const string InvalidPayloadSize = "INVALID_PAYLOAD_SIZE";
    public const string UnknownFieldsPresent = "UNKNOWN_FIELDS_PRESENT";
    public const string PrivateFieldsPresent = "PRIVATE_FIELDS_PRESENT";
    public const string MutationFieldsPresent = "MUTATION_FIELDS_PRESENT";
    public const string SourceRightsDenied = "SOURCE_RIGHTS_DENIED";

    public static readonly string[] All =
        [InvalidRegistrationNumber, UnknownRegistrationNumber, InvalidLocale, InvalidQuery,
         InvalidJson, InvalidPayloadSize, UnknownFieldsPresent, PrivateFieldsPresent,
         MutationFieldsPresent, SourceRightsDenied];

    public static readonly IReadOnlyDictionary<string, string> ClientMessages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [InvalidRegistrationNumber] = "Registration number is malformed or unsupported.",
            [UnknownRegistrationNumber] = "Registration number is not recognised by this preview.",
            [InvalidLocale] = "Locale is not supported by this preview.",
            [InvalidQuery] = "Request contains a field or value outside the accepted preview envelope.",
            [InvalidJson] = "Request body is not well-formed JSON.",
            [InvalidPayloadSize] = "Request exceeds the supported bounded size limit.",
            [UnknownFieldsPresent] = "Request contains a field outside the accepted preview envelope.",
            [PrivateFieldsPresent] = "Request contains a private field that is never accepted.",
            [MutationFieldsPresent] = "Request contains a field that cannot be asserted by this preview.",
            [SourceRightsDenied] = "Licensed, certified or government-verified MahaRERA data cannot be asserted by this preview.",
        };
}

public sealed record MahaReraError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

public sealed record MahaReraProvenance(
    string Kind, bool NotLive, string SourceRightsStatus, string Statement)
{
    public static MahaReraProvenance Synthetic() => new(
        MahaReraLimits.SyntheticProvenanceKind, true, MahaReraLimits.SourceRightsNotApproved,
        "Synthetic preview only: no live MahaRERA portal connection, certified project document, title opinion, investment-return or financial-solvency conclusion.");
}

// Typed enums give the domain a closed registration/certificate/promoter/
// compliance vocabulary; wire codes come from MahaReraWire so JSON parity stays
// exact without leaking enum names to consumers.
public enum MahaRegistrationStatus { Registered, Delayed, PendingExtension }
public enum MahaCertificateStatus
{
    RegistrationCertificateIssued, CompletionCertificateIssued,
    CompletionCertificatePending, CertificateStatusUnavailable
}
public enum MahaPromoterEntity { Builder, Unavailable }
public enum MahaComplianceIndicator { RegistrationInDate, CompletionDateElapsed, ExtensionUnderReview }
public enum MahaCoverageState { RecordedMatch, Unknown, Unavailable }

public static class MahaReraWire
{
    public static string Code(MahaRegistrationStatus status) => status switch
    {
        MahaRegistrationStatus.Registered => MahaReraLimits.StatusRegistered,
        MahaRegistrationStatus.Delayed => MahaReraLimits.StatusDelayed,
        MahaRegistrationStatus.PendingExtension => MahaReraLimits.StatusPendingExtension,
        _ => throw new ArgumentOutOfRangeException(nameof(status)),
    };

    public static string Code(MahaCertificateStatus status) => status switch
    {
        MahaCertificateStatus.RegistrationCertificateIssued => MahaReraLimits.CertificateRegistrationIssued,
        MahaCertificateStatus.CompletionCertificateIssued => MahaReraLimits.CertificateCompletionIssued,
        MahaCertificateStatus.CompletionCertificatePending => MahaReraLimits.CertificateCompletionPending,
        MahaCertificateStatus.CertificateStatusUnavailable => MahaReraLimits.CertificateUnavailable,
        _ => throw new ArgumentOutOfRangeException(nameof(status)),
    };

    public static string Code(MahaPromoterEntity entity) => entity switch
    {
        MahaPromoterEntity.Builder => MahaReraLimits.PromoterBuilder,
        MahaPromoterEntity.Unavailable => MahaReraLimits.PromoterUnavailable,
        _ => throw new ArgumentOutOfRangeException(nameof(entity)),
    };

    public static string Code(MahaComplianceIndicator indicator) => indicator switch
    {
        MahaComplianceIndicator.RegistrationInDate => MahaReraLimits.ComplianceRegistrationInDate,
        MahaComplianceIndicator.CompletionDateElapsed => MahaReraLimits.ComplianceCompletionElapsed,
        MahaComplianceIndicator.ExtensionUnderReview => MahaReraLimits.ComplianceExtensionReview,
        _ => throw new ArgumentOutOfRangeException(nameof(indicator)),
    };

    public static string Code(MahaCoverageState state) => state switch
    {
        MahaCoverageState.RecordedMatch => MahaReraLimits.CoverageRecorded,
        MahaCoverageState.Unknown => MahaReraLimits.CoverageUnknown,
        MahaCoverageState.Unavailable => MahaReraLimits.CoverageUnavailable,
        _ => throw new ArgumentOutOfRangeException(nameof(state)),
    };
}

public sealed record RegistrationStatusDefinition(
    string Code, MahaRegistrationStatus Status, string LabelEn, string LabelMr);

public sealed record CertificateStatusDefinition(
    string Code, MahaCertificateStatus Status, string LabelEn, string LabelMr,
    string Symbol, string Shape, string AriaLabel, bool ColorAlone);

public sealed record PromoterEntityDefinition(
    string Code, MahaPromoterEntity Entity, string DeclarationSummary,
    string LabelEn, string LabelMr, string LegalLimitation);

public sealed record ComplianceIndicatorDefinition(
    string Code, MahaComplianceIndicator Indicator, string LabelEn,
    string Symbol, string Shape, string AriaLabel, bool ColorAlone);

// Non-color accessibility indicator: color is never the sole status carrier and
// no aria label may assert title, compliance or solvency certification.
public sealed record MahaIndicator(
    string Symbol, string Shape, string TextLabel, string AriaLabel, bool ColorAlone)
{
    public bool IsClientSafe =>
        !ColorAlone
        && MahaReraLimits.IndicatorShapes.Contains(Shape, StringComparer.Ordinal)
        && !string.IsNullOrWhiteSpace(Symbol)
        && !string.IsNullOrWhiteSpace(AriaLabel)
        // The accepted contract's aria labels carry negations ("not title or
        // solvency", "no compliance conclusion"). Only affirmative assertions
        // of certification or a clean-compliance badge are unsafe here.
        && !AriaLabel.StartsWith("Certified", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.StartsWith("Guaranteed", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("clean-compliance badge", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("clean-title badge", StringComparison.OrdinalIgnoreCase);
}

public static class RegistrationStatusCatalog
{
    public static readonly IReadOnlyList<RegistrationStatusDefinition> All =
    [
        new(MahaReraLimits.StatusRegistered, MahaRegistrationStatus.Registered, "Registered", "नोंदणीकृत"),
        new(MahaReraLimits.StatusDelayed, MahaRegistrationStatus.Delayed, "Delayed", "विलंबित"),
        new(MahaReraLimits.StatusPendingExtension, MahaRegistrationStatus.PendingExtension,
            "Pending extension", "मुदत वाढ प्रलंबित"),
    ];

    public static string Label(MahaRegistrationStatus status, string locale) =>
        locale == MahaReraLimits.LocaleMarathi
            ? All.First(item => item.Status == status).LabelMr
            : All.First(item => item.Status == status).LabelEn;
}

public static class CertificateStatusCatalog
{
    public static readonly IReadOnlyList<CertificateStatusDefinition> All =
    [
        new(MahaReraLimits.CertificateRegistrationIssued, MahaCertificateStatus.RegistrationCertificateIssued,
            "Registration certificate issued", "नोंदणी प्रमाणपत्र जारी", MahaReraLimits.SymbolCheckCircle,
            MahaReraLimits.ShapeCircle,
            "Registration certificate issued - statutory registration only, not title or solvency", false),
        new(MahaReraLimits.CertificateCompletionIssued, MahaCertificateStatus.CompletionCertificateIssued,
            "Completion certificate issued", "पूर्णता प्रमाणपत्र जारी", MahaReraLimits.SymbolCheckCircle,
            MahaReraLimits.ShapeCircle,
            "Completion certificate issued - not a title or investment conclusion", false),
        new(MahaReraLimits.CertificateCompletionPending, MahaCertificateStatus.CompletionCertificatePending,
            "Completion certificate pending", "पूर्णता प्रमाणपत्र प्रलंबित", MahaReraLimits.SymbolClockCircle,
            MahaReraLimits.ShapeCircle,
            "Completion certificate pending - no compliance or title conclusion inferred", false),
        new(MahaReraLimits.CertificateUnavailable, MahaCertificateStatus.CertificateStatusUnavailable,
            "Certificate status unavailable", "प्रमाणपत्र स्थिती अनुपलब्ध", MahaReraLimits.SymbolQuestionCircle,
            MahaReraLimits.ShapeCircle,
            "Certificate status unavailable - no conclusion inferred", false),
    ];

    public static CertificateStatusDefinition Resolve(string? code) =>
        All.FirstOrDefault(item => item.Code == code) ?? All.Last();

    public static string Label(MahaCertificateStatus status, string locale) =>
        locale == MahaReraLimits.LocaleMarathi
            ? All.First(item => item.Status == status).LabelMr
            : All.First(item => item.Status == status).LabelEn;
}

public static class PromoterEntityCatalog
{
    public static readonly IReadOnlyList<PromoterEntityDefinition> All =
    [
        new(MahaReraLimits.PromoterBuilder, MahaPromoterEntity.Builder,
            "Self-declared developer, builder, or marketing promoter",
            "Builder / Developer Representative", "बिल्डर / विकासक प्रतिनिधी",
            "Developer representation declaration does not certify project sanctions, statutory RERA registration, or unencumbered title."),
        new(MahaReraLimits.PromoterUnavailable, MahaPromoterEntity.Unavailable,
            "Promoter entity unavailable", "Promoter entity unavailable", "प्रमोटर संस्था अनुपलब्ध",
            "Unavailable promoter data fails closed and is never coerced to a verified entity."),
    ];

    public static PromoterEntityDefinition Resolve(string? code) =>
        All.FirstOrDefault(item => item.Code == code) ?? All.Last();
}

public static class ComplianceIndicatorCatalog
{
    public static readonly IReadOnlyList<ComplianceIndicatorDefinition> All =
    [
        new(MahaReraLimits.ComplianceRegistrationInDate, MahaComplianceIndicator.RegistrationInDate,
            "Registration in date", MahaReraLimits.SymbolCheckCircle, MahaReraLimits.ShapeCircle,
            "Registration in date - no compliance or title guarantee", false),
        new(MahaReraLimits.ComplianceCompletionElapsed, MahaComplianceIndicator.CompletionDateElapsed,
            "Proposed completion date elapsed", MahaReraLimits.SymbolExclamationTriangle,
            MahaReraLimits.ShapeTriangle, "Proposed completion date elapsed - informational only", false),
        new(MahaReraLimits.ComplianceExtensionReview, MahaComplianceIndicator.ExtensionUnderReview,
            "Extension under review", MahaReraLimits.SymbolClockCircle, MahaReraLimits.ShapeCircle,
            "Extension under review - no outcome inferred", false),
    ];

    public static ComplianceIndicatorDefinition Resolve(string? code) =>
        All.FirstOrDefault(item => item.Code == code) ?? All.Last();
}

// Bounded synthetic domain records. Nullable date/count values preserve the
// contract's "unknown versus zero" distinction: a missing building count is
// null, never 0, and an unavailable date is null, never an epoch placeholder.
public sealed record MahaReraProject(
    string RegistrationNumber,
    MahaRegistrationStatus RegistrationStatus,
    string District,
    string Locality,
    int? SanctionedBuildingCount,
    string? ProposedCompletionDate,
    string? ExtendedCompletionDate,
    MahaCertificateStatus CertificateStatus,
    string SourceRightsStatus,
    bool ExtensionApplicationFiled,
    MahaComplianceIndicator ComplianceIndicator,
    bool ExtendedDateProvisional);

public sealed record MahaReraPromoter(
    string RegistrationNumber,
    MahaPromoterEntity PromoterEntity,
    string DeclarationSummary,
    string LegalLimitation,
    MahaRegistrationStatus RegistrationStatus,
    string SourceRightsStatus);

public sealed record MahaReraDisclosures(
    string ReraNonCertificationNotice,
    string NoCleanTitleNotice,
    string MandatoryDisclosureNotice,
    string UnindexedComplaintsNotice,
    string DeveloperDeclarationNotice,
    string MissingDocumentCaveat,
    string ZeroMatchesNotice,
    string UnavailableNotice,
    string NonExhaustiveScopeNotice,
    string LegalAdviceNotice,
    string PrivacyNotice,
    string EntitlementNotice,
    string SyntheticOnlyNotice,
    string ProvenanceOnlyNotice,
    string MarathiDraftNotice)
{
    public static MahaReraDisclosures Create() => new(
        MahaReraLimits.ReraNonCertificationNotice,
        MahaReraLimits.NoCleanTitleNotice,
        MahaReraLimits.MandatoryDisclosureNotice,
        MahaReraLimits.UnindexedComplaintsNotice,
        MahaReraLimits.DeveloperDeclarationNotice,
        MahaReraLimits.MissingDocumentCaveat,
        MahaReraLimits.ZeroMatchesNotice,
        MahaReraLimits.UnavailableNotice,
        MahaReraLimits.NonExhaustiveScopeNotice,
        MahaReraLimits.LegalAdviceNotice,
        MahaReraLimits.PrivacyNotice,
        MahaReraLimits.EntitlementNotice,
        MahaReraLimits.SyntheticOnlyNotice,
        MahaReraLimits.ProvenanceOnlyNotice,
        MahaReraLimits.MarathiDraftNotice);
}

public sealed record MahaReraCoverage(string State, string CountLabel, string Notice);

public static class MahaReraCoverageFormatter
{
    // Non-coercion: a null or non-positive count forces UNAVAILABLE or UNKNOWN.
    // RECORDED_MATCH is emitted only with a positive count; UNAVAILABLE and
    // UNKNOWN never become registered, compliant or certified.
    public static MahaReraCoverage FormatProjects(
        MahaCoverageState state, int? count, string? locale = null)
    {
        var marathi = locale == MahaReraLimits.LocaleMarathi;
        return state switch
        {
            MahaCoverageState.Unavailable => new MahaReraCoverage(
                MahaReraLimits.CoverageUnavailable, MahaReraLimits.UnavailableCountLabel,
                MahaReraLimits.UnavailableNotice),
            MahaCoverageState.Unknown => new MahaReraCoverage(
                MahaReraLimits.CoverageUnknown, MahaReraLimits.UnknownCountLabel,
                MahaReraLimits.ZeroMatchesNotice),
            MahaCoverageState.RecordedMatch when count is > 0 => new MahaReraCoverage(
                MahaReraLimits.CoverageRecorded,
                marathi ? MahaReraLimits.RecordedCountLabelMr : MahaReraLimits.RecordedCountLabel,
                marathi ? MahaReraLimits.RecordedCountNoticeMr : MahaReraLimits.RecordedCountNotice),
            _ => new MahaReraCoverage(
                MahaReraLimits.CoverageUnavailable, MahaReraLimits.UnavailableCountLabel,
                MahaReraLimits.UnavailableNotice),
        };
    }

    public static MahaReraCoverage FormatPromoters(MahaCoverageState state, int? count) =>
        state switch
        {
            MahaCoverageState.RecordedMatch when count is > 0 => new MahaReraCoverage(
                MahaReraLimits.CoverageRecorded, MahaReraLimits.PromoterCountLabel,
                MahaReraLimits.PromoterCountNotice),
            MahaCoverageState.Unknown => new MahaReraCoverage(
                MahaReraLimits.CoverageUnknown, MahaReraLimits.UnknownCountLabel,
                MahaReraLimits.ZeroMatchesNotice),
            _ => new MahaReraCoverage(
                MahaReraLimits.CoverageUnavailable, MahaReraLimits.UnavailableCountLabel,
                MahaReraLimits.UnavailableNotice),
        };
}

// Validated request produced only by the pure validator. A rejected request
// never yields a query, and the registration number is echoed only after it has
// passed the strict allow-list/pattern check.
public sealed record MahaReraQuery(
    string RegistrationNumber, string Locale, string Operation, MahaReraProvenance Provenance);

public sealed record MahaReraValidationResult(
    bool Valid, IReadOnlyList<MahaReraError> Errors, MahaReraQuery? Query)
{
    public static MahaReraValidationResult Accepted(MahaReraQuery query) =>
        new(true, Array.Empty<MahaReraError>(), query);

    public static MahaReraValidationResult Denied(IReadOnlyList<MahaReraError> errors) =>
        new(false, errors, null);
}
