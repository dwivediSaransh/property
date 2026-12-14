# MHP-0182 — bounded existing microtasks

**Story:** Write staff-led research and seller no-document operating procedure  
**Parent epic:** EP-36  
**Dependencies:** MHP-0181;MHP-0437  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0363 — Implement write seller and reviewer sop
- **Scope:** SOP states intake, evidence request, QA, escalation and dispute handling
- **Specific acceptance:** Implementation meets MHP-0182 AC1 and produces a reviewable diff at docs/pilot/REVIEWER_SOP.md
- **Hard prerequisites:** MHP-0181
- **Target paths (planned):** docs/pilot/REVIEWER_SOP.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0364 — Test and document write seller and reviewer sop
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0182-POS, T-MHP-0182-NEG and T-MHP-0182-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0363
- **Target paths (planned):** docs/pilot/REVIEWER_SOP.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
