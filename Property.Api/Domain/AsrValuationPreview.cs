using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic Maharashtra
// Annual Statement of Rates (ASR / Ready Reckoner) and stamp-duty guidance
// preview defined by the accepted NET091 contract and implemented by
// MHP-NET-092. No transport, identity, HTTP, EF, provider or persistence type
// belongs here. Every value is a bounded synthetic preview marker: ASR guidance
// never certifies title, investment returns, financial solvency, possession or
// an official IGR e-ASR lookup, and stamp-duty guidance never computes an
// amount or facilitates payment.
public static class AsrValuationLimits
{
    public const string Contract = "property-asr-valuation-preview";
    public const string ContractStory = "MHP-NET-091";
    public const string ImplementationStory = "MHP-NET-092";

    public const string OperationGetAsrValuation = "GET_ASR_VALUATION";
    public const string OperationGetStampDutyGuidance = "GET_STAMP_DUTY_GUIDANCE";

    public const string PathAsrValuation = "/property/preview/valuation/asr";
    public const string PathStampDutyGuidance = "/property/preview/valuation/stamp-duty";

    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";
    public const string SourceRightsNotApproved = "NOT_APPROVED";
    public const string Currency = "INR";

    public const string LocaleEnglish = "en";
    public const string LocaleMarathi = "mr";
    public static readonly string[] SupportedLocales = [LocaleEnglish, LocaleMarathi];

    public const int ListingIdMaxLength = 64;
    public const int MaxTextLength = 128;
    public const int MaxUnknownFields = 32;
    public const string ListingIdPattern = "^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$";

    public const string FieldRequest = "request";
    public const string FieldListingId = "listingId";
    public const string FieldLang = "lang";

    public const string EffectiveDate = "2026-04-01";
    public const string FiscalYear = "FY 2026–27 (Synthetic preview)";

    // Closed synthetic fixtures from the NET091 contract. The NOT_INDEXED shape
    // is contract-only and deliberately not a lookup fixture: a well-formed but
    // unrecognised identifier is a safe 404 until a later slice serves it.
    public const string WakadListingId = "synthetic-wakad-apartment";
    public const string HinjawadiListingId = "synthetic-hinjawadi-plot";
    public const string MissingCoverageListingId = "synthetic-missing-coverage";
    public const string NotIndexedShapeListingId = "synthetic-not-indexed-locality";

    public static readonly string[] AllowedListingIds =
    [
        WakadListingId,
        HinjawadiListingId,
        MissingCoverageListingId,
    ];

    public const string WakadZoneLabel = "Synthetic ASR Zone · PCMC Wakad Sample";
    public const string HinjawadiZoneLabel = "Synthetic ASR Zone · Suburban Plot Sample";
    public const string WakadPropertyCategory = "Residential Apartment";
    public const string HinjawadiPropertyCategory = "Development Plot";
    public const string GuidancePurpose = "Statutory stamp-duty reference guidance (synthetic informational preview only)";

    public const string MissingCoverageReason = "Missing synthetic ASR zone coverage for this preview fixture or locality";
    public const string NotIndexedReason = "Synthetic registry index has no ASR zone row for this listing or locality; NOT_INDEXED is distinct from UNAVAILABLE and never zero.";

    public const string ComputationAuthority = "Registrar of Assurances / Government of Maharashtra";
    public const string StampDutyNotice = "Synthetic ASR zone-rate reference only. Stamp duty is a statutory liability computed by the registering authority under the applicable Act, rules and tariff; this preview does not compute, estimate, certify or collect any amount and facilitates no payment.";
    public const string ComputationNotice = "Stamp duty is a statutory liability computed by the registering authority under the applicable Act, rules and tariff. This synthetic preview does not compute, estimate, certify or collect any amount.";
    public const string PaymentNotice = "No stamp-duty payment, challan, receipt or payment instruction is created, accepted or facilitated by this preview.";
    public const string StatutoryNote = "Stamp duty is a statutory liability computed by the registering authority under the applicable Act, rules and tariff. This preview is informational, does not compute or certify any amount, and facilitates no payment.";
    public const string NoLegalAdvice = "This preview is not legal advice and is not a stamp-duty certificate or determination.";

