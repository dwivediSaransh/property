# MHP-0037 — bounded existing microtasks

**Story:** Implement preference validation  
**Parent epic:** EP-07  
**Dependencies:** MHP-0036  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0073 — Implement implement preference validation
- **Scope:** Validator enforces purpose and property-specific configuration constraints
- **Specific acceptance:** Implementation meets MHP-0037 AC1 and produces a reviewable diff at services/api/Modules/Buyer/ValidateBuyerIntent.cs
- **Hard prerequisites:** MHP-0036
- **Target paths (planned):** services/api/Modules/Buyer/ValidateBuyerIntent.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0074 — Test and document implement preference validation
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0037-POS, T-MHP-0037-NEG and T-MHP-0037-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0073
- **Target paths (planned):** services/api/Modules/Buyer/ValidateBuyerIntent.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
