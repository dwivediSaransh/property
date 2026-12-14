# MHP-0272 — bounded existing microtasks

**Story:** Maintain custody chain of staff-acquired records and inspections  
**Parent epic:** EP-48  
**Dependencies:** MHP-0271;MHP-0431  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0543 — Implement build custody chain and reviewer evidence assignment
- **Scope:** Validate signatures and file hash; log review transitions immutable
- **Specific acceptance:** Task implement: Evidence is attributable to a case, uploader, source, hash and verifier; Hash mismatch or revoked evidence invalidates prior approval
- **Hard prerequisites:** MHP-0271
- **Target paths (planned):** services/api/Application/Verification/AssignReviewEvidence.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0544 — Test and document build custody chain and reviewer evidence assignment
- **Scope:** Execute MHP-0272-POS, MHP-0272-NEG, MHP-0272-AUTH and MHP-0272-REPLAY/MHP-0272-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0272-POS; MHP-0272-NEG; MHP-0272-AUTH; MHP-0272-REPLAY; MHP-0272-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0543
- **Target paths (planned):** services/api/Application/Verification/AssignReviewEvidence.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
