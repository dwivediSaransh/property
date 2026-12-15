# MHP-0120 — bounded existing microtasks

**Story:** Build title-chain visual table  
**Parent epic:** EP-23  
**Dependencies:** MHP-0119  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0239 — Implement build title-chain visual table
- **Scope:** Reviewer sees ordered transfers, evidence links and missing predecessor gaps
- **Specific acceptance:** Implementation meets MHP-0120 AC1 and produces a reviewable diff at apps/web/src/features/verification/TitleChainTable.tsx
- **Hard prerequisites:** MHP-0119
- **Target paths (planned):** apps/web/src/features/verification/TitleChainTable.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0240 — Test and document build title-chain visual table
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0120-POS, T-MHP-0120-NEG and T-MHP-0120-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0239
- **Target paths (planned):** apps/web/src/features/verification/TitleChainTable.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