    public const string SyntheticNotice = "Synthetic local preview only; not an official IGR e-ASR lookup, official valuation, stamp-duty computation, title approval or legal advice.";
    public const string NoTitleApprovalNotice = "This preview does not approve, certify or attest title, ownership, encumbrance clearance or stamp-duty liability.";
    public const string LegalAdviceNotice = "This preview is informational and is not legal advice, a title report or a litigation certificate. Marathi copy remains draft-pending human linguistic and legal review; only English canonical notices are committed here.";
    public const string PrivacyNotice = "Owner phone numbers, email addresses, government identifiers and direct contact particulars are never collected, stored or returned by this preview. Any human-readable scope is redacted with [REDACTED].";
    public const string EntitlementNotice = "Paid intelligence and comparative valuation remain locked by server session and durable app grants. Client headers, URL parameters, local role selection and browser storage never grant access. Revocation clears all restricted preview cards immediately.";
    public const string NoAskingPriceInferenceNotice = "No asking price, registered consideration or other price input is accepted, inferred or used to derive an ASR rate, a stamp-duty amount or any title statement.";
    public const string AreaBasisNote = "Rates are per carpet square foot or per land square metre exactly as labelled; no area or rate is inferred.";

    public static readonly string[] PendingHumanGates =
    [
        "G04",
        "G05",
        "G07",
        "IGR_SOURCE_RIGHTS_REVIEW",
        "STATUTORY_STAMP_DUTY_REVIEW",
        "MAHARASHTRA_LEGAL_APPROVAL",
        "MR_LINGUISTIC_REVIEW",
        "TITLE_APPROVAL",
    ];

    public static readonly string[] ForbiddenResponseKeys =
    [
        "askingPrice",
        "registeredConsideration",
        "price",
        "dutyAmountNonZero",
        "liveIgreAsr",
        "officialValuation",
        "paymentInstruction",
    ];

    // Closed input deny-lists. Classification always rejects; no key is echoed
    // and no key can influence a projection. Envelope duplicates are unknown.
    public static readonly string[] PrivateFields =
    [
        "email", "phone", "mobile", "name", "firstName", "lastName", "ownerName",
        "ownerPhone", "ownerEmail", "address", "aadhaar", "pan", "gstin",
        "documentImage", "certificatePdf", "password", "token", "accessToken",
        "refreshToken", "apiKey", "authorization", "otp", "identityNumber",
        "buyerEmail", "buyerPhone", "contactEmail", "contactPhone",
    ];

    public static readonly string[] MutationFields =
    [
        "write", "approved", "verified", "certifiedOfficialRate", "official",
        "liveIgreAsr", "officialValuation", "paymentInstruction", "dutyAmountNonZero",
        "titleVerified", "clearTitle", "noEncumbrance", "grantEntitlement",
        "bypassEntitlement", "entitlement", "role", "userId", "isAdmin",
        "zoneCode", "area", "areaSqFt", "ratePerUnit",
    ];

    public static readonly string[] SourceRightsAssertionFields =
    [
        "sourceRightsStatus", "certifiedOfficialRate", "officialIgreAsr",
        "licensedIgreData", "certifiedRate", "governmentVerifiedRate",
    ];

    public static readonly string[] EnvelopeFields =
        ["listingId", "lang", "method", "path", "operation"];
}

