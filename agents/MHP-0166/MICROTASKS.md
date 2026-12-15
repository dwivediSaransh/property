# MHP-0166 — bounded existing microtasks

**Story:** Bootstrap React Native navigation shell  
**Parent epic:** EP-33  
**Dependencies:** MHP-0040;MHP-0070;MHP-0085;MHP-0150  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0331 — Implement bootstrap react native navigation shell
- **Scope:** Navigation separates auth, buyer, seller and app settings stacks
- **Specific acceptance:** Implementation meets MHP-0166 AC1 and produces a reviewable diff at apps/mobile/src/navigation/AppNavigator.tsx
- **Hard prerequisites:** MHP-0040;MHP-0070;MHP-0085;MHP-0150
- **Target paths (planned):** apps/mobile/src/navigation/AppNavigator.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0332 — Test and document bootstrap react native navigation shell
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0166-POS, T-MHP-0166-NEG and T-MHP-0166-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0331
- **Target paths (planned):** apps/mobile/src/navigation/AppNavigator.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
