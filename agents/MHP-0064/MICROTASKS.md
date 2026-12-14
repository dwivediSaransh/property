# MHP-0064 — bounded existing microtasks

**Story:** Implement cursor pagination  
**Parent epic:** EP-12  
**Dependencies:** MHP-0062;MHP-0063  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0127 — Implement implement cursor pagination
- **Scope:** Cursor pagination has deterministic tie-breaker and max page size
- **Specific acceptance:** Implementation meets MHP-0064 AC1 and produces a reviewable diff at services/api/Modules/Discovery/ListingConnection.cs
- **Hard prerequisites:** MHP-0062;MHP-0063
- **Target paths (planned):** services/api/Modules/Discovery/ListingConnection.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0128 — Test and document implement cursor pagination
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0064-POS, T-MHP-0064-NEG and T-MHP-0064-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0127
- **Target paths (planned):** services/api/Modules/Discovery/ListingConnection.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
