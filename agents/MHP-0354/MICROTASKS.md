# MHP-0354 — bounded existing microtasks

**Story:** Implement rollout, refunds and disabled-data recovery procedure  
**Parent epic:** EP-61  
**Dependencies:** MHP-0353;MHP-0348;MHP-0301  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0707 — Implement implement rollout, refunds and disabled-data recovery procedure
- **Scope:** Implement contract/validation in docs/runbooks/PREMIUM_ROLLBACK.md
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0353;MHP-0348;MHP-0301
- **Target paths (planned):** docs/runbooks/PREMIUM_ROLLBACK.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0708 — Test and document implement rollout, refunds and disabled-data recovery procedure
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0707
- **Target paths (planned):** docs/runbooks/PREMIUM_ROLLBACK.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
