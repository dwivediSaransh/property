# MHP-0257 — bounded existing microtasks

**Story:** Implement map/list cluster contract for web and native  
**Parent epic:** EP-45  
**Dependencies:** MHP-0256  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0513 — Implement implement map/list cluster contract for web and native
- **Scope:** Group safe point geometries server-side, include bounds revision and count, support selection by listingId
- **Specific acceptance:** Task implement: Consistent map and list filter counts with no private draft pins; Empty bounds, zoom drift or over-large view returns graceful limit response
- **Hard prerequisites:** MHP-0256
- **Target paths (planned):** contracts/graphql/mapClusters.graphql
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0514 — Test and document implement map/list cluster contract for web and native
- **Scope:** Execute MHP-0257-POS, MHP-0257-NEG, MHP-0257-AUTH and MHP-0257-REPLAY/MHP-0257-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0257-POS; MHP-0257-NEG; MHP-0257-AUTH; MHP-0257-REPLAY; MHP-0257-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0513
- **Target paths (planned):** contracts/graphql/mapClusters.graphql
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
