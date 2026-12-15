# MHP-0178 — bounded existing microtasks

**Story:** Add GraphQL authorization regression suite  
**Parent epic:** EP-35  
**Dependencies:** MHP-0176  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0355 — Implement add graphql authorization regression suite
- **Scope:** Tests assert protected queries and mutations reject unauthorized actors
- **Specific acceptance:** Implementation meets MHP-0178 AC1 and produces a reviewable diff at tests/GraphQL/GraphQLAuthRegressionTests.cs
- **Hard prerequisites:** MHP-0176
- **Target paths (planned):** tests/GraphQL/GraphQLAuthRegressionTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0356 — Test and document add graphql authorization regression suite
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0178-POS, T-MHP-0178-NEG and T-MHP-0178-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0355
- **Target paths (planned):** tests/GraphQL/GraphQLAuthRegressionTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
