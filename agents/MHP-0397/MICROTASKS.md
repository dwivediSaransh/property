# MHP-0397 — bounded existing microtasks

**Story:** Define heatmap grid aggregation and suppression policy  
**Parent epic:** EP-69  
**Dependencies:** MHP-0365;MHP-0384  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0793 — Implement smallest contract slice and synthetic fixture — Define heatmap grid aggregation and suppression policy
- **Scope:** Implement cell type H3/approved polygon density window thresholds. Complete only half-story slice.
- **Specific acceptance:** Cell outputs keep count, coverage ratio and suppression reason; include V5-T0397 evidence before Done.
- **Hard prerequisites:** MHP-0365;MHP-0384
- **Target paths (planned):** src/api/Features/MarketIntelligence/DefineHeatmapGridAggregationAndSuppressionPolicy.cs;tests/MarketIntelligence/MHP_0397Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0794 — Run focused tests and document review evidence — Define heatmap grid aggregation and suppression policy
- **Scope:** Test and document cell type H3/approved polygon density window thresholds. Complete only half-story slice.
- **Specific acceptance:** Under-k points must not reveal precise private deed coordinates; include V5-T0397 evidence before Done.
- **Hard prerequisites:** MHT-0793
- **Target paths (planned):** src/api/Features/MarketIntelligence/DefineHeatmapGridAggregationAndSuppressionPolicy.cs;tests/MarketIntelligence/MHP_0397Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
