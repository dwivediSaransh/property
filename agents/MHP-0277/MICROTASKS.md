# MHP-0277 — bounded existing microtasks

**Story:** Create transaction intake entitlement preflight  
**Parent epic:** EP-49  
**Dependencies:** MHP-0198;MHP-0206;MHP-0208  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0553 — Implement create transaction intake entitlement preflight
- **Scope:** Evaluate coverage against signed rights register and immutable approval evidence
- **Specific acceptance:** Task implement: Accept only approved and effective source/purpose and geography; No licence or expired permissions block ingestion without side effects
- **Hard prerequisites:** MHP-0198;MHP-0206;MHP-0208
- **Target paths (planned):** services/market/SourceEntitlementGuard.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0554 — Test and document create transaction intake entitlement preflight
- **Scope:** Execute MHP-0277-POS, MHP-0277-NEG, MHP-0277-AUTH and MHP-0277-REPLAY/MHP-0277-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0277-POS; MHP-0277-NEG; MHP-0277-AUTH; MHP-0277-REPLAY; MHP-0277-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0553
- **Target paths (planned):** services/market/SourceEntitlementGuard.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
