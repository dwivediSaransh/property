# MHP-0070 — bounded existing microtasks

**Story:** Create optimistic action rollback  
**Parent epic:** EP-13  
**Dependencies:** MHP-0069  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0139 — Implement create optimistic action rollback
- **Scope:** Failed swipe restores card and displays retryable error
- **Specific acceptance:** Implementation meets MHP-0070 AC1 and produces a reviewable diff at apps/web/src/features/discovery/SwipeRollback.ts
- **Hard prerequisites:** MHP-0069
- **Target paths (planned):** apps/web/src/features/discovery/SwipeRollback.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0140 — Test and document create optimistic action rollback
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0070-POS, T-MHP-0070-NEG and T-MHP-0070-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0139
- **Target paths (planned):** apps/web/src/features/discovery/SwipeRollback.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
