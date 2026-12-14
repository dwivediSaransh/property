# MHP-0191 — bounded existing microtasks

**Story:** Catalog registration-market data sources  
**Parent epic:** EP-38  
**Dependencies:** MHP-0007;MHP-0109  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0381 — Catalog registration-market data sources: Implement the smallest typed artifact
- **Scope:** Implement the smallest typed artifact at `docs/data/REGISTRATION_SOURCE_INVENTORY.md` for `DataSourceCapability`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0191; negative/authorization cases; reviewed as task step 1.
- **Hard prerequisites:** MHP-0191
- **Target paths (planned):** docs/data/REGISTRATION_SOURCE_INVENTORY.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0382 — Catalog registration-market data sources: Add and run focused tests; prepare handoff
- **Scope:** Add and run focused tests; prepare handoff at `docs/data/REGISTRATION_SOURCE_INVENTORY.md` for `DataSourceCapability`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0191; negative/authorization cases; reviewed as task step 2.
- **Hard prerequisites:** MHT-0381
- **Target paths (planned):** docs/data/REGISTRATION_SOURCE_INVENTORY.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
