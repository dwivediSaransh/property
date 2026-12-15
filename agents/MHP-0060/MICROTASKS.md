# MHP-0060 — bounded existing microtasks

**Story:** Build map pin picker component  
**Parent epic:** EP-11  
**Dependencies:** MHP-0059  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0119 — Implement build map pin picker component
- **Scope:** Picker supports manual pin, fallback and location-permission denial
- **Specific acceptance:** Implementation meets MHP-0060 AC1 and produces a reviewable diff at apps/web/src/features/geo/PropertyMapPicker.tsx
- **Hard prerequisites:** MHP-0059
- **Target paths (planned):** apps/web/src/features/geo/PropertyMapPicker.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0120 — Test and document build map pin picker component
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0060-POS, T-MHP-0060-NEG and T-MHP-0060-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0119
- **Target paths (planned):** apps/web/src/features/geo/PropertyMapPicker.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
