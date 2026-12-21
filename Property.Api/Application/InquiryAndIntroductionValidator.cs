using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values, shaped like a decoded JSON request. Everything is nullable
// so malformed input is observed and rejected rather than silently coerced.
// UnknownFields carries keys present in the payload that are outside RequestFields;
// the validator classifies contact/private keys before mutation keys before all
// other unknown keys. A non-boolean consent value arrives as null (missing or
// non-boolean both map to CONSENT_REQUIRED in the accepted contract).
public sealed record InquiryDraftRequest(
    string? ListingId,
    string? Message,
    bool? ConsentToShareContact,
    IReadOnlyList<string>? UnknownFields = null);

// Pure validator: no I/O, clock, randomness, identity, HTTP, persistence or
// provider. Errors use only the error codes and exact client-safe copy from the
// accepted NET041 contract. No rejected value is ever echoed into an error.
public static class InquiryAndIntroductionValidator
{
    private static readonly Regex SafeListingId = new(
        "^[a-z][a-z0-9-]{0,63}$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    // Bounded defensive deny-list, not a sanitizer. A match rejects the whole
    // draft with a single client-safe code; the payload is never transformed or
    // echoed. The web validator checks emptiness/length/consent only, so this
    // boundary is intentionally .NET-side (recorded as a gap by MHP-NET-041).
    private static readonly string[] HostileMarkers =
    [
        "<", ">", "javascript:", "onerror", "onload", "onclick", "eval(", "document.cookie",
        "drop table", "or 1=1", "union select", "xp_cmdshell", "truncate table",
        "delete from", "insert into", "';", "--", "/*", "*/", "@@version", "waitfor delay",
    ];

    public static InquiryValidationResult ValidateDraft(InquiryDraftRequest? request)
    {
        // Closed-request classification wins over value checks: a forbidden field
        // is reported before any analysed value could be echoed or acted upon.
        var unknown = request?.UnknownFields;
        if (unknown is not null)
        {
            if (unknown.Any(IsPrivateField))
                return DeniedWith(InquiryErrorCodes.PrivateFieldsPresent, InquiryLimits.FieldRequest, request);
            if (unknown.Any(IsMutationField))
                return DeniedWith(InquiryErrorCodes.MutationFieldsRejected, InquiryLimits.FieldRequest, request);
            var extra = unknown.FirstOrDefault(key => !string.IsNullOrEmpty(key));
            if (extra is not null)
                return DeniedWith(InquiryErrorCodes.UnknownField, extra, request);
        }

        // Message evaluation is always computed, even for rejected drafts, so the
        // bounded evaluation metadata remains deterministic for the same bytes.
        var raw = request?.Message ?? string.Empty;
        var trimmed = raw.Trim();
        var evaluation = new InquiryMessageEvaluation(
            InquiryLimits.MessageLengthUnit,
            raw.Length,
            trimmed.Length,
            InquiryLimits.MaxMessageLengthCharacters,
            InquiryLimits.MaxMessageLengthCharacters - raw.Length,
            trimmed.Length > 0,
            ContainsHostileContent(raw));

        var errors = new List<InquiryEvaluationError>();

        // listingId: missing/blank, malformed/hostile, then unknown-but-well-formed.
        var listing = TrimToNull(request?.ListingId);
        if (listing is null)
        {
            errors.Add(Error(InquiryErrorCodes.ListingRequired, InquiryLimits.FieldListingId));
        }
        else if (listing.Length > InquiryLimits.MaxListingIdLength || !SafeListingId.IsMatch(listing))
        {
            errors.Add(Error(InquiryErrorCodes.InvalidListingId, InquiryLimits.FieldListingId));
        }
        else if (!InquiryVocabularies.SyntheticCatalogIds.Contains(listing, StringComparer.Ordinal))
        {
            errors.Add(Error(InquiryErrorCodes.UnknownListingId, InquiryLimits.FieldListingId));
        }

        // message: emptiness, raw-and-trimmed limit, then hostile content.
        if (trimmed.Length == 0)
        {
            errors.Add(Error(InquiryErrorCodes.MessageRequired, InquiryLimits.FieldMessage));
        }
        else if (raw.Length > InquiryLimits.MaxMessageLengthCharacters
                 || trimmed.Length > InquiryLimits.MaxMessageLengthCharacters)
        {
            errors.Add(Error(InquiryErrorCodes.MessageTooLong, InquiryLimits.FieldMessage));
        }
        else if (evaluation.ContentRejected)
        {
            errors.Add(Error(InquiryErrorCodes.MessageContentRejected, InquiryLimits.FieldMessage));
        }

        // Consent is valid only when exactly true; false, missing and non-boolean
        // all yield the same bounded client-safe code.
        var consentGranted = request?.ConsentToShareContact == true;
        if (!consentGranted)
            errors.Add(Error(InquiryErrorCodes.ConsentRequired, InquiryLimits.FieldConsent));

        // Only an accepted draft with explicit opt-in may advance to the reciprocal
        // awaiting state; every rejected draft stays at consent-required.
        var eligible = errors.Count == 0 && consentGranted;
        var reciprocal = ReciprocalIntroduction.For(eligible);

        if (errors.Count == 0)
            return InquiryValidationResult.Accepted(evaluation, reciprocal,
                new InquiryDraftPreview(listing!, trimmed, true));

        return InquiryValidationResult.Denied(errors, evaluation, reciprocal);
    }

    // Pure listing classification for the later synthetic service/HTTP slices:
    // the raw id is retained for the listing check, but never in an error message.
    public static InquiryListingCheck CheckListing(string? raw)
    {
        var listing = TrimToNull(raw);
        var inCatalog = listing is not null
            && listing.Length <= InquiryLimits.MaxListingIdLength
            && SafeListingId.IsMatch(listing)
            && InquiryVocabularies.SyntheticCatalogIds.Contains(listing, StringComparer.Ordinal);
        return new InquiryListingCheck(raw ?? string.Empty, inCatalog, inCatalog ? listing : null);
    }

    private static InquiryValidationResult DeniedWith(
        string code, string field, InquiryDraftRequest? request)
    {
        var raw = request?.Message ?? string.Empty;
        var trimmed = raw.Trim();
        var evaluation = new InquiryMessageEvaluation(
            InquiryLimits.MessageLengthUnit,
            raw.Length,
            trimmed.Length,
            InquiryLimits.MaxMessageLengthCharacters,
            InquiryLimits.MaxMessageLengthCharacters - raw.Length,
            trimmed.Length > 0,
            ContainsHostileContent(raw));
        var errors = new[] { Error(code, field) };
        return InquiryValidationResult.Denied(errors, evaluation,
            ReciprocalIntroduction.For(false));
    }

    private static bool ContainsHostileContent(string raw)
    {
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
        key is not null && InquiryVocabularies.PrivateFields.Contains(key, StringComparer.Ordinal);

    private static bool IsMutationField(string? key) =>
        key is not null && InquiryVocabularies.MutationFields.Contains(key, StringComparer.Ordinal);

    private static string? TrimToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static InquiryEvaluationError Error(string code, string field) =>
        new(code, field, InquiryErrorCodes.ClientMessages[code]);
}
