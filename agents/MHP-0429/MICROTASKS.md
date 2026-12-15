# MHP-0429 — bounded existing microtasks

**Story:** Create independent research case and assignment EF schema  
**Parent epic:** EP-74  
**Dependencies:** MHP-0427;MHP-0030  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0857 — MHP-0429 / Implement bounded contract
- **Scope:** Model ResearchCase, CheckType, Attempt, Assignment, ObservedAt, status, reviewer, source restrictions. / Implement bounded contract
- **Specific acceptance:** Default is NotAssessed; case belongs to canonical PropertyId; only assigned staff can edit; migrations reversible. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0427;MHP-0030
- **Target paths (planned):** src/api/Verification/ResearchCase.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0858 — MHP-0429 / Test and document evidence
- **Scope:** Model ResearchCase, CheckType, Attempt, Assignment, ObservedAt, status, reviewer, source restrictions. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0857
- **Target paths (planned):** src/api/Verification/ResearchCase.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
