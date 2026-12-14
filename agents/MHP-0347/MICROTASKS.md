# MHP-0347 — bounded existing microtasks

**Story:** Design compliant Android/iOS digital purchase pathways  
**Parent epic:** EP-60  
**Dependencies:** MHP-0346;MHP-0341  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0693 — Implement design compliant android/ios digital purchase pathways
- **Scope:** Implement contract/validation in docs/premium/MOBILE_STORE_BILLING_DECISION.md
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0346;MHP-0341
- **Target paths (planned):** docs/premium/MOBILE_STORE_BILLING_DECISION.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0694 — Test and document design compliant android/ios digital purchase pathways
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0693
- **Target paths (planned):** docs/premium/MOBILE_STORE_BILLING_DECISION.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
