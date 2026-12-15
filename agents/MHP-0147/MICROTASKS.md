# MHP-0147 — bounded existing microtasks

**Story:** Add Marathi translation baseline  
**Parent epic:** EP-29  
**Dependencies:** MHP-0146  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0293 — Implement add marathi translation baseline
- **Scope:** High-priority flows have reviewed Marathi strings with fallback
- **Specific acceptance:** Implementation meets MHP-0147 AC1 and produces a reviewable diff at apps/web/src/i18n/mr.json
- **Hard prerequisites:** MHP-0146
- **Target paths (planned):** apps/web/src/i18n/mr.json
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0294 — Test and document add marathi translation baseline
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0147-POS, T-MHP-0147-NEG and T-MHP-0147-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0293
- **Target paths (planned):** apps/web/src/i18n/mr.json
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
