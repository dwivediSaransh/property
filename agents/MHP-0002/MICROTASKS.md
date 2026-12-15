# MHP-0002 — bounded existing microtasks

**Story:** Define stakeholder RACI  
**Parent epic:** EP-00  
**Dependencies:** MHP-0001  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0003 — Implement define stakeholder raci
- **Scope:** RACI identifies product, engineering, counsel, reviewer and operations approvers
- **Specific acceptance:** Implementation meets MHP-0002 AC1 and produces a reviewable diff at docs/product/RACI.csv
- **Hard prerequisites:** MHP-0001
- **Target paths (planned):** docs/product/RACI.csv
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0004 — Test and document define stakeholder raci
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0002-POS, T-MHP-0002-NEG and T-MHP-0002-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0003
- **Target paths (planned):** docs/product/RACI.csv
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
