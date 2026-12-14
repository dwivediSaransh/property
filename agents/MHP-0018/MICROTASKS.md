# MHP-0018 — bounded existing microtasks

**Story:** Define Azure environment templates  
**Parent epic:** EP-03  
**Dependencies:** MHP-0016  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0035 — Implement define azure environment templates
- **Scope:** IaC plan separates dev/staging/prod resource groups and identities
- **Specific acceptance:** Implementation meets MHP-0018 AC1 and produces a reviewable diff at infra/azure/README.md
- **Hard prerequisites:** MHP-0016
- **Target paths (planned):** infra/azure/README.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0036 — Test and document define azure environment templates
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0018-POS, T-MHP-0018-NEG and T-MHP-0018-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0035
- **Target paths (planned):** infra/azure/README.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
