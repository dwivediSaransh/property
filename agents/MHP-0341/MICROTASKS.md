# MHP-0341 — bounded existing microtasks

**Story:** Implement native buyer/seller premium reports and coverage UI  
**Parent epic:** EP-59  
**Dependencies:** MHP-0340;MHP-0339;MHP-0336  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0681 — Implement implement native buyer/seller premium reports and coverage ui
- **Scope:** Implement contract/validation in src/mobile/screens/MarketReportScreen.tsx
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0340;MHP-0339;MHP-0336
- **Target paths (planned):** src/mobile/screens/MarketReportScreen.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0682 — Test and document implement native buyer/seller premium reports and coverage ui
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0681
- **Target paths (planned):** src/mobile/screens/MarketReportScreen.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
