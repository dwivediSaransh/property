# MHP-0249 — bounded existing microtasks

**Story:** Implement index consumer with delete tombstones  
**Parent epic:** EP-44  
**Dependencies:** MHP-0248;MHP-0245  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0497 — Implement implement index consumer with delete tombstones
- **Scope:** Ignore older versions; upsert public document; delete on withdraw; persist checkpoint
- **Specific acceptance:** Task implement: Search index reflects most recent publish, edit or withdrawal, never stale version; Out-of-order event and repeated delivery do not re-open withdrawn listing
- **Hard prerequisites:** MHP-0248;MHP-0245
- **Target paths (planned):** services/search/ListingIndexProjector.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0498 — Test and document implement index consumer with delete tombstones
- **Scope:** Execute MHP-0249-POS, MHP-0249-NEG, MHP-0249-AUTH and MHP-0249-REPLAY/MHP-0249-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0249-POS; MHP-0249-NEG; MHP-0249-AUTH; MHP-0249-REPLAY; MHP-0249-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0497
- **Target paths (planned):** services/search/ListingIndexProjector.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
