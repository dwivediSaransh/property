# MHP-0390 — bounded existing microtasks

**Story:** Expose parcel pricing report with uncertainty bands  
**Parent epic:** EP-67  
**Dependencies:** MHP-0389;MHP-0336  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0779 — Implement smallest contract slice and synthetic fixture — Expose parcel pricing report with uncertainty bands
- **Scope:** Implement parcelId/use/area/date -> band metrics coverage flags. Complete only half-story slice.
- **Specific acceptance:** Buyer sees price comparables and constraints with optional report export; include V5-T0390 evidence before Done.
- **Hard prerequisites:** MHP-0389;MHP-0336
- **Target paths (planned):** src/api/Features/MarketIntelligence/ExposeParcelPricingReportWithUncertaintyBands.cs;tests/MarketIntelligence/MHP_0390Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0780 — Run focused tests and document review evidence — Expose parcel pricing report with uncertainty bands
- **Scope:** Test and document parcelId/use/area/date -> band metrics coverage flags. Complete only half-story slice.
- **Specific acceptance:** Undocumented price-for-every-gat promise is prohibited; include V5-T0390 evidence before Done.
- **Hard prerequisites:** MHT-0779
- **Target paths (planned):** src/api/Features/MarketIntelligence/ExposeParcelPricingReportWithUncertaintyBands.cs;tests/MarketIntelligence/MHP_0390Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
