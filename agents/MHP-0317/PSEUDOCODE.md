# MHP-0317 — implementable pseudocode bridge

**Story:** Deduplicate and confidence-tag transaction/property links  
**Domain:** BACKEND  
**Observable required result:** {groupId,matchLevel,confidence}  
**Input contract:** Resolve(event,parcelKey,projectKey)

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
- **Positive:** Key document by office/year/no; link agreement and conveyance conservatively; confidence-tag geography.
- **Negative:**  Given malformed, sparse or ineligible input, then ambiguous survey number in multiple villages stays unmatched. | AC3 Given an unauthorized actor, then reviewer-only correction with immutable audit history. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights states are preserved.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/api/Features/Market/Import/TransactionLinker.cs` (verify path in repo)
