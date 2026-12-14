# MHP-0273 — bounded existing microtasks

**Story:** Implement chain-of-title discrepancy synthesis  
**Parent epic:** EP-48  
**Dependencies:** MHP-0272  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0545 — Implement implement chain-of-title discrepancy synthesis
- **Scope:** Chronologically link deed dates; compare source identifiers; require human resolution for gaps
- **Specific acceptance:** Task implement: Identify gaps, conflicting owner names and missing transfer documents; Name coincidence alone never establishes legal title
- **Hard prerequisites:** MHP-0272
- **Target paths (planned):** services/api/Domain/Verification/TitleChainEvaluator.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0546 — Test and document implement chain-of-title discrepancy synthesis
- **Scope:** Execute MHP-0273-POS, MHP-0273-NEG, MHP-0273-AUTH and MHP-0273-REPLAY/MHP-0273-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0273-POS; MHP-0273-NEG; MHP-0273-AUTH; MHP-0273-REPLAY; MHP-0273-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0545
- **Target paths (planned):** services/api/Domain/Verification/TitleChainEvaluator.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
