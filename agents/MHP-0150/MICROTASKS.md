# MHP-0150 — bounded existing microtasks

**Story:** Add translation completeness audit  
**Parent epic:** EP-29  
**Dependencies:** MHP-0149  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0299 — Implement add translation completeness audit
- **Scope:** Test verifies keys and missing-fallback report across locales
- **Specific acceptance:** Implementation meets MHP-0150 AC1 and produces a reviewable diff at tests/I18n/TranslationCoverage.test.ts
- **Hard prerequisites:** MHP-0149
- **Target paths (planned):** tests/I18n/TranslationCoverage.test.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0300 — Test and document add translation completeness audit
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0150-POS, T-MHP-0150-NEG and T-MHP-0150-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0299
- **Target paths (planned):** tests/I18n/TranslationCoverage.test.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
