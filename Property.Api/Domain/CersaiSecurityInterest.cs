using System.Text.RegularExpressions;

namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic CERSAI asset
// security-interest / encumbrance preview defined by the accepted NET086
// contract and implemented by MHP-NET-087. No transport, identity, HTTP, EF,
// provider or persistence type belongs here. Every value is a bounded synthetic
// preview marker: a CERSAI registration under the SARFAESI Act 2002 never
// certifies title, marketable title, ownership, valuation, priority,
// enforceability or freedom from other encumbrances.
public static class CersaiLimits
{
    public const string Contract = "property-cersai-security-interest-preview";
    public const string ContractStory = "MHP-NET-086";

    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";
    public const string SourceRightsNotApproved = "NOT_APPROVED";

    public const string OperationSecurityInterest = "GET_CERSAI_SECURITY_INTEREST";
    public const string OperationCharges = "GET_ENCUMBRANCE_CHARGES";

    // Closed coverage states. NOT_INDEXED and UNAVAILABLE are distinct and
    // neither implies a satisfied, clear or no-charge record.
    public const string CoverageRecorded = "RECORDED_MATCH";
    public const string CoverageNotIndexed = "NOT_INDEXED";
    public const string CoverageUnavailable = "UNAVAILABLE";

    // Asset category catalog (closed).
    public const string AssetImmovableProperty = "IMMOVABLE_PROPERTY";
    public const string AssetMovablePlantMachinery = "MOVABLE_PLANT_MACHINERY";
    public const string AssetReceivables = "RECEIVABLES";
    public const string AssetInventoryStock = "INVENTORY_STOCK";
    public const string AssetVehicles = "VEHICLES";
    public const string AssetSecuritiesShares = "SECURITIES_SHARES";

    // Registered charge type catalog (closed) and satisfaction states (closed).
    public const string ChargeEquitableMortgage = "EQUITABLE_MORTGAGE";
    public const string ChargeSimpleMortgage = "SIMPLE_MORTGAGE";
    public const string ChargeHypothecation = "HYPOTHECATION";
    public const string ChargeRegisteredCharge = "REGISTERED_CHARGE";

    public const string SatisfactionActive = "ACTIVE";
    public const string SatisfactionSatisfied = "SATISFIED";
    public const string SatisfactionPartiallySatisfied = "PARTIALLY_SATISFIED";
    public const string SatisfactionNotIndexed = "NOT_INDEXED";

    // Non-color indicator vocabulary. Color is never the sole status carrier.
    public const string ShapeTriangle = "triangle";
    public const string ShapeCheck = "check";
    public const string ShapeHalfCircle = "half-circle";
    public const string ShapeSquare = "square";
    public const string SymbolActive = "!";
    public const string SymbolSatisfied = "OK";
    public const string SymbolPartial = "~";
    public const string SymbolNotIndexed = "?";

    public const string LenderScA = "LENDER_SC_A";
    public const string LenderScB = "LENDER_SC_B";
    public const string LenderNbfcC = "LENDER_NBFC_C";

    public const string ReviewStatusEnglish = "canonical-english";
    public const string ReviewStatusMarathi = "draft-pending-human-linguistic-and-legal-review";

    // Strict bounded scalar limits. The HTTP slice must enforce these before
    // decoding; oversized values never reach a fixture lookup or an error echo.
    public const int AssetIdLength = 14;
    public const int SurveyMaxLength = 12;
    public const int MaxTextLength = 128;
    public const int MaxUnknownFields = 32;
    public const string AssetIdPattern = "^CER-[0-9]{10}$";
    public const string SurveyPattern = "^[0-9]{1,4}[A-Z]{0,2}/([A-Z]{1,2}/)?[0-9]{1,4}$";

    public const string FieldRequest = "request";
    public const string FieldAssetId = "assetId";
    public const string FieldSurveyNumber = "surveyNumber";
    public const string FieldLang = "lang";

