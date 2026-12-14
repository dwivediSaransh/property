# MHP-0371 — bounded existing microtasks

**Story:** Add society directory merge split reviewer workflow  
**Parent epic:** EP-64  
**Dependencies:** MHP-0370;MHP-0368  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0741 — Implement smallest contract slice and synthetic fixture — Add society directory merge split reviewer workflow
- **Scope:** Implement approval audit for alias merge/split and migration of links. Complete only half-story slice.
- **Specific acceptance:** Reviewer can undo mistaken society merge and retain audit trail; include V5-T0371 evidence before Done.
- **Hard prerequisites:** MHP-0370;MHP-0368
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddSocietyDirectoryMergeSplitReviewerWorkflow.cs;tests/MarketIntelligence/MHP_0371Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0742 — Run focused tests and document review evidence — Add society directory merge split reviewer workflow
- **Scope:** Test and document approval audit for alias merge/split and migration of links. Complete only half-story slice.
- **Specific acceptance:** Changing society identity cannot silently reassign sales; include V5-T0371 evidence before Done.
- **Hard prerequisites:** MHT-0741
- **Target paths (planned):** src/api/Features/MarketIntelligence/AddSocietyDirectoryMergeSplitReviewerWorkflow.cs;tests/MarketIntelligence/MHP_0371Tests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
