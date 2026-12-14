# MHP-0373 — bounded existing microtasks

**Story:** Extend registered instrument taxonomy beyond sale deed  
**Parent epic:** EP-65  
**Dependencies:** MHP-0316;MHP-0309  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0745 — Implement smallest contract slice and synthetic fixture — Extend registered instrument taxonomy beyond sale deed
- **Scope:** Implement sale/conveyance/gift/exchange/release/partition/mortgage/lease/POA taxonomy. Complete only half-story slice.
- **Specific acceptance:** Sale analytics include only approved transfer-for-consideration instrument classes; include V5-T0373 evidence before Done.
- **Hard prerequisites:** MHP-0316;MHP-0309
- **Target paths (planned):** src/api/Features/Deeds/ExtendRegisteredInstrumentTaxonomyBeyondSaleDeed.cs;tests/MarketIntelligence/MHP_0373Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0746 — Run focused tests and document review evidence — Extend registered instrument taxonomy beyond sale deed
- **Scope:** Test and document sale/conveyance/gift/exchange/release/partition/mortgage/lease/POA taxonomy. Complete only half-story slice.
- **Specific acceptance:** Gift or mortgage never counted as sale; include V5-T0373 evidence before Done.
- **Hard prerequisites:** MHT-0745
- **Target paths (planned):** src/api/Features/Deeds/ExtendRegisteredInstrumentTaxonomyBeyondSaleDeed.cs;tests/MarketIntelligence/MHP_0373Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
