# MHP-0416 — bounded existing microtasks

**Story:** Render secure native premium society comparison view  
**Parent epic:** EP-72  
**Dependencies:** MHP-0415;MHP-0404  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0831 — Implement smallest contract slice and synthetic fixture — Render secure native premium society comparison view
- **Scope:** Implement median ASR ask triad with suppression and entitlement. Complete only half-story slice.
- **Specific acceptance:** Native displays exactly same registered price sample/area basis as web; include V5-T0416 evidence before Done.
- **Hard prerequisites:** MHP-0415;MHP-0404
- **Target paths (planned):** apps/mobile/src/features/market/RenderSecureNativePremiumSocietyComparisonView.tsx;tests/MarketIntelligence/MHP_0416Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0832 — Run focused tests and document review evidence — Render secure native premium society comparison view
- **Scope:** Test and document median ASR ask triad with suppression and entitlement. Complete only half-story slice.
- **Specific acceptance:** No premium data exposed via navigation deep link; include V5-T0416 evidence before Done.
- **Hard prerequisites:** MHT-0831
- **Target paths (planned):** apps/mobile/src/features/market/RenderSecureNativePremiumSocietyComparisonView.tsx;tests/MarketIntelligence/MHP_0416Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
