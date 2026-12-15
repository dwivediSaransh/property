# MHP-0094 — bounded existing microtasks

**Story:** Add rural-urban record classifier  
**Parent epic:** EP-18  
**Dependencies:** MHP-0092;MHP-0093  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0187 — Implement add rural-urban record classifier
- **Scope:** Classifier recommends source by parcel category and urban jurisdiction
- **Specific acceptance:** Implementation meets MHP-0094 AC1 and produces a reviewable diff at services/api/Modules/LandRecords/RecordApplicability.cs
- **Hard prerequisites:** MHP-0092;MHP-0093
- **Target paths (planned):** services/api/Modules/LandRecords/RecordApplicability.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0188 — Test and document add rural-urban record classifier
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0094-POS, T-MHP-0094-NEG and T-MHP-0094-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0187
- **Target paths (planned):** services/api/Modules/LandRecords/RecordApplicability.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
