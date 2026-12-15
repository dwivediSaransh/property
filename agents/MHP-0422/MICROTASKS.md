# MHP-0422 — bounded existing microtasks

**Story:** Run location identity and BHK mismatch regression suite  
**Parent epic:** EP-73  
**Dependencies:** MHP-0421;MHP-0378  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0843 — Implement smallest contract slice and synthetic fixture — Run location identity and BHK mismatch regression suite
- **Scope:** Implement similar societies in adjacent wards duplicate survey and unknown BHK. Complete only half-story slice.
- **Specific acceptance:** Wrong society/BHK never silently affects price median; include V5-T0422 evidence before Done.
- **Hard prerequisites:** MHP-0421;MHP-0378
- **Target paths (planned):** tests/E2E/MarketIntelligence/RunLocationIdentityAndBhkMismatchRegressionSuiteTests.cs;tests/MarketIntelligence/MHP_0422Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0844 — Run focused tests and document review evidence — Run location identity and BHK mismatch regression suite
- **Scope:** Test and document similar societies in adjacent wards duplicate survey and unknown BHK. Complete only half-story slice.
- **Specific acceptance:** Near-name match rejected, source correction recalculates snapshots; include V5-T0422 evidence before Done.
- **Hard prerequisites:** MHT-0843
- **Target paths (planned):** tests/E2E/MarketIntelligence/RunLocationIdentityAndBhkMismatchRegressionSuiteTests.cs;tests/MarketIntelligence/MHP_0422Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
