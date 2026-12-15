# MHP-0386 — implementable pseudocode bridge

**Story:** Build agricultural and NA land comparables  
**Domain:** MARKET  
**Observable required result:** Output: Comparable engine filters by class/size/rate basis and reports widening radius; state/provenance contract {"state": "AVAILABLE | PARTIAL | SUPPRESSED | UNAVAILABLE | FORBIDDEN", "metricValue": "nullable decimal", "sampleSize": "nullable int", "matchedEntityConfidence": "decimal or null", "asOf": "ISO date or null", "rightsVersion": "nullable string", "sourceRefs": ["approved source IDs only"], "disclaimer": "Not certified title/guaranteed price"}  
**Input contract:** Input: taluka/village/gat size and permitted use comparability; {"actorId": "SYNTHETIC-USER", "geoId": "SYNTHETIC-PUNE", "propertyClass": "RESALE_FLAT", "configuration": "2BHK", "areaBasis": "CARPET_SQFT", "period": "LAST_12_COMPLETE_MONTHS", "sourceMode": "SYNTHETIC"}

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
function computeComparableSummary(query, actor):
    requireApprovedSourceRights(query.sourceId, actor.purpose)
    candidates = loadRegisteredSales(query.location, query.period, query.propertyType)
    eligible = [c for c in candidates if c.verifiedInstrumentType == "SALE" and
                c.areaBasis == query.areaBasis and c.area > 0 and
                c.matchConfidence >= configuredMinConfidence and not c.isDuplicate]
    if len(eligible) < configurableMinSample: return SUPPRESSED(n=len(eligible))
    rates = sorted([c.registeredConsideration / c.area for c in eligible])
    return SUMMARY(mean=mean(rates),median=median(rates),p25=percentile(rates,25),
                   p75=percentile(rates,75),sampleSize=len(eligible),
                   asOf=max(c.registrationDate for c in eligible),rightsVersion=query.rightsVersion)
// Do not mix carpet/built-up/plot area; ASR is a separate official benchmark.
// 2BHK filtering requires actually matched unit configuration; don't infer from price.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** taluka/village/gat size and permitted use comparability.
- **Negative:**  Given rejected or incomplete evidence, then Dissimilar road-front commercial land not treated as agri comparable. | AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data. | AC4 V5-T0386-P/N/A/R prove positive, negative, authorization and rollback behavior; independent review
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/api/Features/MarketIntelligence/BuildAgriculturalAndNaLandComparables.cs` (verify path in repo)
- `tests/MarketIntelligence/MHP_0386Tests.cs` (verify path in repo)
