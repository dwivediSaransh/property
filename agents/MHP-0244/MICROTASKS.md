# MHP-0244 — bounded existing microtasks

**Story:** Implement idempotency key and optimistic-write policy  
**Parent epic:** EP-43  
**Dependencies:** MHP-0243  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0487 — Implement implement idempotency key and optimistic-write policy
- **Scope:** Persist unique actor+key+operation; compare hash; check rowversion; return cached safe result on retry
- **Specific acceptance:** Task implement: Prevent duplicate listings, contacts and offers on retry; Same key with different body returns explicit conflict
- **Hard prerequisites:** MHP-0243
- **Target paths (planned):** services/api/Application/Common/IdempotencyGuard.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0488 — Test and document implement idempotency key and optimistic-write policy
- **Scope:** Execute MHP-0244-POS, MHP-0244-NEG, MHP-0244-AUTH and MHP-0244-REPLAY/MHP-0244-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0244-POS; MHP-0244-NEG; MHP-0244-AUTH; MHP-0244-REPLAY; MHP-0244-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0487
- **Target paths (planned):** services/api/Application/Common/IdempotencyGuard.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
