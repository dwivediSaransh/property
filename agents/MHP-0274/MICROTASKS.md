# MHP-0274 — bounded existing microtasks

**Story:** Build court case match review and scope limitations  
**Parent epic:** EP-48  
**Dependencies:** MHP-0273  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0547 — Implement build court case match review and scope limitations
- **Scope:** Store manual lawful search criteria and results, route collisions to reviewer
- **Specific acceptance:** Task implement: No-hit becomes NoMatchWithinSearchedScope, never NoLitigation; Missing bench or ambiguous party name cannot be auto-cleared
- **Hard prerequisites:** MHP-0273
- **Target paths (planned):** services/api/Application/Verification/LitigationSearchReview.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0548 — Test and document build court case match review and scope limitations
- **Scope:** Execute MHP-0274-POS, MHP-0274-NEG, MHP-0274-AUTH and MHP-0274-REPLAY/MHP-0274-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0274-POS; MHP-0274-NEG; MHP-0274-AUTH; MHP-0274-REPLAY; MHP-0274-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0547
- **Target paths (planned):** services/api/Application/Verification/LitigationSearchReview.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
