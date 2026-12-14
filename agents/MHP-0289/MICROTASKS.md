# MHP-0289 — bounded existing microtasks

**Story:** Contact eligibility based on consent/moderation not title guarantee  
**Parent epic:** EP-51  
**Dependencies:** MHP-0077;MHP-0083;MHP-0239;MHP-0427  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0577 — Implement enforce contact eligibility and seller privacy at resolver
- **Scope:** Evaluate ownership/contact quotas, anti-spam signals and lead status per request
- **Specific acceptance:** Task implement: Buyer can request contact only for approved active listing with lawful purpose; Blocked, withdrawn or rate-limited requests do not reveal phone numbers
- **Hard prerequisites:** MHP-0077;MHP-0083;MHP-0239
- **Target paths (planned):** services/api/Application/Leads/ContactEligibility.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0578 — Test and document enforce contact eligibility and seller privacy at resolver
- **Scope:** Execute MHP-0289-POS, MHP-0289-NEG, MHP-0289-AUTH and MHP-0289-REPLAY/MHP-0289-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0289-POS; MHP-0289-NEG; MHP-0289-AUTH; MHP-0289-REPLAY; MHP-0289-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0577
- **Target paths (planned):** services/api/Application/Leads/ContactEligibility.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
