# MHP-0114 — implementable pseudocode bridge

**Story:** Record litigation search limitations  
**Domain:** RESEARCH  
**Observable required result:** Case file records unsearched courts, inaccessible records and date limits  
**Input contract:** Existing bounded input for Record litigation search limitations (inspect repo and approved contract).

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
// Staff-led and source-rights-gated research; no mandatory seller uploads.
function evaluateResearch(caseId, staff, approvedSources):
    authorize(staff, "RESEARCH_REVIEW", caseId)
    case = loadPropertyResearchCase(caseId)
    for source in approvedSources:
        if not rightsAllow(source, "THIS_CHECK"): continueWithReason("RIGHTS_NOT_APPROVED")
        record = lookupThroughAuthorizedMethod(source, case.geography, case.identifiers)
        saveEvidence(sourceRef=record.ref, retrievedAt=now(), matchConfidence=record.confidence,
                     scope=record.scope, limitations=record.limitations)
    reconcileParcelAndPersonMatchesWithoutAssumingSameNameIsSameOwner()
    requireIndependentReviewerForPublicFindings()
    return publicSummary(states=["NOT_ASSESSED","IN_PROGRESS","FINDINGS","LIMITED"],
                         noClearTitleOrNoLitigationGuarantee=true)
// Site visit establishes observable conditions, never legal title or absence of disputes.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Case file records unsearched courts, inaccessible records and date limits.
- **Negative:**  Given invalid or contradictory input, when the operation is attempted, then reject absence of cases as clearance | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/api/Modules/Litigation/SearchLimitation.cs` (verify path in repo)
