# MHP-0379 — bounded existing microtasks

**Story:** Define comparable eligibility for society and BHK  
**Parent epic:** EP-66  
**Dependencies:** MHP-0378;MHP-0370;MHP-0372  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0757 — Implement smallest contract slice and synthetic fixture — Define comparable eligibility for society and BHK
- **Scope:** Implement society/tower/configuration/size/date/areaBasis match policy. Complete only half-story slice.
- **Specific acceptance:** 2 BHK carpet listings compare only qualified 2 BHK carpet records; include V5-T0379 evidence before Done.
- **Hard prerequisites:** MHP-0378;MHP-0370;MHP-0372
- **Target paths (planned):** src/api/Features/MarketIntelligence/DefineComparableEligibilityForSocietyAndBhk.cs;tests/MarketIntelligence/MHP_0379Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0758 — Run focused tests and document review evidence — Define comparable eligibility for society and BHK
- **Scope:** Test and document society/tower/configuration/size/date/areaBasis match policy. Complete only half-story slice.
- **Specific acceptance:** No eligible observations yields DATA_UNAVAILABLE not zero rate; include V5-T0379 evidence before Done.
- **Hard prerequisites:** MHT-0757
- **Target paths (planned):** src/api/Features/MarketIntelligence/DefineComparableEligibilityForSocietyAndBhk.cs;tests/MarketIntelligence/MHP_0379Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
