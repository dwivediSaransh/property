# MHP-0351 — Create coverage SLA, refresh and incident dashboard

- **Epic:** EP-61 — Premium data product verification and pilot go-live
- **Sprint:** S21 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0318, MHP-0330, MHP-0348
- **Target path (proposed, not inspected in live repository):** `docs/runbooks/MARKET_DATA_OPERATIONS.md`
- **Data rights / external blocker:** Availability targets and on-call
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Domain context
Monitor ingestion lag, SRO coverage, sample sufficiency, query errors and cache invalidation. Treat **registration date**, document count, property sale count, listed asking price and government ASR as independent measurements. Never imply that records prove a clear title or a real-world net gain/loss.

## Data contract
`SloMonitor {freshness,completeness,licensed,queryLatency,tileErrorRate}`

## Sources and data truth
- IGR Index-II / registration summaries: access is not blanket redistribution or bulk-use permission.
- Maharashtra e-ASR: official benchmark *not* sale consideration.
- Seller listings: asking price only.
- Raw source details, private party identities and individual rural landowner information require appropriate legal/privacy treatment.
- Missing/uncertain coverage must be represented as `UNAVAILABLE` or `PARTIAL`, **not numeric zero**.

## Allowed dependencies
MHP-0318, MHP-0330, MHP-0348. Do not fake completion of old V3 stories.

## Definitions
- `eligibleSaleDoc`: document classified as a permitted registered sale instrument, subject to quality and dedup rules.
- `sampleN`: eligible comparable document count; **not** unique number of land parcels unless proven.
- `coverage`: source SROs, geography, dates and completeness with provenance version.
- `registeredRate`: recorded eligible consideration / consistent area basis.
- `entitlement`: server-verified right to access the **licensed** aggregated result.
