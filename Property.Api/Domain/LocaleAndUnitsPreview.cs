using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace Property.Api.Domain;

// App-owned, language-neutral value types for the local synthetic locale,
// numeral and Maharashtra land-unit preview (accepted NET056 contract,
// implemented by MHP-NET-057). No transport, identity, HTTP, EF, provider or
// persistence type belongs here. No approved translation, legal equivalence,
// ownership or title conclusion is derived: every projection stays a bounded
// synthetic preview with explicit provenance.

public static class LocaleAndUnitsLimits
{
    public const string Contract = "property-locale-and-units-preview";
    public const string ContractStory = "MHP-NET-056";

    public const string LocaleEn = "en";
    public const string LocaleMr = "mr";
    public const string ReviewStatusEnglish = "canonical-english";
    public const string ReviewStatusMarathi = "draft-pending-human-linguistic-and-legal-review";

    public const string NumeralLatin = "latin";
    public const string NumeralDevanagari = "devanagari";

    public const string Guntha = "Guntha";
    public const string SqFt = "SqFt";
    public const string Acre = "Acre";
    public const string Hectare = "Hectare";

    public const string SyntheticProvenanceKind = "SYNTHETIC_LOCAL_PREVIEW";
    public const string ProvenanceStatement =
        "Every catalog or formatted value produced by a later implementation of this contract " +
        "must carry explicit synthetic provenance. Draft Marathi strings are never presented " +
        "as human-approved translations and no Maharashtra revenue equivalence is asserted.";

    // Bounded boundaries for untrusted scalar input. The HTTP slice must also
    // enforce MaxBodyBytes before decoding; oversized values never reach here.
    public const int MaxTextLength = 128;
    public const int MaxUnknownFields = 32;
    public const int MaxBodyBytes = 16384;
    public const decimal MaxNumericValue = 1_000_000_000_000m;

    public const string FieldRequest = "request";
    public const string FieldLang = "lang";
    public const string FieldLocale = "locale";
    public const string FieldValue = "value";
    public const string FieldFromUnit = "fromUnit";
    public const string FieldToUnit = "toUnit";
    public const string FieldNumeralSystem = "numeralSystem";

    public static readonly string[] SupportedLocales = [LocaleEn, LocaleMr];
    public static readonly string[] SupportedUnits = [Guntha, SqFt, Acre, Hectare];
    public static readonly string[] NumeralSystems = [NumeralLatin, NumeralDevanagari];
    public static readonly string[] PendingHumanGatesEnglish = [];
    public static readonly string[] PendingHumanGatesMarathi =
        ["human-marathi-linguistic-review", "human-legal-review"];

    // Closed deny-lists. A private or mutation key is never accepted, echoed,
    // or used to influence a projection; all such requests fail bounded.
    public static readonly string[] PrivateFields =
        ["ownerPhone", "ownerEmail", "ownerName", "governmentId", "aadhaar", "aadhaarNumber",
         "pan", "directContactAddress", "sellerContact", "contactPhone", "contactEmail",
         "password", "token", "accessToken", "refreshToken", "apiKey", "authorization", "otp"];
    public static readonly string[] MutationFields =
        ["titleVerified", "cleanTitle", "marketableTitle", "litigationCleared", "courtClearance",
         "grantEntitlement", "bypassEntitlement", "canViewPaidIntelligence", "entitlement",
         "permissions", "role", "userId", "principal", "isAdmin", "approved", "verified"];
}

// Closed code set from the accepted NET056 validation section. Messages are
// constant, client-safe copy; no rejected value or diagnostic detail is echoed.
public static class LocaleAndUnitsErrorCodes
{
    public const string InvalidLocale = "INVALID_LOCALE";
    public const string InvalidNegativeValue = "INVALID_NEGATIVE_VALUE";
    public const string InvalidNumericValue = "INVALID_NUMERIC_VALUE";
    public const string InvalidUnit = "INVALID_UNIT";
    public const string InvalidUnitPair = "INVALID_UNIT_PAIR";
    public const string MalformedRequest = "MALFORMED_REQUEST";
    public const string OversizedRequest = "OVERSIZED_REQUEST";

    public static readonly string[] All =
        [InvalidLocale, InvalidNegativeValue, InvalidNumericValue, InvalidUnit,
         InvalidUnitPair, MalformedRequest, OversizedRequest];

