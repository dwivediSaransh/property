# MHP-0310 — Freeze price metric contracts

- **Epic:** EP-54 — Premium market intelligence and legal scope
- **Sprint:** S14 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0309, MHP-0201
- **Target path (proposed, not inspected in live repository):** `contracts/market/metric_catalog.yaml`
- **Data rights / external blocker:** Domain statistician review
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Input/output contract
`Metric {metricId,formula,unit,areaBasis,window,filters,minN,sourceType}`

## Pseudocode (guide, adapt to actual stack)
```text
handle(request, actor):
    validate required fields and enum types; reject invalid units and unsupported combinations
    check predecessor feature contracts and caller authorization
    if request touches actual licensed records: require a valid SourceRight for this use
    if coverage is missing/incomplete: return typed PARTIAL/UNAVAILABLE with reason
    compute: Document normalized rates, mean, median, P25/P75, transaction count and provenance semantics
    attach metricVersion, sourceVersion, observedAsOf and coverageState
    audit only non-sensitive operational metadata
    return typed response; never claim verified title, complete market coverage or real seller profit
```

## Implementation boundary
- Touch first: `contracts/market/metric_catalog.yaml`; confirm its existence and architecture with the actual repository before editing.
- Add focused test file under the matching test project, not a broad refactor.
- Prefer ASP.NET Core + Hot Chocolate + EF Core + Azure SQL / Next.js and React Native existing conventions.
- Prefer explicit DTO mapping; query-side authorization must be enforced before resolving privileged fields.
- Nullable market metrics must stay nullable; `0` is an observed value, not 'unavailable'.

## Example synthetic request
```json
{"geoId":"SYNTHETIC-PUNE-WAKAD","propertyClass":"RESALE_FLAT","areaBasis":"CARPET_SQFT","period":"LAST_12_COMPLETE_MONTHS","sourceMode":"SYNTHETIC"}
```

## Expected contract outcome
Median of eligible per-unit registered considerations uses matching area basis. The response includes an explicit data state and provenance fields.

## Negative cases
- Missing carpet area never uses super-built-up denominator silently.
- Expired source right -> `UNAVAILABLE`, not a stale cached premium figure.
- Low sample threshold -> suppress numeric premium metric; never extrapolate 0 sales.

## Rollback
Revert targeted module contracts/market/metric_catalog.yaml, database migration by safe forward migration if already deployed; turn off premium feature switch.
