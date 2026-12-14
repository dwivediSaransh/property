# MHP-0009 — bounded existing microtasks

**Story:** Draft reviewer qualification policy  
**Parent epic:** EP-01  
**Dependencies:** MHP-0007;MHP-0008  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0017 — Implement draft reviewer qualification policy
- **Scope:** Qualified-reviewer policy distinguishes clerical checks from legal opinions
- **Specific acceptance:** Implementation meets MHP-0009 AC1 and produces a reviewable diff at docs/legal/REVIEWER_AUTHORITY.md
- **Hard prerequisites:** MHP-0007;MHP-0008
- **Target paths (planned):** docs/legal/REVIEWER_AUTHORITY.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0018 — Test and document draft reviewer qualification policy
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0009-POS, T-MHP-0009-NEG and T-MHP-0009-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0017
- **Target paths (planned):** docs/legal/REVIEWER_AUTHORITY.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
