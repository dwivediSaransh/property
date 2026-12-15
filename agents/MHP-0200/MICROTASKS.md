# MHP-0200 — bounded existing microtasks

**Story:** Publish honest data availability matrix  
**Parent epic:** EP-38  
**Dependencies:** MHP-0199  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0399 — Publish honest data availability matrix: Implement the smallest typed artifact
- **Scope:** Implement the smallest typed artifact at `docs/data/MARKET_DATA_AVAILABILITY.md` for `MarketCoverageMatrix`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0200; negative/authorization cases; reviewed as task step 1.
- **Hard prerequisites:** MHP-0200
- **Target paths (planned):** docs/data/MARKET_DATA_AVAILABILITY.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0400 — Publish honest data availability matrix: Add and run focused tests; prepare handoff
- **Scope:** Add and run focused tests; prepare handoff at `docs/data/MARKET_DATA_AVAILABILITY.md` for `MarketCoverageMatrix`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0200; negative/authorization cases; reviewed as task step 2.
- **Hard prerequisites:** MHT-0399
- **Target paths (planned):** docs/data/MARKET_DATA_AVAILABILITY.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
