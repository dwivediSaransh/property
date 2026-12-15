# MHP-0189 — bounded existing microtasks

**Story:** Define district rollout eligibility rubric  
**Parent epic:** EP-37  
**Dependencies:** MHP-0187;MHP-0188  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0377 — Implement define district rollout eligibility rubric
- **Scope:** Rubric considers source coverage, reviewer capacity and geography quality
- **Specific acceptance:** Implementation meets MHP-0189 AC1 and produces a reviewable diff at docs/release/DISTRICT_ROLLOUT_RULES.md
- **Hard prerequisites:** MHP-0187;MHP-0188
- **Target paths (planned):** docs/release/DISTRICT_ROLLOUT_RULES.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0378 — Test and document define district rollout eligibility rubric
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0189-POS, T-MHP-0189-NEG and T-MHP-0189-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0377
- **Target paths (planned):** docs/release/DISTRICT_ROLLOUT_RULES.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
