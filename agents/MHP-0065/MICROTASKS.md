# MHP-0065 — bounded existing microtasks

**Story:** Build search and filter UI  
**Parent epic:** EP-12  
**Dependencies:** MHP-0064  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0129 — Implement build search and filter ui
- **Scope:** Results sync filters and map/list URL state
- **Specific acceptance:** Implementation meets MHP-0065 AC1 and produces a reviewable diff at apps/web/src/features/discovery/SearchResults.tsx
- **Hard prerequisites:** MHP-0064
- **Target paths (planned):** apps/web/src/features/discovery/SearchResults.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0130 — Test and document build search and filter ui
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0065-POS, T-MHP-0065-NEG and T-MHP-0065-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0129
- **Target paths (planned):** apps/web/src/features/discovery/SearchResults.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
