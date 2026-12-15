# MHP-0362 — bounded existing microtasks

**Story:** Implement Places New autocomplete adapter  
**Parent epic:** EP-63  
**Dependencies:** MHP-0361;MHP-0360  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0723 — Implement smallest contract slice and synthetic fixture — Implement Places New autocomplete adapter
- **Scope:** Implement debounced location suggestions with session tokens and field masks. Complete only half-story slice.
- **Specific acceptance:** Locality query resolves candidate with session token and typed geo backend; include V5-T0362 evidence before Done.
- **Hard prerequisites:** MHP-0361;MHP-0360
- **Target paths (planned):** apps/web/src/features/market/ImplementPlacesNewAutocompleteAdapter.tsx;tests/MarketIntelligence/MHP_0362Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0724 — Run focused tests and document review evidence — Implement Places New autocomplete adapter
- **Scope:** Test and document debounced location suggestions with session tokens and field masks. Complete only half-story slice.
- **Specific acceptance:** Autocomplete cannot become private ownership records cache; include V5-T0362 evidence before Done.
- **Hard prerequisites:** MHT-0723
- **Target paths (planned):** apps/web/src/features/market/ImplementPlacesNewAutocompleteAdapter.tsx;tests/MarketIntelligence/MHP_0362Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
