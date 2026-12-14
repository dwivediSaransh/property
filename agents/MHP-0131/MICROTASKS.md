# MHP-0131 — bounded existing microtasks

**Story:** Define moderation reason catalog  
**Parent epic:** EP-26  
**Dependencies:** MHP-0030;MHP-0045;MHP-0125  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0261 — Implement define moderation reason catalog
- **Scope:** Reasons distinguish abuse, false claim, incomplete docs and legal request
- **Specific acceptance:** Implementation meets MHP-0131 AC1 and produces a reviewable diff at services/api/Modules/Admin/ModerationReason.cs
- **Hard prerequisites:** MHP-0030;MHP-0045;MHP-0125
- **Target paths (planned):** services/api/Modules/Admin/ModerationReason.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0262 — Test and document define moderation reason catalog
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0131-POS, T-MHP-0131-NEG and T-MHP-0131-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0261
- **Target paths (planned):** services/api/Modules/Admin/ModerationReason.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
