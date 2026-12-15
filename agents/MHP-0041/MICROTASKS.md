# MHP-0041 — bounded existing microtasks

**Story:** Define Property and Listing entities  
**Parent epic:** EP-08  
**Dependencies:** MHP-0025;MHP-0030;MHP-0035;MHP-0175  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0081 — Implement define property and listing entities
- **Scope:** Property persists independently of listing, seller and current offer
- **Specific acceptance:** Implementation meets MHP-0041 AC1 and produces a reviewable diff at services/api/Modules/Listing/ListingEntities.cs
- **Hard prerequisites:** MHP-0025;MHP-0030;MHP-0035;MHP-0175
- **Target paths (planned):** services/api/Modules/Listing/ListingEntities.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0082 — Test and document define property and listing entities
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0041-POS, T-MHP-0041-NEG and T-MHP-0041-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0081
- **Target paths (planned):** services/api/Modules/Listing/ListingEntities.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
