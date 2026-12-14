# MHP-0115 — bounded existing microtasks

**Story:** Build dispute review queue  
**Parent epic:** EP-22  
**Dependencies:** MHP-0114  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0229 — Implement build dispute review queue
- **Scope:** Reviewer can escalate potential disputes with cited case records
- **Specific acceptance:** Implementation meets MHP-0115 AC1 and produces a reviewable diff at apps/web/src/features/verification/LitigationReview.tsx
- **Hard prerequisites:** MHP-0114
- **Target paths (planned):** apps/web/src/features/verification/LitigationReview.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0230 — Test and document build dispute review queue
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0115-POS, T-MHP-0115-NEG and T-MHP-0115-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0229
- **Target paths (planned):** apps/web/src/features/verification/LitigationReview.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
