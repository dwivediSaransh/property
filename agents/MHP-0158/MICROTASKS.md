# MHP-0158 — bounded existing microtasks

**Story:** Add consent revocation workflow  
**Parent epic:** EP-31  
**Dependencies:** MHP-0156  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0315 — Implement add consent revocation workflow
- **Scope:** Consent revocation stops nonessential processing and records timestamp
- **Specific acceptance:** Implementation meets MHP-0158 AC1 and produces a reviewable diff at services/api/Modules/Privacy/RevokeConsent.cs
- **Hard prerequisites:** MHP-0156
- **Target paths (planned):** services/api/Modules/Privacy/RevokeConsent.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0316 — Test and document add consent revocation workflow
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0158-POS, T-MHP-0158-NEG and T-MHP-0158-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0315
- **Target paths (planned):** services/api/Modules/Privacy/RevokeConsent.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
