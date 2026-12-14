# MHP-0211 — bounded existing microtasks

**Story:** Define shared web-native navigation architecture  
**Parent epic:** EP-40  
**Dependencies:** MHP-0065;MHP-0166;MHP-0149  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0421 — Define shared web-native navigation architecture: Implement the smallest typed artifact
- **Scope:** Implement the smallest typed artifact at `docs/ux/BUY_SELL_NAVIGATION_MAP.md` for `NavigationContract`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0211; negative/authorization cases; reviewed as task step 1.
- **Hard prerequisites:** MHP-0211
- **Target paths (planned):** docs/ux/BUY_SELL_NAVIGATION_MAP.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0422 — Define shared web-native navigation architecture: Add and run focused tests; prepare handoff
- **Scope:** Add and run focused tests; prepare handoff at `docs/ux/BUY_SELL_NAVIGATION_MAP.md` for `NavigationContract`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0211; negative/authorization cases; reviewed as task step 2.
- **Hard prerequisites:** MHT-0421
- **Target paths (planned):** docs/ux/BUY_SELL_NAVIGATION_MAP.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
