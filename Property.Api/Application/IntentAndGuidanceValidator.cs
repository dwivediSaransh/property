using System.Globalization;
using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values, shaped like a decoded JSON request. Everything is nullable
// so malformed input is observed and rejected rather than silently coerced.
// UnknownFields carries keys present in the payload that are outside RequestFields;
// the validator classifies contact/document keys before all other unknown keys.
public sealed record IntentEvaluateRequest(
    string? IntentKind,
    string? LocalityId,
    string? PropertyType,
    string? Configuration,
    string? Timeline,
    string? BudgetMinRaw,
    string? BudgetMaxRaw,
    string? Lang,
    IReadOnlyList<string>? UnknownFields = null);

// Pure validator: no I/O, clock, randomness, identity, HTTP or storage. Outcomes
// use only the error codes accepted in the NET-031 contract.
public static class IntentAndGuidanceValidator
{
    private static readonly Regex LocalityIdPattern = new(
        "^[a-z][a-z0-9-]{0,63}$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex SafeLocaleTag = new(
        "^[A-Za-z][A-Za-z0-9-]{0,15}$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly IReadOnlyDictionary<string, string> Messages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [IntentAndGuidanceErrorCodes.InvalidJson] = "Request body is not valid JSON.",
            [IntentAndGuidanceErrorCodes.InvalidPayloadSize] = "Request body exceeds the supported size.",
            [IntentAndGuidanceErrorCodes.UnknownField] = "An unsupported field was present in the request.",
            [IntentAndGuidanceErrorCodes.PrivateFieldsPresent] =
                "Contact, document, consent or unknown fields are not accepted by this preview.",
            [IntentAndGuidanceErrorCodes.InvalidIntentKind] = "Intent kind is not supported by this preview.",
            [IntentAndGuidanceErrorCodes.InvalidLocality] = "Locality is not supported by this preview.",
            [IntentAndGuidanceErrorCodes.InvalidPropertyType] = "Property type is not supported by this preview.",
            [IntentAndGuidanceErrorCodes.InvalidConfiguration] = "Configuration is not supported by this preview.",
            [IntentAndGuidanceErrorCodes.InvalidTimeline] = "Timeline is not supported by this preview.",
            [IntentAndGuidanceErrorCodes.InvalidBudgetNonFinite] = "Budget must be a finite integer amount in rupees.",
            [IntentAndGuidanceErrorCodes.InvalidBudgetNegative] = "Budget cannot be negative.",
            [IntentAndGuidanceErrorCodes.InvalidBudgetZero] =
                "Budget minimum must be greater than zero; zero is not a valid property budget.",
            [IntentAndGuidanceErrorCodes.InvalidBudgetTooLarge] = "Budget exceeds the supported maximum.",
            [IntentAndGuidanceErrorCodes.InvalidBudgetRange] = "Budget minimum cannot exceed maximum.",
            [IntentAndGuidanceErrorCodes.InvalidLocalityId] = "Locality identifier is malformed.",
            [IntentAndGuidanceErrorCodes.UnknownLocalityId] =
                "Locality identifier is not available in this preview.",
        };

