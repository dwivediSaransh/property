# MHP-0129 — bounded existing microtasks

**Story:** Create buyer disclosure view  
**Parent epic:** EP-25  
**Dependencies:** MHP-0127;MHP-0128  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0257 — Implement create buyer disclosure view
- **Scope:** Buyer sees red flags, reviewed evidence and conspicuous non-certification disclaimer
- **Specific acceptance:** Implementation meets MHP-0129 AC1 and produces a reviewable diff at apps/web/src/features/verification/BuyerReportView.tsx
- **Hard prerequisites:** MHP-0127;MHP-0128
- **Target paths (planned):** apps/web/src/features/verification/BuyerReportView.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0258 — Test and document create buyer disclosure view
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0129-POS, T-MHP-0129-NEG and T-MHP-0129-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0257
- **Target paths (planned):** apps/web/src/features/verification/BuyerReportView.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
