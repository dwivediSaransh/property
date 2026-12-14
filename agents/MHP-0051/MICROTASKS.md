# MHP-0051 — bounded existing microtasks

**Story:** Define media metadata entity  
**Parent epic:** EP-10  
**Dependencies:** MHP-0020;MHP-0045  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0101 — Implement define media metadata entity
- **Scope:** Media stores listing, object key, mime type, size and moderation state
- **Specific acceptance:** Implementation meets MHP-0051 AC1 and produces a reviewable diff at services/api/Modules/Media/ListingMedia.cs
- **Hard prerequisites:** MHP-0020;MHP-0045
- **Target paths (planned):** services/api/Modules/Media/ListingMedia.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0102 — Test and document define media metadata entity
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0051-POS, T-MHP-0051-NEG and T-MHP-0051-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0101
- **Target paths (planned):** services/api/Modules/Media/ListingMedia.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
