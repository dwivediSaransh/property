# MHP-0190 — bounded existing microtasks

**Story:** Prepare release verification scorecard  
**Parent epic:** EP-37  
**Dependencies:** MHP-0189  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0379 — Implement prepare release verification scorecard
- **Scope:** Scorecard references all critical tests, legal approvals and rollback drills
- **Specific acceptance:** Implementation meets MHP-0190 AC1 and produces a reviewable diff at docs/release/RELEASE_SCORECARD.md
- **Hard prerequisites:** MHP-0189
- **Target paths (planned):** docs/release/RELEASE_SCORECARD.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0380 — Test and document prepare release verification scorecard
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0190-POS, T-MHP-0190-NEG and T-MHP-0190-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0379
- **Target paths (planned):** docs/release/RELEASE_SCORECARD.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
