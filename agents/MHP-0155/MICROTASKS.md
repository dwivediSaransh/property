# MHP-0155 — bounded existing microtasks

**Story:** Define monitoring alert runbook  
**Parent epic:** EP-30  
**Dependencies:** MHP-0154  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0309 — Implement define monitoring alert runbook
- **Scope:** Runbook covers failed uploads, payment alerts, reviewer queues and error spikes
- **Specific acceptance:** Implementation meets MHP-0155 AC1 and produces a reviewable diff at docs/operations/ALERT_RUNBOOK.md
- **Hard prerequisites:** MHP-0154
- **Target paths (planned):** docs/operations/ALERT_RUNBOOK.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0310 — Test and document define monitoring alert runbook
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0155-POS, T-MHP-0155-NEG and T-MHP-0155-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0309
- **Target paths (planned):** docs/operations/ALERT_RUNBOOK.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
