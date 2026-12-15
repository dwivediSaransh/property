# MHP-0059 — bounded existing microtasks

**Story:** Add listing pin mutation  
**Parent epic:** EP-11  
**Dependencies:** MHP-0057;MHP-0058  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0117 — Implement add listing pin mutation
- **Scope:** Seller can set own listing pin and visibility precision
- **Specific acceptance:** Implementation meets MHP-0059 AC1 and produces a reviewable diff at services/api/Modules/Geo/SetListingLocation.cs
- **Hard prerequisites:** MHP-0057;MHP-0058
- **Target paths (planned):** services/api/Modules/Geo/SetListingLocation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0118 — Test and document add listing pin mutation
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0059-POS, T-MHP-0059-NEG and T-MHP-0059-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0117
- **Target paths (planned):** services/api/Modules/Geo/SetListingLocation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
