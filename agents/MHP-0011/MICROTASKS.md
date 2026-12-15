# MHP-0011 — bounded existing microtasks

**Story:** Document architecture decision record  
**Parent epic:** EP-02  
**Dependencies:** MHP-0005  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0021 — Implement document architecture decision record
- **Scope:** ADR defines Next.js, React Native, ASP.NET Core, Hot Chocolate and Azure SQL rationale
- **Specific acceptance:** Implementation meets MHP-0011 AC1 and produces a reviewable diff at docs/architecture/ADR-001-MODULAR-MONOLITH.md
- **Hard prerequisites:** MHP-0005
- **Target paths (planned):** docs/architecture/ADR-001-MODULAR-MONOLITH.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0022 — Test and document document architecture decision record
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0011-POS, T-MHP-0011-NEG and T-MHP-0011-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0021
- **Target paths (planned):** docs/architecture/ADR-001-MODULAR-MONOLITH.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