    public static readonly IReadOnlyDictionary<string, string> ClientMessages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [InvalidLocale] = "Locale is not supported by this preview.",
            [InvalidNegativeValue] = "Area must be a non-negative finite number.",
            [InvalidNumericValue] = "Area must be a finite number within the supported range.",
            [InvalidUnit] = "Land unit is not supported by this preview.",
            [InvalidUnitPair] = "Both source and target land units are required.",
            [MalformedRequest] = "Request contains a field or value outside the accepted preview envelope.",
            [OversizedRequest] = "Request exceeds the supported bounded size limit.",
        };
}

public sealed record LocaleAndUnitsError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

// Source-verified 23-key subset of the web discovery/locale catalogs. English
// is canonical; Marathi is a draft pending human linguistic and legal review.
public static class LocaleCatalogDictionaries
{
    public static readonly IReadOnlyDictionary<string, string> EnglishCanonical =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
        ["discovery.budgetMaxLabel"] = "Budget maximum",
        ["discovery.budgetMinLabel"] = "Budget minimum",
        ["discovery.catalogDraftNotice"] = "English default active; Marathi preview catalog is a draft pending human linguistic and legal review.",
        ["discovery.checkMeaningBody"] = "A seller declaration does not prove ownership. Record research and optional field observations have a defined scope.",
        ["discovery.checkMeaningHeading"] = "Know what a check means",
        ["discovery.eyebrow"] = "Pune & PCMC",
        ["discovery.formAriaLabel"] = "Property search filters",
        ["discovery.heading"] = "Property discovery",
        ["discovery.intro"] = "Explore properties with a clear view of what has been checked.",
        ["discovery.localityAny"] = "Any locality",
        ["discovery.localityComparisonHeading"] = "Locality market comparison preview",
        ["discovery.localityLabel"] = "Locality",
        ["discovery.marketSeparationBody"] = "Market insights are unavailable. Advertised asking prices, registered consideration and ASR guidance will be shown separately.",
        ["discovery.propertyTypeAny"] = "Any type",
        ["discovery.propertyTypeLabel"] = "Property type",
        ["discovery.resetFilters"] = "Reset filters",
        ["discovery.unavailableBody"] = "Search and seller inquiries will open after the service is ready.",
        ["discovery.unavailableHeading"] = "Listings are not available yet",
        ["locale.optionEn"] = "English",
        ["locale.optionMr"] = "मराठी (Draft)",
        ["locale.selectorAriaLabel"] = "Discovery language",
        ["locale.switchedToEn"] = "Discovery language set to English.",
        ["locale.switchedToMr"] = "Discovery language set to Marathi draft preview (pending human linguistic and legal review).",
        };

    public static readonly IReadOnlyDictionary<string, string> MarathiDraft =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
        ["discovery.budgetMaxLabel"] = "कमाल बजेट",
        ["discovery.budgetMinLabel"] = "किमान बजेट",
        ["discovery.catalogDraftNotice"] = "मसुदा मराठी अनुवाद (मानवी भाषिक आणि कायदेशीर पुनरावलोकन प्रलंबित — Draft Marathi pending human linguistic/legal review).",
        ["discovery.checkMeaningBody"] = "विक्रेत्याचे प्रतिज्ञापत्र मालकी सिद्ध करत नाही. दस्तऐवज संशोधन आणि ऐच्छिक क्षेत्र निरीक्षणांची निश्चित व्याप्ती आहे.",
        ["discovery.checkMeaningHeading"] = "तपासणीचा अर्थ समजून घ्या",
        ["discovery.eyebrow"] = "पुणे आणि पिंपरी-चिंचवड (PCMC)",
        ["discovery.formAriaLabel"] = "प्रॉपर्टी शोध फिल्टर्स",
        ["discovery.heading"] = "प्रॉपर्टी शोध",
        ["discovery.intro"] = "काय तपासले गेले आहे याच्या स्पष्ट व्याप्तीसह मालमत्ता पहा.",
        ["discovery.localityAny"] = "कोणताही परिसर",
        ["discovery.localityComparisonHeading"] = "परिसर बाजार तुलना पूर्वावलोकन",
        ["discovery.localityLabel"] = "परिसर",
        ["discovery.marketSeparationBody"] = "बाजार माहिती उपलब्ध नाही. जाहिरात केलेली किंमत, नोंदणीकृत मोबदला आणि ASR मार्गदर्शन स्वतंत्रपणे दाखवले जाईल.",
        ["discovery.propertyTypeAny"] = "कोणताही प्रकार",
        ["discovery.propertyTypeLabel"] = "मालमत्तेचा प्रकार",
        ["discovery.resetFilters"] = "फिल्टर्स रीसेट करा",
        ["discovery.unavailableBody"] = "सेवा तयार झाल्यानंतर शोध आणि विक्रेता चौकशी सुरू होईल.",
        ["discovery.unavailableHeading"] = "याद्या अद्याप उपलब्ध नाहीत",
        ["locale.optionEn"] = "English",
        ["locale.optionMr"] = "मराठी (मसुदा)",
        ["locale.selectorAriaLabel"] = "शोध भाषा",
        ["locale.switchedToEn"] = "शोध भाषा इंग्रजीवर सेट केली आहे.",
        ["locale.switchedToMr"] = "शोध भाषा मसुदा मराठी पूर्वावलोकनावर सेट केली आहे (मानवी भाषिक आणि कायदेशीर पुनरावलोकन प्रलंबित).",
        };

    public static IReadOnlyDictionary<string, string> ForLocale(string locale) =>
        locale == LocaleAndUnitsLimits.LocaleMr ? MarathiDraft : EnglishCanonical;

    public static string ReviewStatus(string locale) =>
        locale == LocaleAndUnitsLimits.LocaleMr
            ? LocaleAndUnitsLimits.ReviewStatusMarathi
            : LocaleAndUnitsLimits.ReviewStatusEnglish;

    public static IReadOnlyList<string> PendingHumanGates(string locale) =>
        locale == LocaleAndUnitsLimits.LocaleMr
            ? LocaleAndUnitsLimits.PendingHumanGatesMarathi
            : LocaleAndUnitsLimits.PendingHumanGatesEnglish;
}

