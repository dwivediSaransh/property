# MHP-0363 — bounded existing microtasks

**Story:** Implement visible-viewport property and seller search  
**Parent epic:** EP-63  
**Dependencies:** MHP-0362;MHP-0248  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0725 — Implement smallest contract slice and synthetic fixture — Implement visible-viewport property and seller search
- **Scope:** Implement viewport bounds, type/price/BHK/area filters, geo service. Complete only half-story slice.
- **Specific acceptance:** Moving map updates counts and clustered active listings with source states; include V5-T0363 evidence before Done.
- **Hard prerequisites:** MHP-0362;MHP-0248
- **Target paths (planned):** apps/web/src/features/market/ImplementVisibleViewportPropertyAndSellerSearch.tsx;tests/MarketIntelligence/MHP_0363Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0726 — Run focused tests and document review evidence — Implement visible-viewport property and seller search
- **Scope:** Test and document viewport bounds, type/price/BHK/area filters, geo service. Complete only half-story slice.
- **Specific acceptance:** No nearby sale listings must not imply no willing owners exist; include V5-T0363 evidence before Done.
- **Hard prerequisites:** MHT-0725
- **Target paths (planned):** apps/web/src/features/market/ImplementVisibleViewportPropertyAndSellerSearch.tsx;tests/MarketIntelligence/MHP_0363Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
