# MHP-0098 — implementable pseudocode bridge

**Story:** Implement parcel identifier comparison  
**Domain:** BACKEND  
**Observable required result:** Comparison flags differing survey, Gat, CTS or area identifiers  
**Input contract:** Existing bounded input for Implement parcel identifier comparison (inspect repo and approved contract).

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
- **Positive:** Comparison flags differing survey, Gat, CTS or area identifiers.
- **Negative:**  Given invalid or contradictory input, when the operation is attempted, then reject equality across different villages by matching number alone | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an expli
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/api/Modules/LandRecords/ParcelCompare.cs` (verify path in repo)
