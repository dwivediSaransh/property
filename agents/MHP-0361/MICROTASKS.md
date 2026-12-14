# MHP-0361 — bounded existing microtasks

**Story:** Set up Google Maps map IDs and API key restrictions  
**Parent epic:** EP-63  
**Dependencies:** MHP-0360;MHP-0342  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0721 — Implement smallest contract slice and synthetic fixture — Set up Google Maps map IDs and API key restrictions
- **Scope:** Implement Map IDs, referrer/bundle restrictions and quota budgets. Complete only half-story slice.
- **Specific acceptance:** Browser and native keys are scoped to approved app identifiers and quota alarms; include V5-T0361 evidence before Done.
- **Hard prerequisites:** MHP-0360;MHP-0342
- **Target paths (planned):** apps/web/src/features/market/SetUpGoogleMapsMapIdsAndApiKeyRestrictions.tsx;tests/MarketIntelligence/MHP_0361Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0722 — Run focused tests and document review evidence — Set up Google Maps map IDs and API key restrictions
- **Scope:** Test and document Map IDs, referrer/bundle restrictions and quota budgets. Complete only half-story slice.
- **Specific acceptance:** Unrestricted maps API key and excess billing fail launch checks; include V5-T0361 evidence before Done.
- **Hard prerequisites:** MHT-0721
- **Target paths (planned):** apps/web/src/features/market/SetUpGoogleMapsMapIdsAndApiKeyRestrictions.tsx;tests/MarketIntelligence/MHP_0361Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
