using System.Text.RegularExpressions;

namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic Record of
// Rights (RoR / 7-12 Satbara Utara), survey/gat boundary and mutation (Ferfar)
// register preview (accepted NET066 contract, implemented by MHP-NET-067).
// No transport, identity, HTTP, EF, provider, persistence or client-cutover
// type belongs here. Every value is a bounded synthetic preview marker: no
// title, ownership, litigation, government-certification or source-rights
// conclusion is derived. Area arithmetic is exact integer/rational; no
// IEEE-754 intermediate is used and missing values never become a false zero.
public static class RecordOfRightsLimits
{
    public const string Contract = "property-record-of-rights-preview";
    public const string ContractStory = "MHP-NET-066";

    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";

    public const string OperationExtract = "GET_ROR_EXTRACT";
    public const string OperationMutations = "GET_ROR_MUTATIONS";

    public const string ExtractAvailable = "AVAILABLE";
    public const string ExtractUnavailable = "UNAVAILABLE";

    public const string CoverageRecorded = "RECORDED_COUNT";
    public const string CoverageZero = "ZERO_RECORDED";
    public const string CoverageUnavailable = "UNAVAILABLE";

    public const string OccupantClassOne = "OCCUPANT_CLASS_I";
    public const string OccupantClassTwo = "OCCUPANT_CLASS_II";
    public const string OccupantHeirDisputed = "HEIR_DISPUTED";
    public const string OccupantTenureUnassessed = "TENURE_UNASSESSED";

    public const string MutationCertified = "CERTIFIED";
    public const string MutationPencilObjection = "PENCIL_PENDING_OBJECTION";
    public const string MutationUncertified = "UNCERTIFIED";
    public const string MutationUnavailable = "UNAVAILABLE";

    public const string ShapeCircle = "circle";
    public const string ShapeTriangle = "triangle";
    public const string ShapeCircleDashed = "circle-dashed";
    public const string ShapeSquare = "square";

    public const string ExtractKindAvailable = "Synthetic 7/12 / Property Card revenue extract preview";
    public const string ExtractKindUnavailable = "Unavailable";
    public const string ExtractDateNotice = "Extract date reflects synthetic snapshot time only";
    public const string MissingExtractDateNotice =
        "Extract date is missing or unverified and must never be assumed current or verified as of today.";
    public const string UnindexedExtractDateNotice = "Unindexed revenue records fail closed to Unavailable.";
    public const string ObjectionNotice =
        "A pending or pencil Ferfar entry under MLRC s.150 is not certified.";

    public const string AreaUnitSource = "LOCALE_AND_UNITS_PREVIEW_CONTRACT v1";
    public const int SqFtPerGuntha = 1089;
    public const int GunthaPerAcre = 40;
    public const int SqFtPerAcre = 43560;

    public const string LocaleEnglish = "en";
    public const string LocaleMarathi = "mr";
    public const string SourceRightsNotApproved = "NOT_APPROVED";
    public const string ReviewStatusEnglish = "canonical-english";
    public const string ReviewStatusMarathi = "draft-pending-human-linguistic-and-legal-review";

    // Bounded boundaries for untrusted scalar input. The HTTP slice must also
    // enforce a query/body size limit before decoding; oversized values never
    // reach a fixture lookup and are never echoed.
    public const int MaxListingIdLength = 64;
    public const int MaxTextLength = 128;
    public const int MaxUnknownFields = 32;

    public const string FieldRequest = "request";
    public const string FieldListingId = "listingId";
    public const string FieldLang = "lang";
    public const string FieldIncludeHistory = "includeHistory";
    public const string FieldOperation = "operation";

    public static readonly string[] SupportedLocales = [LocaleEnglish, LocaleMarathi];

    public static readonly string[] Operations = [OperationExtract, OperationMutations];

    public static readonly string[] ExtractStates = [ExtractAvailable, ExtractUnavailable];

    public static readonly string[] OccupantRoles =
        [OccupantClassOne, OccupantClassTwo, OccupantHeirDisputed, OccupantTenureUnassessed];

