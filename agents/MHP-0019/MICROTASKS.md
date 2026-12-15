# MHP-0019 — bounded existing microtasks

**Story:** Implement secrets retrieval adapter  
**Parent epic:** EP-03  
**Dependencies:** MHP-0017;MHP-0018  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0037 — Implement implement secrets retrieval adapter
- **Scope:** Backend reads secrets via environment or managed identity without logging them
- **Specific acceptance:** Implementation meets MHP-0019 AC1 and produces a reviewable diff at services/api/Infrastructure/Secrets/SecretProvider.cs
- **Hard prerequisites:** MHP-0017;MHP-0018
- **Target paths (planned):** services/api/Infrastructure/Secrets/SecretProvider.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0038 — Test and document implement secrets retrieval adapter
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0019-POS, T-MHP-0019-NEG and T-MHP-0019-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0037
- **Target paths (planned):** services/api/Infrastructure/Secrets/SecretProvider.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
