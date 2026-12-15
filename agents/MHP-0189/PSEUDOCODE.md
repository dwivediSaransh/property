# MHP-0189 — implementable pseudocode bridge

**Story:** Define district rollout eligibility rubric  
**Domain:** DOC_GOVERNANCE  
**Observable required result:** Rubric considers source coverage, reviewer capacity and geography quality  
**Input contract:** Existing bounded input for Define district rollout eligibility rubric (inspect repo and approved contract).

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
function produceReviewedArtifact(existingDecisions, scope, accountableOwner):
    assertNamedOwnerAndSourceReferences(existingDecisions)
    draft = describeScopeInputsOutputsExclusionsAndDecisionStatus(scope)
    explicitlyMarkUnknownsAndUnapprovedExternalDependencies(draft)
    validateTraceabilityToRelevantStoriesAndTerms(draft)
    submitForAuthorizedHumanReview(draft)
    return {artifact:draft,status:"PENDING_APPROVAL"}  // never auto-approve
// Negative: missing owner, unsupported assumption, conflicting previous decision.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Rubric considers source coverage, reviewer capacity and geography quality.
- **Negative:**  Given invalid or contradictory input, when the operation is attempted, then reject new district enabled solely by listing volume | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `docs/release/DISTRICT_ROLLOUT_RULES.md` (verify path in repo)
