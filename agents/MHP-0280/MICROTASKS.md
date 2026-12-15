# MHP-0280 — bounded existing microtasks

**Story:** Calculate monthly registration counts with coverage metadata  
**Parent epic:** EP-49  
**Dependencies:** MHP-0279  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0559 — Implement calculate monthly registration counts with coverage metadata
- **Scope:** Ensure date is registration date; dedupe corrected registrations; attach completeness ratio
- **Specific acceptance:** Task implement: Count eligible registered sale deeds by chosen geography/month and licensed coverage; Missing source periods show Unavailable, not 0 registrations
- **Hard prerequisites:** MHP-0279
- **Target paths (planned):** services/market/analytics/MonthlyRegistrationAggregator.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0560 — Test and document calculate monthly registration counts with coverage metadata
- **Scope:** Execute MHP-0280-POS, MHP-0280-NEG, MHP-0280-AUTH and MHP-0280-REPLAY/MHP-0280-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0280-POS; MHP-0280-NEG; MHP-0280-AUTH; MHP-0280-REPLAY; MHP-0280-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0559
- **Target paths (planned):** services/market/analytics/MonthlyRegistrationAggregator.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
