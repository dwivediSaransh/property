# MHP-0372 — bounded existing microtasks

**Story:** Publish society configuration catalog API  
**Parent epic:** EP-64  
**Dependencies:** MHP-0371;MHP-0360  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0743 — Implement smallest contract slice and synthetic fixture — Publish society configuration catalog API
- **Scope:** Implement society(id)->towers/configuration buckets with evidence states. Complete only half-story slice.
- **Specific acceptance:** Web/mobile can browse 1/2/3 BHK and unknown separately; include V5-T0372 evidence before Done.
- **Hard prerequisites:** MHP-0371;MHP-0360
- **Target paths (planned):** src/api/Features/MarketIntelligence/PublishSocietyConfigurationCatalogApi.cs;tests/MarketIntelligence/MHP_0372Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0744 — Run focused tests and document review evidence — Publish society configuration catalog API
- **Scope:** Test and document society(id)->towers/configuration buckets with evidence states. Complete only half-story slice.
- **Specific acceptance:** Users cannot enumerate private flat owner identities; include V5-T0372 evidence before Done.
- **Hard prerequisites:** MHT-0743
- **Target paths (planned):** src/api/Features/MarketIntelligence/PublishSocietyConfigurationCatalogApi.cs;tests/MarketIntelligence/MHP_0372Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
