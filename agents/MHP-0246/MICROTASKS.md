# MHP-0246 — bounded existing microtasks

**Story:** Create local web-native-API vertical slice smoke  
**Parent epic:** EP-43  
**Dependencies:** MHP-0245  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0491 — Implement create local web-native-api vertical slice smoke
- **Scope:** Launch API in test mode; seed fixture; call GraphQL; verify hidden draft and typed client compile
- **Specific acceptance:** Task implement: Demonstrate DB to GraphQL to web/native typed adapter with synthetic data only; Draft appears in public search or broken client types fails test
- **Hard prerequisites:** MHP-0245
- **Target paths (planned):** tests/e2e/FoundationsVerticalSlice.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0492 — Test and document create local web-native-api vertical slice smoke
- **Scope:** Execute MHP-0246-POS, MHP-0246-NEG, MHP-0246-AUTH and MHP-0246-REPLAY/MHP-0246-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0246-POS; MHP-0246-NEG; MHP-0246-AUTH; MHP-0246-REPLAY; MHP-0246-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0491
- **Target paths (planned):** tests/e2e/FoundationsVerticalSlice.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
