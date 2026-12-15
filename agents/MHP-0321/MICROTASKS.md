# MHP-0321 — bounded existing microtasks

**Story:** Compute mean, median, P25/P75 and sample count  
**Parent epic:** EP-56  
**Dependencies:** MHP-0320;MHP-0317  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0641 — Implement compute mean, median, p25/p75 and sample count
- **Scope:** Implement contract/validation in src/api/Features/Market/Analytics/PriceStatsCalculator.cs
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0320;MHP-0317
- **Target paths (planned):** src/api/Features/Market/Analytics/PriceStatsCalculator.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0642 — Test and document compute mean, median, p25/p75 and sample count
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0641
- **Target paths (planned):** src/api/Features/Market/Analytics/PriceStatsCalculator.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
