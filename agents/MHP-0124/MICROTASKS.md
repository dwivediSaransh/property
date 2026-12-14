# MHP-0124 — bounded existing microtasks

**Story:** Implement second-review QA decision  
**Parent epic:** EP-24  
**Dependencies:** MHP-0122;MHP-0123  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0247 — Implement implement second-review qa decision
- **Scope:** Independent QA records rationale, reviewer and immutable decision timestamp
- **Specific acceptance:** Implementation meets MHP-0124 AC1 and produces a reviewable diff at services/api/Modules/Verification/QualityDecision.cs
- **Hard prerequisites:** MHP-0122;MHP-0123
- **Target paths (planned):** services/api/Modules/Verification/QualityDecision.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0248 — Test and document implement second-review qa decision
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0124-POS, T-MHP-0124-NEG and T-MHP-0124-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0247
- **Target paths (planned):** services/api/Modules/Verification/QualityDecision.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
