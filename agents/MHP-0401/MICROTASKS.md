# MHP-0401 — bounded existing microtasks

**Story:** Add map privacy-aware tile entitlement API  
**Parent epic:** EP-69  
**Dependencies:** MHP-0400;MHP-0345  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0801 — Implement smallest contract slice and synthetic fixture — Add map privacy-aware tile entitlement API
- **Scope:** Implement premium cell snapshots with asOf, rights and access checks. Complete only half-story slice.
- **Specific acceptance:** Unauthorized account cannot fetch paid cells or GIS raw points; include V5-T0401 evidence before Done.
- **Hard prerequisites:** MHP-0400;MHP-0345
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddMapPrivacyAwareTileEntitlementApi.cs;tests/MarketIntelligence/MHP_0401Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0802 — Run focused tests and document review evidence — Add map privacy-aware tile entitlement API
- **Scope:** Test and document premium cell snapshots with asOf, rights and access checks. Complete only half-story slice.
- **Specific acceptance:** Google public dataset cannot contain gated sensitive aggregates; include V5-T0401 evidence before Done.
- **Hard prerequisites:** MHT-0801
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddMapPrivacyAwareTileEntitlementApi.cs;tests/MarketIntelligence/MHP_0401Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
