# MHP-0434 — bounded existing microtasks

**Story:** Capture court-search scope, ambiguous hits and unresolved cases  
**Parent epic:** EP-74  
**Dependencies:** MHP-0430;MHP-0431;MHP-0114  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0867 — MHP-0434 / Implement bounded contract
- **Scope:** Search task records court, party query variants, years, result, coverage and review evidence. / Implement bounded contract
- **Specific acceptance:** No-hit maps to NoMatchWithinScope not NoLitigation; ambiguous names need human reviewer; unavailable court marked Unavailable. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0430;MHP-0431;MHP-0114
- **Target paths (planned):** src/api/Verification/LitigationSearchScope.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0868 — MHP-0434 / Test and document evidence
- **Scope:** Search task records court, party query variants, years, result, coverage and review evidence. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0867
- **Target paths (planned):** src/api/Verification/LitigationSearchScope.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
