# MHP-0411 — bounded existing microtasks

**Story:** Add public map aggregate privacy review  
**Parent epic:** EP-71  
**Dependencies:** MHP-0410;MHP-0401  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0821 — Implement smallest contract slice and synthetic fixture — Add public map aggregate privacy review
- **Scope:** Implement k threshold cell reconstruction query budget risk matrix. Complete only half-story slice.
- **Specific acceptance:** Repeated area filtering cannot isolate single transaction identity; include V5-T0411 evidence before Done.
- **Hard prerequisites:** MHP-0410;MHP-0401
- **Target paths (planned):** src/api/Features/DataRights/AddPublicMapAggregatePrivacyReview.cs;tests/MarketIntelligence/MHP_0411Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0822 — Run focused tests and document review evidence — Add public map aggregate privacy review
- **Scope:** Test and document k threshold cell reconstruction query budget risk matrix. Complete only half-story slice.
- **Specific acceptance:** Paid user cannot export individual registered party names; include V5-T0411 evidence before Done.
- **Hard prerequisites:** MHT-0821
- **Target paths (planned):** src/api/Features/DataRights/AddPublicMapAggregatePrivacyReview.cs;tests/MarketIntelligence/MHP_0411Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
