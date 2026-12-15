# MHP-0402 — bounded existing microtasks

**Story:** Add time slider and map coverage legend  
**Parent epic:** EP-69  
**Dependencies:** MHP-0401;MHP-0366  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0803 — Implement smallest contract slice and synthetic fixture — Add time slider and map coverage legend
- **Scope:** Implement month control, missing-data overlay, performance fallback. Complete only half-story slice.
- **Specific acceptance:** Changing month updates counts and shows data freshness per layer; include V5-T0402 evidence before Done.
- **Hard prerequisites:** MHP-0401;MHP-0366
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddTimeSliderAndMapCoverageLegend.cs;tests/MarketIntelligence/MHP_0402Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0804 — Run focused tests and document review evidence — Add time slider and map coverage legend
- **Scope:** Test and document month control, missing-data overlay, performance fallback. Complete only half-story slice.
- **Specific acceptance:** Outdated or revoked data shows unavailable state and no cached figures; include V5-T0402 evidence before Done.
- **Hard prerequisites:** MHT-0803
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddTimeSliderAndMapCoverageLegend.cs;tests/MarketIntelligence/MHP_0402Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
