# MHP-0187 — bounded existing microtasks

**Story:** Implement canary configuration flags  
**Parent epic:** EP-37  
**Dependencies:** MHP-0186  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0373 — Implement implement canary configuration flags
- **Scope:** Flags support pilot city controls and safe rollback to off
- **Specific acceptance:** Implementation meets MHP-0187 AC1 and produces a reviewable diff at services/api/Infrastructure/Features/FeatureFlags.cs
- **Hard prerequisites:** MHP-0186
- **Target paths (planned):** services/api/Infrastructure/Features/FeatureFlags.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0374 — Test and document implement canary configuration flags
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0187-POS, T-MHP-0187-NEG and T-MHP-0187-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0373
- **Target paths (planned):** services/api/Infrastructure/Features/FeatureFlags.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
