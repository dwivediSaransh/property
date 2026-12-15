# MHP-0413 — bounded existing microtasks

**Story:** Implement data-rights expiry and report revocation E2E  
**Parent epic:** EP-71  
**Dependencies:** MHP-0412;MHP-0312;MHP-0402  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0825 — Implement smallest contract slice and synthetic fixture — Implement data-rights expiry and report revocation E2E
- **Scope:** Implement policy rights version, entitlement and cache revocation. Complete only half-story slice.
- **Specific acceptance:** Source rights expired -> all affected map cells/reports unavailable; include V5-T0413 evidence before Done.
- **Hard prerequisites:** MHP-0412;MHP-0312;MHP-0402
- **Target paths (planned):** src/api/Features/DataRights/ImplementDataRightsExpiryAndReportRevocationE2e.cs;tests/MarketIntelligence/MHP_0413Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0826 — Run focused tests and document review evidence — Implement data-rights expiry and report revocation E2E
- **Scope:** Test and document policy rights version, entitlement and cache revocation. Complete only half-story slice.
- **Specific acceptance:** Previously purchased report is not served without live data rights; include V5-T0413 evidence before Done.
- **Hard prerequisites:** MHT-0825
- **Target paths (planned):** src/api/Features/DataRights/ImplementDataRightsExpiryAndReportRevocationE2e.cs;tests/MarketIntelligence/MHP_0413Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
