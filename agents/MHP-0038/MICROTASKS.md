# MHP-0038 — bounded existing microtasks

**Story:** Add save-buyer-intent mutation  
**Parent epic:** EP-07  
**Dependencies:** MHP-0036  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0075 — Implement add save-buyer-intent mutation
- **Scope:** Buyer can save and resume own intent via GraphQL
- **Specific acceptance:** Implementation meets MHP-0038 AC1 and produces a reviewable diff at services/api/Modules/Buyer/SaveBuyerIntentMutation.cs
- **Hard prerequisites:** MHP-0036
- **Target paths (planned):** services/api/Modules/Buyer/SaveBuyerIntentMutation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0076 — Test and document add save-buyer-intent mutation
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0038-POS, T-MHP-0038-NEG and T-MHP-0038-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0075
- **Target paths (planned):** services/api/Modules/Buyer/SaveBuyerIntentMutation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
