# MHP-0275 — implementable pseudocode bridge

**Story:** Expose five buyer answers via one GraphQL query  
**Domain:** API_CONTRACT  
**Observable required result:** FiveAnswerSummary  
**Input contract:** verificationSummary(listingId)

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
- **Positive:** Return listing check, ownership evidence, title review, litigation scope and sold market coverage with lastVerifiedAt. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Partial data returns PerCheckUnavailable, not a green combined badge. AC3: Public projection redacts parties, documents and source-sensitive fields. AC4: typed contract `verificationSummary(listingId)->FiveAnswerSummary` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0275-POS..MHP-0275-E2E cover nominal, invalid, au
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `contracts/graphql/verificationSummary.graphql` (verify path in repo)
