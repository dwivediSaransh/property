# MHP-0066 — bounded existing microtasks

**Story:** Define swipe action enum  
**Parent epic:** EP-13  
**Dependencies:** MHP-0030;MHP-0065  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0131 — Implement define swipe action enum
- **Scope:** Pass, Save and Interest actions have clear semantics
- **Specific acceptance:** Implementation meets MHP-0066 AC1 and produces a reviewable diff at services/api/Modules/Matching/SwipeAction.cs
- **Hard prerequisites:** MHP-0030;MHP-0065
- **Target paths (planned):** services/api/Modules/Matching/SwipeAction.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0132 — Test and document define swipe action enum
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0066-POS, T-MHP-0066-NEG and T-MHP-0066-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0131
- **Target paths (planned):** services/api/Modules/Matching/SwipeAction.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
