# MHP-0081 — bounded existing microtasks

**Story:** Define visit request entity  
**Parent epic:** EP-16  
**Dependencies:** MHP-0060;MHP-0075  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0161 — Implement define visit request entity
- **Scope:** Request stores listing, buyer, seller, time zone and state
- **Specific acceptance:** Implementation meets MHP-0081 AC1 and produces a reviewable diff at services/api/Modules/Visits/VisitRequest.cs
- **Hard prerequisites:** MHP-0060;MHP-0075
- **Target paths (planned):** services/api/Modules/Visits/VisitRequest.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0162 — Test and document define visit request entity
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0081-POS, T-MHP-0081-NEG and T-MHP-0081-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0161
- **Target paths (planned):** services/api/Modules/Visits/VisitRequest.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
