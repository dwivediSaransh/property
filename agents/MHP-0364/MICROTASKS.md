# MHP-0364 — bounded existing microtasks

**Story:** Render licensed polygon and pin overlays  
**Parent epic:** EP-63  
**Dependencies:** MHP-0363;MHP-0358  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0727 — Implement smallest contract slice and synthetic fixture — Render licensed polygon and pin overlays
- **Scope:** Implement Google vector basemap plus app-owned authorized GeoJSON/markers. Complete only half-story slice.
- **Specific acceptance:** Parcel and locality boundaries show source date and uncertainty; tap opens listing; include V5-T0364 evidence before Done.
- **Hard prerequisites:** MHP-0363;MHP-0358
- **Target paths (planned):** apps/web/src/features/market/RenderLicensedPolygonAndPinOverlays.tsx;tests/MarketIntelligence/MHP_0364Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0728 — Run focused tests and document review evidence — Render licensed polygon and pin overlays
- **Scope:** Test and document Google vector basemap plus app-owned authorized GeoJSON/markers. Complete only half-story slice.
- **Specific acceptance:** Place boundary cannot be presented as surveyed parcel edge; include V5-T0364 evidence before Done.
- **Hard prerequisites:** MHT-0727
- **Target paths (planned):** apps/web/src/features/market/RenderLicensedPolygonAndPinOverlays.tsx;tests/MarketIntelligence/MHP_0364Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
