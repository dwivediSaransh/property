# MHP-0007 — bounded existing microtasks

**Story:** Register official source inventory  
**Parent epic:** EP-01  
**Dependencies:** MHP-0006  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0013 — Implement register official source inventory
- **Scope:** 7/12, 8A, property card, MahaRERA and IGR list coverage and lawful channels
- **Specific acceptance:** Implementation meets MHP-0007 AC1 and produces a reviewable diff at docs/legal/OFFICIAL_SOURCE_REGISTER.csv
- **Hard prerequisites:** MHP-0006
- **Target paths (planned):** docs/legal/OFFICIAL_SOURCE_REGISTER.csv
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0014 — Test and document register official source inventory
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0007-POS, T-MHP-0007-NEG and T-MHP-0007-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0013
- **Target paths (planned):** docs/legal/OFFICIAL_SOURCE_REGISTER.csv
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
