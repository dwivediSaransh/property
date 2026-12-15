# MHP-0123 — bounded existing microtasks

**Story:** Calculate independent research coverage and gaps  
**Parent epic:** EP-24  
**Dependencies:** MHP-0121;MHP-0431  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0245 — Implement add evidence checklist completion service
- **Scope:** Completion computes per-property required documents and unresolved gaps
- **Specific acceptance:** Implementation meets MHP-0123 AC1 and produces a reviewable diff at services/api/Modules/Verification/ChecklistCompletion.cs
- **Hard prerequisites:** MHP-0121
- **Target paths (planned):** services/api/Modules/Verification/ChecklistCompletion.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0246 — Test and document add evidence checklist completion service
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0123-POS, T-MHP-0123-NEG and T-MHP-0123-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0245
- **Target paths (planned):** services/api/Modules/Verification/ChecklistCompletion.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
