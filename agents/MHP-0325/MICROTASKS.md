# MHP-0325 — bounded existing microtasks

**Story:** Create stable locality and SRO jurisdiction mapping  
**Parent epic:** EP-57  
**Dependencies:** MHP-0313;MHP-0311;MHP-0253  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0649 — Implement create stable locality and sro jurisdiction mapping
- **Scope:** Implement contract/validation in src/api/Domain/MarketData/MarketGeography.cs
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0313;MHP-0311;MHP-0253
- **Target paths (planned):** src/api/Domain/MarketData/MarketGeography.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0650 — Test and document create stable locality and sro jurisdiction mapping
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0649
- **Target paths (planned):** src/api/Domain/MarketData/MarketGeography.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
