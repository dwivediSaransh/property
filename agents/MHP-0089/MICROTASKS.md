# MHP-0089 — bounded existing microtasks

**Story:** Implement expiring download grants  
**Parent epic:** EP-17  
**Dependencies:** MHP-0087;MHP-0088  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0177 — Implement implement expiring download grants
- **Scope:** Time-limited grants enforce actor, purpose and audit logging
- **Specific acceptance:** Implementation meets MHP-0089 AC1 and produces a reviewable diff at services/api/Modules/Evidence/CreateDownloadGrant.cs
- **Hard prerequisites:** MHP-0087;MHP-0088
- **Target paths (planned):** services/api/Modules/Evidence/CreateDownloadGrant.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0178 — Test and document implement expiring download grants
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0089-POS, T-MHP-0089-NEG and T-MHP-0089-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0177
- **Target paths (planned):** services/api/Modules/Evidence/CreateDownloadGrant.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
