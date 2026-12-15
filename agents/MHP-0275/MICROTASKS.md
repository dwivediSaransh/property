# MHP-0275 — bounded existing microtasks

**Story:** Expose five buyer answers via one GraphQL query  
**Parent epic:** EP-48  
**Dependencies:** MHP-0274  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0549 — Implement expose five buyer answers via one graphql query
- **Scope:** Map findings to scoped label + explanation + sourceDate + reviewer role + freshness
- **Specific acceptance:** Task implement: Return listing check, ownership evidence, title review, litigation scope and sold market coverage with lastVerifiedAt; Partial data returns PerCheckUnavailable, not a green combined badge
- **Hard prerequisites:** MHP-0274
- **Target paths (planned):** contracts/graphql/verificationSummary.graphql
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0550 — Test and document expose five buyer answers via one graphql query
- **Scope:** Execute MHP-0275-POS, MHP-0275-NEG, MHP-0275-AUTH and MHP-0275-REPLAY/MHP-0275-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0275-POS; MHP-0275-NEG; MHP-0275-AUTH; MHP-0275-REPLAY; MHP-0275-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0549
- **Target paths (planned):** contracts/graphql/verificationSummary.graphql
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
