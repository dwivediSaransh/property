# MHP-0184 — bounded existing microtasks

**Story:** Create pilot incident and feedback register  
**Parent epic:** EP-36  
**Dependencies:** MHP-0182;MHP-0183  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0367 — Implement create pilot incident and feedback register
- **Scope:** Register tracks severity, owner, workaround and resolution evidence
- **Specific acceptance:** Implementation meets MHP-0184 AC1 and produces a reviewable diff at docs/pilot/PILOT_INCIDENTS.csv
- **Hard prerequisites:** MHP-0182;MHP-0183
- **Target paths (planned):** docs/pilot/PILOT_INCIDENTS.csv
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0368 — Test and document create pilot incident and feedback register
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0184-POS, T-MHP-0184-NEG and T-MHP-0184-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0367
- **Target paths (planned):** docs/pilot/PILOT_INCIDENTS.csv
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
