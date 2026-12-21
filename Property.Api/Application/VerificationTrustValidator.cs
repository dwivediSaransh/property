using System.Globalization;
using System.Text.RegularExpressions;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw untrusted values shaped like a decoded JSON request. Every string and
// number is nullable so malformed input is observed and rejected rather than
// silently coerced. CountKeyPresent / CheckedAtKeyPresent distinguish an absent
// key from a present key carrying null (the HTTP slice supplies that signal).
// UnknownFields carries keys outside the closed request or summary envelope;
// the validator classifies private, then mutation, then other unknown keys.
public sealed record VerificationRegistryCoverageRequest(
    string? State, long? RecordedTransactions, bool CountKeyPresent, string? Scope);

public sealed record VerificationCourtCheckRequest(
    string? State, string? Scope, bool CheckedAtKeyPresent, string? CheckedAt);

public sealed record VerificationRorExtractRequest(
    string? State, string? ExtractKind, string? Scope, bool CheckedAtKeyPresent, string? CheckedAt);

public sealed record VerificationEvaluateRequest(
    string? ListingId,
    string? Vocabulary,
    VerificationRegistryCoverageRequest? RegistryCoverage,
    VerificationCourtCheckRequest? CourtCheck,
    VerificationRorExtractRequest? RorExtract,
    IReadOnlyList<string>? UnknownFields = null);

public sealed record VerificationSummaryRequest(
    string? ListingId,
    string? Vocabulary,
    IReadOnlyList<string>? UnknownFields = null,
    IReadOnlyList<string>? UnknownQueryParameters = null);

