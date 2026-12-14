# MHP-0407 — bounded existing microtasks

**Story:** Create land parcel and survey number search detail page  
**Parent epic:** EP-70  
**Dependencies:** MHP-0406;MHP-0390  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0813 — Implement smallest contract slice and synthetic fixture — Create land parcel and survey number search detail page
- **Scope:** Implement parcel reference, land use, status, map pin plus zone confidence. Complete only half-story slice.
- **Specific acceptance:** User can query Gat/CTS with district/village scoping and view price evidence; include V5-T0407 evidence before Done.
- **Hard prerequisites:** MHP-0406;MHP-0390
- **Target paths (planned):** apps/web/src/features/market/CreateLandParcelAndSurveyNumberSearchDetailPage.tsx;tests/MarketIntelligence/MHP_0407Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0814 — Run focused tests and document review evidence — Create land parcel and survey number search detail page
- **Scope:** Test and document parcel reference, land use, status, map pin plus zone confidence. Complete only half-story slice.
- **Specific acceptance:** Exact legal parcel boundary not fabricated from Google map; include V5-T0407 evidence before Done.
- **Hard prerequisites:** MHT-0813
- **Target paths (planned):** apps/web/src/features/market/CreateLandParcelAndSurveyNumberSearchDetailPage.tsx;tests/MarketIntelligence/MHP_0407Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
