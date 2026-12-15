# MHP-0352 — bounded existing microtasks

**Story:** Plan limited Pune/PCMC eligible-locality pilot  
**Parent epic:** EP-61  
**Dependencies:** MHP-0351;MHP-0347;MHP-0339  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0703 — Implement plan limited pune/pcmc eligible-locality pilot
- **Scope:** Implement contract/validation in docs/release/PREMIUM_PILOT_PROTOCOL.md
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0351;MHP-0347;MHP-0339
- **Target paths (planned):** docs/release/PREMIUM_PILOT_PROTOCOL.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0704 — Test and document plan limited pune/pcmc eligible-locality pilot
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0703
- **Target paths (planned):** docs/release/PREMIUM_PILOT_PROTOCOL.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
