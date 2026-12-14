# MHP-0335 — bounded existing microtasks

**Story:** Explain methodology, excluded deals and uncertainty  
**Parent epic:** EP-58  
**Dependencies:** MHP-0331;MHP-0333;MHP-0334  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0669 — Implement explain methodology, excluded deals and uncertainty
- **Scope:** Implement contract/validation in src/web/features/premium/MetricExplainability.tsx
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0331;MHP-0333;MHP-0334
- **Target paths (planned):** src/web/features/premium/MetricExplainability.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0670 — Test and document explain methodology, excluded deals and uncertainty
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0669
- **Target paths (planned):** src/web/features/premium/MetricExplainability.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
