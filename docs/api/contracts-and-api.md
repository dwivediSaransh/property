---
component: "property-api"
type: "contracts-and-api"
book_hub: "docs/README.md"
story_traceability: "MHP-692"
last_verified: "2026-12-06"
---

# Property API — Contracts & API Integration

> **Hub:** [`services/property-api/docs/README.md`](README.md) · **Contracts:** `SAAS_FOUNDATION_CONTRACT.md` (canonical upstream reference)

- **Exposed Endpoint:** `GET /property/foundation` returning fail-closed neutral foundation status (`UNAVAILABLE`, `NotAssessed`, `FOUNDATION_ONLY`).
- **Contract Alignment:** Matches `packages/property-foundation/README.md` (canonical upstream reference) and `API_AND_DATA_MODEL.md` (canonical upstream reference).
- **Pending Cutover:** Client cutover, legacy Nest module retirement, database persistence, and shared `Coefficiant.Core` package integration remain gated follow-up stories.
