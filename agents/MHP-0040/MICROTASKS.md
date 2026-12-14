# MHP-0040 — bounded existing microtasks

**Story:** Create saved search preference model  
**Parent epic:** EP-07  
**Dependencies:** MHP-0039  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0079 — Implement create saved search preference model
- **Scope:** Multiple named preferences can be stored with deduplication
- **Specific acceptance:** Implementation meets MHP-0040 AC1 and produces a reviewable diff at services/api/Modules/Buyer/SavedSearch.cs
- **Hard prerequisites:** MHP-0039
- **Target paths (planned):** services/api/Modules/Buyer/SavedSearch.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0080 — Test and document create saved search preference model
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0040-POS, T-MHP-0040-NEG and T-MHP-0040-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0079
- **Target paths (planned):** services/api/Modules/Buyer/SavedSearch.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
