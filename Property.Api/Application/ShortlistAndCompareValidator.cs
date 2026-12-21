using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values shaped like a decoded JSON request. Everything is nullable
// so malformed input is observed and rejected rather than silently coerced.
// UnknownFields carries payload keys outside RequestFields; the validator classifies
// contact/document keys before mutation keys before all other unknown keys.
public sealed record CompareRequest(
    IReadOnlyList<string?>? ListingIds,
    string? Lang,
    IReadOnlyList<string?>? UnknownFields = null);

// Pure validator: no I/O, clock, randomness, identity, HTTP, persistence or
// provider. Outcomes use only the error codes accepted in the NET036 contract.
public static class ShortlistAndCompareValidator
{
    private static readonly Regex ListingIdPattern = new(
        "^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly IReadOnlyDictionary<string, string> Messages =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [ShortlistCompareErrorCodes.InvalidItemCount] =
                "Provide between one and four listing identifiers to compare.",
            [ShortlistCompareErrorCodes.DuplicateListingId] =
                "A listing identifier appears more than once in the comparison.",
            [ShortlistCompareErrorCodes.InvalidListingId] = "A listing identifier is malformed.",
            [ShortlistCompareErrorCodes.UnknownListingId] =
                "A listing identifier is not available in this preview.",
            [ShortlistCompareErrorCodes.InvalidLocale] = "Language is not supported by this preview.",
            [ShortlistCompareErrorCodes.UnknownField] = "An unsupported field was present in the request.",
            [ShortlistCompareErrorCodes.PrivateFieldsPresent] =
                "Contact, document or private fields are not accepted by this preview.",
            [ShortlistCompareErrorCodes.MutationFieldsRejected] =
                "Mutation or claim fields are not accepted by this read-only preview.",
        };

    public static ShortlistCompareValidationResult<CompareQuery> ValidateCompare(CompareRequest? request)
    {
        // Field classification wins over value checks: a forbidden field is
        // reported before any analysed identifier or locale value can be echoed.
        var unknown = request?.UnknownFields;
        if (unknown is not null)
        {
            if (unknown.Any(IsPrivateField))
                return Invalid(ShortlistCompareErrorCodes.PrivateFieldsPresent);
            if (unknown.Any(IsMutationField))
                return Invalid(ShortlistCompareErrorCodes.MutationFieldsRejected);
            if (unknown.Any(key => !string.IsNullOrEmpty(key)))
                return Invalid(ShortlistCompareErrorCodes.UnknownField);
        }

        var ids = request?.ListingIds;
        if (ids is null || ids.Count < ShortlistCompareLimits.MinItems
            || ids.Count > ShortlistCompareLimits.MaxItems)
        {
            return Invalid(ShortlistCompareErrorCodes.InvalidItemCount);
        }

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var normalized = new List<string>(ids.Count);
        foreach (var raw in ids)
        {
            if (string.IsNullOrWhiteSpace(raw) || raw.Length > ShortlistCompareLimits.ListingIdMaxLength
                || !ListingIdPattern.IsMatch(raw))
            {
                return Invalid(ShortlistCompareErrorCodes.InvalidListingId);
            }
            if (!seen.Add(raw))
                return Invalid(ShortlistCompareErrorCodes.DuplicateListingId);
            if (!IsKnownFixture(raw))
                return Invalid(ShortlistCompareErrorCodes.UnknownListingId);
            normalized.Add(raw);
        }

        var locale = NormalizeLocale(request!.Lang);
        if (locale is null)
            return Invalid(ShortlistCompareErrorCodes.InvalidLocale);

        return ShortlistCompareValidationResult<CompareQuery>.Valid(
            new CompareQuery(normalized, locale));
    }

    // Missing locale uses the en default without a fallback claim; only en|mr
    // are accepted in this web discovery vocabulary. Unknown values are never
    // selected as a locale and are never echoed into an error message.
    public static string? NormalizeLocale(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return ShortlistCompareLimits.DefaultLocale;
        var text = raw.Trim();
        if (string.Equals(text, ShortlistCompareLimits.DefaultLocale, StringComparison.OrdinalIgnoreCase))
            return ShortlistCompareLimits.DefaultLocale;
        if (string.Equals(text, ShortlistCompareLimits.MarathiLocale, StringComparison.OrdinalIgnoreCase))
            return ShortlistCompareLimits.MarathiLocale;
        return null;
    }

    public static bool IsKnownFixture(string id) =>
        ShortlistCompareVocabularies.SyntheticFixtureIds.Contains(id, StringComparer.Ordinal);

    private static bool IsPrivateField(string? key) =>
        key is not null && ShortlistCompareVocabularies.PrivateFields.Contains(key, StringComparer.Ordinal);

    private static bool IsMutationField(string? key) =>
        key is not null && ShortlistCompareVocabularies.MutationFields.Contains(key, StringComparer.Ordinal);

    private static ShortlistCompareValidationResult<CompareQuery> Invalid(string code) =>
        ShortlistCompareValidationResult<CompareQuery>.Invalid(Error(code));

    private static ShortlistCompareError Error(string code) => new(code, Messages[code]);
}
