# MHP-0114 — bounded existing microtasks

**Story:** Record litigation search limitations  
**Parent epic:** EP-22  
**Dependencies:** MHP-0112;MHP-0113  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0227 — Implement record litigation search limitations
- **Scope:** Case file records unsearched courts, inaccessible records and date limits
- **Specific acceptance:** Implementation meets MHP-0114 AC1 and produces a reviewable diff at services/api/Modules/Litigation/SearchLimitation.cs
- **Hard prerequisites:** MHP-0112;MHP-0113
- **Target paths (planned):** services/api/Modules/Litigation/SearchLimitation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0228 — Test and document record litigation search limitations
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0114-POS, T-MHP-0114-NEG and T-MHP-0114-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0227
- **Target paths (planned):** services/api/Modules/Litigation/SearchLimitation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
