# MHP-0083 — bounded existing microtasks

**Story:** Implement request-visit mutation  
**Parent epic:** EP-16  
**Dependencies:** MHP-0081  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0165 — Implement implement request-visit mutation
- **Scope:** Buyer can request eligible listing visit and seller can approve
- **Specific acceptance:** Implementation meets MHP-0083 AC1 and produces a reviewable diff at services/api/Modules/Visits/RequestVisit.cs
- **Hard prerequisites:** MHP-0081
- **Target paths (planned):** services/api/Modules/Visits/RequestVisit.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0166 — Test and document implement request-visit mutation
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0083-POS, T-MHP-0083-NEG and T-MHP-0083-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0165
- **Target paths (planned):** services/api/Modules/Visits/RequestVisit.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
