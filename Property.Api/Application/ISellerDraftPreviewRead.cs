using Property.Api.Domain;

namespace Property.Api.Application;

// App-owned read port for the local synthetic seller-draft catalogue. No
// transport, identity, HTTP, EF, provider or persistence type crosses this
// boundary. A verified data source would need its own reviewed slice and gates.
public interface ISellerDraftPreviewRead
{
    // Exact synthetic fixture identity for one already-validated draft. The id
    // is provenance metadata only: it never changes the evaluation, grants a
    // right to publish or stands in for a verified listing. A pair with no
    // fixture yields no projection, never an arbitrary substitute record.
    ValueTask<SellerDraftPreviewFixture?> FindFixtureAsync(
        SellerDraftPreview draft, CancellationToken cancellationToken);
}

// Read-side projection. The application service owns the guarantee views, so an
// adapter can supply only a fixture id and can never downgrade the zero-document
// or UNAVAILABLE-publication disclosures.
public sealed record SellerDraftPreviewFixture(string? SourceFixtureId);
