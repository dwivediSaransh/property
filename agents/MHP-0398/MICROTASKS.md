# MHP-0398 — bounded existing microtasks

**Story:** Add society and parcel aggregation from matched registered events  
**Parent epic:** EP-69  
**Dependencies:** MHP-0397;MHP-0377  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0795 — Implement smallest contract slice and synthetic fixture — Add society and parcel aggregation from matched registered events
- **Scope:** Implement group matched event by locality society parcel with unique dedupe key. Complete only half-story slice.
- **Specific acceptance:** Monthly count is deduplicated event count not rows of beneficiaries; include V5-T0398 evidence before Done.
- **Hard prerequisites:** MHP-0397;MHP-0377
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddSocietyAndParcelAggregationFromMatchedRegisteredEve.cs;tests/MarketIntelligence/MHP_0398Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0796 — Run focused tests and document review evidence — Add society and parcel aggregation from matched registered events
- **Scope:** Test and document group matched event by locality society parcel with unique dedupe key. Complete only half-story slice.
- **Specific acceptance:** Joint parties do not double count registration; include V5-T0398 evidence before Done.
- **Hard prerequisites:** MHT-0795
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddSocietyAndParcelAggregationFromMatchedRegisteredEve.cs;tests/MarketIntelligence/MHP_0398Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
