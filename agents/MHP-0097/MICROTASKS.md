# MHP-0097 — bounded existing microtasks

**Story:** Add mutation chronology builder  
**Parent epic:** EP-19  
**Dependencies:** MHP-0096  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0193 — Implement add mutation chronology builder
- **Scope:** Timeline orders registered and pending mutations with explicit states
- **Specific acceptance:** Implementation meets MHP-0097 AC1 and produces a reviewable diff at services/api/Modules/LandRecords/MutationTimeline.cs
- **Hard prerequisites:** MHP-0096
- **Target paths (planned):** services/api/Modules/LandRecords/MutationTimeline.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0194 — Test and document add mutation chronology builder
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0097-POS, T-MHP-0097-NEG and T-MHP-0097-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0193
- **Target paths (planned):** services/api/Modules/LandRecords/MutationTimeline.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
