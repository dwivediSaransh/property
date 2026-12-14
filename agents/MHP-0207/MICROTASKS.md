# MHP-0207 — bounded existing microtasks

**Story:** Separate asking/ASR/sold rate models  
**Parent epic:** EP-39  
**Dependencies:** MHP-0206  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0413 — Separate asking/ASR/sold rate models: Implement the smallest typed artifact
- **Scope:** Implement the smallest typed artifact at `services/market/PriceMetricType.cs` for `PriceMetricType`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0207; negative/authorization cases; reviewed as task step 1.
- **Hard prerequisites:** MHP-0207
- **Target paths (planned):** services/market/PriceMetricType.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0414 — Separate asking/ASR/sold rate models: Add and run focused tests; prepare handoff
- **Scope:** Add and run focused tests; prepare handoff at `services/market/PriceMetricType.cs` for `PriceMetricType`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0207; negative/authorization cases; reviewed as task step 2.
- **Hard prerequisites:** MHT-0413
- **Target paths (planned):** services/market/PriceMetricType.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