    public const string LocaleEnglish = "en";
    public const string LocaleMarathi = "mr";
    public static readonly string[] SupportedLocales = [LocaleEnglish, LocaleMarathi];

    // Accepted synthetic fixture allow-lists from the NET086 contract.
    public static readonly string[] AllowedFixtureIds =
        ["CER-0000000001", "CER-0000000002", "CER-0000000003"];
    public static readonly string[] AllowedSurveyValues = ["231/A/512", "88/412", "17B/903"];

    public static readonly string[] CoverageStates =
        [CoverageRecorded, CoverageNotIndexed, CoverageUnavailable];
    public static readonly string[] AssetCategories =
        [AssetImmovableProperty, AssetMovablePlantMachinery, AssetReceivables,
         AssetInventoryStock, AssetVehicles, AssetSecuritiesShares];
    public static readonly string[] ChargeTypes =
        [ChargeEquitableMortgage, ChargeSimpleMortgage, ChargeHypothecation, ChargeRegisteredCharge];
    public static readonly string[] SatisfactionStatuses =
        [SatisfactionActive, SatisfactionSatisfied, SatisfactionPartiallySatisfied, SatisfactionNotIndexed];
    public static readonly string[] LenderCodes = [LenderScA, LenderScB, LenderNbfcC];
    public static readonly string[] IndicatorShapes =
        [ShapeTriangle, ShapeCheck, ShapeHalfCircle, ShapeSquare];

    public static readonly string[] PendingHumanGates =
        ["G04", "G05", "G07", "CERSAI_SOURCE_RIGHTS_REVIEW", "CHARGE_REGISTER_DOCUMENT_REVIEW",
         "LEGAL_TITLE_REVIEW", "SARFAESI_LEGAL_REVIEW", "MR_LINGUISTIC_REVIEW"];

    // Closed deny-lists. Classification always rejects; no key is ever echoed
    // or allowed to influence a projection.
    public static readonly string[] PrivateFields =
        ["lenderName", "accountNumber", "ifsc", "pan", "customerId", "loanAccountNumber",
         "branchAddress", "contactNumber", "documentImage", "ownerPhone", "ownerEmail",
         "aadhaar", "aadhaarNumber", "governmentId", "directContactAddress", "sellerContact",
         "contactPhone", "contactEmail", "password", "token", "accessToken", "refreshToken",
         "apiKey", "authorization", "otp"];

    public static readonly string[] MutationFields =
        ["clearTitle", "titleVerified", "verifiedOwnership", "noEncumbrance", "clearCharge",
         "certifiedChargeRegister", "governmentCertified", "priorityConfirmed", "valuationCertified",
         "sanctionedLoan", "grantEntitlement", "bypassEntitlement", "canViewPaidIntelligence",
         "entitlement", "permissions", "role", "userId", "principal", "isAdmin", "approved", "verified"];

    public static readonly string[] SourceRightsAssertionFields =
        ["liveCersaiFeed", "officialCersaiFeed", "certifiedChargeRegister", "bankSourceRight",
         "bankSourceRightsApproved", "sourceRightsApproved", "certifiedSecurityInterest",
         "governmentVerifiedChargeData", "certifiedCersaiExtract"];

    public static readonly string[] ForbiddenResponseFields =
        ["echoedInput", "stackTrace", "connectionString", "serverPath", "credential",
         "accountNumber", "ifsc", "pan", "customerId", "lenderName", "assetIdEcho"];

    // Bounded response labels from the accepted NET086 exact examples.
    public const string RecordedSecurityInterestCountLabel = "1 synthetic security interest matched";
    public const string RecordedSecurityInterestNotice = "Synthetic CERSAI preview only";
    public const string RecordedChargeCountLabel = "2 synthetic charges matched";
    public const string RecordedChargeNotice = "Synthetic CERSAI charge register only";
    public const string NotIndexedCountLabel = "No indexed synthetic security interest";
    public const string NotIndexedNotice = "Unindexed CERSAI preview fails closed";
    public const string UnavailableCountLabel = "Coverage unavailable";
    public const string UnavailableNotice = "CERSAI preview unavailable and fails closed";

