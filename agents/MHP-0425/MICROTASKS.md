# MHP-0425 — bounded existing microtasks

**Story:** Execute paid society and land field pilot with controlled coverage  
**Parent epic:** EP-73  
**Dependencies:** MHP-0424;MHP-0414;MHP-0420  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0849 — Implement smallest contract slice and synthetic fixture — Execute paid society and land field pilot with controlled coverage
- **Scope:** Implement locality approval report, licensed sample quality and verified support plan. Complete only half-story slice.
- **Specific acceptance:** Only approved society/locality segments ship, with documented metrics and support; include V5-T0425 evidence before Done.
- **Hard prerequisites:** MHP-0424;MHP-0414;MHP-0420
- **Target paths (planned):** tests/E2E/MarketIntelligence/ExecutePaidSocietyAndLandFieldPilotWithControlledCoveTests.cs;tests/MarketIntelligence/MHP_0425Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0850 — Run focused tests and document review evidence — Execute paid society and land field pilot with controlled coverage
- **Scope:** Test and document locality approval report, licensed sample quality and verified support plan. Complete only half-story slice.
- **Specific acceptance:** Lack of source-rights approval blocks paid figures, free platform still works; include V5-T0425 evidence before Done.
- **Hard prerequisites:** MHT-0849
- **Target paths (planned):** tests/E2E/MarketIntelligence/ExecutePaidSocietyAndLandFieldPilotWithControlledCoveTests.cs;tests/MarketIntelligence/MHP_0425Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
