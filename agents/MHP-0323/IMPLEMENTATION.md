# MHP-0323 — Add ASR versioned zone and property-class schedule

- **Epic:** EP-56 — Registered-sale comparable and ASR metrics
- **Sprint:** S16 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0308, MHP-0313, MHP-0207
- **Target path (proposed, not inspected in live repository):** `src/api/Features/Market/Asr/AsrScheduleRepository.cs`
- **Data rights / external blocker:** ASR rights and reviewer confirmation
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Input/output contract
`AsrRate {year,zoneId,propertyClass,unit,rateINR,sourceEvidence,geoMatchLevel}`

## Pseudocode (guide, adapt to actual stack)
```text
handle(request, actor):
    validate required fields and enum types; reject invalid units and unsupported combinations
    check predecessor feature contracts and caller authorization
    if request touches actual licensed records: require a valid SourceRight for this use
    if coverage is missing/incomplete: return typed PARTIAL/UNAVAILABLE with reason
    compute: Store e-ASR year and rate with source URL, original unit and location-zone matching confidence
    attach metricVersion, sourceVersion, observedAsOf and coverageState
    audit only non-sensitive operational metadata
    return typed response; never claim verified title, complete market coverage or real seller profit
```

## Implementation boundary
- Touch first: `src/api/Features/Market/Asr/AsrScheduleRepository.cs`; confirm its existence and architecture with the actual repository before editing.
- Add focused test file under the matching test project, not a broad refactor.
- Prefer ASP.NET Core + Hot Chocolate + EF Core + Azure SQL / Next.js and React Native existing conventions.
- Prefer explicit DTO mapping; query-side authorization must be enforced before resolving privileged fields.
- Nullable market metrics must stay nullable; `0` is an observed value, not 'unavailable'.

## Example synthetic request
```json
{"geoId":"SYNTHETIC-PUNE-WAKAD","propertyClass":"RESALE_FLAT","areaBasis":"CARPET_SQFT","period":"LAST_12_COMPLETE_MONTHS","sourceMode":"SYNTHETIC"}
```

## Expected contract outcome
Current annual asr can be shown with relevant zone. The response includes an explicit data state and provenance fields.

## Negative cases
- Prior-year or ambiguous zone never shown as a current exact rate.
- Expired source right -> `UNAVAILABLE`, not a stale cached premium figure.
- Low sample threshold -> suppress numeric premium metric; never extrapolate 0 sales.

## Rollback
Revert targeted module src/api/Features/Market/Asr/AsrScheduleRepository.cs, database migration by safe forward migration if already deployed; turn off premium feature switch.
