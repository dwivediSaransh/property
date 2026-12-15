# MHP-0298 — bounded existing microtasks

**Story:** Implement safe analytics consent and funnel attribution  
**Parent epic:** EP-52  
**Dependencies:** MHP-0297  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0595 — Implement implement safe analytics consent and funnel attribution
- **Scope:** Validate event schema and allowed properties; purge IDs according to retention controls
- **Specific acceptance:** Task implement: Measure search, detail, inquiry, visit and lead without unapproved identifiers; Revoked consent or forbidden event produces no analytics row
- **Hard prerequisites:** MHP-0297
- **Target paths (planned):** services/api/Application/Analytics/ConsentAwareEvents.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0596 — Test and document implement safe analytics consent and funnel attribution
- **Scope:** Execute MHP-0298-POS, MHP-0298-NEG, MHP-0298-AUTH and MHP-0298-REPLAY/MHP-0298-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0298-POS; MHP-0298-NEG; MHP-0298-AUTH; MHP-0298-REPLAY; MHP-0298-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0595
- **Target paths (planned):** services/api/Application/Analytics/ConsentAwareEvents.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
