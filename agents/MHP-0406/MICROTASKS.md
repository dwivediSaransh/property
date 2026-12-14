# MHP-0406 — bounded existing microtasks

**Story:** Build nearby willing seller discovery screen  
**Parent epic:** EP-70  
**Dependencies:** MHP-0405;MHP-0395  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0811 — Implement smallest contract slice and synthetic fixture — Build nearby willing seller discovery screen
- **Scope:** Implement nearby opt-in listings and Wanted request with privacy-safe map. Complete only half-story slice.
- **Specific acceptance:** Buyer submits Wanted request and sellers respond by consent; include V5-T0406 evidence before Done.
- **Hard prerequisites:** MHP-0405;MHP-0395
- **Target paths (planned):** apps/web/src/features/market/BuildNearbyWillingSellerDiscoveryScreen.tsx;tests/MarketIntelligence/MHP_0406Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0812 — Run focused tests and document review evidence — Build nearby willing seller discovery screen
- **Scope:** Test and document nearby opt-in listings and Wanted request with privacy-safe map. Complete only half-story slice.
- **Specific acceptance:** Inferred private owner identities must never be exposed; include V5-T0406 evidence before Done.
- **Hard prerequisites:** MHT-0811
- **Target paths (planned):** apps/web/src/features/market/BuildNearbyWillingSellerDiscoveryScreen.tsx;tests/MarketIntelligence/MHP_0406Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