// One-to-one U+0966..U+096F digit mapping. Only digits and a single '.' are
// accepted; no letters, signs, exponent, whitespace or nested separators.
public static class DevanagariNumerals
{
    private const char DigitZero = '\u0966';
    private const char DigitNine = '\u096F';

    public static bool TryToLatin(string? text, out decimal value)
    {
        value = 0m;
        if (string.IsNullOrEmpty(text) || text.Length > LocaleAndUnitsLimits.MaxTextLength) return false;
        var dots = 0;
        var digits = 0;
        var latin = new char[text.Length];
        for (var index = 0; index < text.Length; index++)
        {
            var character = text[index];
            if (character == '.')
            {
                if (++dots > 1) return false;
                latin[index] = character;
                continue;
            }
            if (character < DigitZero || character > DigitNine) return false;
            latin[index] = (char)('0' + (character - DigitZero));
            digits++;
        }
        return digits > 0
            && decimal.TryParse(new string(latin), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out value);
    }

    public static string ToDevanagari(string latinDigits)
    {
        ArgumentNullException.ThrowIfNull(latinDigits);
        var chars = new char[latinDigits.Length];
        for (var index = 0; index < latinDigits.Length; index++)
        {
            var character = latinDigits[index];
            chars[index] = character >= '0' && character <= '9'
                ? (char)(DigitZero + (character - '0'))
                : character;
        }
        return new string(chars);
    }
}

public enum LandUnit { Guntha, SqFt, Acre, Hectare }

// Exact rational quantity. Guntha/SqFt/Acre results stay integral; Hectare is
// the SI-derived rational 15625000000/145161 SqFt with no double intermediate.
public readonly record struct LandUnitQuantity(BigInteger Numerator, BigInteger Denominator)
{
    public bool IsInteger => Denominator.IsOne;

    public decimal ToDecimal(int scale = 6)
    {
        if (scale < 0 || scale > 6) throw new ArgumentOutOfRangeException(nameof(scale));
        var factor = BigInteger.Pow(10, scale);
        var rounded = (2 * Numerator * factor + Denominator) / (2 * Denominator);
        return (decimal)rounded / (decimal)factor;
    }
}

public static class MaharashtraLandUnits
{
    // (numerator, denominator) of SqFt per one unit.
    public static (BigInteger Numerator, BigInteger Denominator) SqFtPerUnit(LandUnit unit) => unit switch
    {
        LandUnit.Guntha => (new BigInteger(1089), BigInteger.One),
        LandUnit.SqFt => (BigInteger.One, BigInteger.One),
        LandUnit.Acre => (new BigInteger(43560), BigInteger.One),
        LandUnit.Hectare => (new BigInteger(15625000000), new BigInteger(145161)),
        _ => throw new ArgumentOutOfRangeException(nameof(unit)),
    };

    public static bool TryParse(string? raw, out LandUnit unit)
    {
        unit = default;
        if (string.IsNullOrEmpty(raw) || raw.Length > LocaleAndUnitsLimits.MaxTextLength) return false;
        switch (raw)
        {
            case LocaleAndUnitsLimits.Guntha: unit = LandUnit.Guntha; return true;
            case LocaleAndUnitsLimits.SqFt: unit = LandUnit.SqFt; return true;
            case LocaleAndUnitsLimits.Acre: unit = LandUnit.Acre; return true;
            case LocaleAndUnitsLimits.Hectare: unit = LandUnit.Hectare; return true;
            default: return false;
        }
    }

