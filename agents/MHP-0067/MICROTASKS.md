# MHP-0067 — bounded existing microtasks

**Story:** Add idempotent swipe mutation  
**Parent epic:** EP-13  
**Dependencies:** MHP-0066  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0133 — Implement add idempotent swipe mutation
- **Scope:** Repeated request key records a single actor-listing decision
- **Specific acceptance:** Implementation meets MHP-0067 AC1 and produces a reviewable diff at services/api/Modules/Matching/RecordSwipe.cs
- **Hard prerequisites:** MHP-0066
- **Target paths (planned):** services/api/Modules/Matching/RecordSwipe.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0134 — Test and document add idempotent swipe mutation
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0067-POS, T-MHP-0067-NEG and T-MHP-0067-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0133
- **Target paths (planned):** services/api/Modules/Matching/RecordSwipe.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
