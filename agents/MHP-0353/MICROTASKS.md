# MHP-0353 — bounded existing microtasks

**Story:** Run human legal/security/data-quality launch approvals  
**Parent epic:** EP-61  
**Dependencies:** MHP-0352;MHP-0350;MHP-0312  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0705 — Implement run human legal/security/data-quality launch approvals
- **Scope:** Implement contract/validation in governance/PREMIUM_GO_NO_GO.md
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0352;MHP-0350;MHP-0312
- **Target paths (planned):** governance/PREMIUM_GO_NO_GO.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0706 — Test and document run human legal/security/data-quality launch approvals
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0705
- **Target paths (planned):** governance/PREMIUM_GO_NO_GO.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
