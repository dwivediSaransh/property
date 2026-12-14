# MHP-0409 — implementable pseudocode bridge

**Story:** Audit Maharashtra official document retrieval rights by intended use  
**Domain:** DOC_GOVERNANCE  
**Observable required result:** Output: Each source has approved use flags and human owner before activation; state/provenance contract {"state": "AVAILABLE | PARTIAL | SUPPRESSED | UNAVAILABLE | FORBIDDEN", "metricValue": "nullable decimal", "sampleSize": "nullable int", "matchedEntityConfidence": "decimal or null", "asOf": "ISO date or null", "rightsVersion": "nullable string", "sourceRefs": ["approved source IDs only"], "disclaimer": "Not certified title/guaranteed price"}  
**Input contract:** Input: source per use direct lookup storage analysis paid redistribution; {"actorId": "SYNTHETIC-USER", "geoId": "SYNTHETIC-PUNE", "propertyClass": "RESALE_FLAT", "configuration": "2BHK", "areaBasis": "CARPET_SQFT", "period": "LAST_12_COMPLETE_MONTHS", "sourceMode": "SYNTHETIC"}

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
- **Positive:** source per use direct lookup storage analysis paid redistribution.
- **Negative:**  Given rejected or incomplete evidence, then Citizen-view login alone not marked as bulk analytics license. | AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data. | AC4 V5-T0409-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer reco
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/api/Features/DataRights/AuditMaharashtraOfficialDocumentRetrievalRightsByIntend.cs` (verify path in repo)
- `tests/MarketIntelligence/MHP_0409Tests.cs` (verify path in repo)