    public static readonly string[] MutationStatuses =
        [MutationCertified, MutationPencilObjection, MutationUncertified, MutationUnavailable];

    public static readonly string[] IndicatorShapes =
        [ShapeCircle, ShapeTriangle, ShapeCircleDashed, ShapeSquare];

    // Closed listing fixture allow-list from the accepted NET066 contract.
    public static readonly string[] AllowedFixtureIds =
    [
        "ror-pune-haveli-142", "ror-pcmc-mulshi-88", "ror-pune-maval-205",
        "ror-pcmc-purandar-unindexed", "listing-1", "listing-2"
    ];

    public static readonly string[] PendingHumanGates =
    [
        "G04", "G05", "G07", "IGR_SOURCE_RIGHTS_REVIEW", "LEGAL_TITLE_REVIEW",
        "MAHABHULEKH_SOURCE_RIGHTS_REVIEW", "SURVEY_BOUNDARY_VERIFICATION", "MR_LINGUISTIC_REVIEW"
    ];

    // Identity/contact fields that are never accepted as query keys or emitted
    // at any response depth. The RoR domain reduces occupants to a role class;
    // DPDP Act 2023 data-minimisation applies.
    public static readonly string[] PrivateFields =
    [
        "personName", "fatherName", "aadhaar", "aadhaarNumber", "occupantAadhaar", "pan",
        "mobile", "address", "contactDetail", "surveyChainDocument", "signatureImage",
        "ownerPhone", "ownerEmail", "ownerName", "governmentId", "contactPhone",
        "contactEmail", "password", "token", "accessToken", "refreshToken", "apiKey",
        "authorization", "otp"
    ];

    // Assertions this synthetic preview can never make. Such keys fail bounded
    // and never influence a projection or an error message.
    public static readonly string[] MutationFields =
    [
        "titleVerified", "verifiedOwnership", "verifiedTitle", "clearTitle", "noLitigation",
        "governmentCertified", "certifiedByGovernment", "surveyVerified", "sourceRightsApproved",
        "legalOpinion", "grantEntitlement", "bypassEntitlement", "approved", "verified",
        "entitlement", "permissions", "role", "userId", "principal", "isAdmin"
    ];

    public static readonly string[] ForbiddenResponseFields =
    [
        "personName", "fatherName", "aadhaar", "aadhaarNumber", "occupantAadhaar", "pan",
        "mobile", "address", "contactDetail", "surveyChainDocument", "signatureImage",
        "ownerPhone", "ownerEmail", "governmentId", "echoedInput", "stackTrace",
        "connectionString", "serverPath", "credential", "identityNumber"
    ];

    // Verbatim bounded legal copy from the accepted NET066 contract. These are
    // informational notices only and never certify title or source rights.
    public const string MaharashtraLandRevenueCodeNotice =
        "Record of Rights (7/12 Satbara Utara), Ferfar mutation entries and Aakar revenue assessment are fiscal land-revenue records under the Maharashtra Land Revenue Code 1966. They record liability for land revenue and mutation of names only.";
    public const string FiscalLiabilityNotice =
        "An Aakar or assessment entry is a fiscal revenue liability figure, not a market value, price, consideration or proof of payment. No tax clearance or no-dues certificate is implied.";
    public const string NoCleanTitleGuarantee =
        "A Record of Rights extract, survey/gat entry or mutation entry neither creates nor extinguishes title. The platform provides no clean-title, ownership-verification, litigation-clearance or marketable-title guarantee. Independent legal title search and qualified counsel review remain indispensable.";
    public const string SurveyBoundaryNotice =
        "Survey/gat numbers, hissa and all cultivable-area figures in this preview are synthetic. No licensed survey, physical boundary verification, measurement or revenue-office certification is asserted.";
    public const string AnonymizationNotice =
        "Occupant data is reduced to an anonymized role class. No name, identity number, contact detail or document image is stored, logged or returned; DPDP Act 2023 data-minimisation applies.";
    public const string UnavailableNotice =
        "Unavailable, unindexed, stale or suppressed revenue records fail closed to UNAVAILABLE and are never represented as nil, zero, certified or verified as of today.";
    public const string SyntheticOnlyNotice =
        "All district, village, gat, hissa, area, assessment, occupant-role, mutation and date values in this contract are synthetic fixtures with no live Mahabhulekh, IGR Maharashtra or revenue-office connection.";
    public const string ProvenanceOnlyNotice =
        "Citations to EP-21 and EP-41 are provenance only. They do not satisfy, modify or waive any original product gate, source-rights review or human approval.";

