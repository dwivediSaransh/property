# MHP-0292 — bounded existing microtasks

**Story:** Connect visit booking to seller confirmed availability  
**Parent epic:** EP-51  
**Dependencies:** MHP-0291  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0583 — Implement connect visit booking to seller confirmed availability
- **Scope:** Check optimistic slot version in transaction, send idempotent event
- **Specific acceptance:** Task implement: Buyer sees requested, confirmed and cancelled states across both clients; Double booking same slot rejected transactionally
- **Hard prerequisites:** MHP-0291
- **Target paths (planned):** services/api/GraphQL/Visits/ConfirmVisitMutation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0584 — Test and document connect visit booking to seller confirmed availability
- **Scope:** Execute MHP-0292-POS, MHP-0292-NEG, MHP-0292-AUTH and MHP-0292-REPLAY/MHP-0292-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0292-POS; MHP-0292-NEG; MHP-0292-AUTH; MHP-0292-REPLAY; MHP-0292-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0583
- **Target paths (planned):** services/api/GraphQL/Visits/ConfirmVisitMutation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
