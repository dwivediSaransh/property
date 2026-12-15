# MHP-0399 — bounded existing microtasks

**Story:** Create transaction volume layer last 12 complete months  
**Parent epic:** EP-69  
**Dependencies:** MHP-0398;MHP-0327  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0797 — Implement smallest contract slice and synthetic fixture — Create transaction volume layer last 12 complete months
- **Scope:** Implement sale_count_month, activity grade and coverage-state. Complete only half-story slice.
- **Specific acceptance:** User switches between month and 12 months with consistent units; include V5-T0399 evidence before Done.
- **Hard prerequisites:** MHP-0398;MHP-0327
- **Target paths (planned):** src/api/Features/MarketIntelligence/CreateTransactionVolumeLayerLast12CompleteMonths.cs;tests/MarketIntelligence/MHP_0399Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0798 — Run focused tests and document review evidence — Create transaction volume layer last 12 complete months
- **Scope:** Test and document sale_count_month, activity grade and coverage-state. Complete only half-story slice.
- **Specific acceptance:** Missing reporting month is missing, not 0; include V5-T0399 evidence before Done.
- **Hard prerequisites:** MHT-0797
- **Target paths (planned):** src/api/Features/MarketIntelligence/CreateTransactionVolumeLayerLast12CompleteMonths.cs;tests/MarketIntelligence/MHP_0399Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
