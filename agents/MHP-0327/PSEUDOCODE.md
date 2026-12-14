# MHP-0327 — implementable pseudocode bridge

**Story:** Calculate complete-month sale-registration activity  
**Domain:** BACKEND  
**Observable required result:** MonthPulse {month,deedCount,eligibleSaleDocs,uniqueMatchedProperties,coverageState}  
**Input contract:** MonthPulse {month,deedCount,eligibleSaleDocs,uniqueMatchedProperties,coverageState}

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
- **Positive:** Group eligible document registrations by month; show document count vs unique property estimate distinctly.
- **Negative:**  Given malformed, sparse or ineligible input, then mutation counts and registration docs are never mislabeled as unique sold properties. | AC3 Given an unauthorized actor, then suppressed periods cannot be inferred by unauthorized detailed queries. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights sta
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/api/Features/Market/Analytics/RegistrationPulseService.cs` (verify path in repo)
