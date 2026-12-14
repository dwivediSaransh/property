# MHP-0249 — implementable pseudocode bridge

**Story:** Implement index consumer with delete tombstones  
**Domain:** BACKEND  
**Observable required result:** SearchIndexVersion  
**Input contract:** OnListingEvent(type,id,version)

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
- **Positive:** Search index reflects most recent publish, edit or withdrawal, never stale version. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Out-of-order event and repeated delivery do not re-open withdrawn listing. AC3: Only public-safe fields indexed, never private seller documents. AC4: typed contract `OnListingEvent(type,id,version)->SearchIndexVersion` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0249-POS..MHP-0249-E2E cover nominal, invalid, auth
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/search/ListingIndexProjector.cs` (verify path in repo)
