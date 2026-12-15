# MHP-0062 — bounded existing microtasks

**Story:** Implement indexed search query  
**Parent epic:** EP-12  
**Dependencies:** MHP-0061  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0123 — Implement implement indexed search query
- **Scope:** Query returns only public Published listings with stable ordering
- **Specific acceptance:** Implementation meets MHP-0062 AC1 and produces a reviewable diff at services/api/Modules/Discovery/SearchListings.cs
- **Hard prerequisites:** MHP-0061
- **Target paths (planned):** services/api/Modules/Discovery/SearchListings.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0124 — Test and document implement indexed search query
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0062-POS, T-MHP-0062-NEG and T-MHP-0062-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0123
- **Target paths (planned):** services/api/Modules/Discovery/SearchListings.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
