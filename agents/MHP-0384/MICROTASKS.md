# MHP-0384 — bounded existing microtasks

**Story:** Expose entitled societyPriceInsight GraphQL resolver  
**Parent epic:** EP-66  
**Dependencies:** MHP-0383;MHP-0345  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0767 — Implement smallest contract slice and synthetic fixture — Expose entitled societyPriceInsight GraphQL resolver
- **Scope:** Implement societyId BHK areaBasis period plus market state version. Complete only half-story slice.
- **Specific acceptance:** Authorized premium buyer obtains typed median, range, source, asOf and suppression; include V5-T0384 evidence before Done.
- **Hard prerequisites:** MHP-0383;MHP-0345
- **Target paths (planned):** src/api/Features/MarketIntelligence/ExposeEntitledSocietypriceinsightGraphqlResolver.cs;tests/MarketIntelligence/MHP_0384Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0768 — Run focused tests and document review evidence — Expose entitled societyPriceInsight GraphQL resolver
- **Scope:** Test and document societyId BHK areaBasis period plus market state version. Complete only half-story slice.
- **Specific acceptance:** Non-premium user sees preview only; raw records not enumerable; include V5-T0384 evidence before Done.
- **Hard prerequisites:** MHT-0767
- **Target paths (planned):** src/api/Features/MarketIntelligence/ExposeEntitledSocietypriceinsightGraphqlResolver.cs;tests/MarketIntelligence/MHP_0384Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
