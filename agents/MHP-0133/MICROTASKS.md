# MHP-0133 — bounded existing microtasks

**Story:** Add listing suspend mutation  
**Parent epic:** EP-26  
**Dependencies:** MHP-0131  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0265 — Implement add listing suspend mutation
- **Scope:** Moderation can suspend with reason and auditable actor
- **Specific acceptance:** Implementation meets MHP-0133 AC1 and produces a reviewable diff at services/api/Modules/Admin/SuspendListing.cs
- **Hard prerequisites:** MHP-0131
- **Target paths (planned):** services/api/Modules/Admin/SuspendListing.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0266 — Test and document add listing suspend mutation
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0133-POS, T-MHP-0133-NEG and T-MHP-0133-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0265
- **Target paths (planned):** services/api/Modules/Admin/SuspendListing.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