// Closed wire vocabularies. Enum member names are the exact contract codes so
// Enum.GetNames and the wire mapping cannot drift; an undefined value throws
// instead of defaulting to a third unit or state.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AsrGuidanceUnit
{
    INR_PER_CARPET_SQFT,
    INR_PER_LAND_SQM,
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AsrAvailabilityState
{
    AVAILABLE,
    UNAVAILABLE,
    NOT_INDEXED,
}

public static class AsrValuationWire
{
    public static string Code(AsrGuidanceUnit unit) => unit switch
    {
        AsrGuidanceUnit.INR_PER_CARPET_SQFT => AsrGuidanceUnit.INR_PER_CARPET_SQFT.ToString(),
        AsrGuidanceUnit.INR_PER_LAND_SQM => AsrGuidanceUnit.INR_PER_LAND_SQM.ToString(),
        _ => throw new ArgumentOutOfRangeException(nameof(unit)),
    };

    public static string Code(AsrAvailabilityState state) => state switch
    {
        AsrAvailabilityState.AVAILABLE => AsrAvailabilityState.AVAILABLE.ToString(),
        AsrAvailabilityState.UNAVAILABLE => AsrAvailabilityState.UNAVAILABLE.ToString(),
        AsrAvailabilityState.NOT_INDEXED => AsrAvailabilityState.NOT_INDEXED.ToString(),
        _ => throw new ArgumentOutOfRangeException(nameof(state)),
    };
}

// Strict discriminated guidance. AVAILABLE requires a finite positive rate and
// complete metadata; UNAVAILABLE and NOT_INDEXED require a reason and null
// rate/unit/date. There is no zero, NaN or Infinity path: decimal is finite and
// the factories reject every non-positive rate.
public sealed record AsrGuidanceValue(
    AsrAvailabilityState State,
    decimal? RatePerUnit,
    AsrGuidanceUnit? Unit,
    string? EffectiveDate,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? FiscalYear,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? ZoneLabel,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? PropertyCategory,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Purpose,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Reason)
{
    public static AsrGuidanceValue Available(
        decimal ratePerUnit,
        AsrGuidanceUnit unit,
        string effectiveDate,
        string fiscalYear,
        string zoneLabel,
        string propertyCategory,
        string purpose)
    {
        if (ratePerUnit <= 0m)
            throw new ArgumentException("ASR ratePerUnit must be finite and positive.", nameof(ratePerUnit));
        return new AsrGuidanceValue(
            AsrAvailabilityState.AVAILABLE,
            ratePerUnit,
            unit,
            RequireText(effectiveDate, nameof(effectiveDate)),
            RequireText(fiscalYear, nameof(fiscalYear)),
            RequireText(zoneLabel, nameof(zoneLabel)),
            RequireText(propertyCategory, nameof(propertyCategory)),
            RequireText(purpose, nameof(purpose)),
            null);
    }

    public static AsrGuidanceValue Unavailable(string reason) =>
        new(AsrAvailabilityState.UNAVAILABLE, null, null, null, null, null, null, null,
            RequireText(reason, nameof(reason)));

    public static AsrGuidanceValue NotIndexed(string reason) =>
        new(AsrAvailabilityState.NOT_INDEXED, null, null, null, null, null, null, null,
            RequireText(reason, nameof(reason)));

    [JsonIgnore]
    public bool IsAvailable => State == AsrAvailabilityState.AVAILABLE;

    public void Validate()
    {
        switch (State)
        {
            case AsrAvailabilityState.AVAILABLE:
                if (RatePerUnit is not > 0m || Unit is null || EffectiveDate is null || FiscalYear is null
                    || ZoneLabel is null || PropertyCategory is null || Purpose is null || Reason is not null)
                    throw new InvalidOperationException(
                        "AVAILABLE ASR guidance requires a positive rate, unit, effective date, fiscal year, zone label, property category, purpose and no reason.");
                break;
            case AsrAvailabilityState.UNAVAILABLE:
            case AsrAvailabilityState.NOT_INDEXED:
                if (Reason is null || RatePerUnit is not null || Unit is not null || EffectiveDate is not null
                    || FiscalYear is not null || ZoneLabel is not null || PropertyCategory is not null || Purpose is not null)
                    throw new InvalidOperationException(
                        State + " ASR guidance must carry a reason and null rate, unit and effective date.");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(State));
        }
    }

    private static string RequireText(string? value, string name) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException(name + " is required.", name) : value;
}

