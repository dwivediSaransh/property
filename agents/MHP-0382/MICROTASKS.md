# MHP-0382 — bounded existing microtasks

**Story:** Compute monthly registered flat sales by configuration  
**Parent epic:** EP-66  
**Dependencies:** MHP-0381;MHP-0327  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0763 — Implement smallest contract slice and synthetic fixture — Compute monthly registered flat sales by configuration
- **Scope:** Implement registration-month counts by society/category with rights and cell minimum. Complete only half-story slice.
- **Specific acceptance:** Complete-month counts display registration vs sale date labels clearly; include V5-T0382 evidence before Done.
- **Hard prerequisites:** MHP-0381;MHP-0327
- **Target paths (planned):** src/api/Features/MarketIntelligence/ComputeMonthlyRegisteredFlatSalesByConfiguration.cs;tests/MarketIntelligence/MHP_0382Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0764 — Run focused tests and document review evidence — Compute monthly registered flat sales by configuration
- **Scope:** Test and document registration-month counts by society/category with rights and cell minimum. Complete only half-story slice.
- **Specific acceptance:** Partial monthly feed cannot show zero sales; include V5-T0382 evidence before Done.
- **Hard prerequisites:** MHT-0763
- **Target paths (planned):** src/api/Features/MarketIntelligence/ComputeMonthlyRegisteredFlatSalesByConfiguration.cs;tests/MarketIntelligence/MHP_0382Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
