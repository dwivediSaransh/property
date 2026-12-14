# MHP-0180 — bounded existing microtasks

**Story:** Create go/no-go test report template  
**Parent epic:** EP-35  
**Dependencies:** MHP-0179  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0359 — Implement create go/no-go test report template
- **Scope:** Report records scenario, outcome, evidence, defects and owner
- **Specific acceptance:** Implementation meets MHP-0180 AC1 and produces a reviewable diff at docs/qa/RELEASE_TEST_REPORT.md
- **Hard prerequisites:** MHP-0179
- **Target paths (planned):** docs/qa/RELEASE_TEST_REPORT.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0360 — Test and document create go/no-go test report template
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0180-POS, T-MHP-0180-NEG and T-MHP-0180-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0359
- **Target paths (planned):** docs/qa/RELEASE_TEST_REPORT.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
