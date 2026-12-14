# MHP-0052 — bounded existing microtasks

**Story:** Issue presigned upload intents for optional property photos only  
**Parent epic:** EP-10  
**Dependencies:** MHP-0051;MHP-0427  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0103 — Implement implement presigned upload request
- **Scope:** Authorized seller receives short-lived scoped upload intent
- **Specific acceptance:** Implementation meets MHP-0052 AC1 and produces a reviewable diff at services/api/Modules/Media/RequestUploadMutation.cs
- **Hard prerequisites:** MHP-0051
- **Target paths (planned):** services/api/Modules/Media/RequestUploadMutation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0104 — Test and document implement presigned upload request
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0052-POS, T-MHP-0052-NEG and T-MHP-0052-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0103
- **Target paths (planned):** services/api/Modules/Media/RequestUploadMutation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