    public static string ReviewStatus(string locale) =>
        locale == LocaleMarathi ? ReviewStatusMarathi : ReviewStatusEnglish;
}

// Closed code set from the accepted NET066 constraints section. Messages are
// constant client-safe copy; no rejected value or diagnostic detail is echoed.
public static class RecordOfRightsErrorCodes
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
    [
        InvalidListingId, UnknownListingId, InvalidLocale, InvalidQuery, InvalidJson,
        InvalidPayloadSize, UnknownFieldsPresent, PrivateFieldsPresent, MutationFieldsPresent,
        SourceRightsDenied
    ];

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

public sealed record RecordOfRightsError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

public sealed record RecordOfRightsProvenance(
    string Kind, bool NotLive, bool SourceRightsApproved, string Statement)
{
    public static RecordOfRightsProvenance Synthetic() => new(
        RecordOfRightsLimits.SyntheticProvenanceKind, true, false,
        "Synthetic preview only: no live Mahabhulekh, IGR, revenue office, certified record, survey verification, title opinion or legal clearance.");
}

// Exact integer/rational cultivable area. guntha is the authoritative integer;
// sqFt = guntha * 1089 exactly and acre is the rational guntha/40. A missing,
// negative or non-integer input yields all-null fields, never a false zero;
// derived sqFt and acre stay null in that case.
public sealed record CultivableArea(
    int? Guntha, long? SqFt, int? AcreNumerator, int? AcreDenominator, string UnitSource)
{
    public static CultivableArea FromGuntha(int? guntha)
    {
        if (guntha is null || guntha < 0)
            return new CultivableArea(null, null, null, null, RecordOfRightsLimits.AreaUnitSource);
        return new CultivableArea(
            guntha.Value,
            (long)guntha.Value * RecordOfRightsLimits.SqFtPerGuntha,
            guntha.Value,
            RecordOfRightsLimits.GunthaPerAcre,
            RecordOfRightsLimits.AreaUnitSource);
    }

    public bool IsUnavailable =>
        Guntha is null || SqFt is null || AcreNumerator is null || AcreDenominator is null;

    // Decimal division is exact for the /40 denominator; no IEEE-754 double is
    // used anywhere in this domain model.
    public decimal? AcreAsDecimal =>
        AcreNumerator is null || AcreDenominator is null || AcreDenominator == 0
            ? null
            : (decimal)AcreNumerator.Value / AcreDenominator.Value;
}

// Anonymized role/tenure class only. No name, identity number, contact detail,
// family detail or document image is stored or returned.
public sealed record OccupantRole(string Code, string En, string Mr, string TransferRestriction);

public static class OccupantRolesCatalog
{
    public static readonly IReadOnlyList<OccupantRole> All =
    [
        new(RecordOfRightsLimits.OccupantClassOne,
            "Occupant Class I (Bhogwatdar Varg-1)", "भोगवटदार वर्ग-१", "none recorded"),
        new(RecordOfRightsLimits.OccupantClassTwo,
            "Occupant Class II (Bhogwatdar Varg-2 / Restricted Transfer)",
            "भोगवटदार वर्ग-२ (मर्यादित हस्तांतरण)", "restricted transfer"),
        new(RecordOfRightsLimits.OccupantHeirDisputed,
            "Disputed heir mutation / Objection registered under MLRC s.150",
            "वारसा वाद / महसूल कायदा कलम १५० अंतर्गत आक्षेप", "objection pending"),
        new(RecordOfRightsLimits.OccupantTenureUnassessed,
            "Tenure unassessed", "हक्क मोजणी अपूर्ण", "unassessed")
    ];

