# MHP-0024 — bounded existing microtasks

**Story:** Create measurement unit conversion helper  
**Parent epic:** EP-04  
**Dependencies:** MHP-0022;MHP-0023  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0047 — Implement create measurement unit conversion helper
- **Scope:** Area helper converts square feet, square metres, acres and hectares with rounding rules
- **Specific acceptance:** Implementation meets MHP-0024 AC1 and produces a reviewable diff at services/api/Modules/Property/AreaConverter.cs
- **Hard prerequisites:** MHP-0022;MHP-0023
- **Target paths (planned):** services/api/Modules/Property/AreaConverter.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0048 — Test and document create measurement unit conversion helper
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0024-POS, T-MHP-0024-NEG and T-MHP-0024-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0047
- **Target paths (planned):** services/api/Modules/Property/AreaConverter.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
