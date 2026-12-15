# MHP-0414 — bounded existing microtasks

**Story:** Create market coverage approval gate by locality  
**Parent epic:** EP-71  
**Dependencies:** MHP-0413;MHP-0384  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0827 — Implement smallest contract slice and synthetic fixture — Create market coverage approval gate by locality
- **Scope:** Implement manual signoff data license n sample BHK match health and freshness. Complete only half-story slice.
- **Specific acceptance:** Pune/PCMC locality enabled individually with evidence before premium sale; include V5-T0414 evidence before Done.
- **Hard prerequisites:** MHP-0413;MHP-0384
- **Target paths (planned):** src/api/Features/DataRights/CreateMarketCoverageApprovalGateByLocality.cs;tests/MarketIntelligence/MHP_0414Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0828 — Run focused tests and document review evidence — Create market coverage approval gate by locality
- **Scope:** Test and document manual signoff data license n sample BHK match health and freshness. Complete only half-story slice.
- **Specific acceptance:** Unapproved locality remains preview only; include V5-T0414 evidence before Done.
- **Hard prerequisites:** MHT-0827
- **Target paths (planned):** src/api/Features/DataRights/CreateMarketCoverageApprovalGateByLocality.cs;tests/MarketIntelligence/MHP_0414Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
