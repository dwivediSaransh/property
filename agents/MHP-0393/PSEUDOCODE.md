# MHP-0393 — implementable pseudocode bridge

**Story:** Build nearby buyer wanted request and geofence  
**Domain:** GEO  
**Observable required result:** Output: Opted-in sellers matching area receive aggregate buyer demand alert; state/provenance contract {"state": "AVAILABLE | PARTIAL | SUPPRESSED | UNAVAILABLE | FORBIDDEN", "metricValue": "nullable decimal", "sampleSize": "nullable int", "matchedEntityConfidence": "decimal or null", "asOf": "ISO date or null", "rightsVersion": "nullable string", "sourceRefs": ["approved source IDs only"], "disclaimer": "Not certified title/guaranteed price"}  
**Input contract:** Input: buyer preferred property type plot size budget radius timeline; {"actorId": "SYNTHETIC-USER", "geoId": "SYNTHETIC-PUNE", "propertyClass": "RESALE_FLAT", "configuration": "2BHK", "areaBasis": "CARPET_SQFT", "period": "LAST_12_COMPLETE_MONTHS", "sourceMode": "SYNTHETIC"}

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
- **Positive:** buyer preferred property type plot size budget radius timeline.
- **Negative:**  Given rejected or incomplete evidence, then Buyers cannot see hidden seller pins or identities. | AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data. | AC4 V5-T0393-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer records evidenc
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `src/api/Features/SellerIntent/BuildNearbyBuyerWantedRequestAndGeofence.cs` (verify path in repo)
- `tests/MarketIntelligence/MHP_0393Tests.cs` (verify path in repo)
