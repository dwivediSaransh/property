# MHP-0263 — bounded existing microtasks

**Story:** Implement accessible saved search and recently viewed states  
**Parent epic:** EP-46  
**Dependencies:** MHP-0262  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0525 — Implement implement accessible saved search and recently viewed states
- **Scope:** Optimistic UI with server rollback; keyboard announce; preserve filter URL
- **Specific acceptance:** Task implement: Signed-in buyers save/change searches and return from details seamlessly; Guest saves only local temporary intent or is prompted to log in
- **Hard prerequisites:** MHP-0262
- **Target paths (planned):** apps/web/src/features/search/SavedSearchPanel.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0526 — Test and document implement accessible saved search and recently viewed states
- **Scope:** Execute MHP-0263-POS, MHP-0263-NEG, MHP-0263-AUTH and MHP-0263-REPLAY/MHP-0263-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0263-POS; MHP-0263-NEG; MHP-0263-AUTH; MHP-0263-REPLAY; MHP-0263-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0525
- **Target paths (planned):** apps/web/src/features/search/SavedSearchPanel.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
