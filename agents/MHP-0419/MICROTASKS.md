# MHP-0419 — bounded existing microtasks

**Story:** Implement watchlist alert preferences and notification deep links  
**Parent epic:** EP-72  
**Dependencies:** MHP-0418;MHP-0408  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0837 — Implement smallest contract slice and synthetic fixture — Implement watchlist alert preferences and notification deep links
- **Scope:** Implement preferences quiet hours revoke access and localized text. Complete only half-story slice.
- **Specific acceptance:** Opted-in user sees saved society alert and correct target page; include V5-T0419 evidence before Done.
- **Hard prerequisites:** MHP-0418;MHP-0408
- **Target paths (planned):** apps/mobile/src/features/market/ImplementWatchlistAlertPreferencesAndNotificationDeepLi.tsx;tests/MarketIntelligence/MHP_0419Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0838 — Run focused tests and document review evidence — Implement watchlist alert preferences and notification deep links
- **Scope:** Test and document preferences quiet hours revoke access and localized text. Complete only half-story slice.
- **Specific acceptance:** Unsubscribed users receive no paid-marketing push; include V5-T0419 evidence before Done.
- **Hard prerequisites:** MHT-0837
- **Target paths (planned):** apps/mobile/src/features/market/ImplementWatchlistAlertPreferencesAndNotificationDeepLi.tsx;tests/MarketIntelligence/MHP_0419Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
