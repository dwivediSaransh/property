# MHP-0276 — bounded existing microtasks

**Story:** Test revocation, stale evidence and false title claims E2E  
**Parent epic:** EP-48  
**Dependencies:** MHP-0275;MHP-0232  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0551 — Implement test revocation, stale evidence and false title claims e2e
- **Scope:** Use seeded evidence with time controls; assert GraphQL and client render; test event-based invalidation
- **Specific acceptance:** Task implement: Verify changes immediately downgrade buyer badges on both clients and cached pages; Revoked or conflicting evidence cannot remain trusted via CDN cache
- **Hard prerequisites:** MHP-0275;MHP-0232
- **Target paths (planned):** tests/e2e/TrustDisclosure.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0552 — Test and document test revocation, stale evidence and false title claims e2e
- **Scope:** Execute MHP-0276-POS, MHP-0276-NEG, MHP-0276-AUTH and MHP-0276-REPLAY/MHP-0276-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0276-POS; MHP-0276-NEG; MHP-0276-AUTH; MHP-0276-REPLAY; MHP-0276-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0551
- **Target paths (planned):** tests/e2e/TrustDisclosure.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
