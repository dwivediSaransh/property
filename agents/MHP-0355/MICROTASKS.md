# MHP-0355 — bounded existing microtasks

**Story:** Create canonical geo entity identifiers  
**Parent epic:** EP-62  
**Dependencies:** MHP-0325  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0709 — Implement smallest contract slice and synthetic fixture — Create canonical geo entity identifiers
- **Scope:** Implement geo registry; district/taluka/village/locality/ward IDs and alias keys. Complete only half-story slice.
- **Specific acceptance:** Entity record persists separate govt code, marketing locality and normalized alias; include V5-T0355 evidence before Done.
- **Hard prerequisites:** MHP-0325
- **Target paths (planned):** src/api/Features/MarketIntelligence/CreateCanonicalGeoEntityIdentifiers.cs;tests/MarketIntelligence/MHP_0355Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0710 — Run focused tests and document review evidence — Create canonical geo entity identifiers
- **Scope:** Test and document geo registry; district/taluka/village/locality/ward IDs and alias keys. Complete only half-story slice.
- **Specific acceptance:** Unknown alias returns ambiguous matches, not an invented geo ID; include V5-T0355 evidence before Done.
- **Hard prerequisites:** MHT-0709
- **Target paths (planned):** src/api/Features/MarketIntelligence/CreateCanonicalGeoEntityIdentifiers.cs;tests/MarketIntelligence/MHP_0355Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
