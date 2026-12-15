# MHP-0194 — implementable pseudocode bridge

**Story:** Model registration search coverage  
**Domain:** BACKEND  
**Observable required result:** Store SRO, date range, registered document classes, update date, parcel matchability  
**Input contract:** Existing bounded input for Model registration search coverage (inspect repo and approved contract).

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
function executeBoundedStory(request, actor, approvedContracts):
    validateDocumentedInput(request, approvedContracts)
    authorizeActualResource(actor, request)
    state = loadOnlyRelevantDomainState(request)
    result = applyStorySpecificBusinessRule(state, request)
    if result.blocked: return typedError(result.reason)
    persistOnlyRequiredChangesWithAuditAndIdempotency(result)
    return redactPrivateFields(result)
// Replace applyStorySpecificBusinessRule using the Acceptance Criteria below; do not ship stub.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Store SRO, date range, registered document classes, update date, parcel matchability.
- **Negative:** : Incomplete SRO coverage never returns Complete=true. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/market/RegistrationCoverage.cs` (verify path in repo)
