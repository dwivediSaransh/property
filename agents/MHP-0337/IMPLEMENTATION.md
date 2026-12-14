# MHP-0337 — Build market explorer filters on web

- **Epic:** EP-59 — Web and React Native premium market experience
- **Sprint:** S19 | **Release:** R1-Premium | **Priority:** P1
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0330, MHP-0262
- **Target path (proposed, not inspected in live repository):** `src/web/app/market-insights/page.tsx`
- **Data rights / external blocker:** Design system alignment
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Input/output contract
`MarketFilter {geoId,class,window,unit,layer}; route query`

## Pseudocode (guide, adapt to actual stack)
```text
handle(request, actor):
    validate required fields and enum types; reject invalid units and unsupported combinations
    check predecessor feature contracts and caller authorization
    if request touches actual licensed records: require a valid SourceRight for this use
    if coverage is missing/incomplete: return typed PARTIAL/UNAVAILABLE with reason
    compute: Responsive locality/year/radius/property-class/time-window selection with URL state
    attach metricVersion, sourceVersion, observedAsOf and coverageState
    audit only non-sensitive operational metadata
    return typed response; never claim verified title, complete market coverage or real seller profit
```

## Implementation boundary
- Touch first: `src/web/app/market-insights/page.tsx`; confirm its existence and architecture with the actual repository before editing.
- Add focused test file under the matching test project, not a broad refactor.
- Prefer ASP.NET Core + Hot Chocolate + EF Core + Azure SQL / Next.js and React Native existing conventions.
- Prefer explicit DTO mapping; query-side authorization must be enforced before resolving privileged fields.
- Nullable market metrics must stay nullable; `0` is an observed value, not 'unavailable'.

## Example synthetic request
```json
{"geoId":"SYNTHETIC-PUNE-WAKAD","propertyClass":"RESALE_FLAT","areaBasis":"CARPET_SQFT","period":"LAST_12_COMPLETE_MONTHS","sourceMode":"SYNTHETIC"}
```

## Expected contract outcome
Reload preserves selected locality and search filters. The response includes an explicit data state and provenance fields.

## Negative cases
- Invalid class+unit combination resets with accessible notice.
- Expired source right -> `UNAVAILABLE`, not a stale cached premium figure.
- Low sample threshold -> suppress numeric premium metric; never extrapolate 0 sales.

## Rollback
Revert targeted module src/web/app/market-insights/page.tsx, database migration by safe forward migration if already deployed; turn off premium feature switch.
