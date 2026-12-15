# MHP-0293 — implementable pseudocode bridge

**Story:** Add nonbinding offer and controlled document handoff  
**Domain:** DOC_GOVERNANCE  
**Observable required result:** OfferId  
**Input contract:** DraftOffer(listingId,buyerId,amount,terms)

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
- **Positive:** Clear nonbinding label and legal-counsel handoff, no auto-registered agreement. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Unaccepted or expired offer cannot be advertised as legally binding sale. AC3: Restricted buyer/seller/counsel roles and expiring document links. AC4: typed contract `DraftOffer(listingId,buyerId,amount,terms)->OfferId` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0293-POS..MHP-0293-E2E cover nominal, invalid, aut
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/api/Application/Offers/CreateOfferDraft.cs` (verify path in repo)
