# MHP-0370 — bounded existing microtasks

**Story:** Normalize carpet builtup super builtup area separately  
**Parent epic:** EP-64  
**Dependencies:** MHP-0369;MHP-0319  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0739 — Implement smallest contract slice and synthetic fixture — Normalize carpet builtup super builtup area separately
- **Scope:** Implement sqft/sqm normalization retaining area basis and input accuracy. Complete only half-story slice.
- **Specific acceptance:** 100 sqm carpet converts to consistent sqft; built-up never compared as carpet; include V5-T0370 evidence before Done.
- **Hard prerequisites:** MHP-0369;MHP-0319
- **Target paths (planned):** src/api/Features/MarketIntelligence/NormalizeCarpetBuiltupSuperBuiltupAreaSeparately.cs;tests/MarketIntelligence/MHP_0370Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0740 — Run focused tests and document review evidence — Normalize carpet builtup super builtup area separately
- **Scope:** Test and document sqft/sqm normalization retaining area basis and input accuracy. Complete only half-story slice.
- **Specific acceptance:** Absent basis excludes unit-rate comparison rather than guessing; include V5-T0370 evidence before Done.
- **Hard prerequisites:** MHT-0739
- **Target paths (planned):** src/api/Features/MarketIntelligence/NormalizeCarpetBuiltupSuperBuiltupAreaSeparately.cs;tests/MarketIntelligence/MHP_0370Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
