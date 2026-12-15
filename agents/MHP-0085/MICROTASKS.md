# MHP-0085 — bounded existing microtasks

**Story:** Build appointment calendar view  
**Parent epic:** EP-16  
**Dependencies:** MHP-0084  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0169 — Implement build appointment calendar view
- **Scope:** UI shows local time with explicit time zone and states
- **Specific acceptance:** Implementation meets MHP-0085 AC1 and produces a reviewable diff at apps/web/src/features/visits/VisitCalendar.tsx
- **Hard prerequisites:** MHP-0084
- **Target paths (planned):** apps/web/src/features/visits/VisitCalendar.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0170 — Test and document build appointment calendar view
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0085-POS, T-MHP-0085-NEG and T-MHP-0085-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0169
- **Target paths (planned):** apps/web/src/features/visits/VisitCalendar.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
