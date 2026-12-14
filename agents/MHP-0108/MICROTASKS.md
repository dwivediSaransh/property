# MHP-0108 — bounded existing microtasks

**Story:** Implement manual encumbrance entry  
**Parent epic:** EP-21  
**Dependencies:** MHP-0106  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0215 — Implement implement manual encumbrance entry
- **Scope:** Reviewer records mortgage, lien or release as evidenced observations
- **Specific acceptance:** Implementation meets MHP-0108 AC1 and produces a reviewable diff at services/api/Modules/Registration/RecordEncumbrance.cs
- **Hard prerequisites:** MHP-0106
- **Target paths (planned):** services/api/Modules/Registration/RecordEncumbrance.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0216 — Test and document implement manual encumbrance entry
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0108-POS, T-MHP-0108-NEG and T-MHP-0108-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0215
- **Target paths (planned):** services/api/Modules/Registration/RecordEncumbrance.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
