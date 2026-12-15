# MHP-0034 — bounded existing microtasks

**Story:** Save self-declared seller role without documentary gate  
**Parent epic:** EP-06  
**Dependencies:** MHP-0032;MHP-0033;MHP-0427  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0067 — Implement implement seller profile mutation
- **Scope:** Owner can save draft and submit capacity-specific profile
- **Specific acceptance:** Implementation meets MHP-0034 AC1 and produces a reviewable diff at services/api/Modules/Seller/SaveSellerProfileMutation.cs
- **Hard prerequisites:** MHP-0032;MHP-0033
- **Target paths (planned):** services/api/Modules/Seller/SaveSellerProfileMutation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0068 — Test and document implement seller profile mutation
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0034-POS, T-MHP-0034-NEG and T-MHP-0034-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0067
- **Target paths (planned):** services/api/Modules/Seller/SaveSellerProfileMutation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
