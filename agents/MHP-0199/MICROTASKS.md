# MHP-0199 — bounded existing microtasks

**Story:** Write provenance completeness tests  
**Parent epic:** EP-38  
**Dependencies:** MHP-0198  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0397 — Write provenance completeness tests: Implement the smallest typed artifact
- **Scope:** Implement the smallest typed artifact at `tests/market/SourceProvenanceTests.cs` for `SourceProvenanceTests`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0199; negative/authorization cases; reviewed as task step 1.
- **Hard prerequisites:** MHP-0199
- **Target paths (planned):** tests/market/SourceProvenanceTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0398 — Write provenance completeness tests: Add and run focused tests; prepare handoff
- **Scope:** Add and run focused tests; prepare handoff at `tests/market/SourceProvenanceTests.cs` for `SourceProvenanceTests`; small ≤25-minute change.
- **Specific acceptance:** Actual diff/test results and evidence for MHP-0199; negative/authorization cases; reviewed as task step 2.
- **Hard prerequisites:** MHT-0397
- **Target paths (planned):** tests/market/SourceProvenanceTests.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
