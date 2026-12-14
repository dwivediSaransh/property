# MHP-0213 — bounded existing microtasks

**Story:** Implement category-aware filter panel  
**Parent epic:** EP-40  
**Dependencies:** MHP-0212  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0425 — Implement category-aware filter panel: Implement the smallest typed artifact
- **Scope:** Implement the smallest typed artifact at `apps/web/src/features/search/PropertyFilterPanel.tsx` for `PropertyFilter`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0213; negative/authorization cases; reviewed as task step 1.
- **Hard prerequisites:** MHP-0213
- **Target paths (planned):** apps/web/src/features/search/PropertyFilterPanel.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0426 — Implement category-aware filter panel: Add and run focused tests; prepare handoff
- **Scope:** Add and run focused tests; prepare handoff at `apps/web/src/features/search/PropertyFilterPanel.tsx` for `PropertyFilter`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0213; negative/authorization cases; reviewed as task step 2.
- **Hard prerequisites:** MHT-0425
- **Target paths (planned):** apps/web/src/features/search/PropertyFilterPanel.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
