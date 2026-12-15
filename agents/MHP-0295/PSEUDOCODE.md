# MHP-0295 — implementable pseudocode bridge

**Story:** Implement property taxonomy SEO landing pages and canonicals  
**Domain:** DOC_GOVERNANCE  
**Observable required result:** Metadata+Results  
**Input contract:** SeoPage(city,category)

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
- **Positive:** Index permitted listing categories and readable locality routes with canonical URLs. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Search spam filters and private listings are not indexable. AC3: Never expose owner contact, private parcel docs or buyer saved searches. AC4: typed contract `SeoPage(city,category)->Metadata+Results` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0295-POS..MHP-0295-E2E cover nominal, invalid, authorization, retry/r
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `apps/web/app/buy/[city]/[category]/page.tsx` (verify path in repo)
