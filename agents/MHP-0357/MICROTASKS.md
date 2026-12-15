# MHP-0357 — bounded existing microtasks

**Story:** Implement survey Gat CTS and ULPIN parcel reference model  
**Parent epic:** EP-62  
**Dependencies:** MHP-0356;MHP-0355;MHP-0332  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0713 — Implement smallest contract slice and synthetic fixture — Implement survey Gat CTS and ULPIN parcel reference model
- **Scope:** Implement parcel reference and optional cadastral polygon model with source accuracy. Complete only half-story slice.
- **Specific acceptance:** Survey/Gat/CTS queries always include district taluka village or office context; include V5-T0357 evidence before Done.
- **Hard prerequisites:** MHP-0356;MHP-0355;MHP-0332
- **Target paths (planned):** src/api/Features/MarketIntelligence/ImplementSurveyGatCtsAndUlpinParcelReferenceModel.cs;tests/MarketIntelligence/MHP_0357Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0714 — Run focused tests and document review evidence — Implement survey Gat CTS and ULPIN parcel reference model
- **Scope:** Test and document parcel reference and optional cadastral polygon model with source accuracy. Complete only half-story slice.
- **Specific acceptance:** Same survey number in different villages cannot collide; include V5-T0357 evidence before Done.
- **Hard prerequisites:** MHT-0713
- **Target paths (planned):** src/api/Features/MarketIntelligence/ImplementSurveyGatCtsAndUlpinParcelReferenceModel.cs;tests/MarketIntelligence/MHP_0357Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
