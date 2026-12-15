# MHP-0253 — bounded existing microtasks

**Story:** Define canonical administrative geography reference IDs  
**Parent epic:** EP-45  
**Dependencies:** MHP-0023;MHP-0059;MHP-0063  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0505 — Implement define canonical administrative geography reference ids
- **Scope:** Seed versioned, validated district/taluka/village/locality IDs with source and alias table
- **Specific acceptance:** Task implement: Support rural village/Gat and city/CTS without confusing the two; Ambiguous village name with missing taluka is rejected
- **Hard prerequisites:** MHP-0023;MHP-0059;MHP-0063
- **Target paths (planned):** services/api/Domain/Geo/MaharashtraAdminKey.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0506 — Test and document define canonical administrative geography reference ids
- **Scope:** Execute MHP-0253-POS, MHP-0253-NEG, MHP-0253-AUTH and MHP-0253-REPLAY/MHP-0253-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0253-POS; MHP-0253-NEG; MHP-0253-AUTH; MHP-0253-REPLAY; MHP-0253-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0505
- **Target paths (planned):** services/api/Domain/Geo/MaharashtraAdminKey.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