public sealed record AsrUnits(
    string Currency,
    IReadOnlyList<AsrGuidanceUnit> AsrGuidanceUnits,
    string AreaBasisNote)
{
    public static AsrUnits Synthetic() => new(
        AsrValuationLimits.Currency,
        new[] { AsrGuidanceUnit.INR_PER_CARPET_SQFT, AsrGuidanceUnit.INR_PER_LAND_SQM },
        AsrValuationLimits.AreaBasisNote);

    public void Validate()
    {
        if (Currency != AsrValuationLimits.Currency
            || AsrGuidanceUnits.Count != 2
            || AsrGuidanceUnits[0] != AsrGuidanceUnit.INR_PER_CARPET_SQFT
            || AsrGuidanceUnits[1] != AsrGuidanceUnit.INR_PER_LAND_SQM
            || string.IsNullOrWhiteSpace(AreaBasisNote))
            throw new InvalidOperationException("ASR units must be the closed INR pair with a bounded basis note.");
    }
}

public sealed record AsrValuationProvenance(
    string Kind,
    bool NotLive,
    string SourceRightsStatus,
    string Statement)
{
    public static AsrValuationProvenance Synthetic() => new(
        AsrValuationLimits.SyntheticProvenanceKind,
        true,
        AsrValuationLimits.SourceRightsNotApproved,
        AsrValuationLimits.SyntheticNotice);
}

public sealed record AsrLd04(
    string Id,
    string Jurisdiction,
    string Topic,
    string English,
    string Marathi)
{
    public static AsrLd04 PriceIndependence() => new(
        "LD-04",
        "Maharashtra, India",
        "price independence",
        "Asking price, registered consideration and ASR guidance are independent measures. Absence of one does not imply absence, zero or equality of another. No registered value or title claim is inferred from asking price or ASR.",
        "मागणी केलेली किंमत, नोंदणीकृत व्यवहार मोबदला आणि एएसआर मार्गदर्शन ही स्वतंत्र मूल्यमापने आहेत. एकाचा अभाव दुसऱ्याचा अभाव, शून्य किंवा समानता दर्शवत नाही. मागणी किंमत किंवा एएसआर वरून कोणताही नोंदणीकृत व्यवहार किंवा मालकी दावा गृहीत धरला जात नाही.");
}

public sealed record AsrPriceIndependence(
    AsrLd04 Ld04,
    string NoAskingPriceInferenceNotice)
{
    public static AsrPriceIndependence PriceIndependence() => new(
        AsrLd04.PriceIndependence(),
        AsrValuationLimits.NoAskingPriceInferenceNotice);
}

public sealed record AsrStampDutyDisclosures(
    string ComputationNotice,
    string PaymentNotice,
    string ComputationAuthority)
{
    public static AsrStampDutyDisclosures Synthetic() => new(
        AsrValuationLimits.ComputationNotice,
        AsrValuationLimits.PaymentNotice,
        AsrValuationLimits.ComputationAuthority);
}

public sealed record AsrDisclosures(
    string SyntheticNotice,
    AsrPriceIndependence PriceIndependence,
    string NoTitleApprovalNotice,
    string LegalAdviceNotice,
    string PrivacyNotice,
    string EntitlementNotice,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    AsrStampDutyDisclosures? StampDuty)
{
    public static AsrDisclosures Create(bool includeStampDuty) => new(
        AsrValuationLimits.SyntheticNotice,
        AsrPriceIndependence.PriceIndependence(),
        AsrValuationLimits.NoTitleApprovalNotice,
        AsrValuationLimits.LegalAdviceNotice,
        AsrValuationLimits.PrivacyNotice,
        AsrValuationLimits.EntitlementNotice,
        includeStampDuty ? AsrStampDutyDisclosures.Synthetic() : null);
}

