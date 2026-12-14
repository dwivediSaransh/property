# MHP-0016 — bounded existing microtasks

**Story:** Create .NET build workflow  
**Parent epic:** EP-03  
**Dependencies:** MHP-0015  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0031 — Implement create .net build workflow
- **Scope:** PR workflow restores, builds and tests services/api
- **Specific acceptance:** Implementation meets MHP-0016 AC1 and produces a reviewable diff at .github/workflows/api-ci.yml
- **Hard prerequisites:** MHP-0015
- **Target paths (planned):** .github/workflows/api-ci.yml
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0032 — Test and document create .net build workflow
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0016-POS, T-MHP-0016-NEG and T-MHP-0016-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0031
- **Target paths (planned):** .github/workflows/api-ci.yml
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
