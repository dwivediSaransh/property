# MHP-0283 — bounded existing microtasks

**Story:** Implement React Native typed navigation and deep link allowlist  
**Parent epic:** EP-50  
**Dependencies:** MHP-0166;MHP-0217;MHP-0229  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0565 — Implement implement react native typed navigation and deep link allowlist
- **Scope:** Define typed stacks; prevent duplicate navigation; preserve back stack
- **Specific acceptance:** Task implement: Guest searches and opens listing; restricted routes redirect through auth and return to target; Untrusted deep link cannot access internal reviewer route
- **Hard prerequisites:** MHP-0166;MHP-0217;MHP-0229
- **Target paths (planned):** apps/mobile/src/navigation/AppNavigator.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0566 — Test and document implement react native typed navigation and deep link allowlist
- **Scope:** Execute MHP-0283-POS, MHP-0283-NEG, MHP-0283-AUTH and MHP-0283-REPLAY/MHP-0283-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0283-POS; MHP-0283-NEG; MHP-0283-AUTH; MHP-0283-REPLAY; MHP-0283-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0565
- **Target paths (planned):** apps/mobile/src/navigation/AppNavigator.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
