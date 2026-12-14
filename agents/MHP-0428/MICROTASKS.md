# MHP-0428 — bounded existing microtasks

**Story:** Register source permissions and staff-only lookup SOP  
**Parent epic:** EP-74  
**Dependencies:** MHP-0427;MHP-0025  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0855 — MHP-0428 / Implement bounded contract
- **Scope:** Map each official source to allowed human lookup, retention, internal research, commercialization, attribution and fees. / Implement bounded contract
- **Specific acceptance:** Unknown permissions disable automated ingestion and paid reuse; captcha not bypassed; manual lookup only according to portal terms. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0427;MHP-0025
- **Target paths (planned):** src/api/Verification/SourceRights.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0856 — MHP-0428 / Test and document evidence
- **Scope:** Map each official source to allowed human lookup, retention, internal research, commercialization, attribution and fees. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0855
- **Target paths (planned):** src/api/Verification/SourceRights.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