// Pure validator: no I/O, clock, randomness, identity, HTTP, persistence,
// provider or network call. It uses only the closed codes and bounded client-safe
// copy of the accepted NET051 contract. No rejected value is ever echoed.
// The hostile marker set is a defensive deny-list at the .NET boundary, not a
// sanitizer; private/mutation classification always wins over value analysis.
public static class VerificationTrustValidator
{
    private static readonly Regex SafeListingId = new(
        "^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private const string TimestampFormat = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";

    private static readonly string[] HostileMarkers =
    [
        "<", ">", "javascript:", "onerror", "onload", "onclick", "eval(", "document.cookie",
        "${", "#{", "{{", "}}", "%3c", "%3e", "%27", "../", ".." + Path.DirectorySeparatorChar,
        "drop table", "or 1=1", "union select", "xp_cmdshell", "truncate table",
        "delete from", "insert into", "';", "--", "/*", "*/", "@@version", "waitfor delay",
    ];

    public static VerificationValidationResult ValidateEvaluate(VerificationEvaluateRequest? request)
    {
        var classification = ClassifyUnknown(request?.UnknownFields);
        if (classification is not null)
            return Denied(classification, VerificationTrustLimits.FieldRequest);

        var listing = ReadListingId(request?.ListingId);
        if (!listing.Ok) return Denied(listing.Code!, VerificationTrustLimits.FieldListingId);

        var vocabulary = TrimToNull(request?.Vocabulary);
        if (vocabulary is null || !VerificationVocabularies.ViewVocabularies.Contains(vocabulary, StringComparer.Ordinal))
            return Denied(VerificationTrustErrorCodes.InvalidVocabulary, VerificationTrustLimits.FieldVocabulary);

        var registry = ReadRegistry(request?.RegistryCoverage);
        if (!registry.Ok) return Denied(registry.Code!, VerificationTrustLimits.FieldRegistryCoverage);

        var court = ReadCourt(request?.CourtCheck);
        if (!court.Ok) return Denied(court.Code!, VerificationTrustLimits.FieldCourtCheck);

        var ror = ReadRor(request?.RorExtract);
        if (!ror.Ok) return Denied(ror.Code!, VerificationTrustLimits.FieldRorExtract);

        // Unavailable coverage anywhere flips the bounded outcome; NotAssessed
        // and zero-match states are not treated as clearance or as availability.
        var unavailable = registry.Coverage!.State == VerificationTrustLimits.RegistryUnavailable
            || court.Court!.State == VerificationTrustLimits.CourtUnavailable
            || ror.Ror!.State == VerificationTrustLimits.RorUnavailable;
        var outcome = unavailable
            ? VerificationTrustLimits.OutcomeUnavailable
            : VerificationTrustLimits.OutcomeEvaluated;

        var preview = new VerificationTrustPreview(
            listing.Id!,
            outcome,
            registry.Coverage,
            court.Court!,
            ror.Ror!,
            VerificationEntitlement.Synthetic(),
            VerificationVocabularies.LegalDisclaimerIds,
            VerificationProvenance.Synthetic(listing.Id));

        return VerificationValidationResult.Evaluated(preview);
    }

    // Summary requests carry only a listing id and a closed query envelope. The
    // bounded summary projection itself belongs to the later synthetic service
    // slice; here the request is validated with the same id and closed-envelope
    // rules and no entitlement field is accepted.
    public static VerificationValidationResult ValidateSummary(VerificationSummaryRequest? request)
    {
        var classification = ClassifyUnknown(request?.UnknownFields);
        if (classification is not null)
            return Denied(classification, VerificationTrustLimits.FieldRequest);

        // The summary operation has its own query rule: every parameter outside
        // allowedQueryParameters is UNKNOWN_FIELDS_PRESENT, even a key that also
        // appears on the body mutation deny-list (NET051 eval vs summary split).
        if (request?.UnknownQueryParameters?.Any(key => !string.IsNullOrEmpty(key)) == true)
            return Denied(VerificationTrustErrorCodes.UnknownFieldsPresent, VerificationTrustLimits.FieldQuery);

        var listing = ReadListingId(request?.ListingId);
        if (!listing.Ok) return Denied(listing.Code!, VerificationTrustLimits.FieldListingId);

        var vocabulary = TrimToNull(request?.Vocabulary);
        if (vocabulary is not null && !VerificationVocabularies.ViewVocabularies.Contains(vocabulary, StringComparer.Ordinal))
            return Denied(VerificationTrustErrorCodes.InvalidVocabulary, VerificationTrustLimits.FieldVocabulary);

        return VerificationValidationResult.SummaryAccepted(
            new VerificationSummaryQuery(listing.Id!, vocabulary));
    }

    private static (bool Ok, string? Code, string? Id) ReadListingId(string? raw)
    {
        var id = TrimToNull(raw);
        if (id is null || id.Length > VerificationTrustLimits.MaxListingIdLength
            || !SafeListingId.IsMatch(id) || ContainsHostileContent(id))
            return (false, VerificationTrustErrorCodes.InvalidListingId, null);
        if (!VerificationVocabularies.KnownSyntheticListingIds.Contains(id, StringComparer.Ordinal))
            return (false, VerificationTrustErrorCodes.UnknownListingId, null);
        return (true, null, id);
    }

    private static (bool Ok, string? Code, VerificationRegistryCoverage? Coverage) ReadRegistry(
        VerificationRegistryCoverageRequest? raw)
    {
        if (raw is null)
            return (false, VerificationTrustErrorCodes.InvalidRegistryState, null);

        var state = TrimToNull(raw.State);
        if (state is null || !VerificationVocabularies.RegistryCoverageStates.Contains(state, StringComparer.Ordinal))
            return (false, VerificationTrustErrorCodes.InvalidRegistryState, null);

        var scope = TrimToNull(raw.Scope);
        if (scope is null || scope.Length > VerificationTrustLimits.MaxScopeLength || ContainsHostileContent(scope))
            return (false, VerificationTrustErrorCodes.InvalidRegistryScope, null);

        var count = raw.RecordedTransactions;
        if (count is < 0)
            return (false, VerificationTrustErrorCodes.InvalidRegistryCount, null);
        if (state == VerificationTrustLimits.RegistryUnavailable)
        {
            // Non-coercion: a client-supplied 0 or positive count is accepted as
            // input but never emitted. The projection always carries null.
            return (true, null, new VerificationRegistryCoverage(
                state, null, VerificationTrustNotices.CountUnavailable, scope,
                VerificationTrustNotices.RegistryUnavailableNotice));
        }
        if (count is null || !raw.CountKeyPresent)
            return (false, VerificationTrustErrorCodes.InvalidRegistryCount, null);
        if (state == VerificationTrustLimits.RegistryZeroRecorded && count.Value != 0)
            return (false, VerificationTrustErrorCodes.InvalidRegistryCount, null);

        var label = state == VerificationTrustLimits.RegistryZeroRecorded
            ? VerificationTrustNotices.CountZero
            : $"{count.Value} recorded transactions (synthetic sample)";
        var notice = state == VerificationTrustLimits.RegistryZeroRecorded
            ? VerificationTrustNotices.RegistryZero
            : VerificationTrustNotices.RegistryRecorded;
        return (true, null, new VerificationRegistryCoverage(state, count.Value, label, scope, notice));
    }

    private static (bool Ok, string? Code, VerificationCourtCheck? Court) ReadCourt(
        VerificationCourtCheckRequest? raw)
    {
        if (raw is null)
            return (false, VerificationTrustErrorCodes.InvalidCourtState, null);

        var state = TrimToNull(raw.State);
        if (state is null || !VerificationVocabularies.CourtCheckStates.Contains(state, StringComparer.Ordinal))
            return (false, VerificationTrustErrorCodes.InvalidCourtState, null);

        var scope = TrimToNull(raw.Scope);
        if (scope is null || scope.Length > VerificationTrustLimits.MaxScopeLength || ContainsHostileContent(scope))
            return (false, VerificationTrustErrorCodes.InvalidCourtState, null);

        if (!TryReadTimestamp(raw.CheckedAt, out var checkedAt))
            return (false, VerificationTrustErrorCodes.InvalidCourtState, null);

        var notice = state switch
        {
            VerificationTrustLimits.CourtNoMatchesFound => VerificationTrustNotices.CourtNoMatches,
            VerificationTrustLimits.CourtNotAssessed => VerificationTrustNotices.CourtNotAssessed,
            _ => VerificationTrustNotices.CourtUnavailable,
        };
        return (true, null, new VerificationCourtCheck(state, scope, checkedAt, notice));
    }

    private static (bool Ok, string? Code, VerificationRorExtract? Ror) ReadRor(
        VerificationRorExtractRequest? raw)
    {
        if (raw is null)
            return (false, VerificationTrustErrorCodes.InvalidRorState, null);

        var state = TrimToNull(raw.State);
        if (state is null || !VerificationVocabularies.RorExtractStates.Contains(state, StringComparer.Ordinal))
            return (false, VerificationTrustErrorCodes.InvalidRorState, null);

        var extractKind = TrimToNull(raw.ExtractKind);
        if (extractKind is null || extractKind.Length > VerificationTrustLimits.MaxExtractKindLength
            || ContainsHostileContent(extractKind))
            return (false, VerificationTrustErrorCodes.InvalidRorExtractKind, null);

        var scope = TrimToNull(raw.Scope);
        if (scope is null || scope.Length > VerificationTrustLimits.MaxScopeLength || ContainsHostileContent(scope))
            return (false, VerificationTrustErrorCodes.InvalidRorState, null);

        if (!TryReadTimestamp(raw.CheckedAt, out var checkedAt))
            return (false, VerificationTrustErrorCodes.InvalidRorState, null);

        var notice = state switch
        {
            VerificationTrustLimits.RorExtractMatched => VerificationTrustNotices.RorMatched,
            VerificationTrustLimits.RorNotAssessed => VerificationTrustNotices.RorNotAssessed,
            _ => VerificationTrustNotices.RorUnavailable,
        };
        return (true, null, new VerificationRorExtract(state, extractKind, scope, checkedAt, notice));
    }

    private static bool TryReadTimestamp(string? raw, out string? normalized)
    {
        normalized = null;
        var text = TrimToNull(raw);
        if (text is null) return true;
        if (text.Length > VerificationTrustLimits.MaxTimestampLength) return false;
        if (!DateTimeOffset.TryParseExact(text, TimestampFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed))
            return false;
        normalized = parsed.ToUniversalTime().ToString(TimestampFormat, CultureInfo.InvariantCulture);
        return true;
    }

    private static string? ClassifyUnknown(IReadOnlyList<string>? unknown)
    {
        if (unknown is null) return null;
        if (unknown.Any(IsPrivateField)) return VerificationTrustErrorCodes.PrivateFieldsPresent;
        if (unknown.Any(IsMutationField)) return VerificationTrustErrorCodes.MutationFieldsPresent;
        if (unknown.Any(key => !string.IsNullOrEmpty(key))) return VerificationTrustErrorCodes.UnknownFieldsPresent;
        return null;
    }

    private static VerificationValidationResult Denied(string code, string field) =>
        VerificationValidationResult.Denied(
            [new VerificationEvaluationError(code, field, VerificationTrustErrorCodes.ClientMessages[code])]);

    private static bool ContainsHostileContent(string? raw)
    {
        if (string.IsNullOrEmpty(raw)) return false;
        foreach (var character in raw)
        {
            if (character < ' ' || character == '\u007f') return true;
        }
        var normalized = raw.ToLowerInvariant();
        foreach (var marker in HostileMarkers)
        {
            if (normalized.Contains(marker, StringComparison.Ordinal)) return true;
        }
        return false;
    }

    private static bool IsPrivateField(string? key) =>
        key is not null && VerificationVocabularies.PrivateFields.Contains(key, StringComparer.Ordinal);

    private static bool IsMutationField(string? key) =>
        key is not null && VerificationVocabularies.MutationFields.Contains(key, StringComparer.Ordinal);

    private static string? TrimToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
