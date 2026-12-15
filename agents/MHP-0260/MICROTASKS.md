# MHP-0260 — bounded existing microtasks

**Story:** Create typed multi-locality filter URL codec  
**Parent epic:** EP-46  
**Dependencies:** MHP-0259  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0519 — Implement create typed multi-locality filter url codec
- **Scope:** Zod-style pure schema; normalize INR and sq ft/sq m/acre; encode array params stably
- **Specific acceptance:** Task implement: Three localities, survey filters, price/area and property type survive share/back navigation; Bad INR range, mixed units and unknown locality IDs rejected or reset explicitly
- **Hard prerequisites:** MHP-0259
- **Target paths (planned):** apps/web/src/features/search/filterUrlCodec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0520 — Test and document create typed multi-locality filter url codec
- **Scope:** Execute MHP-0260-POS, MHP-0260-NEG, MHP-0260-AUTH and MHP-0260-REPLAY/MHP-0260-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0260-POS; MHP-0260-NEG; MHP-0260-AUTH; MHP-0260-REPLAY; MHP-0260-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0519
- **Target paths (planned):** apps/web/src/features/search/filterUrlCodec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
