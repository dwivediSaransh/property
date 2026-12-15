# MHP-0342 — bounded existing microtasks

**Story:** Add web/native accessibility, performance and privacy checks  
**Parent epic:** EP-59  
**Dependencies:** MHP-0341;MHP-0335  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0683 — Implement add web/native accessibility, performance and privacy checks
- **Scope:** Implement contract/validation in tests/e2e/premium-market-ux.spec.ts
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0341;MHP-0335
- **Target paths (planned):** tests/e2e/premium-market-ux.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0684 — Test and document add web/native accessibility, performance and privacy checks
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0683
- **Target paths (planned):** tests/e2e/premium-market-ux.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
