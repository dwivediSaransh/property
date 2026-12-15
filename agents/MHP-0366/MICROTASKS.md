# MHP-0366 — bounded existing microtasks

**Story:** Add map performance and cost telemetry  
**Parent epic:** EP-63  
**Dependencies:** MHP-0365;MHP-0361  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0731 — Implement smallest contract slice and synthetic fixture — Add map performance and cost telemetry
- **Scope:** Implement viewport bbox request throttling, clustering, error/fallback UI. Complete only half-story slice.
- **Specific acceptance:** Map zoom and filter loops cap requests; empty errors display list fallback; include V5-T0366 evidence before Done.
- **Hard prerequisites:** MHP-0365;MHP-0361
- **Target paths (planned):** apps/web/src/features/market/AddMapPerformanceAndCostTelemetry.tsx;tests/MarketIntelligence/MHP_0366Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0732 — Run focused tests and document review evidence — Add map performance and cost telemetry
- **Scope:** Test and document viewport bbox request throttling, clustering, error/fallback UI. Complete only half-story slice.
- **Specific acceptance:** API rate limit and map tile failure never block plain list search; include V5-T0366 evidence before Done.
- **Hard prerequisites:** MHT-0731
- **Target paths (planned):** apps/web/src/features/market/AddMapPerformanceAndCostTelemetry.tsx;tests/MarketIntelligence/MHP_0366Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
