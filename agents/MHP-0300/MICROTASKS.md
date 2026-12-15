# MHP-0300 — bounded existing microtasks

**Story:** Run WCAG, Core Web Vitals and conversion regression  
**Parent epic:** EP-52  
**Dependencies:** MHP-0299;MHP-0270;MHP-0282;MHP-0288;MHP-0294  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0599 — Implement run wcag, core web vitals and conversion regression
- **Scope:** Playwright/axe/Lighthouse CI against synthetic preview with threshold ledger
- **Specific acceptance:** Task implement: Web mobile viewport checks, locale Marathi/English, SEO canonical and legal disclosure pass; Slow 3G, image failures, missing consent show usable fallback
- **Hard prerequisites:** MHP-0299;MHP-0270;MHP-0282;MHP-0288;MHP-0294
- **Target paths (planned):** tests/e2e/LaunchUXQuality.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0600 — Test and document run wcag, core web vitals and conversion regression
- **Scope:** Execute MHP-0300-POS, MHP-0300-NEG, MHP-0300-AUTH and MHP-0300-REPLAY/MHP-0300-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0300-POS; MHP-0300-NEG; MHP-0300-AUTH; MHP-0300-REPLAY; MHP-0300-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0599
- **Target paths (planned):** tests/e2e/LaunchUXQuality.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
