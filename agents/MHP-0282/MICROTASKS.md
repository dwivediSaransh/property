# MHP-0282 — bounded existing microtasks

**Story:** Build market tiles with explicit fallback on web and mobile  
**Parent epic:** EP-49  
**Dependencies:** MHP-0281;MHP-0270  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0563 — Implement build market tiles with explicit fallback on web and mobile
- **Scope:** Reuse generated GraphQL types; implement aria labels, locale-specific units and mobile native wrapper
- **Specific acceptance:** Task implement: Show sold medians and monthly counts with coverage warnings where lawful data exists; Unlicensed/sparse returns unavailable panels with no fabricated sales
- **Hard prerequisites:** MHP-0281;MHP-0270
- **Target paths (planned):** packages/ui/src/market/MarketInsightTiles.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0564 — Test and document build market tiles with explicit fallback on web and mobile
- **Scope:** Execute MHP-0282-POS, MHP-0282-NEG, MHP-0282-AUTH and MHP-0282-REPLAY/MHP-0282-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0282-POS; MHP-0282-NEG; MHP-0282-AUTH; MHP-0282-REPLAY; MHP-0282-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0563
- **Target paths (planned):** packages/ui/src/market/MarketInsightTiles.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
