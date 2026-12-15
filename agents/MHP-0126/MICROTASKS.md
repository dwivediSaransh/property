# MHP-0126 — bounded existing microtasks

**Story:** Define finding severity taxonomy  
**Parent epic:** EP-25  
**Dependencies:** MHP-0125  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0251 — Implement define finding severity taxonomy
- **Scope:** Finding stores observation, severity, supporting evidence and reviewer
- **Specific acceptance:** Implementation meets MHP-0126 AC1 and produces a reviewable diff at services/api/Modules/Reports/VerificationFinding.cs
- **Hard prerequisites:** MHP-0125
- **Target paths (planned):** services/api/Modules/Reports/VerificationFinding.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0252 — Test and document define finding severity taxonomy
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0126-POS, T-MHP-0126-NEG and T-MHP-0126-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0251
- **Target paths (planned):** services/api/Modules/Reports/VerificationFinding.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
