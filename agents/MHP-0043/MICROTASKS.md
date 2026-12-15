# MHP-0043 — bounded existing microtasks

**Story:** Create listing drafts without owner documents  
**Parent epic:** EP-08  
**Dependencies:** MHP-0041;MHP-0427  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0085 — Implement add create-listing-draft mutation
- **Scope:** Authorized seller creates draft listing scoped to owned profile
- **Specific acceptance:** Implementation meets MHP-0043 AC1 and produces a reviewable diff at services/api/Modules/Listing/CreateListingDraft.cs
- **Hard prerequisites:** MHP-0041
- **Target paths (planned):** services/api/Modules/Listing/CreateListingDraft.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0086 — Test and document add create-listing-draft mutation
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0043-POS, T-MHP-0043-NEG and T-MHP-0043-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0085
- **Target paths (planned):** services/api/Modules/Listing/CreateListingDraft.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
