# MHP-0309 — Define registration event classification and counting policy

- **Epic:** EP-54 — Premium market intelligence and legal scope
- **Sprint:** S14 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0307, MHP-0196
- **Target path (proposed, not inspected in live repository):** `docs/premium/DEED_COUNTING_POLICY.md`
- **Data rights / external blocker:** Policy approved against real records
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Input/output contract
`DeedClass {type,countsAsEligibleSale,countsAsDocumentRegistration,transferStage}`

## Pseudocode (guide, adapt to actual stack)
```text
handle(request, actor):
    validate required fields and enum types; reject invalid units and unsupported combinations
    check predecessor feature contracts and caller authorization
    if request touches actual licensed records: require a valid SourceRight for this use
    if coverage is missing/incomplete: return typed PARTIAL/UNAVAILABLE with reason
    compute: Classify registered instrument, primary sale, resale, agreement, conveyance, gift and mortgage without mixing them
    attach metricVersion, sourceVersion, observedAsOf and coverageState
    audit only non-sensitive operational metadata
    return typed response; never claim verified title, complete market coverage or real seller profit
```

## Implementation boundary
- Touch first: `docs/premium/DEED_COUNTING_POLICY.md`; confirm its existence and architecture with the actual repository before editing.
- Add focused test file under the matching test project, not a broad refactor.
- Prefer ASP.NET Core + Hot Chocolate + EF Core + Azure SQL / Next.js and React Native existing conventions.
- Prefer explicit DTO mapping; query-side authorization must be enforced before resolving privileged fields.
- Nullable market metrics must stay nullable; `0` is an observed value, not 'unavailable'.

## Example synthetic request
```json
{"geoId":"SYNTHETIC-PUNE-WAKAD","propertyClass":"RESALE_FLAT","areaBasis":"CARPET_SQFT","period":"LAST_12_COMPLETE_MONTHS","sourceMode":"SYNTHETIC"}
```

## Expected contract outcome
Gift and mortgage stay outside sale median. The response includes an explicit data state and provenance fields.

## Negative cases
- Same agreement and final deed never counted as two unique sold properties.
- Expired source right -> `UNAVAILABLE`, not a stale cached premium figure.
- Low sample threshold -> suppress numeric premium metric; never extrapolate 0 sales.

## Rollback
Revert targeted module docs/premium/DEED_COUNTING_POLICY.md, database migration by safe forward migration if already deployed; turn off premium feature switch.
