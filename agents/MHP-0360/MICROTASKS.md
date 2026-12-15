# MHP-0360 — bounded existing microtasks

**Story:** Expose safe geo search GraphQL contract  
**Parent epic:** EP-62  
**Dependencies:** MHP-0359;MHP-0337  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0719 — Implement smallest contract slice and synthetic fixture — Expose safe geo search GraphQL contract
- **Scope:** Implement geoSearch(q,type,scope)->typed candidates with match confidence. Complete only half-story slice.
- **Specific acceptance:** Exact society building and parcel candidates returned with distinguishable source and hierarchy; include V5-T0360 evidence before Done.
- **Hard prerequisites:** MHP-0359;MHP-0337
- **Target paths (planned):** src/api/Features/MarketIntelligence/ExposeSafeGeoSearchGraphqlContract.cs;tests/MarketIntelligence/MHP_0360Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0720 — Run focused tests and document review evidence — Expose safe geo search GraphQL contract
- **Scope:** Test and document geoSearch(q,type,scope)->typed candidates with match confidence. Complete only half-story slice.
- **Specific acceptance:** Autocomplete input cannot enumerate private seller ownership; include V5-T0360 evidence before Done.
- **Hard prerequisites:** MHT-0719
- **Target paths (planned):** src/api/Features/MarketIntelligence/ExposeSafeGeoSearchGraphqlContract.cs;tests/MarketIntelligence/MHP_0360Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
