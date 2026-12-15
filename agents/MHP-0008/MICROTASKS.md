# MHP-0008 — bounded existing microtasks

**Story:** Define consent and lawful basis checklist  
**Parent epic:** EP-01  
**Dependencies:** MHP-0006  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0015 — Implement define consent and lawful basis checklist
- **Scope:** Consent matrix maps actor, purpose, retention and revocation to evidence
- **Specific acceptance:** Implementation meets MHP-0008 AC1 and produces a reviewable diff at docs/legal/CONSENT_MATRIX.md
- **Hard prerequisites:** MHP-0006
- **Target paths (planned):** docs/legal/CONSENT_MATRIX.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0016 — Test and document define consent and lawful basis checklist
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0008-POS, T-MHP-0008-NEG and T-MHP-0008-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0015
- **Target paths (planned):** docs/legal/CONSENT_MATRIX.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
