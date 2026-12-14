# MHP-0270 — bounded existing microtasks

**Story:** Regression test no-document seller roles on web  
**Parent epic:** EP-47  
**Dependencies:** MHP-0269;MHP-0252;MHP-0439  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0539 — Implement run seller web journey matrix across user roles
- **Scope:** Synthetic role fixtures, media scan fake, explicit redirect and mutation tests
- **Specific acceptance:** Task implement: Check role/type conditional fields, resume, rejected mandate and moderator-only approval; Incomplete role evidence or wrong schema cannot enter Published state
- **Hard prerequisites:** MHP-0269;MHP-0252
- **Target paths (planned):** tests/e2e/SellerOnboardingWeb.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0540 — Test and document run seller web journey matrix across user roles
- **Scope:** Execute MHP-0270-POS, MHP-0270-NEG, MHP-0270-AUTH and MHP-0270-REPLAY/MHP-0270-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0270-POS; MHP-0270-NEG; MHP-0270-AUTH; MHP-0270-REPLAY; MHP-0270-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0539
- **Target paths (planned):** tests/e2e/SellerOnboardingWeb.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
