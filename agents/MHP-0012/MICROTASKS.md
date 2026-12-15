# MHP-0012 — bounded existing microtasks

**Story:** Define repository layout  
**Parent epic:** EP-02  
**Dependencies:** MHP-0011  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0023 — Implement define repository layout
- **Scope:** Repository paths establish apps/web, apps/mobile, services/api, tests and infrastructure
- **Specific acceptance:** Implementation meets MHP-0012 AC1 and produces a reviewable diff at docs/architecture/REPOSITORY_LAYOUT.md
- **Hard prerequisites:** MHP-0011
- **Target paths (planned):** docs/architecture/REPOSITORY_LAYOUT.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0024 — Test and document define repository layout
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0012-POS, T-MHP-0012-NEG and T-MHP-0012-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0023
- **Target paths (planned):** docs/architecture/REPOSITORY_LAYOUT.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
