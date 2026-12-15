# MHP-0291 — bounded existing microtasks

**Story:** Implement masked chat and bounded notification delivery  
**Parent epic:** EP-51  
**Dependencies:** MHP-0290  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0581 — Implement implement masked chat and bounded notification delivery
- **Scope:** Validate message length, escape display, store immutable audit, bounded queue retries
- **Specific acceptance:** Task implement: Only buyer and listing's authorized seller exchange sanitized messages; Withdrawn access and XSS payload cannot leak or persist unsafe content
- **Hard prerequisites:** MHP-0290
- **Target paths (planned):** services/api/Application/Messaging/SafeConversation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0582 — Test and document implement masked chat and bounded notification delivery
- **Scope:** Execute MHP-0291-POS, MHP-0291-NEG, MHP-0291-AUTH and MHP-0291-REPLAY/MHP-0291-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0291-POS; MHP-0291-NEG; MHP-0291-AUTH; MHP-0291-REPLAY; MHP-0291-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0581
- **Target paths (planned):** services/api/Application/Messaging/SafeConversation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
