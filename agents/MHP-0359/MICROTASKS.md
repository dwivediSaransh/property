# MHP-0359 — bounded existing microtasks

**Story:** Add geo confidence resolver with review queue  
**Parent epic:** EP-62  
**Dependencies:** MHP-0358;MHP-0356  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0717 — Implement smallest contract slice and synthetic fixture — Add geo confidence resolver with review queue
- **Scope:** Implement location match candidate scorer and manual review for alias collisions. Complete only half-story slice.
- **Specific acceptance:** Ambiguous society and village candidates are held for reviewer selection; include V5-T0359 evidence before Done.
- **Hard prerequisites:** MHP-0358;MHP-0356
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddGeoConfidenceResolverWithReviewQueue.cs;tests/MarketIntelligence/MHP_0359Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0718 — Run focused tests and document review evidence — Add geo confidence resolver with review queue
- **Scope:** Test and document location match candidate scorer and manual review for alias collisions. Complete only half-story slice.
- **Specific acceptance:** Low confidence cannot auto-link a deed or official document; include V5-T0359 evidence before Done.
- **Hard prerequisites:** MHT-0717
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddGeoConfidenceResolverWithReviewQueue.cs;tests/MarketIntelligence/MHP_0359Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
