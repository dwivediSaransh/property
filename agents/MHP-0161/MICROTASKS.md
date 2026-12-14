# MHP-0161 — bounded existing microtasks

**Story:** Define privacy-safe event catalog  
**Parent epic:** EP-32  
**Dependencies:** MHP-0075;MHP-0130;MHP-0155  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0321 — Implement define privacy-safe event catalog
- **Scope:** Events distinguish listing views, saves, leads and review SLA
- **Specific acceptance:** Implementation meets MHP-0161 AC1 and produces a reviewable diff at services/api/Modules/Analytics/EventCatalog.cs
- **Hard prerequisites:** MHP-0075;MHP-0130;MHP-0155
- **Target paths (planned):** services/api/Modules/Analytics/EventCatalog.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0322 — Test and document define privacy-safe event catalog
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0161-POS, T-MHP-0161-NEG and T-MHP-0161-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0321
- **Target paths (planned):** services/api/Modules/Analytics/EventCatalog.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
