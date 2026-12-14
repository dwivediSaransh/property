# MHP-0075 — bounded existing microtasks

**Story:** Build lead dashboard panel  
**Parent epic:** EP-14  
**Dependencies:** MHP-0074  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0149 — Implement build lead dashboard panel
- **Scope:** Dashboard groups new, accepted and declined lead states
- **Specific acceptance:** Implementation meets MHP-0075 AC1 and produces a reviewable diff at apps/web/src/features/matching/LeadDashboard.tsx
- **Hard prerequisites:** MHP-0074
- **Target paths (planned):** apps/web/src/features/matching/LeadDashboard.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0150 — Test and document build lead dashboard panel
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0075-POS, T-MHP-0075-NEG and T-MHP-0075-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0149
- **Target paths (planned):** apps/web/src/features/matching/LeadDashboard.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
