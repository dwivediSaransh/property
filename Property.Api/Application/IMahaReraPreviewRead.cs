using Property.Api.Domain;

namespace Property.Api.Application;

// App-owned read port for the local synthetic MahaRERA project registration /
// promoter / compliance preview defined by the accepted NET076 contract. No
// transport, identity, HTTP, EF, provider or persistence type crosses this
// boundary. A licensed MahaRERA feed or certified project document would need
// its own reviewed slice and source-rights gates; this port is a bounded
// synthetic projection only.
public interface IMahaReraPreviewRead
{
    // Exact ordinal lookup against the immutable synthetic fixture catalogue.
    // Null means the validated registration number has no fixture: no fallback
    // to another project, no widening into a search and no fabricated
    // substitute. The carrier is an immutable domain value snapshot; an
    // adapter never hands out the mutable catalogue table itself.
    ValueTask<MahaReraFixture?> GetAsync(
        string registrationNumber, CancellationToken cancellationToken);
}

// Immutable snapshot returned by the port. The carrier is declared next to the
// port because the accepted NET077 domain file is frozen by that story's
// committed scope; it contains only closed domain value types from that file
// (coverage state, project and promoter records) and never I/O or transport.
public sealed record MahaReraFixture(
    string RegistrationNumber,
    MahaCoverageState CoverageState,
    MahaReraProject? Project,
    MahaReraPromoter? Promoter);
