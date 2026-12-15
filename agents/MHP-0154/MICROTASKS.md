# MHP-0154 — bounded existing microtasks

**Story:** Add health/readiness probes  
**Parent epic:** EP-30  
**Dependencies:** MHP-0152;MHP-0153  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0307 — Implement add health/readiness probes
- **Scope:** Readiness includes DB and queue status without exposing secrets
- **Specific acceptance:** Implementation meets MHP-0154 AC1 and produces a reviewable diff at services/api/Infrastructure/Health/HealthEndpoints.cs
- **Hard prerequisites:** MHP-0152;MHP-0153
- **Target paths (planned):** services/api/Infrastructure/Health/HealthEndpoints.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0308 — Test and document add health/readiness probes
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0154-POS, T-MHP-0154-NEG and T-MHP-0154-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0307
- **Target paths (planned):** services/api/Infrastructure/Health/HealthEndpoints.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
