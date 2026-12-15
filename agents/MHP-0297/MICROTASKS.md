# MHP-0297 — bounded existing microtasks

**Story:** Create accessible common design kit for web and native  
**Parent epic:** EP-52  
**Dependencies:** MHP-0296  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0593 — Implement create accessible common design kit for web and native
- **Scope:** Shared semantic status labels; axe/VoiceOver/TalkBack manual UAT matrix
- **Specific acceptance:** Task implement: Screen reader labels, touch targets and keyboard focus verified on seller/buyer screens; Price sliders unusable without touch or contrast checks fail
- **Hard prerequisites:** MHP-0296
- **Target paths (planned):** packages/ui/src/tokens/accessibility.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0594 — Test and document create accessible common design kit for web and native
- **Scope:** Execute MHP-0297-POS, MHP-0297-NEG, MHP-0297-AUTH and MHP-0297-REPLAY/MHP-0297-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0297-POS; MHP-0297-NEG; MHP-0297-AUTH; MHP-0297-REPLAY; MHP-0297-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0593
- **Target paths (planned):** packages/ui/src/tokens/accessibility.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
