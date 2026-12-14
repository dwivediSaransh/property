# MHP-0117 — bounded existing microtasks

**Story:** Build chain-of-title link model  
**Parent epic:** EP-23  
**Dependencies:** MHP-0116  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0233 — Implement build chain-of-title link model
- **Scope:** Transfer links prior and next owners through deed or inheritance record
- **Specific acceptance:** Implementation meets MHP-0117 AC1 and produces a reviewable diff at services/api/Modules/Title/TitleTransferLink.cs
- **Hard prerequisites:** MHP-0116
- **Target paths (planned):** services/api/Modules/Title/TitleTransferLink.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0234 — Test and document build chain-of-title link model
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0117-POS, T-MHP-0117-NEG and T-MHP-0117-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0233
- **Target paths (planned):** services/api/Modules/Title/TitleTransferLink.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
