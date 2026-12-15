# MHP-0313 — bounded existing microtasks

**Story:** Create typed registered transaction storage  
**Parent epic:** EP-55  
**Dependencies:** MHP-0310;MHP-0196  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0625 — Implement create typed registered transaction storage
- **Scope:** Implement contract/validation in src/api/Infrastructure/Persistence/Migrations/AddMarketRecords.cs
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0310;MHP-0196
- **Target paths (planned):** src/api/Infrastructure/Persistence/Migrations/AddMarketRecords.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0626 — Test and document create typed registered transaction storage
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0625
- **Target paths (planned):** src/api/Infrastructure/Persistence/Migrations/AddMarketRecords.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
