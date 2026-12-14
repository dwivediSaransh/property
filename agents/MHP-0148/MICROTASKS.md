# MHP-0148 — bounded existing microtasks

**Story:** Implement accessible form feedback  
**Parent epic:** EP-29  
**Dependencies:** MHP-0146  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0295 — Implement implement accessible form feedback
- **Scope:** Form errors link to field IDs and announce via accessible status
- **Specific acceptance:** Implementation meets MHP-0148 AC1 and produces a reviewable diff at apps/web/src/components/forms/AccessibleError.tsx
- **Hard prerequisites:** MHP-0146
- **Target paths (planned):** apps/web/src/components/forms/AccessibleError.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0296 — Test and document implement accessible form feedback
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0148-POS, T-MHP-0148-NEG and T-MHP-0148-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0295
- **Target paths (planned):** apps/web/src/components/forms/AccessibleError.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
