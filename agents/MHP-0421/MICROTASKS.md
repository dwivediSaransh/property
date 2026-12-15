# MHP-0421 — bounded existing microtasks

**Story:** Publish synthetic society deed golden test suite  
**Parent epic:** EP-73  
**Dependencies:** MHP-0384;MHP-0382  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0841 — Implement smallest contract slice and synthetic fixture — Publish synthetic society deed golden test suite
- **Scope:** Implement 12 matched synthetic 2BHK events, area units, instrument type, dates. Complete only half-story slice.
- **Specific acceptance:** Golden median, P25, count, exclusion labels and NULL state asserted; include V5-T0421 evidence before Done.
- **Hard prerequisites:** MHP-0384;MHP-0382
- **Target paths (planned):** tests/E2E/MarketIntelligence/PublishSyntheticSocietyDeedGoldenTestSuiteTests.cs;tests/MarketIntelligence/MHP_0421Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0842 — Run focused tests and document review evidence — Publish synthetic society deed golden test suite
- **Scope:** Test and document 12 matched synthetic 2BHK events, area units, instrument type, dates. Complete only half-story slice.
- **Specific acceptance:** Incorrect sale count from mortgage/gift fails suite; include V5-T0421 evidence before Done.
- **Hard prerequisites:** MHT-0841
- **Target paths (planned):** tests/E2E/MarketIntelligence/PublishSyntheticSocietyDeedGoldenTestSuiteTests.cs;tests/MarketIntelligence/MHP_0421Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
