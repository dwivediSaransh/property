# MHP-0031 — bounded existing microtasks

**Story:** Create seller capacity catalog  
**Parent epic:** EP-06  
**Dependencies:** MHP-0010;MHP-0025;MHP-0030;MHP-0175  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0061 — Implement create seller capacity catalog
- **Scope:** Capacity enumerates owner, co-owner, authorized agent, broker and promoter
- **Specific acceptance:** Implementation meets MHP-0031 AC1 and produces a reviewable diff at services/api/Modules/Seller/SellerCapacity.cs
- **Hard prerequisites:** MHP-0010;MHP-0025;MHP-0030;MHP-0175
- **Target paths (planned):** services/api/Modules/Seller/SellerCapacity.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0062 — Test and document create seller capacity catalog
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0031-POS, T-MHP-0031-NEG and T-MHP-0031-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0061
- **Target paths (planned):** services/api/Modules/Seller/SellerCapacity.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
