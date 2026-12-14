# MHP-0256 — implementable pseudocode bridge

**Story:** Build bounds and radius search with scale-safe distance  
**Domain:** BACKEND  
**Observable required result:** IDs  
**Input contract:** Within(bounds,radiusKm,location)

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
- **Positive:** Correct antimeridian-safe bounding logic and geographic distance with indexed prefilter. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Radius results outside permitted cap and impossible coordinates are rejected. AC3: Use only public-safe listing location for guest results. AC4: typed contract `Within(bounds,radiusKm,location)->IDs` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0256-POS..MHP-0256-E2E cover nominal, invalid, authorization, retry/ro
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/api/Application/Search/GeoFilter.cs` (verify path in repo)
