# MHP-0324 — Type sold, asking and ASR differences without declaring fairness

- **Epic:** EP-56 — Registered-sale comparable and ASR metrics
- **Sprint:** S16 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0322, MHP-0323
- **Target path (proposed, not inspected in live repository):** `src/api/Features/Market/Analytics/PriceComparisonService.cs`
- **Data rights / external blocker:** Disclosures approved
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Domain context
Expose separate sold median, listing ask and official ASR with comparability flags. Treat **registration date**, document count, property sale count, listed asking price and government ASR as independent measurements. Never imply that records prove a clear title or a real-world net gain/loss.

## Data contract
`Compare(subject,Stats,Ask,Asr)->{sold,asking,official,deltaPercent,limitations}`

## Sources and data truth
- IGR Index-II / registration summaries: access is not blanket redistribution or bulk-use permission.
- Maharashtra e-ASR: official benchmark *not* sale consideration.
- Seller listings: asking price only.
- Raw source details, private party identities and individual rural landowner information require appropriate legal/privacy treatment.
- Missing/uncertain coverage must be represented as `UNAVAILABLE` or `PARTIAL`, **not numeric zero**.

## Allowed dependencies
MHP-0322, MHP-0323. Do not fake completion of old V3 stories.

## Definitions
- `eligibleSaleDoc`: document classified as a permitted registered sale instrument, subject to quality and dedup rules.
- `sampleN`: eligible comparable document count; **not** unique number of land parcels unless proven.
- `coverage`: source SROs, geography, dates and completeness with provenance version.
- `registeredRate`: recorded eligible consideration / consistent area basis.
- `entitlement`: server-verified right to access the **licensed** aggregated result.
