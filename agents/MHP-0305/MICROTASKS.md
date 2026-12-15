# MHP-0305 — bounded existing microtasks

**Story:** Create seller dispute, takedown and buyer support workflows  
**Parent epic:** EP-53  
**Dependencies:** MHP-0304  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0609 — Implement create seller dispute, takedown and buyer support workflows
- **Scope:** Define queues, emergency suspend, notice process, audit, customer comm templates
- **Specific acceptance:** Task implement: Report-fraud/takedown, verification correction and owner escalation have ownership and SLA; Disputed title or fraudulent listing can be hidden immediately
- **Hard prerequisites:** MHP-0304
- **Target paths (planned):** ops/support/LAUNCH_SUPPORT_SOP.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0610 — Test and document create seller dispute, takedown and buyer support workflows
- **Scope:** Execute MHP-0305-POS, MHP-0305-NEG, MHP-0305-AUTH and MHP-0305-REPLAY/MHP-0305-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0305-POS; MHP-0305-NEG; MHP-0305-AUTH; MHP-0305-REPLAY; MHP-0305-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0609
- **Target paths (planned):** ops/support/LAUNCH_SUPPORT_SOP.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
