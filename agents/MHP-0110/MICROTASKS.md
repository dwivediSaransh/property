# MHP-0110 — bounded existing microtasks

**Story:** Build document chain timeline  
**Parent epic:** EP-21  
**Dependencies:** MHP-0109  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0219 — Implement build document chain timeline
- **Scope:** Timeline displays deeds in date order with conflicting links highlighted
- **Specific acceptance:** Implementation meets MHP-0110 AC1 and produces a reviewable diff at apps/web/src/features/verification/DeedTimeline.tsx
- **Hard prerequisites:** MHP-0109
- **Target paths (planned):** apps/web/src/features/verification/DeedTimeline.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0220 — Test and document build document chain timeline
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0110-POS, T-MHP-0110-NEG and T-MHP-0110-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0219
- **Target paths (planned):** apps/web/src/features/verification/DeedTimeline.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
