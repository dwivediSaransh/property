# MHP-0068 — bounded existing microtasks

**Story:** Create swipe deck web component  
**Parent epic:** EP-13  
**Dependencies:** MHP-0066  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0135 — Implement create swipe deck web component
- **Scope:** Card deck supports keyboard and button equivalents for swipe gestures
- **Specific acceptance:** Implementation meets MHP-0068 AC1 and produces a reviewable diff at apps/web/src/features/discovery/SwipeDeck.tsx
- **Hard prerequisites:** MHP-0066
- **Target paths (planned):** apps/web/src/features/discovery/SwipeDeck.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0136 — Test and document create swipe deck web component
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0068-POS, T-MHP-0068-NEG and T-MHP-0068-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0135
- **Target paths (planned):** apps/web/src/features/discovery/SwipeDeck.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
