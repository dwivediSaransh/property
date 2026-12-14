# MHP-0284 — bounded existing microtasks

**Story:** Create native buyer search filters and map/list state  
**Parent epic:** EP-50  
**Dependencies:** MHP-0283;MHP-0264  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0567 — Implement create native buyer search filters and map/list state
- **Scope:** Generated client, debounce, abort stale response, cluster map markers
- **Specific acceptance:** Task implement: Match web results and unit conversions for same shared query; Offline/timeout shows cached public preview with stale label, never fabricated update
- **Hard prerequisites:** MHP-0283;MHP-0264
- **Target paths (planned):** apps/mobile/src/features/search/BuyerSearchScreen.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0568 — Test and document create native buyer search filters and map/list state
- **Scope:** Execute MHP-0284-POS, MHP-0284-NEG, MHP-0284-AUTH and MHP-0284-REPLAY/MHP-0284-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0284-POS; MHP-0284-NEG; MHP-0284-AUTH; MHP-0284-REPLAY; MHP-0284-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0567
- **Target paths (planned):** apps/mobile/src/features/search/BuyerSearchScreen.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
