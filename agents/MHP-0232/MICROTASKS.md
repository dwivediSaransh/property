# MHP-0232 — bounded existing microtasks

**Story:** Regression test negative trust claims  
**Parent epic:** EP-41  
**Dependencies:** MHP-0231  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0463 — Regression test negative trust claims: Implement the smallest typed artifact
- **Scope:** Implement the smallest typed artifact at `tests/verification/BuyerTrustClaimsTests.cs` for `BuyerTrustClaimsTests`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0232; negative/authorization cases; reviewed as task step 1.
- **Hard prerequisites:** MHP-0232
- **Target paths (planned):** tests/verification/BuyerTrustClaimsTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0464 — Regression test negative trust claims: Add and run focused tests; prepare handoff
- **Scope:** Add and run focused tests; prepare handoff at `tests/verification/BuyerTrustClaimsTests.cs` for `BuyerTrustClaimsTests`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0232; negative/authorization cases; reviewed as task step 2.
- **Hard prerequisites:** MHT-0463
- **Target paths (planned):** tests/verification/BuyerTrustClaimsTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
