# MHP-0273 — implementable pseudocode bridge

**Story:** Implement chain-of-title discrepancy synthesis  
**Domain:** RESEARCH  
**Observable required result:** Findings[]  
**Input contract:** Evaluate(conveyances,RoR,mutations,partyNames)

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
- **Positive:** Identify gaps, conflicting owner names and missing transfer documents. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Name coincidence alone never establishes legal title. AC3: Only counsel can enter legal opinion status. AC4: typed contract `Evaluate(conveyances,RoR,mutations,partyNames)->Findings[]` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0273-POS..MHP-0273-E2E cover nominal, invalid, authorization, retry/rollback, and int
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/api/Domain/Verification/TitleChainEvaluator.cs` (verify path in repo)
