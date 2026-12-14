# MHP-0387 — bounded existing microtasks

**Story:** Add fiscal-year ASR zone link with manual confirmation  
**Parent epic:** EP-67  
**Dependencies:** MHP-0386;MHP-0323  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0773 — Implement smallest contract slice and synthetic fixture — Add fiscal-year ASR zone link with manual confirmation
- **Scope:** Implement ASR zone schedule year class unit and govt reference. Complete only half-story slice.
- **Specific acceptance:** Each ASR value has official zone/year/source and cannot masquerade as market sale rate; include V5-T0387 evidence before Done.
- **Hard prerequisites:** MHP-0386;MHP-0323
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddFiscalYearAsrZoneLinkWithManualConfirmation.cs;tests/MarketIntelligence/MHP_0387Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0774 — Run focused tests and document review evidence — Add fiscal-year ASR zone link with manual confirmation
- **Scope:** Test and document ASR zone schedule year class unit and govt reference. Complete only half-story slice.
- **Specific acceptance:** Missing zone mapping returns NOT_MATCHED; include V5-T0387 evidence before Done.
- **Hard prerequisites:** MHT-0773
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddFiscalYearAsrZoneLinkWithManualConfirmation.cs;tests/MarketIntelligence/MHP_0387Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