    public static IntentAndGuidanceValidationResult<BuyerIntentPreview> ValidateIntent(
        IntentEvaluateRequest? request)
    {
        var unknown = request?.UnknownFields;
        if (unknown is not null)
        {
            // Private keys win over generic unknown keys regardless of ordering.
            if (unknown.Any(IsPrivateField))
                return IntentAndGuidanceValidationResult<BuyerIntentPreview>.Invalid(
                    Error(IntentAndGuidanceErrorCodes.PrivateFieldsPresent));
            if (unknown.Any(key => !string.IsNullOrEmpty(key)))
                return IntentAndGuidanceValidationResult<BuyerIntentPreview>.Invalid(
                    Error(IntentAndGuidanceErrorCodes.UnknownField));
        }

        if (!IsOneOf(request?.IntentKind, IntentAndGuidanceVocabularies.IntentKinds))
            return IntentAndGuidanceValidationResult<BuyerIntentPreview>.Invalid(
                Error(IntentAndGuidanceErrorCodes.InvalidIntentKind));

        var locality = ValidateLocalityId(request?.LocalityId, intentContext: true);
        if (!locality.IsValid)
            return IntentAndGuidanceValidationResult<BuyerIntentPreview>.Invalid(locality.Error!);

        var propertyType = OptionalTerm(request?.PropertyType, IntentAndGuidanceVocabularies.PropertyTypes,
            IntentAndGuidanceErrorCodes.InvalidPropertyType, out var propertyTypeError);
        if (propertyTypeError is not null)
            return IntentAndGuidanceValidationResult<BuyerIntentPreview>.Invalid(propertyTypeError);

        var configuration = OptionalTerm(request?.Configuration, IntentAndGuidanceVocabularies.Configurations,
            IntentAndGuidanceErrorCodes.InvalidConfiguration, out var configurationError);
        if (configurationError is not null)
            return IntentAndGuidanceValidationResult<BuyerIntentPreview>.Invalid(configurationError);

        var timeline = OptionalTerm(request?.Timeline, IntentAndGuidanceVocabularies.Timelines,
            IntentAndGuidanceErrorCodes.InvalidTimeline, out var timelineError);
        if (timelineError is not null)
            return IntentAndGuidanceValidationResult<BuyerIntentPreview>.Invalid(timelineError);

        var min = ParseBudget(request?.BudgetMinRaw);
        if (min.Error is not null)
            return IntentAndGuidanceValidationResult<BuyerIntentPreview>.Invalid(min.Error);
        var max = ParseBudget(request?.BudgetMaxRaw);
        if (max.Error is not null)
            return IntentAndGuidanceValidationResult<BuyerIntentPreview>.Invalid(max.Error);
        if (min.State == IntentBudgetState.Valid && max.State == IntentBudgetState.Valid
            && min.Value > max.Value)
        {
            return IntentAndGuidanceValidationResult<BuyerIntentPreview>.Invalid(
                Error(IntentAndGuidanceErrorCodes.InvalidBudgetRange));
        }

        var budgetState = min.State == IntentBudgetState.Missing && max.State == IntentBudgetState.Missing
            ? IntentBudgetState.Missing
            : IntentBudgetState.Valid;

        return IntentAndGuidanceValidationResult<BuyerIntentPreview>.Valid(new BuyerIntentPreview(
            TrimToNull(request!.IntentKind)!,
            locality.Value!,
            propertyType.Value,
            configuration.Value,
            timeline.Value,
            new IntentBudgetRange(min.Value, max.Value),
            budgetState,
            ResolveLocale(request.Lang)));
    }

    // intentContext uses INVALID_LOCALITY (the intent-evaluate vocabulary outcome);
    // locality-by-id uses UNKNOWN_LOCALITY_ID for a well-formed but absent id.
    public static IntentAndGuidanceValidationResult<string> ValidateLocalityId(
        string? raw, bool intentContext = false)
    {
        var text = TrimToNull(raw);
        if (text is null || text.Length > IntentAndGuidanceLimits.LocalityIdMaxLength
            || !LocalityIdPattern.IsMatch(text))
        {
            return IntentAndGuidanceValidationResult<string>.Invalid(
                Error(IntentAndGuidanceErrorCodes.InvalidLocalityId));
        }
        if (!IntentAndGuidanceVocabularies.Localities.Contains(text, StringComparer.Ordinal))
        {
            return IntentAndGuidanceValidationResult<string>.Invalid(Error(intentContext
                ? IntentAndGuidanceErrorCodes.InvalidLocality
                : IntentAndGuidanceErrorCodes.UnknownLocalityId));
        }
        return IntentAndGuidanceValidationResult<string>.Valid(text);
    }

    public static LocaleResolution ResolveLocale(string? raw)
    {
        var text = TrimToNull(raw);
        if (text is null)
        {
            return new LocaleResolution(string.Empty, IntentAndGuidanceLimits.DefaultLocale,
                false, null, IntentAndGuidanceLimits.CanonicalCatalogReviewStatus);
        }

        var primary = text.Split('-')[0];
        if (string.Equals(primary, IntentAndGuidanceLimits.DefaultLocale, StringComparison.OrdinalIgnoreCase)
            || string.Equals(primary, IntentAndGuidanceLimits.MarathiLocale, StringComparison.OrdinalIgnoreCase))
        {
            var resolved = primary.ToLowerInvariant();
            var requested = SafeLocaleTag.IsMatch(text) ? text : IntentAndGuidanceLimits.RedactionMarker;
            return new LocaleResolution(requested, resolved, false, null,
                resolved == IntentAndGuidanceLimits.DefaultLocale
                    ? IntentAndGuidanceLimits.CanonicalCatalogReviewStatus
                    : IntentAndGuidanceLimits.MarathiCatalogReviewStatus);
        }

        return new LocaleResolution(
            IntentAndGuidanceLimits.RedactionMarker,
            IntentAndGuidanceLimits.DefaultLocale,
            true,
            IntentAndGuidanceLimits.FallbackReason,
            IntentAndGuidanceLimits.CanonicalCatalogReviewStatus);
    }

