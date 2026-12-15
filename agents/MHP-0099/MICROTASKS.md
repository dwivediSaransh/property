# MHP-0099 — bounded existing microtasks

**Story:** Create survey map evidence record  
**Parent epic:** EP-19  
**Dependencies:** MHP-0097;MHP-0098  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0197 — Implement create survey map evidence record
- **Scope:** Map evidence records provenance and geometry confidence independently
- **Specific acceptance:** Implementation meets MHP-0099 AC1 and produces a reviewable diff at services/api/Modules/LandRecords/SurveyMapEvidence.cs
- **Hard prerequisites:** MHP-0097;MHP-0098
- **Target paths (planned):** services/api/Modules/LandRecords/SurveyMapEvidence.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0198 — Test and document create survey map evidence record
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0099-POS, T-MHP-0099-NEG and T-MHP-0099-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0197
- **Target paths (planned):** services/api/Modules/LandRecords/SurveyMapEvidence.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
