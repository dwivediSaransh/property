# MHP-0394 — bounded existing microtasks

**Story:** Send consented seller match alerts with preference center  
**Parent epic:** EP-68  
**Dependencies:** MHP-0393;MHP-0292  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0787 — Implement smallest contract slice and synthetic fixture — Send consented seller match alerts with preference center
- **Scope:** Implement rate limit channels unsubscribe notification templates. Complete only half-story slice.
- **Specific acceptance:** Opted-in sellers can receive/disable interested buyer notices; include V5-T0394 evidence before Done.
- **Hard prerequisites:** MHP-0393;MHP-0292
- **Target paths (planned):** src/api/Features/SellerIntent/SendConsentedSellerMatchAlertsWithPreferenceCenter.cs;tests/MarketIntelligence/MHP_0394Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0788 — Run focused tests and document review evidence — Send consented seller match alerts with preference center
- **Scope:** Test and document rate limit channels unsubscribe notification templates. Complete only half-story slice.
- **Specific acceptance:** Unsubscribe stops all marketing outreach and contact leaks; include V5-T0394 evidence before Done.
- **Hard prerequisites:** MHT-0787
- **Target paths (planned):** src/api/Features/SellerIntent/SendConsentedSellerMatchAlertsWithPreferenceCenter.cs;tests/MarketIntelligence/MHP_0394Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
