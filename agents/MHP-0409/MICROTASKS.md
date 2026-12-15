# MHP-0409 — bounded existing microtasks

**Story:** Audit Maharashtra official document retrieval rights by intended use  
**Parent epic:** EP-71  
**Dependencies:** MHP-0308;MHP-0374  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0817 — Implement smallest contract slice and synthetic fixture — Audit Maharashtra official document retrieval rights by intended use
- **Scope:** Implement source per use direct lookup storage analysis paid redistribution. Complete only half-story slice.
- **Specific acceptance:** Each source has approved use flags and human owner before activation; include V5-T0409 evidence before Done.
- **Hard prerequisites:** MHP-0308;MHP-0374
- **Target paths (planned):** src/api/Features/DataRights/AuditMaharashtraOfficialDocumentRetrievalRightsByIntend.cs;tests/MarketIntelligence/MHP_0409Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0818 — Run focused tests and document review evidence — Audit Maharashtra official document retrieval rights by intended use
- **Scope:** Test and document source per use direct lookup storage analysis paid redistribution. Complete only half-story slice.
- **Specific acceptance:** Citizen-view login alone not marked as bulk analytics license; include V5-T0409 evidence before Done.
- **Hard prerequisites:** MHT-0817
- **Target paths (planned):** src/api/Features/DataRights/AuditMaharashtraOfficialDocumentRetrievalRightsByIntend.cs;tests/MarketIntelligence/MHP_0409Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
