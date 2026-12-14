# MHP-0109 — bounded existing microtasks

**Story:** Add search coverage assessment  
**Parent epic:** EP-21  
**Dependencies:** MHP-0107;MHP-0108  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0217 — Implement add search coverage assessment
- **Scope:** Assessment marks searches complete, partial or not available per scope
- **Specific acceptance:** Implementation meets MHP-0109 AC1 and produces a reviewable diff at services/api/Modules/Registration/CoverageAssessment.cs
- **Hard prerequisites:** MHP-0107;MHP-0108
- **Target paths (planned):** services/api/Modules/Registration/CoverageAssessment.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0218 — Test and document add search coverage assessment
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0109-POS, T-MHP-0109-NEG and T-MHP-0109-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0217
- **Target paths (planned):** services/api/Modules/Registration/CoverageAssessment.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
