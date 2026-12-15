# MHP-0415 — bounded existing microtasks

**Story:** Add native society lookup and BHK filters  
**Parent epic:** EP-72  
**Dependencies:** MHP-0403;MHP-0340  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0829 — Implement smallest contract slice and synthetic fixture — Add native society lookup and BHK filters
- **Scope:** Implement React Native accessible filters and location chooser. Complete only half-story slice.
- **Specific acceptance:** Android/iOS society navigation uses same typed GraphQL contract; include V5-T0415 evidence before Done.
- **Hard prerequisites:** MHP-0403;MHP-0340
- **Target paths (planned):** apps/mobile/src/features/market/AddNativeSocietyLookupAndBhkFilters.tsx;tests/MarketIntelligence/MHP_0415Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0830 — Run focused tests and document review evidence — Add native society lookup and BHK filters
- **Scope:** Test and document React Native accessible filters and location chooser. Complete only half-story slice.
- **Specific acceptance:** Unsupported device location permission offers manual locality search; include V5-T0415 evidence before Done.
- **Hard prerequisites:** MHT-0829
- **Target paths (planned):** apps/mobile/src/features/market/AddNativeSocietyLookupAndBhkFilters.tsx;tests/MarketIntelligence/MHP_0415Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
