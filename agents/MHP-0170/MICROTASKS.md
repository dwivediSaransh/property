# MHP-0170 — bounded existing microtasks

**Story:** Implement visit calendar mobile screen  
**Parent epic:** EP-33  
**Dependencies:** MHP-0169  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0339 — Implement implement visit calendar mobile screen
- **Scope:** Screen displays time zone, rescheduling and cancellation state
- **Specific acceptance:** Implementation meets MHP-0170 AC1 and produces a reviewable diff at apps/mobile/src/features/visits/VisitScreen.tsx
- **Hard prerequisites:** MHP-0169
- **Target paths (planned):** apps/mobile/src/features/visits/VisitScreen.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0340 — Test and document implement visit calendar mobile screen
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0170-POS, T-MHP-0170-NEG and T-MHP-0170-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0339
- **Target paths (planned):** apps/mobile/src/features/visits/VisitScreen.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
