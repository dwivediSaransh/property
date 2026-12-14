# MHP-0268 — bounded existing microtasks

**Story:** Record agent and developer authority declarations for internal staff review  
**Parent epic:** EP-47  
**Dependencies:** MHP-0267;MHP-0439  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0535 — Implement add agent mandate and builder authorization capture
- **Scope:** Vault reference and reviewer queue, never public raw file; record provenance
- **Specific acceptance:** Task implement: Agent/developer claims become PendingReview until evidence is checked; Expired mandate or mismatched legal name rejects publish eligibility
- **Hard prerequisites:** MHP-0267
- **Target paths (planned):** services/api/Application/Sellers/MandateEvidenceHandler.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0536 — Test and document add agent mandate and builder authorization capture
- **Scope:** Execute MHP-0268-POS, MHP-0268-NEG, MHP-0268-AUTH and MHP-0268-REPLAY/MHP-0268-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0268-POS; MHP-0268-NEG; MHP-0268-AUTH; MHP-0268-REPLAY; MHP-0268-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0535
- **Target paths (planned):** services/api/Application/Sellers/MandateEvidenceHandler.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
