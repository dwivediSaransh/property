# MHP-0251 — bounded existing microtasks

**Story:** Implement safe listing edit and unpublish flow  
**Parent epic:** EP-44  
**Dependencies:** MHP-0250  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0501 — Implement implement safe listing edit and unpublish flow
- **Scope:** Check allowed transitions; commit rowversion; dispatch tombstone outbox; preserve audit history
- **Specific acceptance:** Task implement: Authorized seller can edit; withdrawal removes public discovery and existing bookmark routes safely; Lost update or partial bulk media change returns conflict
- **Hard prerequisites:** MHP-0250
- **Target paths (planned):** services/api/GraphQL/Listings/UpdateAndWithdrawMutations.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0502 — Test and document implement safe listing edit and unpublish flow
- **Scope:** Execute MHP-0251-POS, MHP-0251-NEG, MHP-0251-AUTH and MHP-0251-REPLAY/MHP-0251-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0251-POS; MHP-0251-NEG; MHP-0251-AUTH; MHP-0251-REPLAY; MHP-0251-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0501
- **Target paths (planned):** services/api/GraphQL/Listings/UpdateAndWithdrawMutations.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
