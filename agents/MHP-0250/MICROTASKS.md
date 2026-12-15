# MHP-0250 — bounded existing microtasks

**Story:** Add search read-after-publish fallback and lag status  
**Parent epic:** EP-44  
**Dependencies:** MHP-0249  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0499 — Implement add search read-after-publish fallback and lag status
- **Scope:** Bounded reconciliation query; stable cursor; return indexedAt and dedupe by listing ID
- **Specific acceptance:** Task implement: Show explicit indexing delay and eventual consistency without duplicate result cards; Unindexed draft and duplicate IDs never appear in public results
- **Hard prerequisites:** MHP-0249
- **Target paths (planned):** services/api/Application/Search/SearchFreshnessService.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0500 — Test and document add search read-after-publish fallback and lag status
- **Scope:** Execute MHP-0250-POS, MHP-0250-NEG, MHP-0250-AUTH and MHP-0250-REPLAY/MHP-0250-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0250-POS; MHP-0250-NEG; MHP-0250-AUTH; MHP-0250-REPLAY; MHP-0250-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0499
- **Target paths (planned):** services/api/Application/Search/SearchFreshnessService.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
