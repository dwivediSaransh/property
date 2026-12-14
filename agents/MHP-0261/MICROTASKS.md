# MHP-0261 — bounded existing microtasks

**Story:** Connect filters, pagination and sort to one GraphQL query  
**Parent epic:** EP-46  
**Dependencies:** MHP-0260  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0521 — Implement connect filters, pagination and sort to one graphql query
- **Scope:** Abort stale fetch; cursor keyed by filter digest; deterministic sort tie-breaker
- **Specific acceptance:** Task implement: List, map and result counts reflect same query and saved filter state; Rapid filter changes discard stale requests; zero results has recovery suggestions
- **Hard prerequisites:** MHP-0260
- **Target paths (planned):** apps/web/src/features/search/useListingSearch.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0522 — Test and document connect filters, pagination and sort to one graphql query
- **Scope:** Execute MHP-0261-POS, MHP-0261-NEG, MHP-0261-AUTH and MHP-0261-REPLAY/MHP-0261-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0261-POS; MHP-0261-NEG; MHP-0261-AUTH; MHP-0261-REPLAY; MHP-0261-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0521
- **Target paths (planned):** apps/web/src/features/search/useListingSearch.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