    // Verbatim legal copy from the accepted NET086 contract. Never softened.
    public const string SarfaesiRegistrationNotice =
        "Registration of security interest with the Central Registry of Securitisation Asset Reconstruction and Security Interest of India (CERSAI) is a statutory record under the Securitisation and Reconstruction of Financial Assets and Enforcement of Security Interest Act, 2002 (SARFAESI Act 2002). It does NOT certify title, marketable title, ownership, valuation, priority, enforceability or freedom from other encumbrances.";
    public const string NoCleanEncumbranceNotice =
        "A CERSAI search showing no registered charge is not proof of an unencumbered property. Unregistered equitable mortgages by deposit of title deeds, oral arrangements, statutory or tax liens, and revenue (RoR / 7-12) entries are not certified by CERSAI.";
    public const string NotIndexedFailClosedNotice =
        "An unindexed, unavailable or offline CERSAI lookup fails closed: missing records are strictly NOT_INDEXED / UNAVAILABLE and never a satisfied, clear or no-charge conclusion.";
    public const string NoSatisfactionGuaranteeNotice =
        "A satisfied or discharged charge entry reflects a recorded satisfaction only; it is not a guarantee that no other charge, claim, litigation or undisclosed encumbrance exists.";
    public const string NoPriorityOrEnforceabilityNotice =
        "Charge priority, valuation and enforcement steps under the SARFAESI Act 2002 (including section 13 measures) and any DRT / DRAT proceeding are outside this preview and are not concluded here.";
    public const string DrtExclusionNotice =
        "Debt Recovery Tribunal (DRT / DRAT financial encumbrance) excluded";
    public const string StrictZeroDefectNotice =
        "Strict Zero-Defect Non-Coercion Rule: Absence of recorded adverse entries, missing records, or unindexed documents is NEVER a guarantee of zero defects or clean title. A search showing no registered charges does not confirm that unrecorded encumbrances, family partition claims, or pending litigation do not exist.";
    public const string EcScopeNotice =
        "Statutory Caveat: Encumbrance Certificate (EC / Form 15) reflects only registered documents entered in Sub-Registrar Index-II. Unregistered equitable mortgages by deposit of title deeds, oral agreements, statutory tax liens, and revenue entries (RoR / 7-12) are not certified.";
    public const string LegalAdviceNotice =
        "This preview is informational and is not legal advice, a title report, a charge certificate or a litigation certificate. Marathi copy remains draft-pending human linguistic and legal review; only English notices are approved.";
    public const string PrivacyNotice =
        "Lenders and parties are anonymized codes; no account number, IFSC, PAN, customer identifier, contact detail, identity number or document image is returned or logged.";
    public const string MandatoryDisclosureNotice =
        "Mandatory statutory disclosure: Legal disclaimers cannot be bypassed, dismissed, or hidden in accordance with Maharashtra property disclosure requirements.";
    public const string NoPaymentOrValuationClaim =
        "No charge amount returned by this preview is a valuation, a payoff figure, a demand or a payment instrument; no payment is accepted or initiated here.";

    public const string ProvenanceStatement =
        "Every CERSAI asset id, asset category, registered security interest, anonymized lender, charge amount, registration date and satisfaction state returned by a later implementation must carry explicit synthetic provenance and a visible informational-only notice. No fixture represents a real CERSAI registration, a real bank or financial institution, a real charge, a title opinion, a priority/valuation conclusion or legal advice.";

    public static string ReviewStatus(string locale) =>
        locale == LocaleMarathi ? ReviewStatusMarathi : ReviewStatusEnglish;
}

