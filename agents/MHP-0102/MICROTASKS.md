# MHP-0102 — bounded existing microtasks

**Story:** Create registration evidence model  
**Parent epic:** EP-20  
**Dependencies:** MHP-0101  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0203 — Implement create registration evidence model
- **Scope:** Store registration number, promoter, project, scope and retrieval date
- **Specific acceptance:** Implementation meets MHP-0102 AC1 and produces a reviewable diff at services/api/Modules/Rera/ReraRegistrationEvidence.cs
- **Hard prerequisites:** MHP-0101
- **Target paths (planned):** services/api/Modules/Rera/ReraRegistrationEvidence.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0204 — Test and document create registration evidence model
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0102-POS, T-MHP-0102-NEG and T-MHP-0102-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0203
- **Target paths (planned):** services/api/Modules/Rera/ReraRegistrationEvidence.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
