# MHP-0069 — bounded existing microtasks

**Story:** Add saved listings query  
**Parent epic:** EP-13  
**Dependencies:** MHP-0067;MHP-0068  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0137 — Implement add saved listings query
- **Scope:** User can retrieve own saved published listings with pagination
- **Specific acceptance:** Implementation meets MHP-0069 AC1 and produces a reviewable diff at services/api/Modules/Matching/SavedListingsQuery.cs
- **Hard prerequisites:** MHP-0067;MHP-0068
- **Target paths (planned):** services/api/Modules/Matching/SavedListingsQuery.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0138 — Test and document add saved listings query
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0069-POS, T-MHP-0069-NEG and T-MHP-0069-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0137
- **Target paths (planned):** services/api/Modules/Matching/SavedListingsQuery.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
