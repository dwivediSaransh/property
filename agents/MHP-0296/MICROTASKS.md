# MHP-0296 — bounded existing microtasks

**Story:** Generate incremental XML sitemap with removal on withdraw  
**Parent epic:** EP-52  
**Dependencies:** MHP-0295  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0591 — Implement generate incremental xml sitemap with removal on withdraw
- **Scope:** Paginate public DB projection; use canonical links and lastmod from public change
- **Specific acceptance:** Task implement: Only approved active public listings enter sitemap and withdrawn routes expire; Deleted listings never remain active in sitemap beyond refresh budget
- **Hard prerequisites:** MHP-0295
- **Target paths (planned):** apps/web/app/sitemap.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0592 — Test and document generate incremental xml sitemap with removal on withdraw
- **Scope:** Execute MHP-0296-POS, MHP-0296-NEG, MHP-0296-AUTH and MHP-0296-REPLAY/MHP-0296-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0296-POS; MHP-0296-NEG; MHP-0296-AUTH; MHP-0296-REPLAY; MHP-0296-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0591
- **Target paths (planned):** apps/web/app/sitemap.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
