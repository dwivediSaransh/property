# MHP-0252 — bounded existing microtasks

**Story:** Run draft-to-live-to-withdraw API/web integration tests  
**Parent epic:** EP-44  
**Dependencies:** MHP-0251;MHP-0246  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0503 — Implement run draft-to-live-to-withdraw api/web integration tests
- **Scope:** Use deterministic fixtures, fake index event channel, browser scenario and API assertions
- **Specific acceptance:** Task implement: Prove visible public listing after review and invisible after withdraw on web search and GraphQL; Indexed version lag, queued duplicate event and unauthorized publish fail cleanly
- **Hard prerequisites:** MHP-0251;MHP-0246
- **Target paths (planned):** tests/e2e/ListingPublishSearch.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0504 — Test and document run draft-to-live-to-withdraw api/web integration tests
- **Scope:** Execute MHP-0252-POS, MHP-0252-NEG, MHP-0252-AUTH and MHP-0252-REPLAY/MHP-0252-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0252-POS; MHP-0252-NEG; MHP-0252-AUTH; MHP-0252-REPLAY; MHP-0252-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0503
- **Target paths (planned):** tests/e2e/ListingPublishSearch.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
