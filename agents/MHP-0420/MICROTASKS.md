# MHP-0420 — bounded existing microtasks

**Story:** Run web/native contract parity snapshot tests  
**Parent epic:** EP-72  
**Dependencies:** MHP-0419;MHP-0402  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0839 — Implement smallest contract slice and synthetic fixture — Run web/native contract parity snapshot tests
- **Scope:** Implement same fixture across device states filters units and access rights. Complete only half-story slice.
- **Specific acceptance:** Web/native price states and permission results match synthetic truth; include V5-T0420 evidence before Done.
- **Hard prerequisites:** MHP-0419;MHP-0402
- **Target paths (planned):** apps/mobile/src/features/market/RunWebNativeContractParitySnapshotTests.tsx;tests/MarketIntelligence/MHP_0420Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0840 — Run focused tests and document review evidence — Run web/native contract parity snapshot tests
- **Scope:** Test and document same fixture across device states filters units and access rights. Complete only half-story slice.
- **Specific acceptance:** Cell privacy and unavailable data failures block mobile pilot; include V5-T0420 evidence before Done.
- **Hard prerequisites:** MHT-0839
- **Target paths (planned):** apps/mobile/src/features/market/RunWebNativeContractParitySnapshotTests.tsx;tests/MarketIntelligence/MHP_0420Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
