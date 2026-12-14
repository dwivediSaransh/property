# MHP-0392 — bounded existing microtasks

**Story:** Enable private land-selling interest without deed uploads  
**Parent epic:** EP-68  
**Dependencies:** MHP-0391;MHP-0247;MHP-0439  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0783 — Implement smallest contract slice and synthetic fixture — Build private interested-in-selling land onboarding
- **Scope:** Implement owner/agent declaration, parcel reference, price optional, private listing. Complete only half-story slice.
- **Specific acceptance:** Seller can signal may sell without immediately publishing address or identity; include V5-T0392 evidence before Done.
- **Hard prerequisites:** MHP-0391;MHP-0247
- **Target paths (planned):** src/api/Features/SellerIntent/BuildPrivateInterestedInSellingLandOnboarding.cs;tests/MarketIntelligence/MHP_0392Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0784 — Run focused tests and document review evidence — Build private interested-in-selling land onboarding
- **Scope:** Test and document owner/agent declaration, parcel reference, price optional, private listing. Complete only half-story slice.
- **Specific acceptance:** Unverified agent cannot impersonate owner; include V5-T0392 evidence before Done.
- **Hard prerequisites:** MHT-0783
- **Target paths (planned):** src/api/Features/SellerIntent/BuildPrivateInterestedInSellingLandOnboarding.cs;tests/MarketIntelligence/MHP_0392Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
