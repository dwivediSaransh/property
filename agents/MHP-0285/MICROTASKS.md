# MHP-0285 — bounded existing microtasks

**Story:** Mobile listing wizard requires no legal-document uploads  
**Parent epic:** EP-50  
**Dependencies:** MHP-0284;MHP-0439  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0569 — Implement create mobile seller listing wizard and photo upload
- **Scope:** Serialize local encrypted draft metadata; retry presigned upload; no raw docs in telemetry
- **Specific acceptance:** Task implement: Owner/agent/developer have adaptive steps and can resume after app restart; Failed upload and role switch do not lose verified completed steps
- **Hard prerequisites:** MHP-0284
- **Target paths (planned):** apps/mobile/src/features/sell/SellPropertyWizard.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0570 — Test and document create mobile seller listing wizard and photo upload
- **Scope:** Execute MHP-0285-POS, MHP-0285-NEG, MHP-0285-AUTH and MHP-0285-REPLAY/MHP-0285-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0285-POS; MHP-0285-NEG; MHP-0285-AUTH; MHP-0285-REPLAY; MHP-0285-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0569
- **Target paths (planned):** apps/mobile/src/features/sell/SellPropertyWizard.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
