# MHP-0073 — bounded existing microtasks

**Story:** Create interest acknowledgement mutation  
**Parent epic:** EP-14  
**Dependencies:** MHP-0071  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0145 — Implement create interest acknowledgement mutation
- **Scope:** Seller can accept or decline buyer interest with idempotency
- **Specific acceptance:** Implementation meets MHP-0073 AC1 and produces a reviewable diff at services/api/Modules/Matching/AcknowledgeInterest.cs
- **Hard prerequisites:** MHP-0071
- **Target paths (planned):** services/api/Modules/Matching/AcknowledgeInterest.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0146 — Test and document create interest acknowledgement mutation
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0073-POS, T-MHP-0073-NEG and T-MHP-0073-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0145
- **Target paths (planned):** services/api/Modules/Matching/AcknowledgeInterest.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
