# MHP-0247 — bounded existing microtasks

**Story:** Publish eligibility must not require property-document upload  
**Parent epic:** EP-44  
**Dependencies:** MHP-0043;MHP-0062;MHP-0132;MHP-0427;MHP-0429  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0493 — Implement create listing publication eligibility projector
- **Scope:** Combine property-type required-field rules, photo scan result and policy flags into reason codes
- **Specific acceptance:** Task implement: Return exact field-level reasons a draft cannot be published; Missing authority or unsafe media is not eligible
- **Hard prerequisites:** MHP-0043;MHP-0062;MHP-0132
- **Target paths (planned):** services/api/Application/Listings/PublicationEligibility.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0494 — Test and document create listing publication eligibility projector
- **Scope:** Execute MHP-0247-POS, MHP-0247-NEG, MHP-0247-AUTH and MHP-0247-REPLAY/MHP-0247-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0247-POS; MHP-0247-NEG; MHP-0247-AUTH; MHP-0247-REPLAY; MHP-0247-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0493
- **Target paths (planned):** services/api/Application/Listings/PublicationEligibility.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
