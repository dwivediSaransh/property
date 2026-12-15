# MHP-0112 — bounded existing microtasks

**Story:** Create court hit review model  
**Parent epic:** EP-22  
**Dependencies:** MHP-0111  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0223 — Implement create court hit review model
- **Scope:** Hit stores case ID, party relevance, status and evidence provenance
- **Specific acceptance:** Implementation meets MHP-0112 AC1 and produces a reviewable diff at services/api/Modules/Litigation/CourtSearchHit.cs
- **Hard prerequisites:** MHP-0111
- **Target paths (planned):** services/api/Modules/Litigation/CourtSearchHit.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0224 — Test and document create court hit review model
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0112-POS, T-MHP-0112-NEG and T-MHP-0112-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0223
- **Target paths (planned):** services/api/Modules/Litigation/CourtSearchHit.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
