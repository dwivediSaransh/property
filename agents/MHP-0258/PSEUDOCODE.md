# MHP-0258 — implementable pseudocode bridge

**Story:** Test rural/urban geocoding and accuracy disclosures  
**Domain:** GEO  
**Observable required result:** Report  
**Input contract:** Fixture(duplicateVillage,urbanCts,ruralGat,lowAccuracy)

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
- **Positive:** Confirm disambiguation, km units, seller pin privacy and city/rural parity. Implement only the declared file/contract plus its closest tests..
- **Negative:** : False matched cadastral parcel causes explicit review warning. AC3: Guest sees no high-precision restricted point. AC4: typed contract `Fixture(duplicateVillage,urbanCts,ruralGat,lowAccuracy)->Report` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0258-POS..MHP-0258-E2E cover nominal, invalid, authorization, retry/r
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `tests/geo/MaharashtraParcelLocationTests.cs` (verify path in repo)
