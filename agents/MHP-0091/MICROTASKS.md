# MHP-0091 — bounded existing microtasks

**Story:** Define land record document types  
**Parent epic:** EP-18  
**Dependencies:** MHP-0010;MHP-0025;MHP-0090  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0181 — Implement define land record document types
- **Scope:** RoR 7/12, 8A, mutation extract and property card have distinct metadata
- **Specific acceptance:** Implementation meets MHP-0091 AC1 and produces a reviewable diff at services/api/Modules/LandRecords/LandRecordType.cs
- **Hard prerequisites:** MHP-0010;MHP-0025;MHP-0090
- **Target paths (planned):** services/api/Modules/LandRecords/LandRecordType.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0182 — Test and document define land record document types
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0091-POS, T-MHP-0091-NEG and T-MHP-0091-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0181
- **Target paths (planned):** services/api/Modules/LandRecords/LandRecordType.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
