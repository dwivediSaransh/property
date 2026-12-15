# MHP-0410 — bounded existing microtasks

**Story:** Define staff-acquired deed retention; no seller-upload requirement  
**Parent epic:** EP-71  
**Dependencies:** MHP-0409;MHP-0315  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0819 — Implement smallest contract slice and synthetic fixture — Define purchased deed handling and seller-upload consent
- **Scope:** Implement owner-uploaded docs private encrypted and purpose-scoped retention. Complete only half-story slice.
- **Specific acceptance:** Documents used only with consent lawful basis and allowed expiry; include V5-T0410 evidence before Done.
- **Hard prerequisites:** MHP-0409;MHP-0315
- **Target paths (planned):** src/api/Features/DataRights/DefinePurchasedDeedHandlingAndSellerUploadConsent.cs;tests/MarketIntelligence/MHP_0410Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0820 — Run focused tests and document review evidence — Define purchased deed handling and seller-upload consent
- **Scope:** Test and document owner-uploaded docs private encrypted and purpose-scoped retention. Complete only half-story slice.
- **Specific acceptance:** Public app cannot expose deed party contact details; include V5-T0410 evidence before Done.
- **Hard prerequisites:** MHT-0819
- **Target paths (planned):** src/api/Features/DataRights/DefinePurchasedDeedHandlingAndSellerUploadConsent.cs;tests/MarketIntelligence/MHP_0410Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
