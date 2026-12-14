# MHP-0092 — bounded existing microtasks

**Story:** Create RoR extraction field model  
**Parent epic:** EP-18  
**Dependencies:** MHP-0091  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0183 — Implement create ror extraction field model
- **Scope:** Model captures holder, district, taluka, village, survey or Gat and document date
- **Specific acceptance:** Implementation meets MHP-0092 AC1 and produces a reviewable diff at services/api/Modules/LandRecords/RoRFieldSet.cs
- **Hard prerequisites:** MHP-0091
- **Target paths (planned):** services/api/Modules/LandRecords/RoRFieldSet.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0184 — Test and document create ror extraction field model
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0092-POS, T-MHP-0092-NEG and T-MHP-0092-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0183
- **Target paths (planned):** services/api/Modules/LandRecords/RoRFieldSet.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
