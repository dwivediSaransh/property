# MHP-0017 — bounded existing microtasks

**Story:** Create web lint and build workflow  
**Parent epic:** EP-03  
**Dependencies:** MHP-0016  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0033 — Implement create web lint and build workflow
- **Scope:** PR workflow typechecks, lints and builds apps/web
- **Specific acceptance:** Implementation meets MHP-0017 AC1 and produces a reviewable diff at .github/workflows/web-ci.yml
- **Hard prerequisites:** MHP-0016
- **Target paths (planned):** .github/workflows/web-ci.yml
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0034 — Test and document create web lint and build workflow
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0017-POS, T-MHP-0017-NEG and T-MHP-0017-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0033
- **Target paths (planned):** .github/workflows/web-ci.yml
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
