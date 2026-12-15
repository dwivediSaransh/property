# MHP-0098 — bounded existing microtasks

**Story:** Implement parcel identifier comparison  
**Parent epic:** EP-19  
**Dependencies:** MHP-0096  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0195 — Implement implement parcel identifier comparison
- **Scope:** Comparison flags differing survey, Gat, CTS or area identifiers
- **Specific acceptance:** Implementation meets MHP-0098 AC1 and produces a reviewable diff at services/api/Modules/LandRecords/ParcelCompare.cs
- **Hard prerequisites:** MHP-0096
- **Target paths (planned):** services/api/Modules/LandRecords/ParcelCompare.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0196 — Test and document implement parcel identifier comparison
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0098-POS, T-MHP-0098-NEG and T-MHP-0098-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0195
- **Target paths (planned):** services/api/Modules/LandRecords/ParcelCompare.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
