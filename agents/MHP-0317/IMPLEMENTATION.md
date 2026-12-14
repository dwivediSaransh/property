# MHP-0317 — Deduplicate and confidence-tag transaction/property links

- **Epic:** EP-55 — Licensed registered-sale ingestion and quality
- **Sprint:** S15 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0316, MHP-0313, MHP-0203
- **Target path (proposed, not inspected in live repository):** `src/api/Features/Market/Import/TransactionLinker.cs`
- **Data rights / external blocker:** Identity resolution owner
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Input/output contract
`Resolve(event,parcelKey,projectKey)->{groupId,matchLevel,confidence}`

## Pseudocode (guide, adapt to actual stack)
```text
handle(request, actor):
    validate required fields and enum types; reject invalid units and unsupported combinations
    check predecessor feature contracts and caller authorization
    if request touches actual licensed records: require a valid SourceRight for this use
    if coverage is missing/incomplete: return typed PARTIAL/UNAVAILABLE with reason
    compute: Key document by office/year/no; link agreement and conveyance conservatively; confidence-tag geography
    attach metricVersion, sourceVersion, observedAsOf and coverageState
    audit only non-sensitive operational metadata
    return typed response; never claim verified title, complete market coverage or real seller profit
```

## Implementation boundary
- Touch first: `src/api/Features/Market/Import/TransactionLinker.cs`; confirm its existence and architecture with the actual repository before editing.
- Add focused test file under the matching test project, not a broad refactor.
- Prefer ASP.NET Core + Hot Chocolate + EF Core + Azure SQL / Next.js and React Native existing conventions.
- Prefer explicit DTO mapping; query-side authorization must be enforced before resolving privileged fields.
- Nullable market metrics must stay nullable; `0` is an observed value, not 'unavailable'.

## Example synthetic request
```json
{"geoId":"SYNTHETIC-PUNE-WAKAD","propertyClass":"RESALE_FLAT","areaBasis":"CARPET_SQFT","period":"LAST_12_COMPLETE_MONTHS","sourceMode":"SYNTHETIC"}
```

## Expected contract outcome
Same sro/year/doc number collapses duplicate import. The response includes an explicit data state and provenance fields.

## Negative cases
- Ambiguous survey number in multiple villages stays unmatched.
- Expired source right -> `UNAVAILABLE`, not a stale cached premium figure.
- Low sample threshold -> suppress numeric premium metric; never extrapolate 0 sales.

## Rollback
Revert targeted module src/api/Features/Market/Import/TransactionLinker.cs, database migration by safe forward migration if already deployed; turn off premium feature switch.
