# MHP-0087 — bounded existing microtasks

**Story:** Authorize staff-only verification vault ingestion  
**Parent epic:** EP-17  
**Dependencies:** MHP-0086;MHP-0428  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0173 — Implement implement vault upload authorization
- **Scope:** Only owner or delegated verified actor can upload to case
- **Specific acceptance:** Implementation meets MHP-0087 AC1 and produces a reviewable diff at services/api/Modules/Evidence/RequestEvidenceUpload.cs
- **Hard prerequisites:** MHP-0086
- **Target paths (planned):** services/api/Modules/Evidence/RequestEvidenceUpload.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0174 — Test and document implement vault upload authorization
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0087-POS, T-MHP-0087-NEG and T-MHP-0087-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0173
- **Target paths (planned):** services/api/Modules/Evidence/RequestEvidenceUpload.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
