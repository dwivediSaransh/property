# MHP-0356 — bounded existing microtasks

**Story:** Implement society and building directory schema  
**Parent epic:** EP-62  
**Dependencies:** MHP-0355  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0711 — Implement smallest contract slice and synthetic fixture — Implement society and building directory schema
- **Scope:** Implement society/building/tower stable IDs and address-variant tables. Complete only half-story slice.
- **Specific acceptance:** Same society with alternate spelling resolves to one canonical record after moderation; include V5-T0356 evidence before Done.
- **Hard prerequisites:** MHP-0355
- **Target paths (planned):** src/api/Features/MarketIntelligence/ImplementSocietyAndBuildingDirectorySchema.cs;tests/MarketIntelligence/MHP_0356Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0712 — Run focused tests and document review evidence — Implement society and building directory schema
- **Scope:** Test and document society/building/tower stable IDs and address-variant tables. Complete only half-story slice.
- **Specific acceptance:** Two neighboring societies never auto-merge on matching pin; include V5-T0356 evidence before Done.
- **Hard prerequisites:** MHT-0711
- **Target paths (planned):** src/api/Features/MarketIntelligence/ImplementSocietyAndBuildingDirectorySchema.cs;tests/MarketIntelligence/MHP_0356Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
