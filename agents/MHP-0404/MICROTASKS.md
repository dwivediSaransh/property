# MHP-0404 — bounded existing microtasks

**Story:** Design free preview versus premium society rate card  
**Parent epic:** EP-70  
**Dependencies:** MHP-0403;MHP-0384;MHP-0345  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0807 — Implement smallest contract slice and synthetic fixture — Design free preview versus premium society rate card
- **Scope:** Implement blur/no-number preview and entitled metric panel. Complete only half-story slice.
- **Specific acceptance:** Free buyer sees availability/coverage without revealing paid values; include V5-T0404 evidence before Done.
- **Hard prerequisites:** MHP-0403;MHP-0384;MHP-0345
- **Target paths (planned):** apps/web/src/features/market/DesignFreePreviewVersusPremiumSocietyRateCard.tsx;tests/MarketIntelligence/MHP_0404Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0808 — Run focused tests and document review evidence — Design free preview versus premium society rate card
- **Scope:** Test and document blur/no-number preview and entitled metric panel. Complete only half-story slice.
- **Specific acceptance:** Subscription on one account cannot leak paid data via share URL; include V5-T0404 evidence before Done.
- **Hard prerequisites:** MHT-0807
- **Target paths (planned):** apps/web/src/features/market/DesignFreePreviewVersusPremiumSocietyRateCard.tsx;tests/MarketIntelligence/MHP_0404Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
