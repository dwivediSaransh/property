# MHP-0532 — bounded existing microtasks

**Story:** Run mobile foundation contract, accessibility and offline smoke suite  
**Parent epic:** EP-85  
**Dependencies:** MHP-0524;MHP-0526;MHP-0527;MHP-0528;MHP-0529;MHP-0530;MHP-0531  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-1063 — Implement contract and UI/API code for MHP-0532
- **Scope:** Code only approved paths from MHP-0532 agent IMPLEMENTATION.md; add typed state, resolver hook, loader and error handling.
- **Specific acceptance:** Success: correctly typed state->API->server->response->render; Invalid: field error; Denied: no sensitive data; Offline: retry; Source: coverage-aware.
- **Hard prerequisites:** MHP-0532
- **Target paths (planned):** apps/mobile/src/features/...; apps/web/src/features/...; services/api/Features/...; tests/integration/...
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-1064 — Execute tests and evidence review for MHP-0532
- **Scope:** Test success, validation failure, forbidden access, empty/source-unavailable, retry/offline, and 390/1440 screenshots for MHP-0532.
- **Specific acceptance:** Success: correctly typed state->API->server->response->render; Invalid: field error; Denied: no sensitive data; Offline: retry; Source: coverage-aware.
- **Hard prerequisites:** MHT-1063
- **Target paths (planned):** apps/mobile/src/features/...; apps/web/src/features/...; services/api/Features/...; tests/integration/...
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
