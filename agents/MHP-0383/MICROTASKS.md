# MHP-0383 — bounded existing microtasks

**Story:** Build society price range confidence and suppression  
**Parent epic:** EP-66  
**Dependencies:** MHP-0382;MHP-0311  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0765 — Implement smallest contract slice and synthetic fixture — Build society price range confidence and suppression
- **Scope:** Implement coverage ratio match score sample threshold temporal freshness. Complete only half-story slice.
- **Specific acceptance:** Sparse 2BHK records show source coverage, n and withheld median; include V5-T0383 evidence before Done.
- **Hard prerequisites:** MHP-0382;MHP-0311
- **Target paths (planned):** src/api/Features/MarketIntelligence/BuildSocietyPriceRangeConfidenceAndSuppression.cs;tests/MarketIntelligence/MHP_0383Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0766 — Run focused tests and document review evidence — Build society price range confidence and suppression
- **Scope:** Test and document coverage ratio match score sample threshold temporal freshness. Complete only half-story slice.
- **Specific acceptance:** Small-cell individual deed inference from filters fails privacy tests; include V5-T0383 evidence before Done.
- **Hard prerequisites:** MHT-0765
- **Target paths (planned):** src/api/Features/MarketIntelligence/BuildSocietyPriceRangeConfidenceAndSuppression.cs;tests/MarketIntelligence/MHP_0383Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
