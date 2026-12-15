# MHP-0160 — bounded existing microtasks

**Story:** Create retention deletion integration tests  
**Parent epic:** EP-31  
**Dependencies:** MHP-0159  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0319 — Implement create retention deletion integration tests
- **Scope:** Tests cover retention windows, holds and deletion request outcomes
- **Specific acceptance:** Implementation meets MHP-0160 AC1 and produces a reviewable diff at tests/Privacy/RetentionAndHoldTests.cs
- **Hard prerequisites:** MHP-0159
- **Target paths (planned):** tests/Privacy/RetentionAndHoldTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0320 — Test and document create retention deletion integration tests
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0160-POS, T-MHP-0160-NEG and T-MHP-0160-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0319
- **Target paths (planned):** tests/Privacy/RetentionAndHoldTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
