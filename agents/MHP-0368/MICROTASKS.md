# MHP-0368 — bounded existing microtasks

**Story:** Ingest licensed society/project aliases for matching  
**Parent epic:** EP-64  
**Dependencies:** MHP-0367;MHP-0315  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0735 — Implement smallest contract slice and synthetic fixture — Ingest licensed society/project aliases for matching
- **Scope:** Implement approved address/project name aliases + manual imports. Complete only half-story slice.
- **Specific acceptance:** Import links only licensed provenance-backed society and tower candidates; include V5-T0368 evidence before Done.
- **Hard prerequisites:** MHP-0367;MHP-0315
- **Target paths (planned):** src/api/Features/MarketIntelligence/IngestLicensedSocietyProjectAliasesForMatching.cs;tests/MarketIntelligence/MHP_0368Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0736 — Run focused tests and document review evidence — Ingest licensed society/project aliases for matching
- **Scope:** Test and document approved address/project name aliases + manual imports. Complete only half-story slice.
- **Specific acceptance:** Unknown developer name and duplicate spelling quarantined; include V5-T0368 evidence before Done.
- **Hard prerequisites:** MHT-0735
- **Target paths (planned):** src/api/Features/MarketIntelligence/IngestLicensedSocietyProjectAliasesForMatching.cs;tests/MarketIntelligence/MHP_0368Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
