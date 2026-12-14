# MHP-0396 — bounded existing microtasks

**Story:** Add seller abuse report block and deletion controls  
**Parent epic:** EP-68  
**Dependencies:** MHP-0395;MHP-0305  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0791 — Implement smallest contract slice and synthetic fixture — Add seller abuse report block and deletion controls
- **Scope:** Implement spam rate caps account action, privacy deletion workflow. Complete only half-story slice.
- **Specific acceptance:** Admin can block abusive buyer or false seller and audit enforcement; include V5-T0396 evidence before Done.
- **Hard prerequisites:** MHP-0395;MHP-0305
- **Target paths (planned):** src/api/Features/SellerIntent/AddSellerAbuseReportBlockAndDeletionControls.cs;tests/MarketIntelligence/MHP_0396Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0792 — Run focused tests and document review evidence — Add seller abuse report block and deletion controls
- **Scope:** Test and document spam rate caps account action, privacy deletion workflow. Complete only half-story slice.
- **Specific acceptance:** Deleted opt-in must not remain discoverable in caches; include V5-T0396 evidence before Done.
- **Hard prerequisites:** MHT-0791
- **Target paths (planned):** src/api/Features/SellerIntent/AddSellerAbuseReportBlockAndDeletionControls.cs;tests/MarketIntelligence/MHP_0396Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
