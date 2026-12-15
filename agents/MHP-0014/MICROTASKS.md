# MHP-0014 — bounded existing microtasks

**Story:** Define environment configuration boundaries  
**Parent epic:** EP-02  
**Dependencies:** MHP-0012;MHP-0013  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0027 — Implement define environment configuration boundaries
- **Scope:** Local, staging and production secrets and storage are isolated
- **Specific acceptance:** Implementation meets MHP-0014 AC1 and produces a reviewable diff at docs/architecture/ENVIRONMENT_MATRIX.md
- **Hard prerequisites:** MHP-0012;MHP-0013
- **Target paths (planned):** docs/architecture/ENVIRONMENT_MATRIX.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0028 — Test and document define environment configuration boundaries
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0014-POS, T-MHP-0014-NEG and T-MHP-0014-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0027
- **Target paths (planned):** docs/architecture/ENVIRONMENT_MATRIX.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
