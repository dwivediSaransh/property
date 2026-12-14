# MHP-0006 — bounded existing microtasks

**Story:** Write legal claims policy  
**Parent epic:** EP-01  
**Dependencies:** MHP-0005  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0011 — Implement write legal claims policy
- **Scope:** UI wording differentiates document review from legal certification
- **Specific acceptance:** Implementation meets MHP-0006 AC1 and produces a reviewable diff at docs/legal/VERIFICATION_CLAIMS.md
- **Hard prerequisites:** MHP-0005
- **Target paths (planned):** docs/legal/VERIFICATION_CLAIMS.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0012 — Test and document write legal claims policy
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0006-POS, T-MHP-0006-NEG and T-MHP-0006-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0011
- **Target paths (planned):** docs/legal/VERIFICATION_CLAIMS.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
