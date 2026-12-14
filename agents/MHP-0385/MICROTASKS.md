# MHP-0385 — bounded existing microtasks

**Story:** Model land class and legal-use fields separately  
**Parent epic:** EP-67  
**Dependencies:** MHP-0357;MHP-0319  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0769 — Implement smallest contract slice and synthetic fixture — Model land class and legal-use fields separately
- **Scope:** Implement agricultural NA residential industrial landUse evidence and confidence. Complete only half-story slice.
- **Specific acceptance:** Agri and approved NA land differ in category and comparable pool; include V5-T0385 evidence before Done.
- **Hard prerequisites:** MHP-0357;MHP-0319
- **Target paths (planned):** src/api/Features/MarketIntelligence/ModelLandClassAndLegalUseFieldsSeparately.cs;tests/MarketIntelligence/MHP_0385Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0770 — Run focused tests and document review evidence — Model land class and legal-use fields separately
- **Scope:** Test and document agricultural NA residential industrial landUse evidence and confidence. Complete only half-story slice.
- **Specific acceptance:** Seller marking NA cannot automatically imply permitted NA use; include V5-T0385 evidence before Done.
- **Hard prerequisites:** MHT-0769
- **Target paths (planned):** src/api/Features/MarketIntelligence/ModelLandClassAndLegalUseFieldsSeparately.cs;tests/MarketIntelligence/MHP_0385Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
