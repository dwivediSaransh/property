# MHP-0489 — bounded existing microtasks

**Story:** Integrate native semantic tokens and safe areas  
**Parent epic:** EP-81  
**Dependencies:** MHP-0464;MHP-0283  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0977 — Integrate native semantic tokens and safe areas — Implement scoped UX artifact and states
- **Scope:** Microtask 1/2: Implement scoped UX artifact and states. Output: RN theme provider.
- **Specific acceptance:** Design contract and correct labels/states rendered; planned path reviewed
- **Hard prerequisites:** MHP-0464;MHP-0283
- **Target paths (planned):** apps/mobile/src/theme/index.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0978 — Integrate native semantic tokens and safe areas — Write/execute focused tests + record handoff evidence
- **Scope:** Microtask 2/2: Write/execute focused tests + record handoff evidence. Output: RN theme provider.
- **Specific acceptance:** Positive, negative, a11y and 320/390/1440 snapshots covered
- **Hard prerequisites:** MHT-0977
- **Target paths (planned):** apps/mobile/src/theme/index.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
