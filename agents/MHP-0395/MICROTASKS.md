# MHP-0395 — bounded existing microtasks

**Story:** Implement dual-consent introduction workflow  
**Parent epic:** EP-68  
**Dependencies:** MHP-0394;MHP-0289  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0789 — Implement smallest contract slice and synthetic fixture — Implement dual-consent introduction workflow
- **Scope:** Implement buyer inquiry + seller acceptance reveals chat/contact via secure channel. Complete only half-story slice.
- **Specific acceptance:** Contact is shared only after both consent and access policy checks; include V5-T0395 evidence before Done.
- **Hard prerequisites:** MHP-0394;MHP-0289
- **Target paths (planned):** src/api/Features/SellerIntent/ImplementDualConsentIntroductionWorkflow.cs;tests/MarketIntelligence/MHP_0395Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0790 — Run focused tests and document review evidence — Implement dual-consent introduction workflow
- **Scope:** Test and document buyer inquiry + seller acceptance reveals chat/contact via secure channel. Complete only half-story slice.
- **Specific acceptance:** Cancel or expire prevents future contact visibility; include V5-T0395 evidence before Done.
- **Hard prerequisites:** MHT-0789
- **Target paths (planned):** src/api/Features/SellerIntent/ImplementDualConsentIntroductionWorkflow.cs;tests/MarketIntelligence/MHP_0395Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
