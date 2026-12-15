# MHP-0035 — bounded existing microtasks

**Story:** Build zero-document seller profile form  
**Parent epic:** EP-06  
**Dependencies:** MHP-0034;MHP-0427  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0069 — Implement build seller role web form
- **Scope:** Form shows conditional fields and draft/resume state
- **Specific acceptance:** Implementation meets MHP-0035 AC1 and produces a reviewable diff at apps/web/src/features/seller/SellerRoleStep.tsx
- **Hard prerequisites:** MHP-0034
- **Target paths (planned):** apps/web/src/features/seller/SellerRoleStep.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0070 — Test and document build seller role web form
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0035-POS, T-MHP-0035-NEG and T-MHP-0035-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0069
- **Target paths (planned):** apps/web/src/features/seller/SellerRoleStep.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
