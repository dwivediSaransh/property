# MHP-0437 — bounded existing microtasks

**Story:** Reconcile official records and field observations with two-person QA  
**Parent epic:** EP-74  
**Dependencies:** MHP-0432;MHP-0433;MHP-0434;MHP-0436;MHP-0121  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0873 — MHP-0437 / Implement bounded contract
- **Scope:** Produce per-check findings and discrepancy queue; require independent reviewer for positive public findings. / Implement bounded contract
- **Specific acceptance:** Missing checks stay NotAssessed/Unavailable; field visit cannot override deed; reviewer can reject and reopen; every published finding has source. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0432;MHP-0433;MHP-0434;MHP-0436;MHP-0121
- **Target paths (planned):** src/api/Verification/ResearchReconciliation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0874 — MHP-0437 / Test and document evidence
- **Scope:** Produce per-check findings and discrepancy queue; require independent reviewer for positive public findings. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0873
- **Target paths (planned):** src/api/Verification/ResearchReconciliation.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
