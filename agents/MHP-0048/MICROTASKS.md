# MHP-0048 — bounded existing microtasks

**Story:** Define agricultural and NA plot policy  
**Parent epic:** EP-09  
**Dependencies:** MHP-0046  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0095 — Implement define agricultural and na plot policy
- **Scope:** Land policy captures survey or Gat, zoning, approach road and usage declaration
- **Specific acceptance:** Implementation meets MHP-0048 AC1 and produces a reviewable diff at services/api/Modules/Forms/Policies/LandFields.cs
- **Hard prerequisites:** MHP-0046
- **Target paths (planned):** services/api/Modules/Forms/Policies/LandFields.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0096 — Test and document define agricultural and na plot policy
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0048-POS, T-MHP-0048-NEG and T-MHP-0048-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0095
- **Target paths (planned):** services/api/Modules/Forms/Policies/LandFields.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
