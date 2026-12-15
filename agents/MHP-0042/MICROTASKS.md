# MHP-0042 — bounded existing microtasks

**Story:** Implement EF Core listing migration  
**Parent epic:** EP-08  
**Dependencies:** MHP-0041  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0083 — Implement implement ef core listing migration
- **Scope:** Migration creates normalized property, listing and seller link tables
- **Specific acceptance:** Implementation meets MHP-0042 AC1 and produces a reviewable diff at services/api/Persistence/Migrations/ListingInitial.cs
- **Hard prerequisites:** MHP-0041
- **Target paths (planned):** services/api/Persistence/Migrations/ListingInitial.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0084 — Test and document implement ef core listing migration
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0042-POS, T-MHP-0042-NEG and T-MHP-0042-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0083
- **Target paths (planned):** services/api/Persistence/Migrations/ListingInitial.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
