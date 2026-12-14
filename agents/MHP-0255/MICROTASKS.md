# MHP-0255 — bounded existing microtasks

**Story:** Persist location accuracy and seller-selected pin separately  
**Parent epic:** EP-45  
**Dependencies:** MHP-0254  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0509 — Implement persist location accuracy and seller-selected pin separately
- **Scope:** Store WGS84 location + locationConfidence and precision policy; avoid misusing Google content storage
- **Specific acceptance:** Task implement: Track geocoded approximate vs survey verified geometry distinctly; Low accuracy geocode cannot carry parcel verified label
- **Hard prerequisites:** MHP-0254
- **Target paths (planned):** services/api/Domain/Geo/PropertyLocation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0510 — Test and document persist location accuracy and seller-selected pin separately
- **Scope:** Execute MHP-0255-POS, MHP-0255-NEG, MHP-0255-AUTH and MHP-0255-REPLAY/MHP-0255-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0255-POS; MHP-0255-NEG; MHP-0255-AUTH; MHP-0255-REPLAY; MHP-0255-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0509
- **Target paths (planned):** services/api/Domain/Geo/PropertyLocation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
