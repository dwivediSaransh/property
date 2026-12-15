# MHP-0266 — bounded existing microtasks

**Story:** Persist draft with field-level conditional validation  
**Parent epic:** EP-47  
**Dependencies:** MHP-0265;MHP-0244  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0531 — Implement persist draft with field-level conditional validation
- **Scope:** Validate per step; persist versioned fields and change audit; return next required fields
- **Specific acceptance:** Task implement: Allow partial step saves; enforce fields on publish not on intermediate draft; Switching plot to flat clears incompatible hidden fields with warning
- **Hard prerequisites:** MHP-0265;MHP-0244
- **Target paths (planned):** services/api/Application/Listings/SaveSellerDraft.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0532 — Test and document persist draft with field-level conditional validation
- **Scope:** Execute MHP-0266-POS, MHP-0266-NEG, MHP-0266-AUTH and MHP-0266-REPLAY/MHP-0266-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0266-POS; MHP-0266-NEG; MHP-0266-AUTH; MHP-0266-REPLAY; MHP-0266-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0531
- **Target paths (planned):** services/api/Application/Listings/SaveSellerDraft.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
