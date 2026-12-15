# MHP-0424 — bounded existing microtasks

**Story:** Run heatmap privacy data rights and Google quota load tests  
**Parent epic:** EP-73  
**Dependencies:** MHP-0423;MHP-0402;MHP-0414  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0847 — Implement smallest contract slice and synthetic fixture — Run heatmap privacy data rights and Google quota load tests
- **Scope:** Implement premium cells time slider expiry rate cap and map rendering. Complete only half-story slice.
- **Specific acceptance:** Revenue and map access survive quota and rights revocation safely; include V5-T0424 evidence before Done.
- **Hard prerequisites:** MHP-0423;MHP-0402;MHP-0414
- **Target paths (planned):** tests/E2E/MarketIntelligence/RunHeatmapPrivacyDataRightsAndGoogleQuotaLoadTestsTests.cs;tests/MarketIntelligence/MHP_0424Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0848 — Run focused tests and document review evidence — Run heatmap privacy data rights and Google quota load tests
- **Scope:** Test and document premium cells time slider expiry rate cap and map rendering. Complete only half-story slice.
- **Specific acceptance:** Public dataset leak and retired HeatmapLayer usage fail checks; include V5-T0424 evidence before Done.
- **Hard prerequisites:** MHT-0847
- **Target paths (planned):** tests/E2E/MarketIntelligence/RunHeatmapPrivacyDataRightsAndGoogleQuotaLoadTestsTests.cs;tests/MarketIntelligence/MHP_0424Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
