# MHP-0340 — bounded existing microtasks

**Story:** Implement native market explorer screen  
**Parent epic:** EP-59  
**Dependencies:** MHP-0337;MHP-0284  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0679 — Implement implement native market explorer screen
- **Scope:** Implement contract/validation in src/mobile/screens/MarketExplorerScreen.tsx
- **Specific acceptance:** A small reviewed change matches the documented contract
- **Hard prerequisites:** MHP-0337;MHP-0284
- **Target paths (planned):** src/mobile/screens/MarketExplorerScreen.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0680 — Test and document implement native market explorer screen
- **Scope:** Run positive, negative and authorization tests; attach evidence
- **Specific acceptance:** All three tests produce reproducible actual pass/fail output
- **Hard prerequisites:** MHT-0679
- **Target paths (planned):** src/mobile/screens/MarketExplorerScreen.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
