# MHP-0265 — bounded existing microtasks

**Story:** Route roles without legal document upload demands  
**Parent epic:** EP-47  
**Dependencies:** MHP-0034;MHP-0050;MHP-0233;MHP-0439  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0529 — Implement create owner-agent-developer role routing and copy
- **Scope:** Use role policy schema, step indicator and resumable draft token
- **Specific acceptance:** Task implement: Role routes display required evidence checklist and honest marketing claims; Invalid role selection or expired session fails without data loss
- **Hard prerequisites:** MHP-0034;MHP-0050;MHP-0233
- **Target paths (planned):** apps/web/src/features/seller/SellerRoleEntry.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0530 — Test and document create owner-agent-developer role routing and copy
- **Scope:** Execute MHP-0265-POS, MHP-0265-NEG, MHP-0265-AUTH and MHP-0265-REPLAY/MHP-0265-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0265-POS; MHP-0265-NEG; MHP-0265-AUTH; MHP-0265-REPLAY; MHP-0265-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0529
- **Target paths (planned):** apps/web/src/features/seller/SellerRoleEntry.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
