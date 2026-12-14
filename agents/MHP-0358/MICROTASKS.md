# MHP-0358 — bounded existing microtasks

**Story:** Build locality polygon and survey map provenance store  
**Parent epic:** EP-62  
**Dependencies:** MHP-0357  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0715 — Implement smallest contract slice and synthetic fixture — Build locality polygon and survey map provenance store
- **Scope:** Implement SQL geography polygon, boundary source, valid dates, precision class. Complete only half-story slice.
- **Specific acceptance:** Map polygon has source identifier and accuracy label; no cadastral boundary inferred from road map; include V5-T0358 evidence before Done.
- **Hard prerequisites:** MHP-0357
- **Target paths (planned):** src/api/Features/MarketIntelligence/BuildLocalityPolygonAndSurveyMapProvenanceStore.cs;tests/MarketIntelligence/MHP_0358Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0716 — Run focused tests and document review evidence — Build locality polygon and survey map provenance store
- **Scope:** Test and document SQL geography polygon, boundary source, valid dates, precision class. Complete only half-story slice.
- **Specific acceptance:** Absent approved official polygon returns pin/approximate radius rather than exact boundary; include V5-T0358 evidence before Done.
- **Hard prerequisites:** MHT-0715
- **Target paths (planned):** src/api/Features/MarketIntelligence/BuildLocalityPolygonAndSurveyMapProvenanceStore.cs;tests/MarketIntelligence/MHP_0358Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
