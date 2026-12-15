# MHP-0519 — bounded existing microtasks

**Story:** Enforce API authorization for buyer, seller, staff and premium  
**Parent epic:** EP-84  
**Dependencies:** MHP-0518;MHP-0029  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-1037 — Implement contract and UI/API code for MHP-0519
- **Scope:** Code only approved paths from MHP-0519 agent IMPLEMENTATION.md; add typed state, resolver hook, loader and error handling.
- **Specific acceptance:** Success: correctly typed state->API->server->response->render; Invalid: field error; Denied: no sensitive data; Offline: retry; Source: coverage-aware.
- **Hard prerequisites:** MHP-0519
- **Target paths (planned):** apps/mobile/src/features/...; apps/web/src/features/...; services/api/Features/...; tests/integration/...
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-1038 — Execute tests and evidence review for MHP-0519
- **Scope:** Test success, validation failure, forbidden access, empty/source-unavailable, retry/offline, and 390/1440 screenshots for MHP-0519.
- **Specific acceptance:** Success: correctly typed state->API->server->response->render; Invalid: field error; Denied: no sensitive data; Offline: retry; Source: coverage-aware.
- **Hard prerequisites:** MHT-1037
- **Target paths (planned):** apps/mobile/src/features/...; apps/web/src/features/...; services/api/Features/...; tests/integration/...
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