// Closed code set from the accepted NET086 constraints. Messages are constant
// client-safe copy; no rejected value or diagnostic detail is ever echoed.
public static class CersaiErrorCodes
{
    public const string InvalidAssetId = "INVALID_ASSET_ID";
    public const string UnknownAssetId = "UNKNOWN_ASSET_ID";
    public const string InvalidSurveyNumber = "INVALID_SURVEY_NUMBER";
    public const string UnknownSurveyNumber = "UNKNOWN_SURVEY_NUMBER";
    public const string InvalidLocale = "INVALID_LOCALE";
    public const string InvalidQuery = "INVALID_QUERY";
    public const string InvalidJson = "INVALID_JSON";
    public const string InvalidPayloadSize = "INVALID_PAYLOAD_SIZE";
    public const string UnknownFieldsPresent = "UNKNOWN_FIELDS_PRESENT";
    public const string PrivateFieldsPresent = "PRIVATE_FIELDS_PRESENT";
    public const string MutationFieldsPresent = "MUTATION_FIELDS_PRESENT";
    public const string SourceRightsDenied = "SOURCE_RIGHTS_DENIED";

    public static readonly string[] All =
        [InvalidAssetId, UnknownAssetId, InvalidSurveyNumber, UnknownSurveyNumber,
         InvalidLocale, InvalidQuery, InvalidJson, InvalidPayloadSize, UnknownFieldsPresent,
         PrivateFieldsPresent, MutationFieldsPresent, SourceRightsDenied];

    public static readonly IReadOnlyDictionary<string, string> ClientMessages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [InvalidAssetId] = "Asset id is malformed or unsupported by this preview.",
            [UnknownAssetId] = "Asset id is not recognised by this preview.",
            [InvalidSurveyNumber] = "Survey number is malformed or unsupported by this preview.",
            [UnknownSurveyNumber] = "Survey number is not recognised by this preview.",
            [InvalidLocale] = "Locale is not supported by this preview.",
            [InvalidQuery] = "Request contains a field or value outside the accepted preview envelope.",
            [InvalidJson] = "Request body is not well-formed JSON.",
            [InvalidPayloadSize] = "Request exceeds the supported bounded size limit.",
            [UnknownFieldsPresent] = "Request contains a field outside the accepted preview envelope.",
            [PrivateFieldsPresent] = "Request contains a private field that is never accepted.",
            [MutationFieldsPresent] = "Request contains a field that cannot be asserted by this preview.",
            [SourceRightsDenied] = "A live CERSAI feed, certified charge register or bank source right cannot be asserted by this preview.",
        };
}

public sealed record CersaiError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

public sealed record CersaiProvenance(
    string Kind, bool NotLive, string SourceRightsStatus, string Statement)
{
    public static CersaiProvenance Synthetic() => new(
        CersaiLimits.SyntheticProvenanceKind, true, CersaiLimits.SourceRightsNotApproved,
        "Synthetic preview only: no live CERSAI portal connection, certified charge register, title opinion, priority/valuation conclusion or legal advice.");
}

// Typed enums give the domain a closed asset-category / charge-type /
// satisfaction / coverage vocabulary; wire codes come from CersaiWire so JSON
// parity stays exact without leaking enum names to consumers.
public enum AssetCategory
{
    ImmovableProperty, MovablePlantMachinery, Receivables,
    InventoryStock, Vehicles, SecuritiesShares
}

public enum ChargeType
{
    EquitableMortgage, SimpleMortgage, Hypothecation, RegisteredCharge
}

public enum SatisfactionStatus
{
    Active, Satisfied, PartiallySatisfied, NotIndexed
}

public enum CersaiCoverageState
{
    RecordedMatch, NotIndexed, Unavailable
}

