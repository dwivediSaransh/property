# MHP-0049 — bounded existing microtasks

**Story:** Define commercial and warehouse policy  
**Parent epic:** EP-09  
**Dependencies:** MHP-0047;MHP-0048  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0097 — Implement define commercial and warehouse policy
- **Scope:** Shop, office and warehouse policy captures area, access, utility and permitted use
- **Specific acceptance:** Implementation meets MHP-0049 AC1 and produces a reviewable diff at services/api/Modules/Forms/Policies/CommercialFields.cs
- **Hard prerequisites:** MHP-0047;MHP-0048
- **Target paths (planned):** services/api/Modules/Forms/Policies/CommercialFields.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0098 — Test and document define commercial and warehouse policy
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0049-POS, T-MHP-0049-NEG and T-MHP-0049-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0097
- **Target paths (planned):** services/api/Modules/Forms/Policies/CommercialFields.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
