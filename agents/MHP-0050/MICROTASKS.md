# MHP-0050 — bounded existing microtasks

**Story:** Render schema-driven listing form  
**Parent epic:** EP-09  
**Dependencies:** MHP-0049  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0099 — Implement render schema-driven listing form
- **Scope:** Web renderer switches fields by category and form version
- **Specific acceptance:** Implementation meets MHP-0050 AC1 and produces a reviewable diff at apps/web/src/features/listing/DynamicListingForm.tsx
- **Hard prerequisites:** MHP-0049
- **Target paths (planned):** apps/web/src/features/listing/DynamicListingForm.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0100 — Test and document render schema-driven listing form
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0050-POS, T-MHP-0050-NEG and T-MHP-0050-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0099
- **Target paths (planned):** apps/web/src/features/listing/DynamicListingForm.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
