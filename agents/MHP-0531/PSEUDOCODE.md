# MHP-0531 — implementable pseudocode bridge

**Story:** Implement map adapter with clusters and list fallback  
**Domain:** GEO  
**Observable required result:** No fake empty values; GraphQL response and typed UI state per screen contract  
**Input contract:** See contracts/screens/SCREEN.json and UI_API_Field_Bindings.csv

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
- **Positive:** No deprecated Google heatmap layer; viewport bounds, privacy, attributions, quotas..
- **Negative:** Reject malformed/contradictory input, data gaps and unsupported states without side effects.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `apps/mobile/src/features/...` (verify path in repo)
- `apps/web/src/features/...` (verify path in repo)
- `services/api/Features/...` (verify path in repo)
- `tests/integration/...` (verify path in repo)
