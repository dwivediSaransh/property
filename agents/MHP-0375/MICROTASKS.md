# MHP-0375 — bounded existing microtasks

**Story:** Build registered-event to society building candidate matcher  
**Parent epic:** EP-65  
**Dependencies:** MHP-0374;MHP-0372  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0749 — Implement smallest contract slice and synthetic fixture — Build registered-event to society building candidate matcher
- **Scope:** Implement token-normalization/address/CTS/tower with scored candidates. Complete only half-story slice.
- **Specific acceptance:** Deed maps to society only with reviewer or confidence threshold evidence; include V5-T0375 evidence before Done.
- **Hard prerequisites:** MHP-0374;MHP-0372
- **Target paths (planned):** src/api/Features/Deeds/BuildRegisteredEventToSocietyBuildingCandidateMatcher.cs;tests/MarketIntelligence/MHP_0375Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0750 — Run focused tests and document review evidence — Build registered-event to society building candidate matcher
- **Scope:** Test and document token-normalization/address/CTS/tower with scored candidates. Complete only half-story slice.
- **Specific acceptance:** Nearby match alone cannot assert same society; include V5-T0375 evidence before Done.
- **Hard prerequisites:** MHT-0749
- **Target paths (planned):** src/api/Features/Deeds/BuildRegisteredEventToSocietyBuildingCandidateMatcher.cs;tests/MarketIntelligence/MHP_0375Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
