# MHP-0046 — bounded existing microtasks

**Story:** Create versioned form definition schema  
**Parent epic:** EP-09  
**Dependencies:** MHP-0025;MHP-0045  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0091 — Implement create versioned form definition schema
- **Scope:** Form definition tracks property type, version and active state
- **Specific acceptance:** Implementation meets MHP-0046 AC1 and produces a reviewable diff at services/api/Modules/Forms/FormDefinition.cs
- **Hard prerequisites:** MHP-0025;MHP-0045
- **Target paths (planned):** services/api/Modules/Forms/FormDefinition.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0092 — Test and document create versioned form definition schema
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0046-POS, T-MHP-0046-NEG and T-MHP-0046-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0091
- **Target paths (planned):** services/api/Modules/Forms/FormDefinition.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
