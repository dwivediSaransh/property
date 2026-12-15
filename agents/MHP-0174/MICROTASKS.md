# MHP-0174 — bounded existing microtasks

**Story:** Add GraphQL introspection exposure policy  
**Parent epic:** EP-34  
**Dependencies:** MHP-0172;MHP-0173  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0347 — Implement add graphql introspection exposure policy
- **Scope:** Introspection and query depth limits vary by environment/role
- **Specific acceptance:** Implementation meets MHP-0174 AC1 and produces a reviewable diff at services/api/GraphQL/IntrospectionPolicy.cs
- **Hard prerequisites:** MHP-0172;MHP-0173
- **Target paths (planned):** services/api/GraphQL/IntrospectionPolicy.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0348 — Test and document add graphql introspection exposure policy
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0174-POS, T-MHP-0174-NEG and T-MHP-0174-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0347
- **Target paths (planned):** services/api/GraphQL/IntrospectionPolicy.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
