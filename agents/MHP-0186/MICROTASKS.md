# MHP-0186 — bounded existing microtasks

**Story:** Create production deployment checklist  
**Parent epic:** EP-37  
**Dependencies:** MHP-0185  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0371 — Implement create production deployment checklist
- **Scope:** Checklist includes secret rotation, backups, CI status and external approvals
- **Specific acceptance:** Implementation meets MHP-0186 AC1 and produces a reviewable diff at docs/release/PRODUCTION_CHECKLIST.md
- **Hard prerequisites:** MHP-0185
- **Target paths (planned):** docs/release/PRODUCTION_CHECKLIST.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0372 — Test and document create production deployment checklist
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0186-POS, T-MHP-0186-NEG and T-MHP-0186-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0371
- **Target paths (planned):** docs/release/PRODUCTION_CHECKLIST.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