public static class CersaiWire
{
    public static string Code(AssetCategory category) => category switch
    {
        AssetCategory.ImmovableProperty => CersaiLimits.AssetImmovableProperty,
        AssetCategory.MovablePlantMachinery => CersaiLimits.AssetMovablePlantMachinery,
        AssetCategory.Receivables => CersaiLimits.AssetReceivables,
        AssetCategory.InventoryStock => CersaiLimits.AssetInventoryStock,
        AssetCategory.Vehicles => CersaiLimits.AssetVehicles,
        AssetCategory.SecuritiesShares => CersaiLimits.AssetSecuritiesShares,
        _ => throw new ArgumentOutOfRangeException(nameof(category)),
    };

    public static string Code(ChargeType chargeType) => chargeType switch
    {
        ChargeType.EquitableMortgage => CersaiLimits.ChargeEquitableMortgage,
        ChargeType.SimpleMortgage => CersaiLimits.ChargeSimpleMortgage,
        ChargeType.Hypothecation => CersaiLimits.ChargeHypothecation,
        ChargeType.RegisteredCharge => CersaiLimits.ChargeRegisteredCharge,
        _ => throw new ArgumentOutOfRangeException(nameof(chargeType)),
    };

    public static string Code(SatisfactionStatus status) => status switch
    {
        SatisfactionStatus.Active => CersaiLimits.SatisfactionActive,
        SatisfactionStatus.Satisfied => CersaiLimits.SatisfactionSatisfied,
        SatisfactionStatus.PartiallySatisfied => CersaiLimits.SatisfactionPartiallySatisfied,
        SatisfactionStatus.NotIndexed => CersaiLimits.SatisfactionNotIndexed,
        _ => throw new ArgumentOutOfRangeException(nameof(status)),
    };

    public static string Code(CersaiCoverageState state) => state switch
    {
        CersaiCoverageState.RecordedMatch => CersaiLimits.CoverageRecorded,
        CersaiCoverageState.NotIndexed => CersaiLimits.CoverageNotIndexed,
        CersaiCoverageState.Unavailable => CersaiLimits.CoverageUnavailable,
        _ => throw new ArgumentOutOfRangeException(nameof(state)),
    };
}

public sealed record AssetCategoryDefinition(
    string Code, AssetCategory Category, string LabelEn, string LabelMr);

public sealed record ChargeTypeDefinition(
    string Code, ChargeType ChargeType, string LabelEn, string LabelMr, string Definition);

public sealed record SatisfactionStatusDefinition(
    string Code, SatisfactionStatus Status, string LabelEn,
    string Symbol, string Shape, string AriaLabel, bool ColorAlone);

