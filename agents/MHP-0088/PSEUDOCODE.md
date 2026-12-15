# MHP-0088 — implementable pseudocode bridge

**Story:** Quarantine staff-acquired official records before review  
**Domain:** BACKEND  
**Observable required result:** Explicit NotAssessed/Unconfirmed status, source/coverage/reviewer/checkedAt when available; PII-safe public output.  
**Input contract:** Listing declarations and/or staff-obtained licensed/official evidence; no user-uploaded legal papers required.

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
- **Positive:** Scan and quarantine official records acquired by authorized internal staff; never require seller to send title documents as part of listing..
- **Negative:** Reject malformed/contradictory input, data gaps and unsupported states without side effects.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/api/Modules/Evidence/EvidenceQuarantine.cs` (verify path in repo)
