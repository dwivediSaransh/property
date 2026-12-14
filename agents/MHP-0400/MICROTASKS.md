# MHP-0400 — bounded existing microtasks

**Story:** Create society-BHK and land use price choropleths  
**Parent epic:** EP-69  
**Dependencies:** MHP-0399;MHP-0384;MHP-0390  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0799 — Implement smallest contract slice and synthetic fixture — Create society-BHK and land use price choropleths
- **Scope:** Implement median_rate per approved type basis with legend and sample count. Complete only half-story slice.
- **Specific acceptance:** Layer filters society 2BHK separately from agri and NA plots; include V5-T0400 evidence before Done.
- **Hard prerequisites:** MHP-0399;MHP-0384;MHP-0390
- **Target paths (planned):** src/api/Features/MarketIntelligence/CreateSocietyBhkAndLandUsePriceChoropleths.cs;tests/MarketIntelligence/MHP_0400Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0800 — Run focused tests and document review evidence — Create society-BHK and land use price choropleths
- **Scope:** Test and document median_rate per approved type basis with legend and sample count. Complete only half-story slice.
- **Specific acceptance:** Cross-class price gradients never mixed in a single untyped legend; include V5-T0400 evidence before Done.
- **Hard prerequisites:** MHT-0799
- **Target paths (planned):** src/api/Features/MarketIntelligence/CreateSocietyBhkAndLandUsePriceChoropleths.cs;tests/MarketIntelligence/MHP_0400Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
