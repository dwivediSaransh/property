# MHP-0021 — bounded existing microtasks

**Story:** Define property type enum and catalog  
**Parent epic:** EP-04  
**Dependencies:** MHP-0005  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0041 — Implement define property type enum and catalog
- **Scope:** Catalog covers flat, house, shop, office, warehouse, industrial, agricultural and NA land
- **Specific acceptance:** Implementation meets MHP-0021 AC1 and produces a reviewable diff at services/api/Modules/ReferenceData/PropertyTypeCatalog.cs
- **Hard prerequisites:** MHP-0005
- **Target paths (planned):** services/api/Modules/ReferenceData/PropertyTypeCatalog.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0042 — Test and document define property type enum and catalog
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0021-POS, T-MHP-0021-NEG and T-MHP-0021-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0041
- **Target paths (planned):** services/api/Modules/ReferenceData/PropertyTypeCatalog.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
