# MHP-0497 — bounded existing microtasks

**Story:** Publish product UX writing and Marathi glossary  
**Parent epic:** EP-82  
**Dependencies:** MHP-0472;MHP-0480;MHP-0488;MHP-0496  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0993 — Publish product UX writing and Marathi glossary — Implement scoped UX artifact and states
- **Scope:** Microtask 1/2: Implement scoped UX artifact and states. Output: copy and glossary.
- **Specific acceptance:** Design contract and correct labels/states rendered; planned path reviewed
- **Hard prerequisites:** MHP-0472;MHP-0480;MHP-0488;MHP-0496
- **Target paths (planned):** design/guidelines/Content_Style_Guide.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0994 — Publish product UX writing and Marathi glossary — Write/execute focused tests + record handoff evidence
- **Scope:** Microtask 2/2: Write/execute focused tests + record handoff evidence. Output: copy and glossary.
- **Specific acceptance:** Positive, negative, a11y and 320/390/1440 snapshots covered
- **Hard prerequisites:** MHT-0993
- **Target paths (planned):** design/guidelines/Content_Style_Guide.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
