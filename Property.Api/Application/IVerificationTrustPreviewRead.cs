using Property.Api.Domain;

namespace Property.Api.Application;

// App-owned read port for the local synthetic verification-trust preview. No
// transport, identity, entitlement, provider, EF or persistence type crosses
// this boundary. A verified registry/court/revenue source would need its own
// reviewed slice and gates.
public interface IVerificationTrustPreviewRead
{
    // Exact id lookup against an immutable synthetic fixture catalogue. Null
    // means the validated id has no fixture: no fallback to another listing,
    // no widening into a search and no fabricated substitute. An adapter must
    // never hand out mutable fixture state to its caller.
    ValueTask<VerificationTrustFixture?> GetAsync(
        string listingId, CancellationToken cancellationToken);
}

// Application-facing fixture projection. Registry counts stay null when
// coverage is unavailable, court zero-matches is never litigation clearance
// and an RoR extract is never title. Every field is bounded client-safe copy
// from the accepted NET051 contract; no private record, provider payload or
// source-rights claim is represented here.
public sealed record VerificationTrustFixture(
    string ListingId,
    string SourceFixtureId,
    VerificationRegistryCoverage RegistryTransactions,
    VerificationCourtCheck CourtCheck,
    VerificationRorExtract RorExtract);
