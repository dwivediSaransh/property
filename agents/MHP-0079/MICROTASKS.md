# MHP-0079 — bounded existing microtasks

**Story:** Implement notification template catalog  
**Parent epic:** EP-15  
**Dependencies:** MHP-0077;MHP-0078  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0157 — Implement implement notification template catalog
- **Scope:** Templates separate transactional and marketing consent
- **Specific acceptance:** Implementation meets MHP-0079 AC1 and produces a reviewable diff at services/api/Modules/Notifications/TemplateCatalog.cs
- **Hard prerequisites:** MHP-0077;MHP-0078
- **Target paths (planned):** services/api/Modules/Notifications/TemplateCatalog.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0158 — Test and document implement notification template catalog
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0079-POS, T-MHP-0079-NEG and T-MHP-0079-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0157
- **Target paths (planned):** services/api/Modules/Notifications/TemplateCatalog.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
