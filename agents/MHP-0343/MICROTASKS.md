# MHP-0343 — bounded existing microtasks

**Story:** Define premium tiers and locality report credits  
**Parent epic:** EP-60  
**Dependencies:** MHP-0307;MHP-0138  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0685 — Implement define premium tiers and locality report credits
- **Scope:** Implement contract/validation in docs/premium/PRICING_AND_ENTITLEMENTS.md
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0307;MHP-0138
- **Target paths (planned):** docs/premium/PRICING_AND_ENTITLEMENTS.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0686 — Test and document define premium tiers and locality report credits
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0685
- **Target paths (planned):** docs/premium/PRICING_AND_ENTITLEMENTS.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
