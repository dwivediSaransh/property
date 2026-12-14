# MHP-0241 — bounded existing microtasks

**Story:** Create database migration smoke baseline  
**Parent epic:** EP-43  
**Dependencies:** MHP-0042;MHP-0013  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0481 — Implement create database migration smoke baseline
- **Scope:** Use isolated SQL Server test container; apply migrations twice; compare expected constraints and table counts
- **Specific acceptance:** Task implement: Ensure migrations can upgrade an empty and one-version-old database with a deterministic seed; Duplicate migration or incompatible SQL schema is rejected
- **Hard prerequisites:** MHP-0042;MHP-0013
- **Target paths (planned):** services/api/tests/DatabaseMigrationSmokeTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0482 — Test and document create database migration smoke baseline
- **Scope:** Execute MHP-0241-POS, MHP-0241-NEG, MHP-0241-AUTH and MHP-0241-REPLAY/MHP-0241-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0241-POS; MHP-0241-NEG; MHP-0241-AUTH; MHP-0241-REPLAY; MHP-0241-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0481
- **Target paths (planned):** services/api/tests/DatabaseMigrationSmokeTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
