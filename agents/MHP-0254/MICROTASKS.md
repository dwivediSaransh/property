# MHP-0254 — bounded existing microtasks

**Story:** Build survey and CTS autocomplete with disambiguation  
**Parent epic:** EP-45  
**Dependencies:** MHP-0253  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0507 — Implement build survey and cts autocomplete with disambiguation
- **Scope:** Require district/taluka/urban zone; normalize identifier; paginate ambiguous candidates
- **Specific acceptance:** Task implement: Return locality-aware candidates with confidence and exact vs approximate flags; No match must be Unknown; fuzzy match must not auto-merge two parcels
- **Hard prerequisites:** MHP-0253
- **Target paths (planned):** services/api/GraphQL/Geo/ParcelLookupQuery.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0508 — Test and document build survey and cts autocomplete with disambiguation
- **Scope:** Execute MHP-0254-POS, MHP-0254-NEG, MHP-0254-AUTH and MHP-0254-REPLAY/MHP-0254-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0254-POS; MHP-0254-NEG; MHP-0254-AUTH; MHP-0254-REPLAY; MHP-0254-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0507
- **Target paths (planned):** services/api/GraphQL/Geo/ParcelLookupQuery.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
