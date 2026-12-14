# MHP-0385 — implementable pseudocode bridge

**Story:** Model land class and legal-use fields separately  
**Domain:** RIGHTS  
**Observable required result:** Output: Agri and approved NA land differ in category and comparable pool; state/provenance contract {"state": "AVAILABLE | PARTIAL | SUPPRESSED | UNAVAILABLE | FORBIDDEN", "metricValue": "nullable decimal", "sampleSize": "nullable int", "matchedEntityConfidence": "decimal or null", "asOf": "ISO date or null", "rightsVersion": "nullable string", "sourceRefs": ["approved source IDs only"], "disclaimer": "Not certified title/guaranteed price"}  
**Input contract:** Input: agricultural NA residential industrial landUse evidence and confidence; {"actorId": "SYNTHETIC-USER", "geoId": "SYNTHETIC-PUNE", "propertyClass": "RESALE_FLAT", "configuration": "2BHK", "areaBasis": "CARPET_SQFT", "period": "LAST_12_COMPLETE_MONTHS", "sourceMode": "SYNTHETIC"}

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
function decideSourceAccess(source, intendedUse, owner):
    evidence = loadWrittenTermsAndCurrentPermission(source)
    if missing(evidence) or not permits(evidence, intendedUse):
        return Decision(status="NOT_APPROVED", owner=owner, reason="MISSING_RIGHTS")
    recordApprovalVersionAndExpiry(evidence, reviewer=authorizedHuman)
    return Decision(status="APPROVED_FOR_SCOPED_USE", allowedActions=evidence.scopes)
// No bulk scrape / automated download / public redistribution without explicit approval.
// An unapproved data adapter returns UNAVAILABLE, not invented values.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** agricultural NA residential industrial landUse evidence and confidence.
- **Negative:**  Given rejected or incomplete evidence, then Seller marking NA cannot automatically imply permitted NA use. | AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data. | AC4 V5-T0385-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer reco
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/api/Features/MarketIntelligence/ModelLandClassAndLegalUseFieldsSeparately.cs` (verify path in repo)
- `tests/MarketIntelligence/MHP_0385Tests.cs` (verify path in repo)
