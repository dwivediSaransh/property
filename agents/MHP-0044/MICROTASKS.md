# MHP-0044 — bounded existing microtasks

**Story:** Define listing state machine  
**Parent epic:** EP-08  
**Dependencies:** MHP-0042;MHP-0043  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0087 — Implement define listing state machine
- **Scope:** Draft, Submitted, InReview, Published, Suspended and Archived transitions are defined
- **Specific acceptance:** Implementation meets MHP-0044 AC1 and produces a reviewable diff at services/api/Modules/Listing/ListingStateMachine.cs
- **Hard prerequisites:** MHP-0042;MHP-0043
- **Target paths (planned):** services/api/Modules/Listing/ListingStateMachine.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0088 — Test and document define listing state machine
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0044-POS, T-MHP-0044-NEG and T-MHP-0044-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0087
- **Target paths (planned):** services/api/Modules/Listing/ListingStateMachine.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
