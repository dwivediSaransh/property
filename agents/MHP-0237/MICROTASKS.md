# MHP-0237 — bounded existing microtasks

**Story:** Define nonbinding offer and negotiation record  
**Parent epic:** EP-42  
**Dependencies:** MHP-0236;MHP-0127  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0473 — Define nonbinding offer and negotiation record: Implement the smallest typed artifact
- **Scope:** Implement the smallest typed artifact at `services/offers/BuyerOffer.cs` for `BuyerOffer`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0237; negative/authorization cases; reviewed as task step 1.
- **Hard prerequisites:** MHP-0237
- **Target paths (planned):** services/offers/BuyerOffer.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0474 — Define nonbinding offer and negotiation record: Add and run focused tests; prepare handoff
- **Scope:** Add and run focused tests; prepare handoff at `services/offers/BuyerOffer.cs` for `BuyerOffer`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0237; negative/authorization cases; reviewed as task step 2.
- **Hard prerequisites:** MHT-0473
- **Target paths (planned):** services/offers/BuyerOffer.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
