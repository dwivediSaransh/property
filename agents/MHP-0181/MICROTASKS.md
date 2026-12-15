# MHP-0181 — bounded existing microtasks

**Story:** Document pilot coverage matrix  
**Parent epic:** EP-36  
**Dependencies:** MHP-0130;MHP-0135;MHP-0140;MHP-0160;MHP-0165;MHP-0170;MHP-0180  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0361 — Implement document pilot coverage matrix
- **Scope:** Matrix identifies city, property types, property-law applicability and out-of-scope data
- **Specific acceptance:** Implementation meets MHP-0181 AC1 and produces a reviewable diff at docs/pilot/PILOT_COVERAGE.csv
- **Hard prerequisites:** MHP-0130;MHP-0135;MHP-0140;MHP-0160;MHP-0165;MHP-0170;MHP-0180
- **Target paths (planned):** docs/pilot/PILOT_COVERAGE.csv
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0362 — Test and document document pilot coverage matrix
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0181-POS, T-MHP-0181-NEG and T-MHP-0181-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0361
- **Target paths (planned):** docs/pilot/PILOT_COVERAGE.csv
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
