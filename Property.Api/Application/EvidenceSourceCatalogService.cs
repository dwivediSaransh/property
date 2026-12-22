using System.Collections.Immutable;
using Property.Api.Domain;

namespace Property.Api.Application;

// Application orchestration only: compose the reviewed, immutable seven-source
// evidence catalog from the NET097 domain types and the accepted NET096
// contract. Pure and deterministic: no I/O, clock, randomness, identity, HTTP,
// persistence, provider, network call, raw record collection, fixture join or
// property association. Every entry stays route-metadata-only and NOT_INDEXED,
// so missing evidence remains explicitly unassessed and no clearance,
// ownership, encumbrance, tax, litigation or risk conclusion is inferred.
public sealed class EvidenceSourceCatalogService
{
    // Transport-neutral status classes so a later HTTP slice can map the
    // bounded outcomes to client-safe 200/400/404 without re-deriving them.
    public const int StatusOk = 200;
    public const int StatusBadRequest = 400;
    public const int StatusNotFound = 404;

    public const string OutcomeCatalog = "CATALOG";
    public const string OutcomeRejected = "REJECTED";
    public const string OutcomeUnavailable = "UNAVAILABLE";

    public EvidenceSourceCatalogService()
    {
    }

    public async ValueTask<EvidenceSourceCatalogServiceResult> GetCatalogAsync(
        EvidenceSourceCatalogQueryRequest? request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // The service, not the caller, fixes the transport status for each
        // closed validator code: an unknown source id is unavailable (404),
        // malformed input is a bad request (400). A rejected request has no
        // catalog and no partial projection.
        var validation = EvidenceSourceCatalogValidator.Validate(request);
        if (!validation.IsValid)
        {
            var error = SingleError(validation);
            var unavailable = error.Code == EvidenceSourceCatalogValidator.CodeSourceUnavailable;
            return EvidenceSourceCatalogServiceResult.Rejected(
                unavailable ? StatusNotFound : StatusBadRequest,
                unavailable ? OutcomeUnavailable : OutcomeRejected,
                validation.Errors);
        }

        // One yield so a concurrently cancelled token is observed before the
        // result is published; the composition itself is pure and atomic.
        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();

        var catalog = validation.Catalog;
        if (catalog is null)
            throw new InvalidOperationException("The catalog validator accepted without a catalog.");

        return EvidenceSourceCatalogServiceResult.Ok(StatusOk, OutcomeCatalog, catalog);
    }

    private static EvidenceSourceCatalogError SingleError(
        EvidenceSourceCatalogValidationResult validation)
    {
        if (validation.Errors.Length != 1)
            throw new InvalidOperationException("The catalog validator must return at most one bounded error.");
        return validation.Errors[0];
    }
}

// Transport-neutral service result. Success carries the immutable catalog and
// no errors; rejection carries exactly one bounded client-safe error, no
// catalog and no partial projection. No data, count, price, score, PII or
// property-identifier member exists.
public sealed record EvidenceSourceCatalogServiceResult(
    int StatusCode,
    string Outcome,
    EvidenceSourceCatalog? Catalog,
    ImmutableArray<EvidenceSourceCatalogError> Errors)
{
    public bool IsSuccess => Catalog is not null;

    public static EvidenceSourceCatalogServiceResult Ok(
        int statusCode, string outcome, EvidenceSourceCatalog catalog)
    {
        if (catalog is null)
            throw new ArgumentException("A successful catalog result requires a catalog.", nameof(catalog));
        return new EvidenceSourceCatalogServiceResult(
            statusCode, outcome, catalog, ImmutableArray<EvidenceSourceCatalogError>.Empty);
    }

    public static EvidenceSourceCatalogServiceResult Rejected(
        int statusCode, string outcome, ImmutableArray<EvidenceSourceCatalogError> errors)
    {
        if (errors.IsDefault || errors.Length != 1)
            throw new ArgumentException("A rejection must carry exactly one bounded error.", nameof(errors));
        if (!errors[0].ClientSafe)
            throw new ArgumentException("A rejection error must be client-safe.", nameof(errors));
        return new EvidenceSourceCatalogServiceResult(statusCode, outcome, null, errors);
    }
}