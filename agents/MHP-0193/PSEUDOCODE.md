# MHP-0193 — implementable pseudocode bridge

**Story:** Define deed acquisition modes  
**Domain:** RESEARCH  
**Observable required result:** Support ManualReviewer, LicensedProvider, PublicAggregate and NotAvailable modes  
**Input contract:** Existing bounded input for Define deed acquisition modes (inspect repo and approved contract).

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
- **Positive:** Support ManualReviewer, LicensedProvider, PublicAggregate and NotAvailable modes.
- **Negative:** : Do not treat official search-page UI as unrestricted API; no captcha bypass. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/market/AcquisitionMode.cs` (verify path in repo)
