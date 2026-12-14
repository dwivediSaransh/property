# MHP-0175 — bounded existing microtasks

**Story:** Generate client contract validation workflow  
**Parent epic:** EP-34  
**Dependencies:** MHP-0174  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0349 — Implement generate client contract validation workflow
- **Scope:** CI detects breaking schema and generated client type drift
- **Specific acceptance:** Implementation meets MHP-0175 AC1 and produces a reviewable diff at .github/workflows/graphql-contract.yml
- **Hard prerequisites:** MHP-0174
- **Target paths (planned):** .github/workflows/graphql-contract.yml
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0350 — Test and document generate client contract validation workflow
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0175-POS, T-MHP-0175-NEG and T-MHP-0175-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0349
- **Target paths (planned):** .github/workflows/graphql-contract.yml
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
