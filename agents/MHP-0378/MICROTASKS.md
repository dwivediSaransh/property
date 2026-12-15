# MHP-0378 — bounded existing microtasks

**Story:** Create discrepancy reconciliation and correction audit  
**Parent epic:** EP-65  
**Dependencies:** MHP-0377;MHP-0318  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0755 — Implement smallest contract slice and synthetic fixture — Create discrepancy reconciliation and correction audit
- **Scope:** Implement review queue for duplicates, values, area, society/parcel mismatch. Complete only half-story slice.
- **Specific acceptance:** Corrected match invalidates derived price/heatmap snapshots; include V5-T0378 evidence before Done.
- **Hard prerequisites:** MHP-0377;MHP-0318
- **Target paths (planned):** src/api/Features/Deeds/CreateDiscrepancyReconciliationAndCorrectionAudit.cs;tests/MarketIntelligence/MHP_0378Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0756 — Run focused tests and document review evidence — Create discrepancy reconciliation and correction audit
- **Scope:** Test and document review queue for duplicates, values, area, society/parcel mismatch. Complete only half-story slice.
- **Specific acceptance:** Manual correction may not delete original immutable source evidence; include V5-T0378 evidence before Done.
- **Hard prerequisites:** MHT-0755
- **Target paths (planned):** src/api/Features/Deeds/CreateDiscrepancyReconciliationAndCorrectionAudit.cs;tests/MarketIntelligence/MHP_0378Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
