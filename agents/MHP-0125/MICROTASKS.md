# MHP-0125 — bounded existing microtasks

**Story:** Build casework queue UI  
**Parent epic:** EP-24  
**Dependencies:** MHP-0124  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0249 — Implement build casework queue ui
- **Scope:** Queue filters by assignment, SLA, evidence state and blockers
- **Specific acceptance:** Implementation meets MHP-0125 AC1 and produces a reviewable diff at apps/web/src/features/verification/CaseQueue.tsx
- **Hard prerequisites:** MHP-0124
- **Target paths (planned):** apps/web/src/features/verification/CaseQueue.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0250 — Test and document build casework queue ui
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0125-POS, T-MHP-0125-NEG and T-MHP-0125-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0249
- **Target paths (planned):** apps/web/src/features/verification/CaseQueue.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
