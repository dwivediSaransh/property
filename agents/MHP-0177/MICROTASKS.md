# MHP-0177 — bounded existing microtasks

**Story:** Define synthetic Maharashtra fixture factory  
**Parent epic:** EP-35  
**Dependencies:** MHP-0176  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0353 — Implement define synthetic maharashtra fixture factory
- **Scope:** Fixture generates rural, urban, commercial properties without real PII
- **Specific acceptance:** Implementation meets MHP-0177 AC1 and produces a reviewable diff at tests/Fixtures/MaharashtraPropertyFactory.cs
- **Hard prerequisites:** MHP-0176
- **Target paths (planned):** tests/Fixtures/MaharashtraPropertyFactory.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0354 — Test and document define synthetic maharashtra fixture factory
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0177-POS, T-MHP-0177-NEG and T-MHP-0177-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0353
- **Target paths (planned):** tests/Fixtures/MaharashtraPropertyFactory.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
