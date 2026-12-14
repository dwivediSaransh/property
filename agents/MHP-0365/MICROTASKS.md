# MHP-0365 — bounded existing microtasks

**Story:** Build supported heatmap renderer abstraction  
**Parent epic:** EP-63  
**Dependencies:** MHP-0364;MHP-0330;MHP-0345  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0729 — Implement smallest contract slice and synthetic fixture — Build supported heatmap renderer abstraction
- **Scope:** Implement deck.gl or private authorized GeoJSON cells; no deprecated HeatmapLayer. Complete only half-story slice.
- **Specific acceptance:** Activity and median-price layers switch without leaking premium cell payloads; include V5-T0365 evidence before Done.
- **Hard prerequisites:** MHP-0364;MHP-0330;MHP-0345
- **Target paths (planned):** apps/web/src/features/market/BuildSupportedHeatmapRendererAbstraction.tsx;tests/MarketIntelligence/MHP_0365Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0730 — Run focused tests and document review evidence — Build supported heatmap renderer abstraction
- **Scope:** Test and document deck.gl or private authorized GeoJSON cells; no deprecated HeatmapLayer. Complete only half-story slice.
- **Specific acceptance:** Unauthenticated viewers cannot retrieve premium map data from public dataset; include V5-T0365 evidence before Done.
- **Hard prerequisites:** MHT-0729
- **Target paths (planned):** apps/web/src/features/market/BuildSupportedHeatmapRendererAbstraction.tsx;tests/MarketIntelligence/MHP_0365Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
