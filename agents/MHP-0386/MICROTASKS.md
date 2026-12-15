# MHP-0386 — bounded existing microtasks

**Story:** Build agricultural and NA land comparables  
**Parent epic:** EP-67  
**Dependencies:** MHP-0385;MHP-0320  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0771 — Implement smallest contract slice and synthetic fixture — Build agricultural and NA land comparables
- **Scope:** Implement taluka/village/gat size and permitted use comparability. Complete only half-story slice.
- **Specific acceptance:** Comparable engine filters by class/size/rate basis and reports widening radius; include V5-T0386 evidence before Done.
- **Hard prerequisites:** MHP-0385;MHP-0320
- **Target paths (planned):** src/api/Features/MarketIntelligence/BuildAgriculturalAndNaLandComparables.cs;tests/MarketIntelligence/MHP_0386Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0772 — Run focused tests and document review evidence — Build agricultural and NA land comparables
- **Scope:** Test and document taluka/village/gat size and permitted use comparability. Complete only half-story slice.
- **Specific acceptance:** Dissimilar road-front commercial land not treated as agri comparable; include V5-T0386 evidence before Done.
- **Hard prerequisites:** MHT-0771
- **Target paths (planned):** src/api/Features/MarketIntelligence/BuildAgriculturalAndNaLandComparables.cs;tests/MarketIntelligence/MHP_0386Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
