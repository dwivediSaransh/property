# MHP-0295 — bounded existing microtasks

**Story:** Implement property taxonomy SEO landing pages and canonicals  
**Parent epic:** EP-52  
**Dependencies:** MHP-0148;MHP-0165;MHP-0215  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0589 — Implement implement property taxonomy seo landing pages and canonicals
- **Scope:** Server-render approved counts and noindex empty thin pages
- **Specific acceptance:** Task implement: Index permitted listing categories and readable locality routes with canonical URLs; Search spam filters and private listings are not indexable
- **Hard prerequisites:** MHP-0148;MHP-0165;MHP-0215
- **Target paths (planned):** apps/web/app/buy/[city]/[category]/page.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0590 — Test and document implement property taxonomy seo landing pages and canonicals
- **Scope:** Execute MHP-0295-POS, MHP-0295-NEG, MHP-0295-AUTH and MHP-0295-REPLAY/MHP-0295-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0295-POS; MHP-0295-NEG; MHP-0295-AUTH; MHP-0295-REPLAY; MHP-0295-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0589
- **Target paths (planned):** apps/web/app/buy/[city]/[category]/page.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
