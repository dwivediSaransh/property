using System.Globalization;
using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values, shaped like web/mobile request parameters. Everything is
// nullable so malformed input is observed and rejected rather than silently coerced.
public sealed record DiscoverySearchRequest(
    string? Vocabulary,
    string? Locality,
    string? PropertyType,
    string? PropertyClass,
    string? BudgetMin,
    string? BudgetMax,
    string? Page,
    string? PageSize,
    string? Lang);

public sealed record DiscoveryDetailRequest(string? Vocabulary, string? ListingId, string? Lang);

// Normalized query. Money is bounded integer rupees; absent values remain null.
public sealed record DiscoverySearchQuery(
    DiscoveryVocabulary Vocabulary,
    string? Locality,
    string? PropertyType,
    string? PropertyClass,
    long? BudgetMin,
    long? BudgetMax,
    int Page,
    int PageSize,
    string Lang);

public sealed record DiscoveryDetailQuery(DiscoveryVocabulary Vocabulary, string ListingId, string Lang);

// Bounded client-safe error. Carries no private data, stack detail or source path.
public sealed record DiscoveryPreviewError(string Code, string Message)
{
    public bool ClientSafe => true;
}

public sealed record DiscoveryValidationResult<T>(T? Value, DiscoveryPreviewError? Error)
{
    public bool IsValid => Error is null && Value is not null;
    public static DiscoveryValidationResult<T> Valid(T value) => new(value, null);
    public static DiscoveryValidationResult<T> Invalid(DiscoveryPreviewError error) => new(default, error);
}

// Pure validator: no I/O, clock, randomness, identity or storage. Deterministic
// outcomes use only the 12 error codes accepted in the NET-026 contract.
public static class DiscoveryPreviewQueryValidator
{
    private static readonly Regex ListingIdPattern = new(
        "^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly IReadOnlyDictionary<string, string> Messages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [DiscoveryPreviewErrorCodes.InvalidLocality] = "Locality is not supported by this preview.",
            [DiscoveryPreviewErrorCodes.InvalidPropertyType] = "Property type is not supported by this preview.",
            [DiscoveryPreviewErrorCodes.InvalidPropertyClass] = "Property class is not supported by this preview.",
            [DiscoveryPreviewErrorCodes.InvalidBudgetRange] = "Budget minimum cannot exceed maximum.",
            [DiscoveryPreviewErrorCodes.InvalidBudgetNonFinite] = "Budget must be a finite integer amount in rupees.",
            [DiscoveryPreviewErrorCodes.InvalidBudgetNegative] = "Budget cannot be negative.",
            [DiscoveryPreviewErrorCodes.InvalidBudgetTooLarge] = "Budget exceeds the supported maximum.",
            [DiscoveryPreviewErrorCodes.InvalidPage] = "Page must be at least one.",
            [DiscoveryPreviewErrorCodes.InvalidPageSize] = "Page size is outside the supported range.",
            [DiscoveryPreviewErrorCodes.InvalidLocale] = "Language is not supported by this preview.",
            [DiscoveryPreviewErrorCodes.InvalidListingId] = "Listing identifier is malformed.",
            [DiscoveryPreviewErrorCodes.UnknownListingId] = "Listing identifier is not available in this preview.",
        };

    public static DiscoveryValidationResult<DiscoverySearchQuery> ValidateSearch(DiscoverySearchRequest? request)
    {
        // A null request is a bounded empty request: the same defaults as an empty search.
        request ??= new DiscoverySearchRequest(null, null, null, null, null, null, null, null, null);

        var vocabulary = ParseVocabulary(request.Vocabulary);
        var langError = ValidateLocale(request.Lang, out var lang);
        if (langError is not null) return DiscoveryValidationResult<DiscoverySearchQuery>.Invalid(langError);

        var locality = TrimToNull(request.Locality);
        if (locality is not null)
        {
            var allowed = vocabulary == DiscoveryVocabulary.Web
                ? DiscoveryPreviewVocabularies.WebLocalities
                : DiscoveryPreviewVocabularies.MobileLocalities;
            if (!allowed.Contains(locality, StringComparer.Ordinal))
                return DiscoveryValidationResult<DiscoverySearchQuery>.Invalid(Error(DiscoveryPreviewErrorCodes.InvalidLocality));
        }

        var propertyType = TrimToNull(request.PropertyType);
        if (propertyType is not null && !DiscoveryPreviewVocabularies.PropertyTypes.Contains(propertyType, StringComparer.Ordinal))
            return DiscoveryValidationResult<DiscoverySearchQuery>.Invalid(Error(DiscoveryPreviewErrorCodes.InvalidPropertyType));

        var propertyClass = TrimToNull(request.PropertyClass);
        if (propertyClass is not null && !DiscoveryPreviewVocabularies.PropertyClasses.Contains(propertyClass, StringComparer.Ordinal))
            return DiscoveryValidationResult<DiscoverySearchQuery>.Invalid(Error(DiscoveryPreviewErrorCodes.InvalidPropertyClass));

        var budgetMin = ParseBudget(request.BudgetMin);
        if (!budgetMin.Ok)
            return DiscoveryValidationResult<DiscoverySearchQuery>.Invalid(Error(budgetMin.Code!));
        var budgetMax = ParseBudget(request.BudgetMax);
        if (!budgetMax.Ok)
            return DiscoveryValidationResult<DiscoverySearchQuery>.Invalid(Error(budgetMax.Code!));
        if (budgetMin.Value is long min && budgetMax.Value is long max && min > max)
            return DiscoveryValidationResult<DiscoverySearchQuery>.Invalid(Error(DiscoveryPreviewErrorCodes.InvalidBudgetRange));

        var page = ParseBoundedInt(request.Page, DiscoveryPreviewLimits.PageDefault, DiscoveryPreviewLimits.PageMin, null);
        if (!page.Ok)
            return DiscoveryValidationResult<DiscoverySearchQuery>.Invalid(Error(DiscoveryPreviewErrorCodes.InvalidPage));
        var pageSize = ParseBoundedInt(request.PageSize, DiscoveryPreviewLimits.PageSizeDefault,
            DiscoveryPreviewLimits.PageSizeMin, DiscoveryPreviewLimits.PageSizeMax);
        if (!pageSize.Ok)
            return DiscoveryValidationResult<DiscoverySearchQuery>.Invalid(Error(DiscoveryPreviewErrorCodes.InvalidPageSize));

        return DiscoveryValidationResult<DiscoverySearchQuery>.Valid(new DiscoverySearchQuery(
            vocabulary, locality, propertyType, propertyClass, budgetMin.Value, budgetMax.Value,
            page.Value, pageSize.Value, lang));
    }

