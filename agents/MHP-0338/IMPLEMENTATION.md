# MHP-0338 — Build multi-layer interactive heatmap on web

- **Epic:** EP-59 — Web and React Native premium market experience
- **Sprint:** S19 | **Release:** R1-Premium | **Priority:** P1
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0337, MHP-0329, MHP-0328
- **Target path (proposed, not inspected in live repository):** `src/web/features/premium/MarketHeatmap.tsx`
- **Data rights / external blocker:** Map SDK/provider commercial terms
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Input/output contract
`MarketMap {layer,tiles,legend,coverage,asOf}`

## Pseudocode (guide, adapt to actual stack)
```text
handle(request, actor):
    validate required fields and enum types; reject invalid units and unsupported combinations
    check predecessor feature contracts and caller authorization
    if request touches actual licensed records: require a valid SourceRight for this use
    if coverage is missing/incomplete: return typed PARTIAL/UNAVAILABLE with reason
    compute: Separate volume, registered median, ASR and availability legends with no-data hatch
    attach metricVersion, sourceVersion, observedAsOf and coverageState
    audit only non-sensitive operational metadata
    return typed response; never claim verified title, complete market coverage or real seller profit
```

## Implementation boundary
- Touch first: `src/web/features/premium/MarketHeatmap.tsx`; confirm its existence and architecture with the actual repository before editing.
- Add focused test file under the matching test project, not a broad refactor.
- Prefer ASP.NET Core + Hot Chocolate + EF Core + Azure SQL / Next.js and React Native existing conventions.
- Prefer explicit DTO mapping; query-side authorization must be enforced before resolving privileged fields.
- Nullable market metrics must stay nullable; `0` is an observed value, not 'unavailable'.

## Example synthetic request
```json
{"geoId":"SYNTHETIC-PUNE-WAKAD","propertyClass":"RESALE_FLAT","areaBasis":"CARPET_SQFT","period":"LAST_12_COMPLETE_MONTHS","sourceMode":"SYNTHETIC"}
```

## Expected contract outcome
Toggle never changes denominator without indicating it. The response includes an explicit data state and provenance fields.

## Negative cases
- Zero and unknown cells have distinct treatments.
- Expired source right -> `UNAVAILABLE`, not a stale cached premium figure.
- Low sample threshold -> suppress numeric premium metric; never extrapolate 0 sales.

## Rollback
Revert targeted module src/web/features/premium/MarketHeatmap.tsx, database migration by safe forward migration if already deployed; turn off premium feature switch.
