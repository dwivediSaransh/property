# MHP-0054 — bounded existing microtasks

**Story:** Add media reorder mutation  
**Parent epic:** EP-10  
**Dependencies:** MHP-0052;MHP-0053  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0107 — Implement add media reorder mutation
- **Scope:** Seller can reorder own approved media deterministically
- **Specific acceptance:** Implementation meets MHP-0054 AC1 and produces a reviewable diff at services/api/Modules/Media/ReorderMedia.cs
- **Hard prerequisites:** MHP-0052;MHP-0053
- **Target paths (planned):** services/api/Modules/Media/ReorderMedia.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0108 — Test and document add media reorder mutation
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0054-POS, T-MHP-0054-NEG and T-MHP-0054-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0107
- **Target paths (planned):** services/api/Modules/Media/ReorderMedia.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
