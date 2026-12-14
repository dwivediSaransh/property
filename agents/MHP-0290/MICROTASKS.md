# MHP-0290 — bounded existing microtasks

**Story:** Create idempotent lead capture and consent ledger  
**Parent epic:** EP-51  
**Dependencies:** MHP-0289  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0579 — Implement create idempotent lead capture and consent ledger
- **Scope:** Unique key; save lead and consent receipt + outbox event transactionally
- **Specific acceptance:** Task implement: Single buyer action creates one lead despite retries; Same idempotency key with altered payload conflicts
- **Hard prerequisites:** MHP-0289
- **Target paths (planned):** services/api/Domain/Leads/LeadRequest.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0580 — Test and document create idempotent lead capture and consent ledger
- **Scope:** Execute MHP-0290-POS, MHP-0290-NEG, MHP-0290-AUTH and MHP-0290-REPLAY/MHP-0290-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0290-POS; MHP-0290-NEG; MHP-0290-AUTH; MHP-0290-REPLAY; MHP-0290-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0579
- **Target paths (planned):** services/api/Domain/Leads/LeadRequest.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
