using Property.Api.Domain;

namespace Property.Api.Application;

// App-owned read port for the local synthetic registered-deed index (Index II)
// and encumbrance certificate preview (accepted NET061 contract). No transport,
// identity, entitlement, provider, EF or persistence type crosses this
// boundary. A licensed IGR/e-Search or Sub-Registrar source would need its own
// reviewed slice and gates; this port is a bounded synthetic projection only.
public interface IRegistryTransactionPreviewRead
{
    // Exact ordinal id lookup against an immutable synthetic fixture catalogue.
    // Null means the validated id has no fixture: no fallback to another
    // listing, no widening into a search and no fabricated substitute. An
    // adapter never hands out mutable fixture state to its caller.
    ValueTask<RegistryTransactionFixture?> GetAsync(
        string listingId, CancellationToken cancellationToken);
}

// Application-facing, immutable projection assembled by a synthetic adapter.
// Coverage counts stay null when coverage is unavailable; a nil encumbrance is
// only a bounded windowed observation, never a title conclusion. Every scalar
// is bounded client-safe copy from the accepted NET061 contract; no PII,
// private record, provider payload or source-rights claim is represented.
public sealed record RegistryTransactionFixture(
    string ListingId,
    string SourceFixtureId,
    string CoverageState,
    int? RecordedTransactions,
    string? WindowFrom,
    string? WindowTo,
    string SroCode,
    IReadOnlyList<IndexIiDeedEntry> Transactions,
    string EncumbranceStatus,
    string EcCoverage,
    string? EcCertificateNumber,
    string? EcPeriodFrom,
    string? EcPeriodTo);
