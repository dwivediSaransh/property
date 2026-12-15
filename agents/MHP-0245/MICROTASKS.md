# MHP-0245 — bounded existing microtasks

**Story:** Build reliable outbox relay for listing and lead events  
**Parent epic:** EP-43  
**Dependencies:** MHP-0244  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0489 — Implement build reliable outbox relay for listing and lead events
- **Scope:** Write transactionally; lease due rows; retry with backoff; dead-letter after bounded attempts; tag trace IDs
- **Specific acceptance:** Task implement: Persist domain mutation and outbox atomically, process at least once with idempotent consumers; Worker crash and poison message cannot drop or silently publish duplicate side effects
- **Hard prerequisites:** MHP-0244
- **Target paths (planned):** services/api/Infrastructure/Outbox/OutboxWorker.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0490 — Test and document build reliable outbox relay for listing and lead events
- **Scope:** Execute MHP-0245-POS, MHP-0245-NEG, MHP-0245-AUTH and MHP-0245-REPLAY/MHP-0245-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0245-POS; MHP-0245-NEG; MHP-0245-AUTH; MHP-0245-REPLAY; MHP-0245-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0489
- **Target paths (planned):** services/api/Infrastructure/Outbox/OutboxWorker.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
