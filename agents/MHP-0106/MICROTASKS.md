# MHP-0106 — bounded existing microtasks

**Story:** Define registration search scope  
**Parent epic:** EP-21  
**Dependencies:** MHP-0010;MHP-0090  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0211 — Implement define registration search scope
- **Scope:** Scope contains SRO, district, period, identifier and coverage note
- **Specific acceptance:** Implementation meets MHP-0106 AC1 and produces a reviewable diff at services/api/Modules/Registration/RegistrationSearchScope.cs
- **Hard prerequisites:** MHP-0010;MHP-0090
- **Target paths (planned):** services/api/Modules/Registration/RegistrationSearchScope.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0212 — Test and document define registration search scope
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0106-POS, T-MHP-0106-NEG and T-MHP-0106-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0211
- **Target paths (planned):** services/api/Modules/Registration/RegistrationSearchScope.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
