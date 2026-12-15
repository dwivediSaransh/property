# MHP-0303 — bounded existing microtasks

**Story:** Test database restore, outbox replay and operational rollback  
**Parent epic:** EP-53  
**Dependencies:** MHP-0302  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0605 — Implement test database restore, outbox replay and operational rollback
- **Scope:** Restore SQL copy; replay events idempotently; verify row counts and secret rotation
- **Specific acceptance:** Task implement: Demonstrate supported RPO/RTO and no duplicate leads after replay; Backup corruption and failed restore block launch
- **Hard prerequisites:** MHP-0302
- **Target paths (planned):** infra/runbooks/restore-replay-drill.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0606 — Test and document test database restore, outbox replay and operational rollback
- **Scope:** Execute MHP-0303-POS, MHP-0303-NEG, MHP-0303-AUTH and MHP-0303-REPLAY/MHP-0303-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0303-POS; MHP-0303-NEG; MHP-0303-AUTH; MHP-0303-REPLAY; MHP-0303-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0605
- **Target paths (planned):** infra/runbooks/restore-replay-drill.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
