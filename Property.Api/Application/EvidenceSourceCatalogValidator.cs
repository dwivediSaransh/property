using System.Collections.Frozen;
using System.Collections.Immutable;
using Property.Api.Domain;

namespace Property.Api.Application;

// Raw request shape: an optional exact source filter and the field names the
// caller supplied. Every value is nullable or key-present so malformed input is
// observed and rejected rather than silently coerced. Pure validator: no I/O,
// clock, randomness, identity, HTTP, persistence, provider or network call.
// No rejected value is echoed and a hostile identifier is never normalised into
// a source id or a property id.
public sealed record EvidenceSourceCatalogQueryRequest(
    IReadOnlyList<string>? SourceFilter,
    bool SourceFilterKeyPresent,
    IReadOnlyList<string>? SuppliedFieldNames,
    bool SuppliedFieldNamesKeyPresent);

// Bounded client-safe error. Code and field are closed enums-as-strings;
// Message is a constant per code and never carries the rejected value.
public sealed record EvidenceSourceCatalogError(string Code, string Field, string Message)
{
    public bool ClientSafe => true;
}

// All-or-nothing result: a rejected request has no catalog and no partial
// projection, so callers cannot render a partially valid payload.
public sealed record EvidenceSourceCatalogValidationResult(
    bool IsValid,
    EvidenceSourceCatalog? Catalog,
    ImmutableArray<EvidenceSourceCatalogError> Errors)
{
    public static EvidenceSourceCatalogValidationResult Accepted(EvidenceSourceCatalog catalog) =>
        new(true, catalog, ImmutableArray<EvidenceSourceCatalogError>.Empty);

    public static EvidenceSourceCatalogValidationResult Rejected(params EvidenceSourceCatalogError[] errors)
    {
        if (errors is null || errors.Length == 0)
            throw new ArgumentException("A rejection must carry exactly one bounded error.", nameof(errors));
        return new(false, null, [.. errors]);
    }
}

// Pure validator for the reviewed NET096 catalog: default catalog or an exact
// supported source filter. Rejects unknown names, duplicate/overlong inputs and
// private/mutation/entitlement fields with only bounded errors. Source ids are
// never property ids: the result carries no property identifier and every
// catalog entry declares PropertyAssociation false.
public static class EvidenceSourceCatalogValidator
{
    public const string CodeSourceUnavailable = "SOURCE_UNAVAILABLE";
    public const string CodeMalformedRequest = "MALFORMED_REQUEST";

    public static readonly string[] ErrorCodes =
    [
        CodeSourceUnavailable,
        CodeMalformedRequest,
    ];

    public const int MaxSourceIdLength = 32;
    public const int MaxSourceFilterEntries = 16;
    public const int MaxFieldNameLength = 64;
    public const int MaxSuppliedFieldCount = 256;

    private const string FieldRequest = "request";
    private const string FieldSourceFilter = "sourceFilter";
    private const string FieldSuppliedFieldNames = "suppliedFieldNames";

    private const string MalformedMessage = "Malformed request. No catalog or value is echoed.";
    private const string SourceUnavailableMessage = "Unknown source id. The closed catalog contains seven sources.";

    private static readonly FrozenSet<string> PrivateFields = new[]
    {
        "ownerName",
        "ownerContact",
        "contactName",
        "phone",
        "mobile",
        "email",
        "aadhaar",
        "pan",
        "passport",
        "documentNumber",
        "registrationNumber",
        "surveyNumber",
        "caseNumber",
        "addressLine",
        "pinCode",
        "accountNumber",
        "ifsc",
        "bankAccount",
    }.ToFrozenSet(StringComparer.Ordinal);

    private static readonly FrozenSet<string> MutationFields = new[]
    {
        "create",
        "update",
        "updateById",
        "patch",
        "delete",
        "remove",
        "submit",
        "apply",
        "mutate",
        "mutation",
        "save",
        "write",
        "upsert",
        "insert",
        "truncate",
    }.ToFrozenSet(StringComparer.Ordinal);

