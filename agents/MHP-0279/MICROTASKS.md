# MHP-0279 — bounded existing microtasks

**Story:** Implement robust comparables normalization and exclusions  
**Parent epic:** EP-49  
**Dependencies:** MHP-0278  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0557 — Implement implement robust comparables normalization and exclusions
- **Scope:** Classify instrument; compute INR per sq ft and INR per acre with documented units; record exclusion reasons
- **Specific acceptance:** Task implement: Separate land from flat, use correct area denominator and clearly label sample distance; Family transfers and INR zero never enter sold-price median
- **Hard prerequisites:** MHP-0278
- **Target paths (planned):** services/market/analytics/ComparableSaleNormalizer.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0558 — Test and document implement robust comparables normalization and exclusions
- **Scope:** Execute MHP-0279-POS, MHP-0279-NEG, MHP-0279-AUTH and MHP-0279-REPLAY/MHP-0279-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0279-POS; MHP-0279-NEG; MHP-0279-AUTH; MHP-0279-REPLAY; MHP-0279-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0557
- **Target paths (planned):** services/market/analytics/ComparableSaleNormalizer.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
