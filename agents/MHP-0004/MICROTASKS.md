# MHP-0004 — bounded existing microtasks

**Story:** Define delivery status vocabulary  
**Parent epic:** EP-00  
**Dependencies:** MHP-0002;MHP-0003  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0007 — Implement define delivery status vocabulary
- **Scope:** Backlog uses Not Started, In Progress, Blocked, In Review and Done consistently
- **Specific acceptance:** Implementation meets MHP-0004 AC1 and produces a reviewable diff at docs/governance/STATUS_RULES.md
- **Hard prerequisites:** MHP-0002;MHP-0003
- **Target paths (planned):** docs/governance/STATUS_RULES.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0008 — Test and document define delivery status vocabulary
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0004-POS, T-MHP-0004-NEG and T-MHP-0004-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0007
- **Target paths (planned):** docs/governance/STATUS_RULES.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