    public static DiscoveryValidationResult<DiscoveryDetailQuery> ValidateDetail(DiscoveryDetailRequest? request)
    {
        var vocabulary = ParseVocabulary(request?.Vocabulary);
        var langError = ValidateLocale(request?.Lang, out var lang);
        if (langError is not null) return DiscoveryValidationResult<DiscoveryDetailQuery>.Invalid(langError);

        var listingId = TrimToNull(request?.ListingId);
        if (listingId is null || listingId.Length > DiscoveryPreviewLimits.ListingIdMaxLength
            || !ListingIdPattern.IsMatch(listingId))
        {
            return DiscoveryValidationResult<DiscoveryDetailQuery>.Invalid(Error(DiscoveryPreviewErrorCodes.InvalidListingId));
        }
        if (!DiscoveryPreviewVocabularies.KnownSyntheticListingIds.Contains(listingId, StringComparer.Ordinal))
        {
            return DiscoveryValidationResult<DiscoveryDetailQuery>.Invalid(Error(DiscoveryPreviewErrorCodes.UnknownListingId));
        }

        return DiscoveryValidationResult<DiscoveryDetailQuery>.Valid(
            new DiscoveryDetailQuery(vocabulary, listingId, lang));
    }

    private static DiscoveryPreviewError? ValidateLocale(string? raw, out string lang)
    {
        lang = DiscoveryPreviewLimits.DefaultLocale;
        var text = TrimToNull(raw);
        if (text is null) return null;
        if (!DiscoveryPreviewVocabularies.Locales.Contains(text, StringComparer.Ordinal))
            return Error(DiscoveryPreviewErrorCodes.InvalidLocale);
        lang = text;
        return null;
    }

    private static DiscoveryVocabulary ParseVocabulary(string? raw) =>
        string.Equals(TrimToNull(raw), "mobile", StringComparison.OrdinalIgnoreCase)
            ? DiscoveryVocabulary.Mobile
            : DiscoveryVocabulary.Web; // bounded default; no new code outside the accepted 12

    // Returns integer rupees only. Floating parsing is used solely to classify
    // non-finite, negative or overflow input into a bounded client-safe code.
    private static (bool Ok, long? Value, string? Code) ParseBudget(string? raw)
    {
        var text = TrimToNull(raw);
        if (text is null) return (true, null, null);

        if (long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var exact))
        {
            if (exact < DiscoveryPreviewLimits.MoneyMinInr)
                return (false, null, DiscoveryPreviewErrorCodes.InvalidBudgetNegative);
            if (exact > DiscoveryPreviewLimits.MoneyMaxAbsoluteInr)
                return (false, null, DiscoveryPreviewErrorCodes.InvalidBudgetTooLarge);
            return (true, exact, null);
        }

        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var approximate))
        {
            if (double.IsNaN(approximate) || double.IsInfinity(approximate))
                return (false, null, DiscoveryPreviewErrorCodes.InvalidBudgetNonFinite);
            if (approximate < DiscoveryPreviewLimits.MoneyMinInr)
                return (false, null, DiscoveryPreviewErrorCodes.InvalidBudgetNegative);
            if (approximate > DiscoveryPreviewLimits.MoneyMaxAbsoluteInr)
                return (false, null, DiscoveryPreviewErrorCodes.InvalidBudgetTooLarge);
        }
        return (false, null, DiscoveryPreviewErrorCodes.InvalidBudgetNonFinite);
    }

    private static (bool Ok, int Value) ParseBoundedInt(string? raw, int defaultValue, int min, int? max)
    {
        var text = TrimToNull(raw);
        if (text is null) return (true, defaultValue);
        if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            || value < min || (max.HasValue && value > max.Value))
        {
            return (false, default);
        }
        return (true, value);
    }

    private static string? TrimToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static DiscoveryPreviewError Error(string code) => new(code, Messages[code]);
}
