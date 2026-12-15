# MHP-0010 — bounded existing microtasks

**Story:** Record unresolved access decisions  
**Parent epic:** EP-01  
**Dependencies:** MHP-0009  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0019 — Implement record unresolved access decisions
- **Scope:** Unknown government API and scraping permissions stay Not Approved with owner
- **Specific acceptance:** Implementation meets MHP-0010 AC1 and produces a reviewable diff at docs/legal/DATA_ACCESS_DECISIONS.csv
- **Hard prerequisites:** MHP-0009
- **Target paths (planned):** docs/legal/DATA_ACCESS_DECISIONS.csv
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0020 — Test and document record unresolved access decisions
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0010-POS, T-MHP-0010-NEG and T-MHP-0010-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0019
- **Target paths (planned):** docs/legal/DATA_ACCESS_DECISIONS.csv
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
