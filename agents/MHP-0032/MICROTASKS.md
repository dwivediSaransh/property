# MHP-0032 — bounded existing microtasks

**Story:** Add seller profile schema  
**Parent epic:** EP-06  
**Dependencies:** MHP-0031  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0063 — Implement add seller profile schema
- **Scope:** Profile stores role and declared authority state linked to account
- **Specific acceptance:** Implementation meets MHP-0032 AC1 and produces a reviewable diff at services/api/Modules/Seller/SellerProfile.cs
- **Hard prerequisites:** MHP-0031
- **Target paths (planned):** services/api/Modules/Seller/SellerProfile.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0064 — Test and document add seller profile schema
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0032-POS, T-MHP-0032-NEG and T-MHP-0032-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0063
- **Target paths (planned):** services/api/Modules/Seller/SellerProfile.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
