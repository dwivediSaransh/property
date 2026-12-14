# MHP-0156 — bounded existing microtasks

**Story:** Add cross-account authorization test matrix  
**Parent epic:** EP-31  
**Dependencies:** MHP-0030;MHP-0090;MHP-0155  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0311 — Implement add cross-account authorization test matrix
- **Scope:** Tests prevent buyer, seller, reviewer and admin resource leakage
- **Specific acceptance:** Implementation meets MHP-0156 AC1 and produces a reviewable diff at tests/Security/ResourceAuthorizationTests.cs
- **Hard prerequisites:** MHP-0030;MHP-0090;MHP-0155
- **Target paths (planned):** tests/Security/ResourceAuthorizationTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0312 — Test and document add cross-account authorization test matrix
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0156-POS, T-MHP-0156-NEG and T-MHP-0156-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0311
- **Target paths (planned):** tests/Security/ResourceAuthorizationTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
