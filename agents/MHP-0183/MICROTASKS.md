# MHP-0183 — bounded existing microtasks

**Story:** Generate synthetic demo listings  
**Parent epic:** EP-36  
**Dependencies:** MHP-0181  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0365 — Implement generate synthetic demo listings
- **Scope:** Demo shows flat, land and commercial categories with clearly synthetic values
- **Specific acceptance:** Implementation meets MHP-0183 AC1 and produces a reviewable diff at database/seeds/pilot-demo-listings.json
- **Hard prerequisites:** MHP-0181
- **Target paths (planned):** database/seeds/pilot-demo-listings.json
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0366 — Test and document generate synthetic demo listings
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0183-POS, T-MHP-0183-NEG and T-MHP-0183-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0365
- **Target paths (planned):** database/seeds/pilot-demo-listings.json
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
