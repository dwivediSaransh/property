# MHP-0132 — bounded existing microtasks

**Story:** Implement publish-review action  
**Parent epic:** EP-26  
**Dependencies:** MHP-0131  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0263 — Implement implement publish-review action
- **Scope:** Reviewer approves publication only after required checks and policy
- **Specific acceptance:** Implementation meets MHP-0132 AC1 and produces a reviewable diff at services/api/Modules/Admin/ReviewListing.cs
- **Hard prerequisites:** MHP-0131
- **Target paths (planned):** services/api/Modules/Admin/ReviewListing.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0264 — Test and document implement publish-review action
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0132-POS, T-MHP-0132-NEG and T-MHP-0132-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0263
- **Target paths (planned):** services/api/Modules/Admin/ReviewListing.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
