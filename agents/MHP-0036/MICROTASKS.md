# MHP-0036 — bounded existing microtasks

**Story:** Define buyer intent model  
**Parent epic:** EP-07  
**Dependencies:** MHP-0025;MHP-0030;MHP-0175  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0071 — Implement define buyer intent model
- **Scope:** Intent stores purpose, budget range, size, property type and location choices
- **Specific acceptance:** Implementation meets MHP-0036 AC1 and produces a reviewable diff at services/api/Modules/Buyer/BuyerIntent.cs
- **Hard prerequisites:** MHP-0025;MHP-0030;MHP-0175
- **Target paths (planned):** services/api/Modules/Buyer/BuyerIntent.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0072 — Test and document define buyer intent model
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0036-POS, T-MHP-0036-NEG and T-MHP-0036-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0071
- **Target paths (planned):** services/api/Modules/Buyer/BuyerIntent.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
