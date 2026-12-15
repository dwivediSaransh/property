# MHP-0045 — bounded existing microtasks

**Story:** Create listing edit concurrency guard  
**Parent epic:** EP-08  
**Dependencies:** MHP-0044  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0089 — Implement create listing edit concurrency guard
- **Scope:** Draft update honors row version and owner permission
- **Specific acceptance:** Implementation meets MHP-0045 AC1 and produces a reviewable diff at services/api/Modules/Listing/UpdateListingDraft.cs
- **Hard prerequisites:** MHP-0044
- **Target paths (planned):** services/api/Modules/Listing/UpdateListingDraft.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0090 — Test and document create listing edit concurrency guard
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0045-POS, T-MHP-0045-NEG and T-MHP-0045-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0089
- **Target paths (planned):** services/api/Modules/Listing/UpdateListingDraft.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
