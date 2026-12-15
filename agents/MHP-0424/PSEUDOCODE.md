# MHP-0424 — implementable pseudocode bridge

**Story:** Run heatmap privacy data rights and Google quota load tests  
**Domain:** GEO  
**Observable required result:** Output: Revenue and map access survive quota and rights revocation safely; state/provenance contract {"state": "AVAILABLE | PARTIAL | SUPPRESSED | UNAVAILABLE | FORBIDDEN", "metricValue": "nullable decimal", "sampleSize": "nullable int", "matchedEntityConfidence": "decimal or null", "asOf": "ISO date or null", "rightsVersion": "nullable string", "sourceRefs": ["approved source IDs only"], "disclaimer": "Not certified title/guaranteed price"}  
**Input contract:** Input: premium cells time slider expiry rate cap and map rendering; {"actorId": "SYNTHETIC-USER", "geoId": "SYNTHETIC-PUNE", "propertyClass": "RESALE_FLAT", "configuration": "2BHK", "areaBasis": "CARPET_SQFT", "period": "LAST_12_COMPLETE_MONTHS", "sourceMode": "SYNTHETIC"}

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
function spatialSearch(geoFilter, actor, viewport):
    validated = normalizeDistrictTalukaVillageAndIdentifiers(geoFilter)
    geometry = loadLicensedBoundaryOrApproximatePoint(validated)
    if geometry.quality != "SURVEYED_OR_AUTHORITATIVE": labelAsApproximate(geometry)
    properties = repository.boundingBoxQuery(viewport, geometry, limit=MAX_PAGE_SIZE)
    return clusterForZoomAndRole(properties, hideSensitiveSellerLocation=true)
function heatmap(geoCells, observations):
    cells = groupLicensedComparableObservations(geoCells, observations)
    return [privacySuppressOrLabelCoverage(c) for c in cells]
// Google Maps supplies basemap/UX, not proof of parcel ownership or legal boundary.
// Use a supported overlay renderer; do not depend on discontinued HeatmapLayer.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** premium cells time slider expiry rate cap and map rendering.
- **Negative:**  Given rejected or incomplete evidence, then Public dataset leak and retired HeatmapLayer usage fail checks. | AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data. | AC4 V5-T0424-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer rec
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `tests/E2E/MarketIntelligence/RunHeatmapPrivacyDataRightsAndGoogleQuotaLoadTestsTests.cs` (verify path in repo)
- `tests/MarketIntelligence/MHP_0424Tests.cs` (verify path in repo)
