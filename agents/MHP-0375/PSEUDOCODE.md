# MHP-0375 — implementable pseudocode bridge

**Story:** Build registered-event to society building candidate matcher  
**Domain:** BACKEND  
**Observable required result:** Output: Deed maps to society only with reviewer or confidence threshold evidence; state/provenance contract {"state": "AVAILABLE | PARTIAL | SUPPRESSED | UNAVAILABLE | FORBIDDEN", "metricValue": "nullable decimal", "sampleSize": "nullable int", "matchedEntityConfidence": "decimal or null", "asOf": "ISO date or null", "rightsVersion": "nullable string", "sourceRefs": ["approved source IDs only"], "disclaimer": "Not certified title/guaranteed price"}  
**Input contract:** Input: token-normalization/address/CTS/tower with scored candidates; {"actorId": "SYNTHETIC-USER", "geoId": "SYNTHETIC-PUNE", "propertyClass": "RESALE_FLAT", "configuration": "2BHK", "areaBasis": "CARPET_SQFT", "period": "LAST_12_COMPLETE_MONTHS", "sourceMode": "SYNTHETIC"}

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
- **Positive:** token-normalization/address/CTS/tower with scored candidates.
- **Negative:**  Given rejected or incomplete evidence, then Nearby match alone cannot assert same society. | AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data. | AC4 V5-T0375-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer records evidence.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/api/Features/Deeds/BuildRegisteredEventToSocietyBuildingCandidateMatcher.cs` (verify path in repo)
- `tests/MarketIntelligence/MHP_0375Tests.cs` (verify path in repo)
