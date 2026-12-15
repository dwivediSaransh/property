# MHP-0119 — bounded existing microtasks

**Story:** Add ownership contradiction rule  
**Parent epic:** EP-23  
**Dependencies:** MHP-0117;MHP-0118  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0237 — Implement add ownership contradiction rule
- **Scope:** Rule flags inconsistent holders, area, parcel and dates across evidence
- **Specific acceptance:** Implementation meets MHP-0119 AC1 and produces a reviewable diff at services/api/Modules/Title/OwnershipContradictions.cs
- **Hard prerequisites:** MHP-0117;MHP-0118
- **Target paths (planned):** services/api/Modules/Title/OwnershipContradictions.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0238 — Test and document add ownership contradiction rule
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0119-POS, T-MHP-0119-NEG and T-MHP-0119-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0237
- **Target paths (planned):** services/api/Modules/Title/OwnershipContradictions.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
