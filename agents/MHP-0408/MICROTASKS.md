# MHP-0408 — bounded existing microtasks

**Story:** Build watchlist and property report history  
**Parent epic:** EP-70  
**Dependencies:** MHP-0407;MHP-0348  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0815 — Implement smallest contract slice and synthetic fixture — Build watchlist and property report history
- **Scope:** Implement saved societies/localities comparisons and data asOf. Complete only half-story slice.
- **Specific acceptance:** Signed-in user tracks saved society and report version; include V5-T0408 evidence before Done.
- **Hard prerequisites:** MHP-0407;MHP-0348
- **Target paths (planned):** apps/web/src/features/market/BuildWatchlistAndPropertyReportHistory.tsx;tests/MarketIntelligence/MHP_0408Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0816 — Run focused tests and document review evidence — Build watchlist and property report history
- **Scope:** Test and document saved societies/localities comparisons and data asOf. Complete only half-story slice.
- **Specific acceptance:** Shared old report cannot bypass entitlement or active rights; include V5-T0408 evidence before Done.
- **Hard prerequisites:** MHT-0815
- **Target paths (planned):** apps/web/src/features/market/BuildWatchlistAndPropertyReportHistory.tsx;tests/MarketIntelligence/MHP_0408Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
