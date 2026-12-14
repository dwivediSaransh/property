# MHP-0423 — bounded existing microtasks

**Story:** Run seller interest consent anti-scraping E2E suite  
**Parent epic:** EP-73  
**Dependencies:** MHP-0422;MHP-0396  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0845 — Implement smallest contract slice and synthetic fixture — Run seller interest consent anti-scraping E2E suite
- **Scope:** Implement seller opt-in lead privacy dual consent remove and abuse workflows. Complete only half-story slice.
- **Specific acceptance:** Buyer finds sellers only when explicit permission valid; include V5-T0423 evidence before Done.
- **Hard prerequisites:** MHP-0422;MHP-0396
- **Target paths (planned):** tests/E2E/MarketIntelligence/RunSellerInterestConsentAntiScrapingE2eSuiteTests.cs;tests/MarketIntelligence/MHP_0423Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0846 — Run focused tests and document review evidence — Run seller interest consent anti-scraping E2E suite
- **Scope:** Test and document seller opt-in lead privacy dual consent remove and abuse workflows. Complete only half-story slice.
- **Specific acceptance:** Unverified owner list export and contact disclosure fail; include V5-T0423 evidence before Done.
- **Hard prerequisites:** MHT-0845
- **Target paths (planned):** tests/E2E/MarketIntelligence/RunSellerInterestConsentAntiScrapingE2eSuiteTests.cs;tests/MarketIntelligence/MHP_0423Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
