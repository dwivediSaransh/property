using Property.Api.Domain;

namespace Property.Api.Application;

// App-owned read port for the local synthetic bilingual catalog. No transport,
// identity, entitlement, HTTP, EF, provider or persistence type crosses this
// boundary. A reviewed live catalog/source-rights authority would need its own
// gated slice; this port never grants translation approval or revenue equivalence.
public interface ILocaleAndUnitsPreviewRead
{
    // Exact ordinal locale lookup against an immutable synthetic catalogue.
    // Null means the validated locale has no fixture: no widening into another
    // locale, no fabricated substitute and no silent English default. Callers
    // receive a bounded snapshot, never the adapter's mutable fixture state.
    ValueTask<LocalePreviewFixture?> GetAsync(string locale, CancellationToken cancellationToken);
}

// Application-facing fixture projection. Every field is bounded client-safe
// copy from the accepted NET056 contract; no private field, mutation flag,
// human-approved translation claim or Maharashtra revenue equivalence appears.
public sealed record LocalePreviewFixture(
    string Locale,
    string SourceFixtureId,
    IReadOnlyDictionary<string, string> Messages,
    IReadOnlyDictionary<string, string> UnitLabels,
    string ReviewStatus,
    IReadOnlyList<string> PendingHumanGates,
    LocaleAndUnitsPreviewProvenance Provenance);
