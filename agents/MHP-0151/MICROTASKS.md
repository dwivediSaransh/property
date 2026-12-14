# MHP-0151 — bounded existing microtasks

**Story:** Define correlation ID middleware  
**Parent epic:** EP-30  
**Dependencies:** MHP-0020;MHP-0030  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0301 — Implement define correlation id middleware
- **Scope:** Every API request has validated trace and correlation IDs
- **Specific acceptance:** Implementation meets MHP-0151 AC1 and produces a reviewable diff at services/api/Infrastructure/Telemetry/CorrelationMiddleware.cs
- **Hard prerequisites:** MHP-0020;MHP-0030
- **Target paths (planned):** services/api/Infrastructure/Telemetry/CorrelationMiddleware.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0302 — Test and document define correlation id middleware
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0151-POS, T-MHP-0151-NEG and T-MHP-0151-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0301
- **Target paths (planned):** services/api/Infrastructure/Telemetry/CorrelationMiddleware.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
