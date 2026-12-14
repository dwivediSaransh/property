# MHP-0288 — bounded existing microtasks

**Story:** Create Android/iOS build and real-device UAT checklist  
**Parent epic:** EP-50  
**Dependencies:** MHP-0287;MHP-0264;MHP-0270;MHP-0276;MHP-0282;MHP-0294  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0575 — Implement create android/ios build and real-device uat checklist
- **Scope:** CI builds both platforms; run Detox/Maestro as available; attach device results and store-review checklist
- **Specific acceptance:** Task implement: Document install, permission, screen sizes, crash-free navigation and restoration scenarios; Missing signing creds/closed permissions causes explicit blocked gate
- **Hard prerequisites:** MHP-0287;MHP-0264;MHP-0270;MHP-0276;MHP-0282;MHP-0294
- **Target paths (planned):** tests/mobile/MobileReleaseSmoke.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0576 — Test and document create android/ios build and real-device uat checklist
- **Scope:** Execute MHP-0288-POS, MHP-0288-NEG, MHP-0288-AUTH and MHP-0288-REPLAY/MHP-0288-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0288-POS; MHP-0288-NEG; MHP-0288-AUTH; MHP-0288-REPLAY; MHP-0288-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0575
- **Target paths (planned):** tests/mobile/MobileReleaseSmoke.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
