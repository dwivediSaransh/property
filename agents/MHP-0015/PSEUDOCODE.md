# MHP-0015 — implementable pseudocode bridge

**Story:** Define domain boundary contracts  
**Domain:** API_CONTRACT  
**Observable required result:** Identity, Listing, Verification, Discovery and Administration own their data contracts  
**Input contract:** Existing bounded input for Define domain boundary contracts (inspect repo and approved contract).

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
// GraphQL/.NET contracts must be generated, typed, role-safe.
type TypedRequest { // fill ONLY verified schema fields from contract registry }
type TypedResponse { state; data?; errors?; sourceAsOf?; provenance? }
resolver(request, currentUser, cancellationToken):
    validateInputAndPropertyAreaBasis(request)
    authorizeRoleAndResourceScope(currentUser, request)
    payload = domainService.execute(request, cancellationToken)
    return mapToPublicDto(payload, omitPrivateFields=true)
// Generate matching web + React Native types; validate no breaking schema changes.
// Tests: contract snapshot, invalid variable, forbidden resolver, null and unavailable states.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Identity, Listing, Verification, Discovery and Administration own their data contracts.
- **Negative:**  Given invalid or contradictory input, when the operation is attempted, then reject cross-module table writes bypassing boundaries | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorize
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `docs/architecture/MODULE_BOUNDARIES.md` (verify path in repo)
