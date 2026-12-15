# MHP-0431 — bounded existing microtasks

**Story:** Record official lookup provenance and redact stored evidence  
**Parent epic:** EP-74  
**Dependencies:** MHP-0428;MHP-0429;MHP-0086  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0861 — MHP-0431 / Implement bounded contract
- **Scope:** Persist staff-provided source reference, visited date, lookup scope, access permission, hash, redacted summary and retention. / Implement bounded contract
- **Specific acceptance:** Missing rights => no raw storage/redistribution; public DTO excludes PII; evidence alteration requires new version. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0428;MHP-0429;MHP-0086
- **Target paths (planned):** src/api/Verification/OfficialLookupEvidence.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0862 — MHP-0431 / Test and document evidence
- **Scope:** Persist staff-provided source reference, visited date, lookup scope, access permission, hash, redacted summary and retention. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0861
- **Target paths (planned):** src/api/Verification/OfficialLookupEvidence.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
