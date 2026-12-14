# MHP-0171 — bounded existing microtasks

**Story:** Define GraphQL query/mutation naming spec  
**Parent epic:** EP-34  
**Dependencies:** MHP-0015;MHP-0025;MHP-0030  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0341 — Implement define graphql query/mutation naming spec
- **Scope:** Schema conventions define ownership, cursor pagination, errors and deprecations
- **Specific acceptance:** Implementation meets MHP-0171 AC1 and produces a reviewable diff at docs/architecture/GRAPHQL_CONVENTIONS.md
- **Hard prerequisites:** MHP-0015;MHP-0025;MHP-0030
- **Target paths (planned):** docs/architecture/GRAPHQL_CONVENTIONS.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0342 — Test and document define graphql query/mutation naming spec
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0171-POS, T-MHP-0171-NEG and T-MHP-0171-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0341
- **Target paths (planned):** docs/architecture/GRAPHQL_CONVENTIONS.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
