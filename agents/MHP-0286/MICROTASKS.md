# MHP-0286 — bounded existing microtasks

**Story:** Build trust and market status UI parity on native  
**Parent epic:** EP-50  
**Dependencies:** MHP-0285;MHP-0276;MHP-0282  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0571 — Implement build trust and market status ui parity on native
- **Scope:** Use shared display-state contract and explicit stale/offline banner
- **Specific acceptance:** Task implement: Same scope, dates and not-available statuses as web; Offline old verification cannot display current green check
- **Hard prerequisites:** MHP-0285;MHP-0276;MHP-0282
- **Target paths (planned):** apps/mobile/src/features/listing/ListingEvidencePanel.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0572 — Test and document build trust and market status ui parity on native
- **Scope:** Execute MHP-0286-POS, MHP-0286-NEG, MHP-0286-AUTH and MHP-0286-REPLAY/MHP-0286-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0286-POS; MHP-0286-NEG; MHP-0286-AUTH; MHP-0286-REPLAY; MHP-0286-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0571
- **Target paths (planned):** apps/mobile/src/features/listing/ListingEvidencePanel.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
