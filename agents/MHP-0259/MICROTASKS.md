# MHP-0259 — bounded existing microtasks

**Story:** Build server-rendered buyer search landing page  
**Parent epic:** EP-46  
**Dependencies:** MHP-0064;MHP-0212;MHP-0215  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0517 — Implement build server-rendered buyer search landing page
- **Scope:** Decode URL into typed DTO; prefetch public GraphQL; render accessible skeleton and empty state
- **Specific acceptance:** Task implement: Show SEO-safe curated listings, search location and category without login; Invalid or absent filters display default results without crash
- **Hard prerequisites:** MHP-0064;MHP-0212;MHP-0215
- **Target paths (planned):** apps/web/app/buy/page.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0518 — Test and document build server-rendered buyer search landing page
- **Scope:** Execute MHP-0259-POS, MHP-0259-NEG, MHP-0259-AUTH and MHP-0259-REPLAY/MHP-0259-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0259-POS; MHP-0259-NEG; MHP-0259-AUTH; MHP-0259-REPLAY; MHP-0259-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0517
- **Target paths (planned):** apps/web/app/buy/page.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
