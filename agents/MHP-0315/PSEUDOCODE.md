# MHP-0315 — implementable pseudocode bridge

**Story:** Attach source provenance and retention policy  
**Domain:** DOC_GOVERNANCE  
**Observable required result:** Provenance {eventId,sourceRightId,batchId,rowNumber,fields,retentionUntil}  
**Input contract:** Provenance {eventId,sourceRightId,batchId,rowNumber,fields,retentionUntil}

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
- **Positive:** Link each canonical value to its raw source, import batch, line and permitted retention.
- **Negative:**  Given malformed, sparse or ineligible input, then missing provenance prevents inclusion in paid aggregation. | AC3 Given an unauthorized actor, then raw PII never returned to end-user resolver. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights states are preserved.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/api/Features/Market/Import/ProvenanceWriter.cs` (verify path in repo)
