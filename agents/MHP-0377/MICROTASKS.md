# MHP-0377 — bounded existing microtasks

**Story:** Define multi-unit deed and fractional interest exclusions  
**Parent epic:** EP-65  
**Dependencies:** MHP-0376;MHP-0373  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0753 — Implement smallest contract slice and synthetic fixture — Define multi-unit deed and fractional interest exclusions
- **Scope:** Implement event-to-many assets allocation state and joint deed handling. Complete only half-story slice.
- **Specific acceptance:** Whole building sale or undivided share withheld from flat price median unless allocated credibly; include V5-T0377 evidence before Done.
- **Hard prerequisites:** MHP-0376;MHP-0373
- **Target paths (planned):** src/api/Features/Deeds/DefineMultiUnitDeedAndFractionalInterestExclusions.cs;tests/MarketIntelligence/MHP_0377Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0754 — Run focused tests and document review evidence — Define multi-unit deed and fractional interest exclusions
- **Scope:** Test and document event-to-many assets allocation state and joint deed handling. Complete only half-story slice.
- **Specific acceptance:** Artificially dividing deed price by number of apartments forbidden; include V5-T0377 evidence before Done.
- **Hard prerequisites:** MHT-0753
- **Target paths (planned):** src/api/Features/Deeds/DefineMultiUnitDeedAndFractionalInterestExclusions.cs;tests/MarketIntelligence/MHP_0377Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
