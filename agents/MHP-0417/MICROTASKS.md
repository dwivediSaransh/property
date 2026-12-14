# MHP-0417 — bounded existing microtasks

**Story:** Render native land parcel map and confidence panel  
**Parent epic:** EP-72  
**Dependencies:** MHP-0416;MHP-0407  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0833 — Implement smallest contract slice and synthetic fixture — Render native land parcel map and confidence panel
- **Scope:** Implement survey Gat CTS and boundary warning plus list fallback. Complete only half-story slice.
- **Specific acceptance:** Tap parcel pin shows recorded official field evidence and source; include V5-T0417 evidence before Done.
- **Hard prerequisites:** MHP-0416;MHP-0407
- **Target paths (planned):** apps/mobile/src/features/market/RenderNativeLandParcelMapAndConfidencePanel.tsx;tests/MarketIntelligence/MHP_0417Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0834 — Run focused tests and document review evidence — Render native land parcel map and confidence panel
- **Scope:** Test and document survey Gat CTS and boundary warning plus list fallback. Complete only half-story slice.
- **Specific acceptance:** Maps SDK platform failure never blocks text report; include V5-T0417 evidence before Done.
- **Hard prerequisites:** MHT-0833
- **Target paths (planned):** apps/mobile/src/features/market/RenderNativeLandParcelMapAndConfidencePanel.tsx;tests/MarketIntelligence/MHP_0417Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
