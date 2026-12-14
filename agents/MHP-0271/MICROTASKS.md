# MHP-0271 — bounded existing microtasks

**Story:** Create source-scope and coverage DTO for each check  
**Parent epic:** EP-48  
**Dependencies:** MHP-0128;MHP-0225;MHP-0114  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0541 — Implement create source-scope and coverage dto for each check
- **Scope:** Model each check as independent result, never one magic verified boolean
- **Specific acceptance:** Task implement: Every title, litigation and RERA answer exposes what was actually searched and when; Missing jurisdiction or stale evidence yields Unknown or NeedsReview
- **Hard prerequisites:** MHP-0128;MHP-0225;MHP-0114
- **Target paths (planned):** services/api/Domain/Verification/EvidenceCoverage.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0542 — Test and document create source-scope and coverage dto for each check
- **Scope:** Execute MHP-0271-POS, MHP-0271-NEG, MHP-0271-AUTH and MHP-0271-REPLAY/MHP-0271-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0271-POS; MHP-0271-NEG; MHP-0271-AUTH; MHP-0271-REPLAY; MHP-0271-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0541
- **Target paths (planned):** services/api/Domain/Verification/EvidenceCoverage.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
