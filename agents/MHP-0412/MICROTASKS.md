# MHP-0412 — bounded existing microtasks

**Story:** Build data confidence correction appeal workflow  
**Parent epic:** EP-71  
**Dependencies:** MHP-0411;MHP-0378  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0823 — Implement smallest contract slice and synthetic fixture — Build data confidence correction appeal workflow
- **Scope:** Implement source dispute, society identity correction, reaggregate queue. Complete only half-story slice.
- **Specific acceptance:** Reviewer corrects wrong BHK and invalidates cached median; include V5-T0412 evidence before Done.
- **Hard prerequisites:** MHP-0411;MHP-0378
- **Target paths (planned):** src/api/Features/DataRights/BuildDataConfidenceCorrectionAppealWorkflow.cs;tests/MarketIntelligence/MHP_0412Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0824 — Run focused tests and document review evidence — Build data confidence correction appeal workflow
- **Scope:** Test and document source dispute, society identity correction, reaggregate queue. Complete only half-story slice.
- **Specific acceptance:** No hard delete of audit/source on correction; include V5-T0412 evidence before Done.
- **Hard prerequisites:** MHT-0823
- **Target paths (planned):** src/api/Features/DataRights/BuildDataConfidenceCorrectionAppealWorkflow.cs;tests/MarketIntelligence/MHP_0412Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