    // Integer rupees only. Floating parsing is used solely to classify non-finite,
    // fractional, negative or overflow text into a bounded client-safe code.
    private static (IntentBudgetState State, long? Value, IntentAndGuidanceError? Error) ParseBudget(string? raw)
    {
        var text = TrimToNull(raw);
        if (text is null) return (IntentBudgetState.Missing, null, null);
        if (text.Length > IntentAndGuidanceLimits.MaxBudgetRawLength)
            return (IntentBudgetState.Invalid, null, Error(IntentAndGuidanceErrorCodes.InvalidBudgetNonFinite));

        if (long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var exact))
        {
            return ClassifyExact(exact);
        }

        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var approximate))
        {
            if (double.IsNaN(approximate) || double.IsInfinity(approximate))
                return (IntentBudgetState.Invalid, null, Error(IntentAndGuidanceErrorCodes.InvalidBudgetNonFinite));
            if (approximate == 0d)
                return (IntentBudgetState.Zero, null, Error(IntentAndGuidanceErrorCodes.InvalidBudgetZero));
            if (approximate < 0d)
                return (IntentBudgetState.Invalid, null, Error(IntentAndGuidanceErrorCodes.InvalidBudgetNegative));
            if (approximate > IntentAndGuidanceLimits.MaxSafeBudgetInr || approximate > long.MaxValue)
                return (IntentBudgetState.Invalid, null, Error(IntentAndGuidanceErrorCodes.InvalidBudgetTooLarge));
            if (approximate != Math.Truncate(approximate))
                return (IntentBudgetState.Invalid, null, Error(IntentAndGuidanceErrorCodes.InvalidBudgetNonFinite));
            return (IntentBudgetState.Valid, (long)approximate, null);
        }

        return (IntentBudgetState.Invalid, null, Error(IntentAndGuidanceErrorCodes.InvalidBudgetNonFinite));
    }

    private static (IntentBudgetState State, long? Value, IntentAndGuidanceError? Error) ClassifyExact(decimal amount)
    {
        if (amount == 0m)
            return (IntentBudgetState.Zero, null, Error(IntentAndGuidanceErrorCodes.InvalidBudgetZero));
        if (amount < 0m)
            return (IntentBudgetState.Invalid, null, Error(IntentAndGuidanceErrorCodes.InvalidBudgetNegative));
        if (amount > IntentAndGuidanceLimits.MaxSafeBudgetInr)
            return (IntentBudgetState.Invalid, null, Error(IntentAndGuidanceErrorCodes.InvalidBudgetTooLarge));
        if (amount != decimal.Truncate(amount))
            return (IntentBudgetState.Invalid, null, Error(IntentAndGuidanceErrorCodes.InvalidBudgetNonFinite));
        return (IntentBudgetState.Valid, (long)amount, null);
    }

    private static (string? Value, IntentAndGuidanceError? Error) OptionalTerm(
        string? raw, string[] allowed, string code, out IntentAndGuidanceError? error)
    {
        var text = TrimToNull(raw);
        if (text is null)
        {
            error = null;
            return (null, null);
        }
        if (!allowed.Contains(text, StringComparer.Ordinal))
        {
            error = Error(code);
            return (null, error);
        }
        error = null;
        return (text, null);
    }

    private static bool IsOneOf(string? raw, string[] allowed)
    {
        var text = TrimToNull(raw);
        return text is not null && allowed.Contains(text, StringComparer.Ordinal);
    }

    private static bool IsPrivateField(string? key) =>
        key is not null && IntentAndGuidanceVocabularies.PrivateFields.Contains(key, StringComparer.Ordinal);

    private static string? TrimToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static IntentAndGuidanceError Error(string code) => new(code, Messages[code]);
}
