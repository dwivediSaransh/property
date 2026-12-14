# MHP-0262 — bounded existing microtasks

**Story:** Create evidence-aware responsive property details layout  
**Parent epic:** EP-46  
**Dependencies:** MHP-0261  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0523 — Implement create evidence-aware responsive property details layout
- **Scope:** Use shared trust-component mapper; fallback for missing market or verification data
- **Specific acceptance:** Task implement: Render photos, price/area, localities, seller badge, checks with scope and buyer CTAs; Unknown title status never renders clear-title or zero-dispute badge
- **Hard prerequisites:** MHP-0261
- **Target paths (planned):** apps/web/app/property/[id]/page.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0524 — Test and document create evidence-aware responsive property details layout
- **Scope:** Execute MHP-0262-POS, MHP-0262-NEG, MHP-0262-AUTH and MHP-0262-REPLAY/MHP-0262-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0262-POS; MHP-0262-NEG; MHP-0262-AUTH; MHP-0262-REPLAY; MHP-0262-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0523
- **Target paths (planned):** apps/web/app/property/[id]/page.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