    public static OccupantRole? ByCode(string? code) =>
        code is null ? null : All.FirstOrDefault(role => role.Code == code);

    public static string Label(string? code, string locale)
    {
        var role = ByCode(code) ?? All.First(item => item.Code == RecordOfRightsLimits.OccupantTenureUnassessed);
        return locale == RecordOfRightsLimits.LocaleMarathi ? role.Mr : role.En;
    }
}

// Non-color accessibility indicator: color is never the sole status carrier.
public sealed record MutationIndicator(
    string Symbol, string Shape, string TextLabel, string AriaLabel, bool ColorAlone)
{
    public bool IsClientSafe =>
        !ColorAlone
        && RecordOfRightsLimits.IndicatorShapes.Contains(Shape, StringComparer.Ordinal)
        && !AriaLabel.Contains("clear title", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("verified ownership", StringComparison.OrdinalIgnoreCase)
        && !AriaLabel.Contains("no litigation", StringComparison.OrdinalIgnoreCase);
}

public sealed record MutationStatusDefinition(
    string Code, string En, string Mr, MutationIndicator Indicator, string Meaning);

public static class MutationStatusCatalog
{
    public static readonly IReadOnlyDictionary<string, MutationStatusDefinition> Catalog =
        new Dictionary<string, MutationStatusDefinition>(StringComparer.Ordinal)
        {
            [RecordOfRightsLimits.MutationCertified] = new(
                RecordOfRightsLimits.MutationCertified, "Certified Pherphar", "प्रमाणित फेरफार",
                new MutationIndicator("solid-check-in-circle", RecordOfRightsLimits.ShapeCircle,
                    "Certified", "Certified mutation entry", false),
                "Synthetic mutation entry is certified in the fixture snapshot only."),
            [RecordOfRightsLimits.MutationPencilObjection] = new(
                RecordOfRightsLimits.MutationPencilObjection,
                "Pencil entry under objection (MLRC s.150)",
                "आक्षेपाखालील पेन्सिल नोंद (महसूल कायदा कलम १५०)",
                new MutationIndicator("open-triangle-with-exclamation", RecordOfRightsLimits.ShapeTriangle,
                    "Pending objection", "Pencil mutation entry under objection", false),
                "Entry is not certified; an objection is recorded."),
            [RecordOfRightsLimits.MutationUncertified] = new(
                RecordOfRightsLimits.MutationUncertified, "Uncertified Ferfar entry",
                "अप्रमाणित फेरफार नोंद",
                new MutationIndicator("dashed-circle", RecordOfRightsLimits.ShapeCircleDashed,
                    "Uncertified", "Uncertified mutation entry", false),
                "Entry exists in the fixture but certification is not evidenced."),
            [RecordOfRightsLimits.MutationUnavailable] = new(
                RecordOfRightsLimits.MutationUnavailable, "No digitized mutation entry available",
                "डिजिटल फेरफार नोंद उपलब्ध नाही",
                new MutationIndicator("empty-square-with-dash", RecordOfRightsLimits.ShapeSquare,
                    "Unavailable", "Mutation record unavailable", false),
                "Coverage is unavailable; never zero and never verified-empty."),
        };

    // Fail closed: an unknown or null status resolves to UNAVAILABLE. A pencil
    // objection or uncertified entry is never promoted to CERTIFIED here.
    public static MutationStatusDefinition Resolve(string? status) =>
        status is not null && Catalog.ContainsKey(status)
            ? Catalog[status]
            : Catalog[RecordOfRightsLimits.MutationUnavailable];

    public static string Label(string? status, string locale)
    {
        var definition = Resolve(status);
        return locale == RecordOfRightsLimits.LocaleMarathi ? definition.Mr : definition.En;
    }
}

public sealed record MutationEntry(string EntryNumber, string Status, string Summary);

public sealed record RorFixture(
    string ListingId, string District, string Village, string Taluka,
    string SurveyGatNumber, string HissaNumber, int? Guntha, long? SqFt,
    int? AcreNumerator, int? AcreDenominator, string? PotKharaba,
    string OccupantRole, long? AakarAssessmentInr, string? AakarPeriod,
    string AakarDescription, string? ExtractDate, string ExtractState,
    string? ExtractDateNotice, IReadOnlyList<MutationEntry> MutationEntries,
    string SourceRightsStatus)
{
    public CultivableArea CultivableArea => CultivableArea.FromGuntha(Guntha);
}

public static class RorFixtures
{
    public static readonly IReadOnlyList<RorFixture> All =
    [
        new("ror-pune-haveli-142", "Pune", "Haveli", "Haveli", "Gat No. 142/1",
            "Hissa No. 1A", 12, 13068, 12, 40, "0.10 Hectare Pot-Kharaba (Class A)",
            RecordOfRightsLimits.OccupantClassOne, 140, "annual",
            "Agricultural assessment: Rs. 140/yr (Land Revenue)",
            "2026-09-12T00:00:00Z", RecordOfRightsLimits.ExtractAvailable, null,
            [new MutationEntry("Mutation Entry No. 4812", RecordOfRightsLimits.MutationCertified,
                "Certified Pherphar (synthetic)")],
            RecordOfRightsLimits.SourceRightsNotApproved),
        new("ror-pcmc-mulshi-88", "Pune (PCMC)", "Mulshi", "Mulshi", "Gat No. 88/2",
            "Hissa No. 2", 8, 8712, 8, 40, null,
            RecordOfRightsLimits.OccupantClassTwo, null, null,
            "Non-agricultural assessment pending", null,
            RecordOfRightsLimits.ExtractUnavailable,
            RecordOfRightsLimits.MissingExtractDateNotice, [],
            RecordOfRightsLimits.SourceRightsNotApproved),
        new("ror-pune-maval-205", "Pune", "Maval", "Maval", "Gat No. 205",
            "Hissa No. 1", 20, 21780, 20, 40, "0.25 Hectare Pot-Kharaba (Class B)",
            RecordOfRightsLimits.OccupantHeirDisputed, null, null,
            "Disputed revenue ledger assessment", "2026-09-12T00:00:00Z",
            RecordOfRightsLimits.ExtractAvailable, null,
            [new MutationEntry("Mutation Entry No. 5104",
                RecordOfRightsLimits.MutationPencilObjection,
                "Pencil entry under objection (MLRC s.150) (synthetic)")],
            RecordOfRightsLimits.SourceRightsNotApproved),
        new("ror-pcmc-purandar-unindexed", "Pune (PCMC)", "Purandar", "Purandar",
            "Unindexed Survey Block", "Unindexed", null, null, null, null, "Unindexed",
            RecordOfRightsLimits.OccupantTenureUnassessed, null, null,
            "Unindexed assessment", null, RecordOfRightsLimits.ExtractUnavailable,
            RecordOfRightsLimits.UnindexedExtractDateNotice, [],
            RecordOfRightsLimits.SourceRightsNotApproved),
    ];

    public static RorFixture? ByListingId(string? id) =>
        id is null ? null : All.FirstOrDefault(fixture => fixture.ListingId == id);
}

// Validated request produced only by the pure validator. A rejected request
// never yields a query, and the listing id is echoed only after it has passed
// the strict allow-list/pattern check.
public sealed record RorQuery(
    string ListingId, string Locale, string Operation, bool IncludeHistory,
    RecordOfRightsProvenance Provenance);

public sealed record RecordOfRightsValidationResult(
    bool Valid, IReadOnlyList<RecordOfRightsError> Errors, RorQuery? Query)
{
    public static RecordOfRightsValidationResult Accepted(RorQuery query) =>
        new(true, Array.Empty<RecordOfRightsError>(), query);

    public static RecordOfRightsValidationResult Denied(IReadOnlyList<RecordOfRightsError> errors) =>
        new(false, errors, null);
}
