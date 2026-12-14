# MHP-0179 — bounded existing microtasks

**Story:** Implement buyer-seller listing E2E smoke  
**Parent epic:** EP-35  
**Dependencies:** MHP-0177;MHP-0178  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0357 — Implement implement buyer-seller listing e2e smoke
- **Scope:** Smoke covers seller draft, moderation, search and buyer save
- **Specific acceptance:** Implementation meets MHP-0179 AC1 and produces a reviewable diff at tests/E2E/BuyerSellerSmoke.spec.ts
- **Hard prerequisites:** MHP-0177;MHP-0178
- **Target paths (planned):** tests/E2E/BuyerSellerSmoke.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0358 — Test and document implement buyer-seller listing e2e smoke
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0179-POS, T-MHP-0179-NEG and T-MHP-0179-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0357
- **Target paths (planned):** tests/E2E/BuyerSellerSmoke.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
