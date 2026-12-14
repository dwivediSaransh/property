# MHP-0393 — bounded existing microtasks

**Story:** Build nearby buyer wanted request and geofence  
**Parent epic:** EP-68  
**Dependencies:** MHP-0392;MHP-0363  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0785 — Implement smallest contract slice and synthetic fixture — Build nearby buyer wanted request and geofence
- **Scope:** Implement buyer preferred property type plot size budget radius timeline. Complete only half-story slice.
- **Specific acceptance:** Opted-in sellers matching area receive aggregate buyer demand alert; include V5-T0393 evidence before Done.
- **Hard prerequisites:** MHP-0392;MHP-0363
- **Target paths (planned):** src/api/Features/SellerIntent/BuildNearbyBuyerWantedRequestAndGeofence.cs;tests/MarketIntelligence/MHP_0393Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0786 — Run focused tests and document review evidence — Build nearby buyer wanted request and geofence
- **Scope:** Test and document buyer preferred property type plot size budget radius timeline. Complete only half-story slice.
- **Specific acceptance:** Buyers cannot see hidden seller pins or identities; include V5-T0393 evidence before Done.
- **Hard prerequisites:** MHT-0785
- **Target paths (planned):** src/api/Features/SellerIntent/BuildNearbyBuyerWantedRequestAndGeofence.cs;tests/MarketIntelligence/MHP_0393Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
