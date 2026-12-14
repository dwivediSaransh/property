# MHP-0267 — bounded existing microtasks

**Story:** Create commercial, flat, land, warehouse adaptive steps  
**Parent epic:** EP-47  
**Dependencies:** MHP-0266  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0533 — Implement create commercial, flat, land, warehouse adaptive steps
- **Scope:** Render typed schema with accessible localized validation and preview
- **Specific acceptance:** Task implement: Show plot FSI/NA, flat OC/CC/RERA, warehouse zoning and access fields by class; Hidden optional fields are not silently submitted
- **Hard prerequisites:** MHP-0266
- **Target paths (planned):** apps/web/src/features/seller/PropertyTypeSteps.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0534 — Test and document create commercial, flat, land, warehouse adaptive steps
- **Scope:** Execute MHP-0267-POS, MHP-0267-NEG, MHP-0267-AUTH and MHP-0267-REPLAY/MHP-0267-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0267-POS; MHP-0267-NEG; MHP-0267-AUTH; MHP-0267-REPLAY; MHP-0267-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0533
- **Target paths (planned):** apps/web/src/features/seller/PropertyTypeSteps.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
