# MHP-0369 — bounded existing microtasks

**Story:** Implement configuration evidence source and confidence  
**Parent epic:** EP-64  
**Dependencies:** MHP-0368;MHP-0332  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0737 — Implement smallest contract slice and synthetic fixture — Implement configuration evidence source and confidence
- **Scope:** Implement BHK derived only from supported deed/plan/listing with source flag. Complete only half-story slice.
- **Specific acceptance:** BHK value includes source and confidence; unknown remains unknown; include V5-T0369 evidence before Done.
- **Hard prerequisites:** MHP-0368;MHP-0332
- **Target paths (planned):** src/api/Features/MarketIntelligence/ImplementConfigurationEvidenceSourceAndConfidence.cs;tests/MarketIntelligence/MHP_0369Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0738 — Run focused tests and document review evidence — Implement configuration evidence source and confidence
- **Scope:** Test and document BHK derived only from supported deed/plan/listing with source flag. Complete only half-story slice.
- **Specific acceptance:** Heuristic area-only BHK inference not treated as registered fact; include V5-T0369 evidence before Done.
- **Hard prerequisites:** MHT-0737
- **Target paths (planned):** src/api/Features/MarketIntelligence/ImplementConfigurationEvidenceSourceAndConfidence.cs;tests/MarketIntelligence/MHP_0369Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
