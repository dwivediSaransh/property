# MHP-0258 — bounded existing microtasks

**Story:** Test rural/urban geocoding and accuracy disclosures  
**Parent epic:** EP-45  
**Dependencies:** MHP-0257  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0515 — Implement test rural/urban geocoding and accuracy disclosures
- **Scope:** Load synthetic MH fixtures; compare search count and map count; assert accuracy labels
- **Specific acceptance:** Task implement: Confirm disambiguation, km units, seller pin privacy and city/rural parity; False matched cadastral parcel causes explicit review warning
- **Hard prerequisites:** MHP-0257
- **Target paths (planned):** tests/geo/MaharashtraParcelLocationTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0516 — Test and document test rural/urban geocoding and accuracy disclosures
- **Scope:** Execute MHP-0258-POS, MHP-0258-NEG, MHP-0258-AUTH and MHP-0258-REPLAY/MHP-0258-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0258-POS; MHP-0258-NEG; MHP-0258-AUTH; MHP-0258-REPLAY; MHP-0258-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0515
- **Target paths (planned):** tests/geo/MaharashtraParcelLocationTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
