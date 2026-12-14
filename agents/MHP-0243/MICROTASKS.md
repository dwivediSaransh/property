# MHP-0243 — bounded existing microtasks

**Story:** Publish shared GraphQL error contract and generated clients  
**Parent epic:** EP-43  
**Dependencies:** MHP-0242  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0485 — Implement publish shared graphql error contract and generated clients
- **Scope:** Add extension error codes; generate TS types with CI drift check; test GraphQL snapshot compatibility
- **Specific acceptance:** Task implement: Web and native clients handle validation, auth, forbidden, stale and unavailable uniformly; GraphQL null or server exception is never displayed as success
- **Hard prerequisites:** MHP-0242
- **Target paths (planned):** contracts/graphql/errors.graphql
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0486 — Test and document publish shared graphql error contract and generated clients
- **Scope:** Execute MHP-0243-POS, MHP-0243-NEG, MHP-0243-AUTH and MHP-0243-REPLAY/MHP-0243-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0243-POS; MHP-0243-NEG; MHP-0243-AUTH; MHP-0243-REPLAY; MHP-0243-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0485
- **Target paths (planned):** contracts/graphql/errors.graphql
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
