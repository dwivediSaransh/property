# MHP-0306 — bounded existing microtasks

**Story:** Assemble human-approved GA versus limited pilot launch certificate  
**Parent epic:** EP-53  
**Dependencies:** MHP-0305;MHP-0252;MHP-0258;MHP-0264;MHP-0270;MHP-0276;MHP-0282;MHP-0288;MHP-0294;MHP-0300;MHP-0210;MHP-0240  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0611 — Implement assemble human-approved ga versus limited pilot launch certificate
- **Scope:** Generate linkable checklist, trace to 54 epics and 306 stories, require signatures with dates
- **Specific acceptance:** Task implement: Pilot permitted only within approved scope; GA requires all agreed exit criteria and UAT artifacts; Unapproved source/false trust claim/security blocker yields NoGo
- **Hard prerequisites:** MHP-0305;MHP-0252;MHP-0258;MHP-0264;MHP-0270;MHP-0276;MHP-0282;MHP-0288;MHP-0294;MHP-0300;MHP-0210;MHP-0240
- **Target paths (planned):** release/GO_NO_GO.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0612 — Test and document assemble human-approved ga versus limited pilot launch certificate
- **Scope:** Execute MHP-0306-POS, MHP-0306-NEG, MHP-0306-AUTH and MHP-0306-REPLAY/MHP-0306-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0306-POS; MHP-0306-NEG; MHP-0306-AUTH; MHP-0306-REPLAY; MHP-0306-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0611
- **Target paths (planned):** release/GO_NO_GO.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