public sealed record AsrStampDutyGuidance(
    AsrAvailabilityState State,
    decimal? DutyAmount,
    string Currency,
    bool ComputationPerformed,
    string ComputationAuthority,
    string Notice)
{
    public static AsrStampDutyGuidance For(AsrGuidanceValue asr) => new(
        asr.State,
        null,
        AsrValuationLimits.Currency,
        false,
        AsrValuationLimits.ComputationAuthority,
        AsrValuationLimits.StampDutyNotice);

    public bool IsMirrorOf(AsrGuidanceValue asr) =>
        State == asr.State && DutyAmount is null && !ComputationPerformed;

    public void Validate()
    {
        if (DutyAmount is not null || ComputationPerformed)
            throw new InvalidOperationException("Stamp-duty guidance never emits an amount or performs computation.");
        if (Currency != AsrValuationLimits.Currency
            || string.IsNullOrWhiteSpace(ComputationAuthority)
            || string.IsNullOrWhiteSpace(Notice))
            throw new InvalidOperationException("Stamp-duty guidance requires currency, authority and a bounded notice.");
    }
}

public sealed record AsrValuationProjection(
    string Operation,
    string ListingId,
    string Locale,
    AsrValuationProvenance Provenance,
    string Currency,
    AsrUnits Units,
    AsrGuidanceValue Asr,
    AsrDisclosures Disclosures,
    IReadOnlyList<string> PendingHumanGates,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    AsrStampDutyGuidance? StampDutyGuidance)
{
    [JsonIgnore]
    public bool IsStampDutyOperation =>
        Operation == AsrValuationLimits.OperationGetStampDutyGuidance;

    public void Validate()
    {
        if (Operation != AsrValuationLimits.OperationGetAsrValuation
            && Operation != AsrValuationLimits.OperationGetStampDutyGuidance)
            throw new ArgumentException("Unknown ASR operation: " + Operation, nameof(Operation));
        if (IsStampDutyOperation != (StampDutyGuidance is not null))
            throw new InvalidOperationException("Stamp-duty guidance is present exactly for GET_STAMP_DUTY_GUIDANCE.");
        Asr.Validate();
        Units.Validate();
        StampDutyGuidance?.Validate();
    }
}

public static class AsrValuationProjectionFactory
{
    // Domain-only projection assembly used by the synthetic service slice. It
    // never performs I/O and never turns missing coverage into zero.
    public static AsrValuationProjection Create(
        string operation, string listingId, string locale, AsrGuidanceValue asr)
    {
        if (operation != AsrValuationLimits.OperationGetAsrValuation
            && operation != AsrValuationLimits.OperationGetStampDutyGuidance)
            throw new ArgumentException("Unknown ASR operation: " + operation, nameof(operation));
        if (string.IsNullOrWhiteSpace(listingId) || string.IsNullOrWhiteSpace(locale))
            throw new ArgumentException("listingId and locale are required.", nameof(listingId));
        asr.Validate();
        var isStampDuty = operation == AsrValuationLimits.OperationGetStampDutyGuidance;
        var stamp = isStampDuty ? AsrStampDutyGuidance.For(asr) : null;
        var projection = new AsrValuationProjection(
            operation,
            listingId,
            locale,
            AsrValuationProvenance.Synthetic(),
            AsrValuationLimits.Currency,
            AsrUnits.Synthetic(),
            asr,
            AsrDisclosures.Create(isStampDuty),
            AsrValuationLimits.PendingHumanGates,
            stamp);
        projection.Validate();
        return projection;
    }
}

