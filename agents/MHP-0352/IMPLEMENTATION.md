# MHP-0352 — Plan limited Pune/PCMC eligible-locality pilot

- **Epic:** EP-61 — Premium data product verification and pilot go-live
- **Sprint:** S21 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0351, MHP-0347, MHP-0339
- **Target path (proposed, not inspected in live repository):** `docs/release/PREMIUM_PILOT_PROTOCOL.md`
- **Data rights / external blocker:** Supply coverage and consent approvals
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Input/output contract
`PilotConfig {coveredGeoIds,period,classes,minimumN,sourceRights}`

## Pseudocode (guide, adapt to actual stack)
```text
handle(request, actor):
    validate required fields and enum types; reject invalid units and unsupported combinations
    check predecessor feature contracts and caller authorization
    if request touches actual licensed records: require a valid SourceRight for this use
    if coverage is missing/incomplete: return typed PARTIAL/UNAVAILABLE with reason
    compute: Pilot registration classes and geography allowlist with no-data and manual QA protocol
    attach metricVersion, sourceVersion, observedAsOf and coverageState
    audit only non-sensitive operational metadata
    return typed response; never claim verified title, complete market coverage or real seller profit
```

## Implementation boundary
- Touch first: `docs/release/PREMIUM_PILOT_PROTOCOL.md`; confirm its existence and architecture with the actual repository before editing.
- Add focused test file under the matching test project, not a broad refactor.
- Prefer ASP.NET Core + Hot Chocolate + EF Core + Azure SQL / Next.js and React Native existing conventions.
- Prefer explicit DTO mapping; query-side authorization must be enforced before resolving privileged fields.
- Nullable market metrics must stay nullable; `0` is an observed value, not 'unavailable'.

## Example synthetic request
```json
{"geoId":"SYNTHETIC-PUNE-WAKAD","propertyClass":"RESALE_FLAT","areaBasis":"CARPET_SQFT","period":"LAST_12_COMPLETE_MONTHS","sourceMode":"SYNTHETIC"}
```

## Expected contract outcome
Eligible covered village available under flag after qa signoff. The response includes an explicit data state and provenance fields.

## Negative cases
- Unknown village never claims zero sales or triggers unfair billing.
- Expired source right -> `UNAVAILABLE`, not a stale cached premium figure.
- Low sample threshold -> suppress numeric premium metric; never extrapolate 0 sales.

## Rollback
Revert targeted module docs/release/PREMIUM_PILOT_PROTOCOL.md, database migration by safe forward migration if already deployed; turn off premium feature switch.
