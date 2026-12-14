# MHP-0026 — bounded existing microtasks

**Story:** Add identity domain model  
**Parent epic:** EP-05  
**Dependencies:** MHP-0015;MHP-0020  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0051 — Implement add identity domain model
- **Scope:** Identity model stores user, state, verified-contact flags and tenant scope
- **Specific acceptance:** Implementation meets MHP-0026 AC1 and produces a reviewable diff at services/api/Modules/Identity/UserAccount.cs
- **Hard prerequisites:** MHP-0015;MHP-0020
- **Target paths (planned):** services/api/Modules/Identity/UserAccount.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0052 — Test and document add identity domain model
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0026-POS, T-MHP-0026-NEG and T-MHP-0026-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0051
- **Target paths (planned):** services/api/Modules/Identity/UserAccount.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
