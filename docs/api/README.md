---
component: "property-api"
type: "service-hub"
framework: "ASP.NET Core (.NET)"
maintainer: "Property Backend Lead"
last_verified: "2026-12-06"
backlog_source: "autopilot/projects/property/backlog/MASTER_ISSUES.csv"
book_hub: "docs/README.md"
story_traceability: "MHP-692"
---

# Property API (`services/property-api`) — Documentation Hub

`services/property-api` is the ASP.NET Core loopback parity candidate (`MHP-NET-001`, bound to `127.0.0.1:5087`) mirroring the isolated Property Nest foundation contract for Angular (`apps/property`) and React Native (`apps/property-mobile`).

## 1. The 5 Documentation Pillars

| Pillar | File | Scope |
|---|---|---|
| **Hub & Index** | [`docs/README.md`](README.md) | Service overview, local entry files, sibling Property hubs |
| **System Architecture** | [`docs/architecture.md`](architecture.md) | Minimal ASP.NET Core DI/HTTP parity, denied-by-default research port |
| **Contracts & API** | [`docs/contracts-and-api.md`](contracts-and-api.md) | `GET /property/foundation`, legacy Nest provenance, principal policy |
| **Backlog & Traceability** | [`docs/backlog-and-traceability.md`](backlog-and-traceability.md) | `MASTER_ISSUES.csv`, `MHP-NET-*` gate, migration boundaries |
| **Developer Runbook** | [`docs/runbook.md`](runbook.md) | `dotnet restore/build/run`, ephemeral Kestrel contract tests |

## 2. Complete `services/property-api/` Documentation Map (`MHP-692`)
- **Service Root & Agent Guides:** [`README.md`](DEVELOPMENT.md) · [`AGENTS.md`](AGENTS.md)
- **Web & Mobile Siblings:** `apps/property/docs/README.md` (canonical upstream reference) · `apps/property-mobile/docs/README.md` (canonical upstream reference)
- **Central Backend Contracts:** `API_AND_DATA_MODEL.md` (canonical upstream reference) · `VERIFICATION_AND_MARKET_API_CONTRACTS.md` (canonical upstream reference)
