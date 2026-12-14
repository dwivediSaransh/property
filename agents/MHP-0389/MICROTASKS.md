# MHP-0389 — bounded existing microtasks

**Story:** Add licensed satellite and access contextual flags  
**Parent epic:** EP-67  
**Dependencies:** MHP-0388;MHP-0364  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0777 — Implement smallest contract slice and synthetic fixture — Add licensed satellite and access contextual flags
- **Scope:** Implement road proximity terrain flood context only when provider rights exist. Complete only half-story slice.
- **Specific acceptance:** Nearby amenities/roads display factual map context with source and non-legal label; include V5-T0389 evidence before Done.
- **Hard prerequisites:** MHP-0388;MHP-0364
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddLicensedSatelliteAndAccessContextualFlags.cs;tests/MarketIntelligence/MHP_0389Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0778 — Run focused tests and document review evidence — Add licensed satellite and access contextual flags
- **Scope:** Test and document road proximity terrain flood context only when provider rights exist. Complete only half-story slice.
- **Specific acceptance:** Satellite appearance cannot certify physical access or buildability; include V5-T0389 evidence before Done.
- **Hard prerequisites:** MHT-0777
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddLicensedSatelliteAndAccessContextualFlags.cs;tests/MarketIntelligence/MHP_0389Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
