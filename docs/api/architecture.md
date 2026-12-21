---
component: "property-api"
type: "architecture"
book_hub: "docs/README.md"
story_traceability: "MHP-692"
last_verified: "2026-12-06"
---

# Property API — System Architecture

> **Hub:** [`services/property-api/docs/README.md`](README.md) · **Full Spec:** `ARCHITECTURE.md` (canonical upstream reference)

- **Parity Candidate (`MHP-NET-001`):** Pure .NET HTTP/DI/JSON service with zero external NuGet dependencies.
- **Security Posture:** Exposes only `GET /property/foundation` on `127.0.0.1:5087`; private research stays behind a denied-by-default application port, and request headers never establish a trusted server principal.
- **Nest Provenance:** Original isolated Nest foundation (`property-foundation.service.ts`, `property-foundation.controller.ts`, `property.module.ts`, `property-foundation.spec.ts` in `services/coefficiant-api`) remains intact as historical/rollback reference.
