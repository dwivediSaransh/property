# MHP-0435 — bounded existing microtasks

**Story:** Schedule consented and lawful on-site inspections  
**Parent epic:** EP-74  
**Dependencies:** MHP-0430;MHP-0429  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0869 — MHP-0435 / Implement bounded contract
- **Scope:** Field dispatcher plans inspections; requires authorization/permission for entering private premises; public vantage option. / Implement bounded contract
- **Specific acceptance:** No consent => no entry; visit must not assert ownership/title; missed visit reschedules; staff roles enforced. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0430;MHP-0429
- **Target paths (planned):** src/api/Verification/FieldVisit.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0870 — MHP-0435 / Test and document evidence
- **Scope:** Field dispatcher plans inspections; requires authorization/permission for entering private premises; public vantage option. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0869
- **Target paths (planned):** src/api/Verification/FieldVisit.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
