# MHP-0152 — bounded existing microtasks

**Story:** Implement structured logging redaction  
**Parent epic:** EP-30  
**Dependencies:** MHP-0151  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0303 — Implement implement structured logging redaction
- **Scope:** Logs strip IDs, tokens and private document bodies
- **Specific acceptance:** Implementation meets MHP-0152 AC1 and produces a reviewable diff at services/api/Infrastructure/Telemetry/LogRedactor.cs
- **Hard prerequisites:** MHP-0151
- **Target paths (planned):** services/api/Infrastructure/Telemetry/LogRedactor.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0304 — Test and document implement structured logging redaction
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0152-POS, T-MHP-0152-NEG and T-MHP-0152-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0303
- **Target paths (planned):** services/api/Infrastructure/Telemetry/LogRedactor.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
