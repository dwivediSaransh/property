# MHP-0074 — bounded existing microtasks

**Story:** Add buyer match inbox query  
**Parent epic:** EP-14  
**Dependencies:** MHP-0072;MHP-0073  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0147 — Implement add buyer match inbox query
- **Scope:** Buyer sees only own permitted lead states
- **Specific acceptance:** Implementation meets MHP-0074 AC1 and produces a reviewable diff at services/api/Modules/Matching/BuyerMatches.cs
- **Hard prerequisites:** MHP-0072;MHP-0073
- **Target paths (planned):** services/api/Modules/Matching/BuyerMatches.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0148 — Test and document add buyer match inbox query
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0074-POS, T-MHP-0074-NEG and T-MHP-0074-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0147
- **Target paths (planned):** services/api/Modules/Matching/BuyerMatches.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
