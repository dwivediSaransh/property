# MHP-0301 — bounded existing microtasks

**Story:** Enforce launch feature-flag and market data kill switches  
**Parent epic:** EP-53  
**Dependencies:** MHP-0185;MHP-0155;MHP-0187  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0601 — Implement enforce launch feature-flag and market data kill switches
- **Scope:** Read versioned flags with short TTL; fail closed for sensitive features
- **Specific acceptance:** Task implement: Each market metric, owner contact and document view can be disabled independently by region; Unlicensed feed or outage cannot bypass disabled flag due to cache
- **Hard prerequisites:** MHP-0185;MHP-0155;MHP-0187
- **Target paths (planned):** services/api/Infrastructure/Flags/FeatureGate.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0602 — Test and document enforce launch feature-flag and market data kill switches
- **Scope:** Execute MHP-0301-POS, MHP-0301-NEG, MHP-0301-AUTH and MHP-0301-REPLAY/MHP-0301-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0301-POS; MHP-0301-NEG; MHP-0301-AUTH; MHP-0301-REPLAY; MHP-0301-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0601
- **Target paths (planned):** services/api/Infrastructure/Flags/FeatureGate.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
