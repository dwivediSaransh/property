# MHP-0367 — bounded existing microtasks

**Story:** Define canonical society tower unit type contract  
**Parent epic:** EP-64  
**Dependencies:** MHP-0356  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0733 — Implement smallest contract slice and synthetic fixture — Define canonical society tower unit type contract
- **Scope:** Implement society/tower/unit class, BHK enum, floor and room types. Complete only half-story slice.
- **Specific acceptance:** Society -> tower -> optional unit hierarchy supports unknown building names; include V5-T0367 evidence before Done.
- **Hard prerequisites:** MHP-0356
- **Target paths (planned):** src/api/Features/MarketIntelligence/DefineCanonicalSocietyTowerUnitTypeContract.cs;tests/MarketIntelligence/MHP_0367Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0734 — Run focused tests and document review evidence — Define canonical society tower unit type contract
- **Scope:** Test and document society/tower/unit class, BHK enum, floor and room types. Complete only half-story slice.
- **Specific acceptance:** Unknown BHK never defaults to 2BHK; include V5-T0367 evidence before Done.
- **Hard prerequisites:** MHT-0733
- **Target paths (planned):** src/api/Features/MarketIntelligence/DefineCanonicalSocietyTowerUnitTypeContract.cs;tests/MarketIntelligence/MHP_0367Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
