# MHP-0202 — bounded existing microtasks

**Story:** Filter transfers that are not market sales  
**Parent epic:** EP-39  
**Dependencies:** MHP-0201  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0403 — Filter transfers that are not market sales: Implement the smallest typed artifact
- **Scope:** Implement the smallest typed artifact at `services/market/SaleClassifier.cs` for `SaleClassifier`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0202; negative/authorization cases; reviewed as task step 1.
- **Hard prerequisites:** MHP-0202
- **Target paths (planned):** services/market/SaleClassifier.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0404 — Filter transfers that are not market sales: Add and run focused tests; prepare handoff
- **Scope:** Add and run focused tests; prepare handoff at `services/market/SaleClassifier.cs` for `SaleClassifier`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0202; negative/authorization cases; reviewed as task step 2.
- **Hard prerequisites:** MHT-0403
- **Target paths (planned):** services/market/SaleClassifier.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
