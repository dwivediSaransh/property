# MHP-0121 — bounded existing microtasks

**Story:** Implement staff-led property research case lifecycle  
**Parent epic:** EP-24  
**Dependencies:** MHP-0090;MHP-0095;MHP-0105;MHP-0110;MHP-0115;MHP-0120;MHP-0429;MHP-0430  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0241 — Implement define verification case state machine
- **Scope:** Case transitions Intake, EvidencePending, UnderReview, QA, Closed and Reopened
- **Specific acceptance:** Implementation meets MHP-0121 AC1 and produces a reviewable diff at services/api/Modules/Verification/VerificationCaseState.cs
- **Hard prerequisites:** MHP-0090;MHP-0095;MHP-0105;MHP-0110;MHP-0115;MHP-0120
- **Target paths (planned):** services/api/Modules/Verification/VerificationCaseState.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0242 — Test and document define verification case state machine
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0121-POS, T-MHP-0121-NEG and T-MHP-0121-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0241
- **Target paths (planned):** services/api/Modules/Verification/VerificationCaseState.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
