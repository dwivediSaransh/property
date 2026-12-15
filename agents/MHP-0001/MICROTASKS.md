# MHP-0001 — bounded existing microtasks

**Story:** Capture pilot charter  
**Parent epic:** EP-00  
**Dependencies:** None  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0001 — Implement capture pilot charter
- **Scope:** Charter identifies Pune/PCMC, MVP inclusions, exclusions and success KPIs
- **Specific acceptance:** Implementation meets MHP-0001 AC1 and produces a reviewable diff at docs/product/PILOT_CHARTER.md
- **Hard prerequisites:** None
- **Target paths (planned):** docs/product/PILOT_CHARTER.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0002 — Test and document capture pilot charter
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0001-POS, T-MHP-0001-NEG and T-MHP-0001-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0001
- **Target paths (planned):** docs/product/PILOT_CHARTER.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