public sealed record AsrValuationFixture(string ListingId, string Label, AsrGuidanceValue Asr)
{
    public static IReadOnlyList<AsrValuationFixture> All { get; } =
    [
        new(AsrValuationLimits.WakadListingId, "Wakad residential apartment (synthetic)",
            AsrGuidanceValue.Available(
                6850m,
                AsrGuidanceUnit.INR_PER_CARPET_SQFT,
                AsrValuationLimits.EffectiveDate,
                AsrValuationLimits.FiscalYear,
                AsrValuationLimits.WakadZoneLabel,
                AsrValuationLimits.WakadPropertyCategory,
                AsrValuationLimits.GuidancePurpose)),
        new(AsrValuationLimits.HinjawadiListingId, "Hinjawadi development plot (synthetic)",
            AsrGuidanceValue.Available(
                24500m,
                AsrGuidanceUnit.INR_PER_LAND_SQM,
                AsrValuationLimits.EffectiveDate,
                AsrValuationLimits.FiscalYear,
                AsrValuationLimits.HinjawadiZoneLabel,
                AsrValuationLimits.HinjawadiPropertyCategory,
                AsrValuationLimits.GuidancePurpose)),
        new(AsrValuationLimits.MissingCoverageListingId, "Missing ASR coverage (synthetic)",
            AsrGuidanceValue.Unavailable(AsrValuationLimits.MissingCoverageReason)),
    ];

    public static AsrValuationFixture? Find(string listingId) =>
        All.FirstOrDefault(fixture => fixture.ListingId == listingId);

    // Contract shape only: NOT_INDEXED is a distinct coverage state, never a
    // live fixture and never zero.
    public static AsrGuidanceValue NotIndexedShape() =>
        AsrGuidanceValue.NotIndexed(AsrValuationLimits.NotIndexedReason);
}

// Closed code set from the accepted NET091 constraints. Messages are constant
// client-safe copy; no rejected value or diagnostic detail is ever echoed.
public static class AsrValuationErrorCodes
{
    public const string InvalidQuery = "INVALID_QUERY";
    public const string InvalidListingId = "INVALID_LISTING_ID";
    public const string InvalidLocale = "INVALID_LOCALE";
    public const string UnknownFieldsPresent = "UNKNOWN_FIELDS_PRESENT";
    public const string PrivateFieldsPresent = "PRIVATE_FIELDS_PRESENT";
    public const string MutationFieldsPresent = "MUTATION_FIELDS_PRESENT";
    public const string SourceRightsDenied = "SOURCE_RIGHTS_DENIED";
    public const string UnknownListingId = "UNKNOWN_LISTING_ID";

    public static readonly string[] All =
    [
        InvalidQuery,
        InvalidListingId,
        InvalidLocale,
        UnknownFieldsPresent,
        PrivateFieldsPresent,
        MutationFieldsPresent,
        SourceRightsDenied,
        UnknownListingId,
    ];

    public static readonly IReadOnlyDictionary<string, string> ClientMessages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [InvalidQuery] = "Request contains a field or value outside the accepted preview envelope.",
            [InvalidListingId] = "Listing identifier is malformed or unsupported.",
            [InvalidLocale] = "Locale is not supported by this preview.",
            [UnknownFieldsPresent] = "Request contains a field outside the accepted preview envelope.",
            [PrivateFieldsPresent] = "Request contains a private field that is never accepted.",
            [MutationFieldsPresent] = "Request contains a field that cannot be asserted by this preview.",
            [SourceRightsDenied] = "Licensed, certified or government-verified official IGR e-ASR data cannot be asserted by this preview.",
            [UnknownListingId] = "Listing identifier is not recognised by this preview.",
        };

    public static int Status(string code) => code switch
    {
        SourceRightsDenied => 403,
        UnknownListingId => 404,
        _ => 400,
    };
}

public sealed record AsrValuationError(string Code, string Field, string Message)
{
    public int Status => AsrValuationErrorCodes.Status(Code);
    public bool ClientSafe => true;
}

public sealed record AsrValuationQuery(
    string ListingId,
    string Locale,
    string Operation,
    AsrValuationProvenance Provenance);

public sealed record AsrValuationValidationResult(
    bool Valid,
    IReadOnlyList<AsrValuationError> Errors,
    AsrValuationQuery? Query)
{
    public static AsrValuationValidationResult Accepted(AsrValuationQuery query) =>
        new(true, Array.Empty<AsrValuationError>(), query);

    public static AsrValuationValidationResult Denied(IReadOnlyList<AsrValuationError> errors) =>
        new(false, errors, null);
}
