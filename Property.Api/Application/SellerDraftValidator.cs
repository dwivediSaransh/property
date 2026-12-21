using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values, shaped like a decoded JSON request. Everything string/
// nullable so malformed input is observed and rejected rather than coerced.
// ExpectedPriceKeyPresent distinguishes an absent price from a present but
// non-integer/non-finite value: the HTTP slice supplies true with a null value
// for a numeric-string, decimal or overflowed payload. UnknownFields carries
// keys outside RequestFields; the validator classifies private, then mutation,
// then all other unknown keys before any value is analysed.
public sealed record SellerDraftRequest(
    string? PropertyType,
    string? LocalityId,
    string? VillageName,
    string? SellerRole,
    bool? SharePhotos,
    bool? ConsentToShareContact,
    long? ExpectedPrice,
    bool ExpectedPriceKeyPresent,
    IReadOnlyList<string>? UnknownFields = null);

// Pure validator: no I/O, clock, randomness, identity, HTTP, persistence,
// upload, provider or contact delivery. Errors use only the closed codes and
// bounded client-safe copy from the NET046 contract. No rejected value is
// echoed into any result. The hostile marker set is a defensive deny-list at
// the .NET boundary, not a sanitizer (web validation only checksVocabulary,
// emptiness and consent).
public static class SellerDraftValidator
{
    private static readonly Regex SafeLocalityId = new(
        "^[A-Za-z][A-Za-z0-9 .\\-]{1,63}$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    // Empty string and null both mean omitted; a supplied name starts with a
    // letter and stays within the accepted character class and length.
    private static readonly Regex SafeVillageName = new(
        "^(?:[A-Za-z][A-Za-z0-9 .\\-]{0,119})?$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly string[] HostileMarkers =
    [
        "<", ">", "javascript:", "onerror", "onload", "onclick", "eval(", "document.cookie",
        "${", "#{", "{{", "}}", "%3c", "%3e", "%27", ".." + Path.DirectorySeparatorChar, "../",
        "drop table", "or 1=1", "union select", "xp_cmdshell", "truncate table",
        "delete from", "insert into", "';", "--", "/*", "*/", "@@version", "waitfor delay",
    ];

    public static SellerValidationResult ValidateDraft(SellerDraftRequest? request)
    {
        // Closed-request classification wins over value checks: a forbidden key
        // is reported before any analysed value could be echoed or acted upon.
        var unknown = request?.UnknownFields;
        if (unknown is not null)
        {
            if (unknown.Any(IsPrivateField))
                return DeniedWith(SellerErrorCodes.PrivateFieldsPresent);
            if (unknown.Any(IsMutationField))
                return DeniedWith(SellerErrorCodes.MutationFieldsPresent);
            if (unknown.Any(key => !string.IsNullOrEmpty(key)))
                return DeniedWith(SellerErrorCodes.UnknownFieldsPresent);
        }

        // Hostile text anywhere in the string fields rejects the whole draft
        // with one bounded code. Nothing is normalized, stored or echoed.
        if (ContainsHostileContent(request?.PropertyType)
            || ContainsHostileContent(request?.LocalityId)
            || ContainsHostileContent(request?.VillageName)
            || ContainsHostileContent(request?.SellerRole))
            return DeniedWith(SellerErrorCodes.HostileInputRejected);

        var errors = new List<SellerEvaluationError>();

        // propertyType: closed two-value vocabulary, never defaulted or aliased.
        var propertyType = TrimToNull(request?.PropertyType);
        if (propertyType is null
            || !SellerVocabularies.PropertyTypes.Contains(propertyType, StringComparer.Ordinal))
            errors.Add(Error(SellerErrorCodes.InvalidPropertyType, SellerLimits.FieldPropertyType));

        // localityId: opaque id, pattern and length only; no client equivalence.
        var locality = TrimToNull(request?.LocalityId);
        if (locality is null
            || locality.Length > SellerLimits.MaxLocalityIdLength
            || !SafeLocalityId.IsMatch(locality))
            errors.Add(Error(SellerErrorCodes.InvalidLocalityId, SellerLimits.FieldLocalityId));

        // villageName: null/empty is a valid omission; over-long or malformed is not.
        var village = TrimToNull(request?.VillageName);
        if (village is not null
            && (village.Length > SellerLimits.MaxVillageNameLength || !SafeVillageName.IsMatch(village)))
            errors.Add(Error(SellerErrorCodes.InvalidVillageName, SellerLimits.FieldVillageName));

        // sellerRole: closed two-value wire vocabulary; mobile refinements are
        // view-only and never accepted as canonical roles.
        var role = TrimToNull(request?.SellerRole);
        if (role is null
            || !SellerVocabularies.SellerRoles.Contains(role, StringComparer.Ordinal))
            errors.Add(Error(SellerErrorCodes.InvalidSellerRole, SellerLimits.FieldSellerRole));

        // Consent is valid only when exactly true; false, missing and non-boolean
        // all yield the same bounded client-safe code.
        if (request?.ConsentToShareContact != true)
            errors.Add(Error(SellerErrorCodes.ConsentRequired, SellerLimits.FieldConsent));

        // Expected price: absent -> REQUIRED; present but non-integer -> INVALID;
        // below the positive minimum -> INVALID; above the bound -> TOO_LARGE.
        // No absent value is ever rendered as zero.
        var pricePresent = request?.ExpectedPriceKeyPresent == true;
        var price = request?.ExpectedPrice;
        if (!pricePresent)
            errors.Add(Error(SellerErrorCodes.ExpectedPriceRequired, SellerLimits.FieldExpectedPrice));
        else if (price is null || price.Value < SellerLimits.MinExpectedPriceRupees)
            errors.Add(Error(SellerErrorCodes.InvalidExpectedPrice, SellerLimits.FieldExpectedPrice));
        else if (price.Value > SellerLimits.MaxExpectedPriceRupees)
            errors.Add(Error(SellerErrorCodes.ExpectedPriceTooLarge, SellerLimits.FieldExpectedPrice));

        if (errors.Count != 0)
            return SellerValidationResult.Denied(errors);

        var roleLabel = SellerVocabularies.RoleLabels[role!];
        var preview = new SellerDraftPreview(
            propertyType!,
            locality!,
            village,
            role!,
            roleLabel,
            request?.SharePhotos == true,
            new SellerExpectedPrice(
                price!.Value, SellerLimits.Currency, SellerLimits.ExpectedPriceUnit,
                SellerLimits.ExpectedPriceBasis),
            SellerLimits.PriceBoundaryNotice,
            new SellerOwnershipBoundary(
                SellerLimits.DeclarationPreviewOnly, roleLabel, SellerLimits.OwnershipBoundaryNotice),
            new SellerZeroDocumentGuarantee(
                false, false, SellerLimits.ZeroDocumentNotice),
            new SellerListingPublication(
                SellerLimits.ListingPublicationUnavailable, SellerLimits.ListingPublicationReason,
                true, true, SellerLimits.LivePublicationNotice));

        return SellerValidationResult.Accepted(preview);
    }

    private static SellerValidationResult DeniedWith(string code) =>
        SellerValidationResult.Denied([Error(code, SellerLimits.FieldRequest)]);

    private static bool ContainsHostileContent(string? raw)
    {
        if (string.IsNullOrEmpty(raw))
            return false;

        foreach (var character in raw)
        {
            if (character < ' ' || character == '\u007f')
                return true;
        }

        var normalized = raw.ToLowerInvariant();
        foreach (var marker in HostileMarkers)
        {
            if (normalized.Contains(marker, StringComparison.Ordinal))
                return true;
        }
        return false;
    }

    private static bool IsPrivateField(string? key) =>
        key is not null && SellerVocabularies.PrivateFields.Contains(key, StringComparer.Ordinal);

    private static bool IsMutationField(string? key) =>
        key is not null && SellerVocabularies.MutationFields.Contains(key, StringComparer.Ordinal);

    private static string? TrimToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static SellerEvaluationError Error(string code, string field) =>
        new(code, field, SellerErrorCodes.ClientMessages[code]);
}
