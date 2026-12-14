# MHP-0137 — bounded existing microtasks

**Story:** Add suspicious activity signal model  
**Parent epic:** EP-27  
**Dependencies:** MHP-0136  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0273 — Implement add suspicious activity signal model
- **Scope:** Signal records source, explanation and review status
- **Specific acceptance:** Implementation meets MHP-0137 AC1 and produces a reviewable diff at services/api/Modules/Risk/AbuseSignal.cs
- **Hard prerequisites:** MHP-0136
- **Target paths (planned):** services/api/Modules/Risk/AbuseSignal.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0274 — Test and document add suspicious activity signal model
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0137-POS, T-MHP-0137-NEG and T-MHP-0137-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0273
- **Target paths (planned):** services/api/Modules/Risk/AbuseSignal.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
