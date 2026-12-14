# MHP-0418 — bounded existing microtasks

**Story:** Build native opt-in seller interest without deed uploads  
**Parent epic:** EP-72  
**Dependencies:** MHP-0417;MHP-0395;MHP-0439  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0835 — Implement smallest contract slice and synthetic fixture — Build native wanted request and private seller onboarding
- **Scope:** Implement seller opt-in and buyer buyer-wanted wizard state sync. Complete only half-story slice.
- **Specific acceptance:** Draft and consent state sync across web/native identity; include V5-T0418 evidence before Done.
- **Hard prerequisites:** MHP-0417;MHP-0395
- **Target paths (planned):** apps/mobile/src/features/market/BuildNativeWantedRequestAndPrivateSellerOnboarding.tsx;tests/MarketIntelligence/MHP_0418Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0836 — Run focused tests and document review evidence — Build native wanted request and private seller onboarding
- **Scope:** Test and document seller opt-in and buyer buyer-wanted wizard state sync. Complete only half-story slice.
- **Specific acceptance:** Offline draft does not auto-publish without explicit consent; include V5-T0418 evidence before Done.
- **Hard prerequisites:** MHT-0835
- **Target paths (planned):** apps/mobile/src/features/market/BuildNativeWantedRequestAndPrivateSellerOnboarding.tsx;tests/MarketIntelligence/MHP_0418Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
