# MHP-0322 — bounded existing microtasks

**Story:** Rank nearby comparable registrations with size/date checks  
**Parent epic:** EP-56  
**Dependencies:** MHP-0321;MHP-0204  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0643 — Implement rank nearby comparable registrations with size/date checks
- **Scope:** Implement contract/validation in src/api/Features/Market/Analytics/ComparableSelector.cs
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0321;MHP-0204
- **Target paths (planned):** src/api/Features/Market/Analytics/ComparableSelector.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0644 — Test and document rank nearby comparable registrations with size/date checks
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0643
- **Target paths (planned):** src/api/Features/Market/Analytics/ComparableSelector.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