    private static readonly FrozenSet<string> EntitlementFields = new[]
    {
        "entitlement",
        "entitlementId",
        "entitlementGrant",
        "entitlementGrants",
        "role",
        "roles",
        "permissions",
        "isAdmin",
        "admin",
        "authorization",
        "authorize",
        "scope",
        "scopes",
    }.ToFrozenSet(StringComparer.Ordinal);

    public static EvidenceSourceCatalogValidationResult Validate(EvidenceSourceCatalogQueryRequest? request)
    {
        if (request is null)
            return EvidenceSourceCatalogValidationResult.Rejected(Malformed(FieldRequest));

        // Partially valid payloads are rejected: an absent key cannot carry a
        // value, and a present key cannot be null.
        if (request.SourceFilter is null && request.SourceFilterKeyPresent)
            return EvidenceSourceCatalogValidationResult.Rejected(Malformed(FieldSourceFilter));
        if (request.SourceFilter is not null && !request.SourceFilterKeyPresent)
            return EvidenceSourceCatalogValidationResult.Rejected(Malformed(FieldSourceFilter));
        if (request.SuppliedFieldNames is null && request.SuppliedFieldNamesKeyPresent)
            return EvidenceSourceCatalogValidationResult.Rejected(Malformed(FieldSuppliedFieldNames));

        if (request.SourceFilter is not null)
        {
            var oversized = CheckSourceFilter(request.SourceFilter);
            if (oversized is not null)
                return EvidenceSourceCatalogValidationResult.Rejected(oversized);

            if (request.SourceFilter.Any(IsDeniedFieldName))
                return EvidenceSourceCatalogValidationResult.Rejected(Malformed(FieldSourceFilter));

            foreach (var id in request.SourceFilter)
            {
                if (!EvidenceSourceCatalog.Default.Contains(id))
                    return EvidenceSourceCatalogValidationResult.Rejected(
                        SourceUnavailable(FieldSourceFilter));
            }
        }

        if (request.SuppliedFieldNames is not null)
        {
            var oversized = CheckSuppliedFieldNames(request.SuppliedFieldNames);
            if (oversized is not null)
                return EvidenceSourceCatalogValidationResult.Rejected(oversized);

            if (request.SuppliedFieldNames.Any(IsDeniedFieldName))
                return EvidenceSourceCatalogValidationResult.Rejected(Malformed(FieldSuppliedFieldNames));
        }

        var catalog = request.SourceFilter is null
            ? EvidenceSourceCatalog.Default
            : EvidenceSourceCatalog.Default.Filter(request.SourceFilter.ToImmutableHashSet());

        return EvidenceSourceCatalogValidationResult.Accepted(catalog);
    }

    private static EvidenceSourceCatalogError? CheckSourceFilter(IReadOnlyList<string> ids)
    {
        if (ids.Count == 0)
            return Malformed(FieldSourceFilter);

        if (ids.Count > MaxSourceFilterEntries)
            return Malformed(FieldSourceFilter);

        foreach (var id in ids)
        {
            if (id is null || id.Length == 0 || id.Length > MaxSourceIdLength)
                return Malformed(FieldSourceFilter);
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var id in ids)
        {
            if (!seen.Add(id))
                return Malformed(FieldSourceFilter);
        }

        return null;
    }

    private static EvidenceSourceCatalogError? CheckSuppliedFieldNames(IReadOnlyList<string> names)
    {
        if (names.Count > MaxSuppliedFieldCount)
            return Malformed(FieldSuppliedFieldNames);

        foreach (var name in names)
        {
            if (name is null || name.Length == 0 || name.Length > MaxFieldNameLength)
                return Malformed(FieldSuppliedFieldNames);
        }

        return null;
    }

    private static bool IsDeniedFieldName(string? name) =>
        name is not null
        && (PrivateFields.Contains(name)
            || MutationFields.Contains(name)
            || EntitlementFields.Contains(name));

    private static EvidenceSourceCatalogError Malformed(string field) =>
        new(CodeMalformedRequest, field, MalformedMessage);

    private static EvidenceSourceCatalogError SourceUnavailable(string field) =>
        new(CodeSourceUnavailable, field, SourceUnavailableMessage);
}