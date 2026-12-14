# MHP-0096 — bounded existing microtasks

**Story:** Define mutation entry model  
**Parent epic:** EP-19  
**Dependencies:** MHP-0095  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0191 — Implement define mutation entry model
- **Scope:** Entry records mutation number, effective date, parties, source and status
- **Specific acceptance:** Implementation meets MHP-0096 AC1 and produces a reviewable diff at services/api/Modules/LandRecords/MutationEntry.cs
- **Hard prerequisites:** MHP-0095
- **Target paths (planned):** services/api/Modules/LandRecords/MutationEntry.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0192 — Test and document define mutation entry model
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0096-POS, T-MHP-0096-NEG and T-MHP-0096-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0191
- **Target paths (planned):** services/api/Modules/LandRecords/MutationEntry.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
