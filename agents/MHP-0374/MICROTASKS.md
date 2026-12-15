# MHP-0374 — bounded existing microtasks

**Story:** Capture Index-II deed fields and source provenance adapter  
**Parent epic:** EP-65  
**Dependencies:** MHP-0373;MHP-0308  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0747 — Implement smallest contract slice and synthetic fixture — Capture Index-II deed fields and source provenance adapter
- **Scope:** Implement manual/licensed document input with doc number SRO year and rights key. Complete only half-story slice.
- **Specific acceptance:** Record retains registration year, execution date, SRO and source access scope; include V5-T0374 evidence before Done.
- **Hard prerequisites:** MHP-0373;MHP-0308
- **Target paths (planned):** src/api/Features/Deeds/CaptureIndexIiDeedFieldsAndSourceProvenanceAdapter.cs;tests/MarketIntelligence/MHP_0374Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0748 — Run focused tests and document review evidence — Capture Index-II deed fields and source provenance adapter
- **Scope:** Test and document manual/licensed document input with doc number SRO year and rights key. Complete only half-story slice.
- **Specific acceptance:** Public portal scraping or captcha bypass not implemented; include V5-T0374 evidence before Done.
- **Hard prerequisites:** MHT-0747
- **Target paths (planned):** src/api/Features/Deeds/CaptureIndexIiDeedFieldsAndSourceProvenanceAdapter.cs;tests/MarketIntelligence/MHP_0374Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
