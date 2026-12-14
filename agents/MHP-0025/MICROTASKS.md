# MHP-0025 — bounded existing microtasks

**Story:** Seed controlled reference data  
**Parent epic:** EP-04  
**Dependencies:** MHP-0024  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0049 — Implement seed controlled reference data
- **Scope:** Versioned pilot reference data includes codes and provenance
- **Specific acceptance:** Implementation meets MHP-0025 AC1 and produces a reviewable diff at database/seeds/maharashtra-reference.json
- **Hard prerequisites:** MHP-0024
- **Target paths (planned):** database/seeds/maharashtra-reference.json
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0050 — Test and document seed controlled reference data
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0025-POS, T-MHP-0025-NEG and T-MHP-0025-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0049
- **Target paths (planned):** database/seeds/maharashtra-reference.json
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
