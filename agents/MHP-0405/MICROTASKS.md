# MHP-0405 — bounded existing microtasks

**Story:** Create side-by-side seller asking registered ASR card  
**Parent epic:** EP-70  
**Dependencies:** MHP-0404;MHP-0390  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0809 — Implement smallest contract slice and synthetic fixture — Create side-by-side seller asking registered ASR card
- **Scope:** Implement price basis label sample range rate date provenance badge. Complete only half-story slice.
- **Specific acceptance:** Card clearly separates registered consideration ASR and asking price; include V5-T0405 evidence before Done.
- **Hard prerequisites:** MHP-0404;MHP-0390
- **Target paths (planned):** apps/web/src/features/market/CreateSideBySideSellerAskingRegisteredAsrCard.tsx;tests/MarketIntelligence/MHP_0405Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0810 — Run focused tests and document review evidence — Create side-by-side seller asking registered ASR card
- **Scope:** Test and document price basis label sample range rate date provenance badge. Complete only half-story slice.
- **Specific acceptance:** No automatic assertion of property fairness or seller loss; include V5-T0405 evidence before Done.
- **Hard prerequisites:** MHT-0809
- **Target paths (planned):** apps/web/src/features/market/CreateSideBySideSellerAskingRegisteredAsrCard.tsx;tests/MarketIntelligence/MHP_0405Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
