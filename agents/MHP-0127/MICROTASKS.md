# MHP-0127 — bounded existing microtasks

**Story:** Create verification report DTO  
**Parent epic:** EP-25  
**Dependencies:** MHP-0126  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0253 — Implement create verification report dto
- **Scope:** DTO exposes source, observed date, gaps, conflicts and confidence limits
- **Specific acceptance:** Implementation meets MHP-0127 AC1 and produces a reviewable diff at services/api/Modules/Reports/VerificationReportDto.cs
- **Hard prerequisites:** MHP-0126
- **Target paths (planned):** services/api/Modules/Reports/VerificationReportDto.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0254 — Test and document create verification report dto
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0127-POS, T-MHP-0127-NEG and T-MHP-0127-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0253
- **Target paths (planned):** services/api/Modules/Reports/VerificationReportDto.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
