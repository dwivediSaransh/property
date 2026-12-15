# MHP-0321 — implementable pseudocode bridge

**Story:** Compute mean, median, P25/P75 and sample count  
**Domain:** MARKET  
**Observable required result:** PriceStats {mean,median,p25,p75,n,window,areaBasis,methodVersion}  
**Input contract:** PriceStats {mean,median,p25,p75,n,window,areaBasis,methodVersion}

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
- **Positive:** Calculate statistics for eligible unit rates with deterministic percentile convention.
- **Negative:**  Given malformed, sparse or ineligible input, then n below threshold suppresses price instead of averaging all classes. | AC3 Given an unauthorized actor, then no identifiers emitted in aggregates. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights states are preserved.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/api/Features/Market/Analytics/PriceStatsCalculator.cs` (verify path in repo)
