# MHP-0086 — bounded existing microtasks

**Story:** Store independently collected evidence provenance  
**Parent epic:** EP-17  
**Dependencies:** MHP-0010;MHP-0020;MHP-0030;MHP-0175;MHP-0428  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0171 — Implement define evidence asset metadata
- **Scope:** Asset stores owner, case, doc type, checksum, version and provenance
- **Specific acceptance:** Implementation meets MHP-0086 AC1 and produces a reviewable diff at services/api/Modules/Evidence/EvidenceAsset.cs
- **Hard prerequisites:** MHP-0010;MHP-0020;MHP-0030;MHP-0175
- **Target paths (planned):** services/api/Modules/Evidence/EvidenceAsset.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0172 — Test and document define evidence asset metadata
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0086-POS, T-MHP-0086-NEG and T-MHP-0086-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0171
- **Target paths (planned):** services/api/Modules/Evidence/EvidenceAsset.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
