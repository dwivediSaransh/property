# MHP-0317 — Deduplicate and confidence-tag transaction/property links

- **Epic:** EP-55 — Licensed registered-sale ingestion and quality
- **Sprint:** S15 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0316, MHP-0313, MHP-0203
- **Target path (proposed, not inspected in live repository):** `src/api/Features/Market/Import/TransactionLinker.cs`
- **Data rights / external blocker:** Identity resolution owner
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Domain context
Key document by office/year/no; link agreement and conveyance conservatively; confidence-tag geography. Treat **registration date**, document count, property sale count, listed asking price and government ASR as independent measurements. Never imply that records prove a clear title or a real-world net gain/loss.

## Data contract
`Resolve(event,parcelKey,projectKey)->{groupId,matchLevel,confidence}`

## Sources and data truth
- IGR Index-II / registration summaries: access is not blanket redistribution or bulk-use permission.
- Maharashtra e-ASR: official benchmark *not* sale consideration.
- Seller listings: asking price only.
- Raw source details, private party identities and individual rural landowner information require appropriate legal/privacy treatment.
- Missing/uncertain coverage must be represented as `UNAVAILABLE` or `PARTIAL`, **not numeric zero**.

## Allowed dependencies
MHP-0316, MHP-0313, MHP-0203. Do not fake completion of old V3 stories.

## Definitions
- `eligibleSaleDoc`: document classified as a permitted registered sale instrument, subject to quality and dedup rules.
- `sampleN`: eligible comparable document count; **not** unique number of land parcels unless proven.
- `coverage`: source SROs, geography, dates and completeness with provenance version.
- `registeredRate`: recorded eligible consideration / consistent area basis.
- `entitlement`: server-verified right to access the **licensed** aggregated result.
