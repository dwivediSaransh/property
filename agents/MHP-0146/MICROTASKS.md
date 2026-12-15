# MHP-0146 — bounded existing microtasks

**Story:** Define locale translation keys  
**Parent epic:** EP-29  
**Dependencies:** MHP-0035;MHP-0040  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0291 — Implement define locale translation keys
- **Scope:** Versioned semantic keys cover buyer, seller and verification labels
- **Specific acceptance:** Implementation meets MHP-0146 AC1 and produces a reviewable diff at apps/web/src/i18n/en.json
- **Hard prerequisites:** MHP-0035;MHP-0040
- **Target paths (planned):** apps/web/src/i18n/en.json
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0292 — Test and document define locale translation keys
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0146-POS, T-MHP-0146-NEG and T-MHP-0146-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0291
- **Target paths (planned):** apps/web/src/i18n/en.json
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
