# MHP-0176 — bounded existing microtasks

**Story:** Create isolated integration test host  
**Parent epic:** EP-35  
**Dependencies:** MHP-0015;MHP-0020;MHP-0175  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0351 — Implement create isolated integration test host
- **Scope:** Test host provisions disposable database and auth fixtures
- **Specific acceptance:** Implementation meets MHP-0176 AC1 and produces a reviewable diff at tests/Infrastructure/ApiTestHost.cs
- **Hard prerequisites:** MHP-0015;MHP-0020;MHP-0175
- **Target paths (planned):** tests/Infrastructure/ApiTestHost.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0352 — Test and document create isolated integration test host
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0176-POS, T-MHP-0176-NEG and T-MHP-0176-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0351
- **Target paths (planned):** tests/Infrastructure/ApiTestHost.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
