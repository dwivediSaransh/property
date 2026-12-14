# MHP-0391 — bounded existing microtasks

**Story:** Private willing-seller opt-in without documents  
**Parent epic:** EP-68  
**Dependencies:** MHP-0289;MHP-0357;MHP-0427  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0781 — Implement smallest contract slice and synthetic fixture — Define seller intent opt-in and authority contract
- **Scope:** Implement seller interest status willing/open/later and consent/matching rules. Complete only half-story slice.
- **Specific acceptance:** Owner or authorized agent explicitly opts in before any lead publication; include V5-T0391 evidence before Done.
- **Hard prerequisites:** MHP-0289;MHP-0357
- **Target paths (planned):** src/api/Features/SellerIntent/DefineSellerIntentOptInAndAuthorityContract.cs;tests/MarketIntelligence/MHP_0391Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0782 — Run focused tests and document review evidence — Define seller intent opt-in and authority contract
- **Scope:** Test and document seller interest status willing/open/later and consent/matching rules. Complete only half-story slice.
- **Specific acceptance:** Land registry holder never auto-marked willing-to-sell; include V5-T0391 evidence before Done.
- **Hard prerequisites:** MHT-0781
- **Target paths (planned):** src/api/Features/SellerIntent/DefineSellerIntentOptInAndAuthorityContract.cs;tests/MarketIntelligence/MHP_0391Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
