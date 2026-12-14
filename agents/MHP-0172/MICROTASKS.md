# MHP-0172 — bounded existing microtasks

**Story:** Implement authenticated GraphQL context  
**Parent epic:** EP-34  
**Dependencies:** MHP-0171  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0343 — Implement implement authenticated graphql context
- **Scope:** GraphQL resolvers receive tenant, user, permissions and trace context
- **Specific acceptance:** Implementation meets MHP-0172 AC1 and produces a reviewable diff at services/api/GraphQL/RequestUserContext.cs
- **Hard prerequisites:** MHP-0171
- **Target paths (planned):** services/api/GraphQL/RequestUserContext.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0344 — Test and document implement authenticated graphql context
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0172-POS, T-MHP-0172-NEG and T-MHP-0172-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0343
- **Target paths (planned):** services/api/GraphQL/RequestUserContext.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
