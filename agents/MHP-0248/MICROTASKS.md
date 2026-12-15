# MHP-0248 — bounded existing microtasks

**Story:** Make publish mutation atomic with idempotent event  
**Parent epic:** EP-44  
**Dependencies:** MHP-0247;MHP-0244;MHP-0245  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0495 — Implement make publish mutation atomic with idempotent event
- **Scope:** Validate role, version, eligibility, state transition; save with outbox and audit
- **Specific acceptance:** Task implement: Publish only validated version and write outbox event in same transaction; Concurrent stale update returns conflict; no partial publication
- **Hard prerequisites:** MHP-0247;MHP-0244;MHP-0245
- **Target paths (planned):** services/api/GraphQL/Listings/PublishListingMutation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0496 — Test and document make publish mutation atomic with idempotent event
- **Scope:** Execute MHP-0248-POS, MHP-0248-NEG, MHP-0248-AUTH and MHP-0248-REPLAY/MHP-0248-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0248-POS; MHP-0248-NEG; MHP-0248-AUTH; MHP-0248-REPLAY; MHP-0248-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0495
- **Target paths (planned):** services/api/GraphQL/Listings/PublishListingMutation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
