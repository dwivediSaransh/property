# MHP-0164 — bounded existing microtasks

**Story:** Create pilot KPI dashboard  
**Parent epic:** EP-32  
**Dependencies:** MHP-0162;MHP-0163  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0327 — Implement create pilot kpi dashboard
- **Scope:** Dashboard displays approved pilot KPIs and date window
- **Specific acceptance:** Implementation meets MHP-0164 AC1 and produces a reviewable diff at apps/web/src/features/admin/PilotKpiDashboard.tsx
- **Hard prerequisites:** MHP-0162;MHP-0163
- **Target paths (planned):** apps/web/src/features/admin/PilotKpiDashboard.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0328 — Test and document create pilot kpi dashboard
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0164-POS, T-MHP-0164-NEG and T-MHP-0164-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0327
- **Target paths (planned):** apps/web/src/features/admin/PilotKpiDashboard.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
