# MHP-0351 — bounded existing microtasks

**Story:** Create coverage SLA, refresh and incident dashboard  
**Parent epic:** EP-61  
**Dependencies:** MHP-0318;MHP-0330;MHP-0348  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0701 — Implement create coverage sla, refresh and incident dashboard
- **Scope:** Implement contract/validation in docs/runbooks/MARKET_DATA_OPERATIONS.md
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0318;MHP-0330;MHP-0348
- **Target paths (planned):** docs/runbooks/MARKET_DATA_OPERATIONS.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0702 — Test and document create coverage sla, refresh and incident dashboard
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0701
- **Target paths (planned):** docs/runbooks/MARKET_DATA_OPERATIONS.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
