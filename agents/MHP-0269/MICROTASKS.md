# MHP-0269 — bounded existing microtasks

**Story:** Implement draft preview, submit and moderation status screen  
**Parent epic:** EP-47  
**Dependencies:** MHP-0268  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0537 — Implement implement draft preview, submit and moderation status screen
- **Scope:** Read eligibility reasons; separate SubmitForReview vs Publish; render action retry states
- **Specific acceptance:** Task implement: Seller sees exactly what's public and why draft is blocked or approved; Submission with pending malware scan cannot publish
- **Hard prerequisites:** MHP-0268
- **Target paths (planned):** apps/web/app/sell/[draftId]/review/page.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0538 — Test and document implement draft preview, submit and moderation status screen
- **Scope:** Execute MHP-0269-POS, MHP-0269-NEG, MHP-0269-AUTH and MHP-0269-REPLAY/MHP-0269-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0269-POS; MHP-0269-NEG; MHP-0269-AUTH; MHP-0269-REPLAY; MHP-0269-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0537
- **Target paths (planned):** apps/web/app/sell/[draftId]/review/page.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
