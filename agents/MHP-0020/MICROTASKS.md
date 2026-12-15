# MHP-0020 — bounded existing microtasks

**Story:** Write deployment rollback playbook  
**Parent epic:** EP-03  
**Dependencies:** MHP-0019  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0039 — Implement write deployment rollback playbook
- **Scope:** Playbook documents backup, migration compatibility and rollback signals
- **Specific acceptance:** Implementation meets MHP-0020 AC1 and produces a reviewable diff at docs/operations/DEPLOYMENT_ROLLBACK.md
- **Hard prerequisites:** MHP-0019
- **Target paths (planned):** docs/operations/DEPLOYMENT_ROLLBACK.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0040 — Test and document write deployment rollback playbook
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0020-POS, T-MHP-0020-NEG and T-MHP-0020-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0039
- **Target paths (planned):** docs/operations/DEPLOYMENT_ROLLBACK.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
