# MHP-0264 — bounded existing microtasks

**Story:** Add complete buyer web journey Playwright regression  
**Parent epic:** EP-46  
**Dependencies:** MHP-0263;MHP-0252;MHP-0258  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0527 — Implement add complete buyer web journey playwright regression
- **Scope:** Mock GraphQL fixtures; assert URL, focus order, accessibility checks and screenshots
- **Specific acceptance:** Task implement: Visible price and units, filter counts, trust states and contact CTA work on desktop/tablet/mobile web; No results, expired source, invalid area, back/forward handled
- **Hard prerequisites:** MHP-0263;MHP-0252;MHP-0258
- **Target paths (planned):** tests/e2e/BuyerSearchWeb.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0528 — Test and document add complete buyer web journey playwright regression
- **Scope:** Execute MHP-0264-POS, MHP-0264-NEG, MHP-0264-AUTH and MHP-0264-REPLAY/MHP-0264-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0264-POS; MHP-0264-NEG; MHP-0264-AUTH; MHP-0264-REPLAY; MHP-0264-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0527
- **Target paths (planned):** tests/e2e/BuyerSearchWeb.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
