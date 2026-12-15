# MHP-0293 — bounded existing microtasks

**Story:** Add nonbinding offer and controlled document handoff  
**Parent epic:** EP-51  
**Dependencies:** MHP-0292  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0585 — Implement add nonbinding offer and controlled document handoff
- **Scope:** Persist negotiation trail and authorization, require explicit acknowledgment of nonbinding status
- **Specific acceptance:** Task implement: Clear nonbinding label and legal-counsel handoff, no auto-registered agreement; Unaccepted or expired offer cannot be advertised as legally binding sale
- **Hard prerequisites:** MHP-0292
- **Target paths (planned):** services/api/Application/Offers/CreateOfferDraft.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0586 — Test and document add nonbinding offer and controlled document handoff
- **Scope:** Execute MHP-0293-POS, MHP-0293-NEG, MHP-0293-AUTH and MHP-0293-REPLAY/MHP-0293-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0293-POS; MHP-0293-NEG; MHP-0293-AUTH; MHP-0293-REPLAY; MHP-0293-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0585
- **Target paths (planned):** services/api/Application/Offers/CreateOfferDraft.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
