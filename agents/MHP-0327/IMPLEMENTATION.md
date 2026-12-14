# MHP-0327 — Calculate complete-month sale-registration activity

- **Epic:** EP-57 — Hyperlocal transaction heat maps and liquidity
- **Sprint:** S17 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0318, MHP-0326
- **Target path (proposed, not inspected in live repository):** `src/api/Features/Market/Analytics/RegistrationPulseService.cs`
- **Data rights / external blocker:** Approved register counts coverage
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Input/output contract
`MonthPulse {month,deedCount,eligibleSaleDocs,uniqueMatchedProperties,coverageState}`

## Pseudocode (guide, adapt to actual stack)
```text
handle(request, actor):
    validate required fields and enum types; reject invalid units and unsupported combinations
    check predecessor feature contracts and caller authorization
    if request touches actual licensed records: require a valid SourceRight for this use
    if coverage is missing/incomplete: return typed PARTIAL/UNAVAILABLE with reason
    compute: Group eligible document registrations by month; show document count vs unique property estimate distinctly
    attach metricVersion, sourceVersion, observedAsOf and coverageState
    audit only non-sensitive operational metadata
    return typed response; never claim verified title, complete market coverage or real seller profit
```

## Implementation boundary
- Touch first: `src/api/Features/Market/Analytics/RegistrationPulseService.cs`; confirm its existence and architecture with the actual repository before editing.
- Add focused test file under the matching test project, not a broad refactor.
- Prefer ASP.NET Core + Hot Chocolate + EF Core + Azure SQL / Next.js and React Native existing conventions.
- Prefer explicit DTO mapping; query-side authorization must be enforced before resolving privileged fields.
- Nullable market metrics must stay nullable; `0` is an observed value, not 'unavailable'.

## Example synthetic request
```json
{"geoId":"SYNTHETIC-PUNE-WAKAD","propertyClass":"RESALE_FLAT","areaBasis":"CARPET_SQFT","period":"LAST_12_COMPLETE_MONTHS","sourceMode":"SYNTHETIC"}
```

## Expected contract outcome
Same-month dedup and partial-period marker match fixtures. The response includes an explicit data state and provenance fields.

## Negative cases
- Mutation counts and registration docs are never mislabeled as unique sold properties.
- Expired source right -> `UNAVAILABLE`, not a stale cached premium figure.
- Low sample threshold -> suppress numeric premium metric; never extrapolate 0 sales.

## Rollback
Revert targeted module src/api/Features/Market/Analytics/RegistrationPulseService.cs, database migration by safe forward migration if already deployed; turn off premium feature switch.
