# MHP-0345 — bounded existing microtasks

**Story:** Enforce paywall at GraphQL/report/tiles API boundary  
**Parent epic:** EP-60  
**Dependencies:** MHP-0344;MHP-0330;MHP-0312  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0689 — Implement enforce paywall at graphql/report/tiles api boundary
- **Scope:** Implement contract/validation in src/api/Features/Market/Auth/MarketEntitlementPolicy.cs
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0344;MHP-0330;MHP-0312
- **Target paths (planned):** src/api/Features/Market/Auth/MarketEntitlementPolicy.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0690 — Test and document enforce paywall at graphql/report/tiles api boundary
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0689
- **Target paths (planned):** src/api/Features/Market/Auth/MarketEntitlementPolicy.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
