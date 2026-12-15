# MHP-0071 — bounded existing microtasks

**Story:** Define match eligibility rules  
**Parent epic:** EP-14  
**Dependencies:** MHP-0035;MHP-0040;MHP-0070  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0141 — Implement define match eligibility rules
- **Scope:** Eligibility checks purpose, listing state, budget and seller contact policy
- **Specific acceptance:** Implementation meets MHP-0071 AC1 and produces a reviewable diff at services/api/Modules/Matching/EligibilityPolicy.cs
- **Hard prerequisites:** MHP-0035;MHP-0040;MHP-0070
- **Target paths (planned):** services/api/Modules/Matching/EligibilityPolicy.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0142 — Test and document define match eligibility rules
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0071-POS, T-MHP-0071-NEG and T-MHP-0071-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0141
- **Target paths (planned):** services/api/Modules/Matching/EligibilityPolicy.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
