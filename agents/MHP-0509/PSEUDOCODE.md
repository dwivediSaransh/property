# MHP-0509 — implementable pseudocode bridge

**Story:** Specify society pricing, registered-sale, ASR and evidence states  
**Domain:** RESEARCH  
**Observable required result:** Screen/component spec, implemented UI and evidence artifacts  
**Input contract:** Token JSON, screen inventory, existing UI primitives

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
- **Positive:** One bounded work item for DATA; implement from V5.3 approved palette and editable screen sources, no guessed backend contracts..
- **Negative:** : desktop 1440 and mobile 390 states; AC3: no unsafe verified/title language; AC4: test IDs T-MHP-0509-01 token/layout; T-MHP-0509-02 mobile+desktop; T-MHP-0509-03 keyboard; T-MHP-0509-04 negative/empty data; AC5: no production claim without evidence.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `design/tokens/*` (verify path in repo)
- `design/screens/*` (verify path in repo)
- `design/wireframes/*` (verify path in repo)
- `design/screen-specs/*` (verify path in repo)