// Non-color accessibility indicator: color is never the sole status carrier and
// no aria label may assert title, priority, satisfaction guarantee or a clean
// encumbrance conclusion.
public sealed record CersaiIndicator(
    string Symbol, string Shape, string TextLabel, string AriaLabel, bool ColorAlone)
{
    public bool IsClientSafe =>
        !ColorAlone
        && CersaiLimits.IndicatorShapes.Contains(Shape, StringComparer.Ordinal)
        && !string.IsNullOrWhiteSpace(Symbol)
        && !string.IsNullOrWhiteSpace(AriaLabel)
        && !AriaLabel.StartsWith("Certified", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.StartsWith("Guaranteed", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("clean-title", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("no-encumbrance", StringComparison.OrdinalIgnoreCase);
}

public static class AssetCategoryCatalog
{
    public static readonly IReadOnlyList<AssetCategoryDefinition> All =
    [
        new(CersaiLimits.AssetImmovableProperty, AssetCategory.ImmovableProperty,
            "Immovable property", "स्थावर मालमत्ता"),
        new(CersaiLimits.AssetMovablePlantMachinery, AssetCategory.MovablePlantMachinery,
            "Movable plant and machinery", "जंगम यंत्रसामग्री"),
        new(CersaiLimits.AssetReceivables, AssetCategory.Receivables,
            "Receivables", "प्राप्य रक्का"),
        new(CersaiLimits.AssetInventoryStock, AssetCategory.InventoryStock,
            "Inventory and stock", "साठा"),
        new(CersaiLimits.AssetVehicles, AssetCategory.Vehicles,
            "Vehicles", "वाहने"),
        new(CersaiLimits.AssetSecuritiesShares, AssetCategory.SecuritiesShares,
            "Securities and shares", "सिक्युरिटीज व समभाग"),
    ];

    public static AssetCategoryDefinition Resolve(string? code) =>
        All.FirstOrDefault(item => item.Code == code) ?? All[0];

    public static string Label(AssetCategory category, string locale) =>
        locale == CersaiLimits.LocaleMarathi
            ? All.First(item => item.Category == category).LabelMr
            : All.First(item => item.Category == category).LabelEn;
}

public static class ChargeTypeCatalog
{
    public static readonly IReadOnlyList<ChargeTypeDefinition> All =
    [
        new(CersaiLimits.ChargeEquitableMortgage, ChargeType.EquitableMortgage,
            "Equitable mortgage", "समान गहाण",
            "Security interest created by deposit of title documents; not necessarily a registered Index-II instrument."),
        new(CersaiLimits.ChargeSimpleMortgage, ChargeType.SimpleMortgage,
            "Simple mortgage", "साधा गहाण",
            "Registered mortgage creating a charge over immovable property without transfer of possession."),
        new(CersaiLimits.ChargeHypothecation, ChargeType.Hypothecation,
            "Hypothecation", "गहाणखत (हायपोथिकेशन)",
            "Charge over movable assets or receivables without delivery of possession."),
        new(CersaiLimits.ChargeRegisteredCharge, ChargeType.RegisteredCharge,
            "Registered charge", "नोंदणीकृत बोजा",
            "Other registered security interest recorded with the central registry."),
    ];

    public static ChargeTypeDefinition Resolve(string? code) =>
        All.FirstOrDefault(item => item.Code == code) ?? All[0];

    public static string Label(ChargeType chargeType, string locale) =>
        locale == CersaiLimits.LocaleMarathi
            ? All.First(item => item.ChargeType == chargeType).LabelMr
            : All.First(item => item.ChargeType == chargeType).LabelEn;
}

public static class SatisfactionStatusCatalog
{
    public static readonly IReadOnlyList<SatisfactionStatusDefinition> All =
    [
        new(CersaiLimits.SatisfactionActive, SatisfactionStatus.Active,
            "Active charge", CersaiLimits.SymbolActive, CersaiLimits.ShapeTriangle,
            "Active registered security interest", false),
        new(CersaiLimits.SatisfactionSatisfied, SatisfactionStatus.Satisfied,
            "Satisfied / discharged", CersaiLimits.SymbolSatisfied, CersaiLimits.ShapeCheck,
            "Registered security interest satisfied", false),
        new(CersaiLimits.SatisfactionPartiallySatisfied, SatisfactionStatus.PartiallySatisfied,
            "Partially satisfied", CersaiLimits.SymbolPartial, CersaiLimits.ShapeHalfCircle,
            "Security interest partially satisfied", false),
        new(CersaiLimits.SatisfactionNotIndexed, SatisfactionStatus.NotIndexed,
            "Not indexed / unavailable", CersaiLimits.SymbolNotIndexed, CersaiLimits.ShapeSquare,
            "Charge index not available, fails closed", false),
    ];

    // Unknown or absent codes fail closed to NOT_INDEXED; never to satisfied.
    public static SatisfactionStatusDefinition Resolve(string? code) =>
        All.FirstOrDefault(item => item.Code == code) ?? All[3];

    public static CersaiIndicator Indicator(SatisfactionStatus status)
    {
        var d = All.First(item => item.Status == status);
        return new CersaiIndicator(d.Symbol, d.Shape, d.LabelEn, d.AriaLabel, d.ColorAlone);
    }
}

// Bounded synthetic domain records. Nullable satisfaction dates preserve the
// contract's unknown-versus-zero distinction: an absent date is null, never an
// epoch placeholder, and an unindexed fixture never coerces to satisfied.
public sealed record CersaiSecurityInterest(
    string ChargeId,
    ChargeType ChargeType,
    string LenderCode,
    string RegistrationDate,
    string RegistrationNumber,
    SatisfactionStatus SatisfactionStatus,
    string? SatisfactionDate,
    string ChargeAmountINR,
    string SourceRightsStatus);

public sealed record CersaiAsset(
    string AssetId,
    AssetCategory AssetCategory,
    string SurveyNumber,
    IReadOnlyList<CersaiSecurityInterest> SecurityInterests,
    CersaiCoverageState CoverageState,
    string SourceRightsStatus);

public sealed record CersaiCharge(
    string AssetId,
    string SurveyNumber,
    string? ChargeId,
    ChargeType? ChargeType,
    string? LenderCode,
    string? RegistrationDate,
    SatisfactionStatus SatisfactionStatus,
    string? SatisfactionDate,
    string NonColorIndicator,
    string SourceRightsStatus);

public static class CersaiFixtureCatalog
{
    public static readonly IReadOnlyList<CersaiAsset> Assets =
    [
        new("CER-0000000001", AssetCategory.ImmovableProperty, "231/A/512",
            [new("CHG-0001-A", ChargeType.SimpleMortgage, CersaiLimits.LenderScA,
                  "2019-08-14", "CERSAI-2019-008144", SatisfactionStatus.Active,
                  null, "4500000", CersaiLimits.SourceRightsNotApproved)],
            CersaiCoverageState.RecordedMatch, CersaiLimits.SourceRightsNotApproved),
        new("CER-0000000002", AssetCategory.ImmovableProperty, "88/412",
            [new("CHG-0002-A", ChargeType.EquitableMortgage, CersaiLimits.LenderNbfcC,
                  "2017-03-02", "CERSAI-2017-003102", SatisfactionStatus.Satisfied,
                  "2024-06-12", "2800000", CersaiLimits.SourceRightsNotApproved)],
            CersaiCoverageState.RecordedMatch, CersaiLimits.SourceRightsNotApproved),
        new("CER-0000000003", AssetCategory.ImmovableProperty, "17B/903",
            [], CersaiCoverageState.NotIndexed, CersaiLimits.SourceRightsNotApproved),
    ];

    public static readonly IReadOnlyList<CersaiCharge> Charges =
    [
        new("CER-0000000001", "231/A/512", "CHG-0001-A", ChargeType.SimpleMortgage,
            CersaiLimits.LenderScA, "2019-08-14", SatisfactionStatus.Active, null,
            CersaiLimits.SymbolActive, CersaiLimits.SourceRightsNotApproved),
        new("CER-0000000002", "88/412", "CHG-0002-A", ChargeType.EquitableMortgage,
            CersaiLimits.LenderNbfcC, "2017-03-02", SatisfactionStatus.Satisfied, "2024-06-12",
            CersaiLimits.SymbolSatisfied, CersaiLimits.SourceRightsNotApproved),
        new("CER-0000000002", "88/412", "CHG-0002-B", ChargeType.Hypothecation,
            CersaiLimits.LenderScB, "2021-11-19", SatisfactionStatus.PartiallySatisfied, null,
            CersaiLimits.SymbolPartial, CersaiLimits.SourceRightsNotApproved),
        new("CER-0000000003", "17B/903", null, null, null, null,
            SatisfactionStatus.NotIndexed, null, CersaiLimits.SymbolNotIndexed,
            CersaiLimits.SourceRightsNotApproved),
    ];

    public static CersaiAsset? Asset(string? assetId) =>
        Assets.FirstOrDefault(item => item.AssetId == assetId);

    public static IReadOnlyList<CersaiCharge> ChargesFor(string? assetId, string? surveyNumber = null) =>
        Charges.Where(item => item.AssetId == assetId
                              && (surveyNumber is null || item.SurveyNumber == surveyNumber)).ToArray();
}

public sealed record CersaiDisclosures(
    string SarfaesiRegistrationNotice,
    string NoCleanEncumbranceNotice,
    string NotIndexedFailClosedNotice,
    string NoSatisfactionGuaranteeNotice,
    string NoPriorityOrEnforceabilityNotice,
    string DrtExclusionNotice,
    string StrictZeroDefectNotice,
    string EcScopeNotice,
    string LegalAdviceNotice,
    string PrivacyNotice,
    string MandatoryDisclosureNotice,
    string NoPaymentOrValuationClaim)
{
    public static CersaiDisclosures Create() => new(
        CersaiLimits.SarfaesiRegistrationNotice,
        CersaiLimits.NoCleanEncumbranceNotice,
        CersaiLimits.NotIndexedFailClosedNotice,
        CersaiLimits.NoSatisfactionGuaranteeNotice,
        CersaiLimits.NoPriorityOrEnforceabilityNotice,
        CersaiLimits.DrtExclusionNotice,
        CersaiLimits.StrictZeroDefectNotice,
        CersaiLimits.EcScopeNotice,
        CersaiLimits.LegalAdviceNotice,
        CersaiLimits.PrivacyNotice,
        CersaiLimits.MandatoryDisclosureNotice,
        CersaiLimits.NoPaymentOrValuationClaim);
}

public sealed record CersaiCoverage(string State, string CountLabel, string Notice);

public static class CersaiCoverageFormatter
{
    // Non-coercion: a null or non-positive count forces UNAVAILABLE or NOT_INDEXED.
    // RECORDED_MATCH is emitted only with a positive count; an unindexed or
    // unavailable lookup never becomes satisfied, clear or no-charge.
    public static CersaiCoverage FormatSecurityInterests(CersaiCoverageState state, int? count) =>
        state switch
        {
            CersaiCoverageState.RecordedMatch when count is > 0 => new CersaiCoverage(
                CersaiLimits.CoverageRecorded, CersaiLimits.RecordedSecurityInterestCountLabel,
                CersaiLimits.RecordedSecurityInterestNotice),
            CersaiCoverageState.NotIndexed => new CersaiCoverage(
                CersaiLimits.CoverageNotIndexed, CersaiLimits.NotIndexedCountLabel,
                CersaiLimits.NotIndexedNotice),
            _ => new CersaiCoverage(
                CersaiLimits.CoverageUnavailable, CersaiLimits.UnavailableCountLabel,
                CersaiLimits.UnavailableNotice),
        };

    public static CersaiCoverage FormatCharges(CersaiCoverageState state, int? count) =>
        state switch
        {
            CersaiCoverageState.RecordedMatch when count is > 0 => new CersaiCoverage(
                CersaiLimits.CoverageRecorded, CersaiLimits.RecordedChargeCountLabel,
                CersaiLimits.RecordedChargeNotice),
            CersaiCoverageState.NotIndexed => new CersaiCoverage(
                CersaiLimits.CoverageNotIndexed, CersaiLimits.NotIndexedCountLabel,
                CersaiLimits.NotIndexedNotice),
            _ => new CersaiCoverage(
                CersaiLimits.CoverageUnavailable, CersaiLimits.UnavailableCountLabel,
                CersaiLimits.UnavailableNotice),
        };
}

// Validated request produced only by the pure validator. A rejected request
// never yields a query, and the asset id / survey number are echoed only after
// strict pattern and allow-list checks have passed.
public sealed record CersaiQuery(
    string AssetId,
    string? SurveyNumber,
    string Locale,
    string Operation,
    CersaiProvenance Provenance);

public sealed record CersaiValidationResult(
    bool Valid, IReadOnlyList<CersaiError> Errors, CersaiQuery? Query)
{
    public static CersaiValidationResult Accepted(CersaiQuery query) =>
        new(true, Array.Empty<CersaiError>(), query);

    public static CersaiValidationResult Denied(IReadOnlyList<CersaiError> errors) =>
        new(false, errors, null);
}
