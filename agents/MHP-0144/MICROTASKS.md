# MHP-0144 — bounded existing microtasks

**Story:** Add entitlement policy check  
**Parent epic:** EP-28  
**Dependencies:** MHP-0142;MHP-0143  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0287 — Implement add entitlement policy check
- **Scope:** Limits are enforced server-side and fail closed when policy invalid
- **Specific acceptance:** Implementation meets MHP-0144 AC1 and produces a reviewable diff at services/api/Modules/Billing/EnforceEntitlement.cs
- **Hard prerequisites:** MHP-0142;MHP-0143
- **Target paths (planned):** services/api/Modules/Billing/EnforceEntitlement.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0288 — Test and document add entitlement policy check
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0144-POS, T-MHP-0144-NEG and T-MHP-0144-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0287
- **Target paths (planned):** services/api/Modules/Billing/EnforceEntitlement.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
