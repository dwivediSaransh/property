# MHP-0224 — bounded existing microtasks

**Story:** Model independently assessed component statuses  
**Parent epic:** EP-41  
**Dependencies:** MHP-0223;MHP-0437  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0447 — Model evidence-checked component statuses: Implement the smallest typed artifact
- **Scope:** Implement the smallest typed artifact at `services/verification/VerificationComponents.cs` for `VerificationComponents`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0224; negative/authorization cases; reviewed as task step 1.
- **Hard prerequisites:** MHP-0224
- **Target paths (planned):** services/verification/VerificationComponents.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0448 — Model evidence-checked component statuses: Add and run focused tests; prepare handoff
- **Scope:** Add and run focused tests; prepare handoff at `services/verification/VerificationComponents.cs` for `VerificationComponents`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0224; negative/authorization cases; reviewed as task step 2.
- **Hard prerequisites:** MHT-0447
- **Target paths (planned):** services/verification/VerificationComponents.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
