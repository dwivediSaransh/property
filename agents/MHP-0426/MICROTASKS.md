# MHP-0426 — bounded existing microtasks

**Story:** Write launch certificate rollback and post-release monitoring checklist  
**Parent epic:** EP-73  
**Dependencies:** MHP-0425;MHP-0354;MHP-0306  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0851 — Implement smallest contract slice and synthetic fixture — Write launch certificate rollback and post-release monitoring checklist
- **Scope:** Implement signoff responsibilities incident backout data deletion and complaint flows. Complete only half-story slice.
- **Specific acceptance:** Human signoff from legal security data quality and mobile leads before switch; include V5-T0426 evidence before Done.
- **Hard prerequisites:** MHP-0425;MHP-0354;MHP-0306
- **Target paths (planned):** tests/E2E/MarketIntelligence/WriteLaunchCertificateRollbackAndPostReleaseMonitoringTests.cs;tests/MarketIntelligence/MHP_0426Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0852 — Run focused tests and document review evidence — Write launch certificate rollback and post-release monitoring checklist
- **Scope:** Test and document signoff responsibilities incident backout data deletion and complaint flows. Complete only half-story slice.
- **Specific acceptance:** Synthetic test pass cannot be recorded as production E2E pass; include V5-T0426 evidence before Done.
- **Hard prerequisites:** MHT-0851
- **Target paths (planned):** tests/E2E/MarketIntelligence/WriteLaunchCertificateRollbackAndPostReleaseMonitoringTests.cs;tests/MarketIntelligence/MHP_0426Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
