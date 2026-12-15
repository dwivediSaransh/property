# MHP-0403 — bounded existing microtasks

**Story:** Build society address and building search journey  
**Parent epic:** EP-70  
**Dependencies:** MHP-0372;MHP-0362  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0805 — Implement smallest contract slice and synthetic fixture — Build society address and building search journey
- **Scope:** Implement society name + locality suggestion, building selection and filters. Complete only half-story slice.
- **Specific acceptance:** Resident locates society and filters BHK/area/date without deed ID knowledge; include V5-T0403 evidence before Done.
- **Hard prerequisites:** MHP-0372;MHP-0362
- **Target paths (planned):** apps/web/src/features/market/BuildSocietyAddressAndBuildingSearchJourney.tsx;tests/MarketIntelligence/MHP_0403Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0806 — Run focused tests and document review evidence — Build society address and building search journey
- **Scope:** Test and document society name + locality suggestion, building selection and filters. Complete only half-story slice.
- **Specific acceptance:** Ambiguous society names require confirmation before showing prices; include V5-T0403 evidence before Done.
- **Hard prerequisites:** MHT-0805
- **Target paths (planned):** apps/web/src/features/market/BuildSocietyAddressAndBuildingSearchJourney.tsx;tests/MarketIntelligence/MHP_0403Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
