# MHP-0243 — implementable pseudocode bridge

**Story:** Publish shared GraphQL error contract and generated clients  
**Domain:** API_CONTRACT  
**Observable required result:** TypedError  
**Input contract:** Result<T>(data,code,correlationId,fieldErrors)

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
- **Positive:** Web and native clients handle validation, auth, forbidden, stale and unavailable uniformly. Implement only the declared file/contract plus its closest tests..
- **Negative:** : GraphQL null or server exception is never displayed as success. AC3: No internal exception details in public errors. AC4: typed contract `Result<T>(data,code,correlationId,fieldErrors)->TypedError` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0243-POS..MHP-0243-E2E cover nominal, invalid, authorization, retry/roll
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `contracts/graphql/errors.graphql` (verify path in repo)
