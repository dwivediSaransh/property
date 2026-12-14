# MHP-0185 — bounded existing microtasks

**Story:** Draft go/no-go evidence bundle  
**Parent epic:** EP-36  
**Dependencies:** MHP-0184;MHP-0210;MHP-0222;MHP-0232;MHP-0240  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0369 — Implement draft go/no-go evidence bundle
- **Scope:** Bundle cites passed gates, tests, privacy review and operations staffing
- **Specific acceptance:** Implementation meets MHP-0185 AC1 and produces a reviewable diff at docs/pilot/PILOT_GO_NO_GO.md
- **Hard prerequisites:** MHP-0184
- **Target paths (planned):** docs/pilot/PILOT_GO_NO_GO.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0370 — Test and document draft go/no-go evidence bundle
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0185-POS, T-MHP-0185-NEG and T-MHP-0185-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0369
- **Target paths (planned):** docs/pilot/PILOT_GO_NO_GO.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
