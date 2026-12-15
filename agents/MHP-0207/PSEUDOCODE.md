# MHP-0207 — implementable pseudocode bridge

**Story:** Separate asking/ASR/sold rate models  
**Domain:** MARKET  
**Observable required result:** Preserve SOLD_REGISTERED, ASR_GUIDANCE and LISTING_ASKING as different measures  
**Input contract:** Existing bounded input for Separate asking/ASR/sold rate models (inspect repo and approved contract).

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
- **Positive:** Preserve SOLD_REGISTERED, ASR_GUIDANCE and LISTING_ASKING as different measures.
- **Negative:** : No blended average or unlabelled price chart; cannot substitute ASR for sold. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/market/PriceMetricType.cs` (verify path in repo)
