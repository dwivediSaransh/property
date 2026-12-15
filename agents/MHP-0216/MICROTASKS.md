# MHP-0216 — bounded existing microtasks

**Story:** Build zero-document seller listing wizard on web  
**Parent epic:** EP-40  
**Dependencies:** MHP-0215;MHP-0034;MHP-0050;MHP-0439  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0431 — Build five-step seller listing wizard web: Implement the smallest typed artifact
- **Scope:** Implement the smallest typed artifact at `apps/web/src/features/seller/SellerWizard.tsx` for `SellerWizard`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0216; negative/authorization cases; reviewed as task step 1.
- **Hard prerequisites:** MHP-0216
- **Target paths (planned):** apps/web/src/features/seller/SellerWizard.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0432 — Build five-step seller listing wizard web: Add and run focused tests; prepare handoff
- **Scope:** Add and run focused tests; prepare handoff at `apps/web/src/features/seller/SellerWizard.tsx` for `SellerWizard`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0216; negative/authorization cases; reviewed as task step 2.
- **Hard prerequisites:** MHT-0431
- **Target paths (planned):** apps/web/src/features/seller/SellerWizard.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
