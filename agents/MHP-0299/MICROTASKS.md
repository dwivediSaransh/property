# MHP-0299 — bounded existing microtasks

**Story:** Build quality and conversion metrics without dark patterns  
**Parent epic:** EP-52  
**Dependencies:** MHP-0298  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0597 — Implement build quality and conversion metrics without dark patterns
- **Scope:** Use server flags, A/B exposure event, rollback-to-control; avoid paywall surprise
- **Specific acceptance:** Task implement: Measure contact CTA and search quality without implying property certification; Experiment cannot hide evidence caveats, or trigger duplicate requests
- **Hard prerequisites:** MHP-0298
- **Target paths (planned):** apps/web/src/features/growth/ConversionExperimentFlags.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0598 — Test and document build quality and conversion metrics without dark patterns
- **Scope:** Execute MHP-0299-POS, MHP-0299-NEG, MHP-0299-AUTH and MHP-0299-REPLAY/MHP-0299-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0299-POS; MHP-0299-NEG; MHP-0299-AUTH; MHP-0299-REPLAY; MHP-0299-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0597
- **Target paths (planned):** apps/web/src/features/growth/ConversionExperimentFlags.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
