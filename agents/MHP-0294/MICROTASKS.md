# MHP-0294 — bounded existing microtasks

**Story:** Create contact-to-visit-to-offer E2E fraud regression  
**Parent epic:** EP-51  
**Dependencies:** MHP-0293;MHP-0264;MHP-0270;MHP-0276;MHP-0282  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0587 — Implement create contact-to-visit-to-offer e2e fraud regression
- **Scope:** Synthetic buyer/seller session matrix; assert DB rows and outbox events
- **Specific acceptance:** Task implement: Validate buyer owner consent, status transitions, web/native parity and notifications; Duplicate leads, impersonated owner and expired offer handled safely
- **Hard prerequisites:** MHP-0293;MHP-0264;MHP-0270;MHP-0276;MHP-0282
- **Target paths (planned):** tests/e2e/BuyerSellerConversion.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0588 — Test and document create contact-to-visit-to-offer e2e fraud regression
- **Scope:** Execute MHP-0294-POS, MHP-0294-NEG, MHP-0294-AUTH and MHP-0294-REPLAY/MHP-0294-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0294-POS; MHP-0294-NEG; MHP-0294-AUTH; MHP-0294-REPLAY; MHP-0294-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0587
- **Target paths (planned):** tests/e2e/BuyerSellerConversion.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
