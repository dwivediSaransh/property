# MHP-0256 — bounded existing microtasks

**Story:** Build bounds and radius search with scale-safe distance  
**Parent epic:** EP-45  
**Dependencies:** MHP-0255  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0511 — Implement build bounds and radius search with scale-safe distance
- **Scope:** Validate lat/lng; run spatial indexed bbox then exact distance; test km conversion
- **Specific acceptance:** Task implement: Correct antimeridian-safe bounding logic and geographic distance with indexed prefilter; Radius results outside permitted cap and impossible coordinates are rejected
- **Hard prerequisites:** MHP-0255
- **Target paths (planned):** services/api/Application/Search/GeoFilter.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0512 — Test and document build bounds and radius search with scale-safe distance
- **Scope:** Execute MHP-0256-POS, MHP-0256-NEG, MHP-0256-AUTH and MHP-0256-REPLAY/MHP-0256-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0256-POS; MHP-0256-NEG; MHP-0256-AUTH; MHP-0256-REPLAY; MHP-0256-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0511
- **Target paths (planned):** services/api/Application/Search/GeoFilter.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
