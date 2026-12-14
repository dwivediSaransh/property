# MHP-0139 — bounded existing microtasks

**Story:** Build flagged listing queue  
**Parent epic:** EP-27  
**Dependencies:** MHP-0137;MHP-0138  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0277 — Implement build flagged listing queue
- **Scope:** Reviewer can dismiss or escalate with documented reason
- **Specific acceptance:** Implementation meets MHP-0139 AC1 and produces a reviewable diff at apps/web/src/features/admin/FraudSignals.tsx
- **Hard prerequisites:** MHP-0137;MHP-0138
- **Target paths (planned):** apps/web/src/features/admin/FraudSignals.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0278 — Test and document build flagged listing queue
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0139-POS, T-MHP-0139-NEG and T-MHP-0139-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0277
- **Target paths (planned):** apps/web/src/features/admin/FraudSignals.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
