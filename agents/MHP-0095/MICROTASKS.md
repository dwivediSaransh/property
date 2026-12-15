# MHP-0095 — bounded existing microtasks

**Story:** Compare declared property attributes to staff-sourced RoR  
**Parent epic:** EP-18  
**Dependencies:** MHP-0094  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0189 — Implement build ror evidence comparison screen
- **Scope:** Screen displays seller claim versus source-backed field and discrepancy
- **Specific acceptance:** Implementation meets MHP-0095 AC1 and produces a reviewable diff at apps/web/src/features/verification/RoRComparison.tsx
- **Hard prerequisites:** MHP-0094
- **Target paths (planned):** apps/web/src/features/verification/RoRComparison.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0190 — Test and document build ror evidence comparison screen
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0095-POS, T-MHP-0095-NEG and T-MHP-0095-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0189
- **Target paths (planned):** apps/web/src/features/verification/RoRComparison.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
