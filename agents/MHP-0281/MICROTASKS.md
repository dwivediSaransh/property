# MHP-0281 — bounded existing microtasks

**Story:** Expose sold/asking/ASR typed market snapshots  
**Parent epic:** EP-49  
**Dependencies:** MHP-0280  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0561 — Implement expose sold/asking/asr typed market snapshots
- **Scope:** Enforce k-anonymity threshold policy; query cached materialized aggregates by licensed coverage
- **Specific acceptance:** Task implement: Separate SoldMedian, AskingMedian and ASR; each shows source, period, sample and confidence limits; Sparse or mixed-area data returns InsufficientData; never invented numeric metrics
- **Hard prerequisites:** MHP-0280
- **Target paths (planned):** contracts/graphql/marketInsights.graphql
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0562 — Test and document expose sold/asking/asr typed market snapshots
- **Scope:** Execute MHP-0281-POS, MHP-0281-NEG, MHP-0281-AUTH and MHP-0281-REPLAY/MHP-0281-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0281-POS; MHP-0281-NEG; MHP-0281-AUTH; MHP-0281-REPLAY; MHP-0281-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0561
- **Target paths (planned):** contracts/graphql/marketInsights.graphql
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
