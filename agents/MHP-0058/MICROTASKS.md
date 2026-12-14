# MHP-0058 — bounded existing microtasks

**Story:** Add geocode provider adapter  
**Parent epic:** EP-11  
**Dependencies:** MHP-0056  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0115 — Implement add geocode provider adapter
- **Scope:** Adapter returns candidate address, source and confidence without certifying parcel
- **Specific acceptance:** Implementation meets MHP-0058 AC1 and produces a reviewable diff at services/api/Integrations/Maps/GeocodeProvider.cs
- **Hard prerequisites:** MHP-0056
- **Target paths (planned):** services/api/Integrations/Maps/GeocodeProvider.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0116 — Test and document add geocode provider adapter
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0058-POS, T-MHP-0058-NEG and T-MHP-0058-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0115
- **Target paths (planned):** services/api/Integrations/Maps/GeocodeProvider.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
