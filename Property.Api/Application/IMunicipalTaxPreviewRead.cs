using Property.Api.Domain;

namespace Property.Api.Application;

// App-owned read port for the local synthetic Municipal Property Tax
// assessment / challan-receipt catalogue defined by the accepted NET081
// contract. No transport, identity, HTTP, EF, provider or persistence type
// crosses this boundary. A licensed PMC/PCMC feed or certified bill would need
// its own reviewed slice and source-rights gates; this port is a bounded
// synthetic projection only.
public interface IMunicipalTaxPreviewRead
{
    // Exact ordinal lookup against the immutable synthetic fixture catalogue.
    // Null means the validated PTIN has no local fixture: no fallback to
    // another property, no widening into a search and no fabricated record.
    // The carrier is an immutable domain value snapshot; an adapter never
    // hands out the mutable catalogue table itself.
    ValueTask<MunicipalTaxFixture?> GetAsync(
        string ptin, CancellationToken cancellationToken);
}

// Immutable snapshot returned by the port. City and locality are the only
// fixture attributes not already present on the frozen NET082 TaxAssessment;
// authority, assessment year, rateable value, receipts and dues stay in that
// domain record. No I/O, transport or persistence value is carried here.
public sealed record MunicipalTaxFixture(
    string Ptin, string City, string Locality, TaxAssessment Assessment);
