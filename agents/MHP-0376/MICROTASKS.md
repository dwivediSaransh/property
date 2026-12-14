# MHP-0376 — bounded existing microtasks

**Story:** Build registered-event to parcel survey matcher  
**Parent epic:** EP-65  
**Dependencies:** MHP-0375;MHP-0357  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0751 — Implement smallest contract slice and synthetic fixture — Build registered-event to parcel survey matcher
- **Scope:** Implement village taluka survey gat CTS and portion area comparability. Complete only half-story slice.
- **Specific acceptance:** Sale event links to qualified parcel with spatial and text confidence; include V5-T0376 evidence before Done.
- **Hard prerequisites:** MHP-0375;MHP-0357
- **Target paths (planned):** src/api/Features/Deeds/BuildRegisteredEventToParcelSurveyMatcher.cs;tests/MarketIntelligence/MHP_0376Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0752 — Run focused tests and document review evidence — Build registered-event to parcel survey matcher
- **Scope:** Test and document village taluka survey gat CTS and portion area comparability. Complete only half-story slice.
- **Specific acceptance:** Survey prefix collision across villages is rejected; include V5-T0376 evidence before Done.
- **Hard prerequisites:** MHT-0751
- **Target paths (planned):** src/api/Features/Deeds/BuildRegisteredEventToParcelSurveyMatcher.cs;tests/MarketIntelligence/MHP_0376Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