    public static string Label(LandUnit unit, string locale)
    {
        var english = unit switch
        {
            LandUnit.Guntha => LocaleAndUnitsLimits.Guntha,
            LandUnit.SqFt => LocaleAndUnitsLimits.SqFt,
            LandUnit.Acre => LocaleAndUnitsLimits.Acre,
            LandUnit.Hectare => LocaleAndUnitsLimits.Hectare,
            _ => throw new ArgumentOutOfRangeException(nameof(unit)),
        };
        if (locale != LocaleAndUnitsLimits.LocaleMr) return english;
        return unit switch
        {
            LandUnit.Guntha => "\u0917\u0941\u0902\u0920\u093e",
            LandUnit.SqFt => "\u091a\u094c\u0930\u0938 \u092b\u0942\u091f",
            LandUnit.Acre => "\u090f\u0915\u0930",
            LandUnit.Hectare => "\u0939\u0947\u0915\u94c8\u0930",
            _ => throw new ArgumentOutOfRangeException(nameof(unit)),
        };
    }

    // result = value * (SqFt per source) / (SqFt per target), reduced exactly.
    public static LandUnitQuantity Convert(decimal value, LandUnit from, LandUnit to)
    {
        var (number, scale) = ToRational(value);
        var (fromNumerator, fromDenominator) = SqFtPerUnit(from);
        var (toNumerator, toDenominator) = SqFtPerUnit(to);
        var numerator = number * fromNumerator * toDenominator;
        var denominator = scale * fromDenominator * toNumerator;
        var divisor = BigInteger.GreatestCommonDivisor(numerator, denominator);
        if (divisor.IsZero) return new LandUnitQuantity(BigInteger.Zero, BigInteger.One);
        return new LandUnitQuantity(numerator / divisor, denominator / divisor);
    }

    private static (BigInteger Numerator, BigInteger Denominator) ToRational(decimal value)
    {
        var bits = decimal.GetBits(value);
        var unscaled = ((BigInteger)(uint)bits[2] << 64) | ((BigInteger)(uint)bits[1] << 32) | (uint)bits[0];
        if ((bits[3] & unchecked((int)0x80000000)) != 0) unscaled = -unscaled;
        var scale = (bits[3] >> 16) & 0x7F;
        return (unscaled, BigInteger.Pow(10, scale));
    }
}

public sealed record LocaleAndUnitsPreviewProvenance(
    string Kind, bool NotLive, bool NoSourceRightsClaim, bool NoLitigationClearanceClaim, string Statement)
{
    public static LocaleAndUnitsPreviewProvenance Synthetic() => new(
        LocaleAndUnitsLimits.SyntheticProvenanceKind, true, true, true,
        LocaleAndUnitsLimits.ProvenanceStatement);
}

public static class LocaleCatalogQueries
{
    public static LocaleCatalogQuery For(string locale) => new(
        locale, locale, false,
        LocaleCatalogDictionaries.ReviewStatus(locale),
        LocaleCatalogDictionaries.PendingHumanGates(locale),
        LocaleAndUnitsPreviewProvenance.Synthetic());
}

public sealed record LocaleCatalogQuery(
    string Locale,
    string ResolvedLocale,
    bool UsedEnglishFallback,
    string ReviewStatus,
    IReadOnlyList<string> PendingHumanGates,
    LocaleAndUnitsPreviewProvenance Provenance);

public sealed record FormatUnitsQuery(
    string Locale,
    decimal Value,
    LandUnit FromUnit,
    LandUnit ToUnit,
    string NumeralSystem,
    LocaleAndUnitsPreviewProvenance Provenance);

public sealed record LocaleAndUnitsValidationResult(
    bool Valid,
    IReadOnlyList<LocaleAndUnitsError> Errors,
    LocaleCatalogQuery? CatalogQuery,
    FormatUnitsQuery? FormatQuery)
{
    public static LocaleAndUnitsValidationResult CatalogAccepted(LocaleCatalogQuery query) =>
        new(true, Array.Empty<LocaleAndUnitsError>(), query, null);

    public static LocaleAndUnitsValidationResult FormatAccepted(FormatUnitsQuery query) =>
        new(true, Array.Empty<LocaleAndUnitsError>(), null, query);

    public static LocaleAndUnitsValidationResult Denied(IReadOnlyList<LocaleAndUnitsError> errors) =>
        new(false, errors, null, null);
}
