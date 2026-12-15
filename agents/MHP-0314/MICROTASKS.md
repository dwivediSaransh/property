# MHP-0314 — bounded existing microtasks

**Story:** Create idempotent licensed CSV import batch  
**Parent epic:** EP-55  
**Dependencies:** MHP-0313;MHP-0308;MHP-0278  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0627 — Implement create idempotent licensed csv import batch
- **Scope:** Implement contract/validation in src/api/Features/Market/Import/BatchImporter.cs
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0313;MHP-0308;MHP-0278
- **Target paths (planned):** src/api/Features/Market/Import/BatchImporter.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0628 — Test and document create idempotent licensed csv import batch
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0627
- **Target paths (planned):** src/api/Features/Market/Import/BatchImporter.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
