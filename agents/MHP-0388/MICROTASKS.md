# MHP-0388 — bounded existing microtasks

**Story:** Compute registered price to ASR differences  
**Parent epic:** EP-67  
**Dependencies:** MHP-0387;MHP-0324  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0775 — Implement smallest contract slice and synthetic fixture — Compute registered price to ASR differences
- **Scope:** Implement P50 registered vs govt ASR normalized per same basis. Complete only half-story slice.
- **Specific acceptance:** Rate card shows registered median, asking range, ASR separately; include V5-T0388 evidence before Done.
- **Hard prerequisites:** MHP-0387;MHP-0324
- **Target paths (planned):** src/api/Features/MarketIntelligence/ComputeRegisteredPriceToAsrDifferences.cs;tests/MarketIntelligence/MHP_0388Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0776 — Run focused tests and document review evidence — Compute registered price to ASR differences
- **Scope:** Test and document P50 registered vs govt ASR normalized per same basis. Complete only half-story slice.
- **Specific acceptance:** Unknown comparable unit basis never produces percentage gap; include V5-T0388 evidence before Done.
- **Hard prerequisites:** MHT-0775
- **Target paths (planned):** src/api/Features/MarketIntelligence/ComputeRegisteredPriceToAsrDifferences.cs;tests/MarketIntelligence/MHP_0388Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
