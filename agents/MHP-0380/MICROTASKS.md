# MHP-0380 — bounded existing microtasks

**Story:** Calculate matched society registered median and IQR  
**Parent epic:** EP-66  
**Dependencies:** MHP-0379;MHP-0321  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0759 — Implement smallest contract slice and synthetic fixture — Calculate matched society registered median and IQR
- **Scope:** Implement eligible consideration per area, medians and quartiles. Complete only half-story slice.
- **Specific acceptance:** For synthetic 12 comparables exact median/P25/P75 and unit rate match fixtures; include V5-T0380 evidence before Done.
- **Hard prerequisites:** MHP-0379;MHP-0321
- **Target paths (planned):** src/api/Features/MarketIntelligence/CalculateMatchedSocietyRegisteredMedianAndIqr.cs;tests/MarketIntelligence/MHP_0380Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0760 — Run focused tests and document review evidence — Calculate matched society registered median and IQR
- **Scope:** Test and document eligible consideration per area, medians and quartiles. Complete only half-story slice.
- **Specific acceptance:** Outlier and null values excluded with rationale not silently overwritten; include V5-T0380 evidence before Done.
- **Hard prerequisites:** MHT-0759
- **Target paths (planned):** src/api/Features/MarketIntelligence/CalculateMatchedSocietyRegisteredMedianAndIqr.cs;tests/MarketIntelligence/MHP_0380Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
