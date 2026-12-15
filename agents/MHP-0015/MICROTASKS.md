# MHP-0015 — bounded existing microtasks

**Story:** Define domain boundary contracts  
**Parent epic:** EP-02  
**Dependencies:** MHP-0014  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0029 — Implement define domain boundary contracts
- **Scope:** Identity, Listing, Verification, Discovery and Administration own their data contracts
- **Specific acceptance:** Implementation meets MHP-0015 AC1 and produces a reviewable diff at docs/architecture/MODULE_BOUNDARIES.md
- **Hard prerequisites:** MHP-0014
- **Target paths (planned):** docs/architecture/MODULE_BOUNDARIES.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0030 — Test and document define domain boundary contracts
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0015-POS, T-MHP-0015-NEG and T-MHP-0015-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0029
- **Target paths (planned):** docs/architecture/MODULE_BOUNDARIES.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
