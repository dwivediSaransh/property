# MHP-0116 — bounded existing microtasks

**Story:** Define owner claim entity  
**Parent epic:** EP-23  
**Dependencies:** MHP-0095;MHP-0100;MHP-0110;MHP-0115  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0231 — Implement define owner claim entity
- **Scope:** Claim links persons or entities, interest share, dates and supporting records
- **Specific acceptance:** Implementation meets MHP-0116 AC1 and produces a reviewable diff at services/api/Modules/Title/OwnershipClaim.cs
- **Hard prerequisites:** MHP-0095;MHP-0100;MHP-0110;MHP-0115
- **Target paths (planned):** services/api/Modules/Title/OwnershipClaim.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0232 — Test and document define owner claim entity
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0116-POS, T-MHP-0116-NEG and T-MHP-0116-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0231
- **Target paths (planned):** services/api/Modules/Title/OwnershipClaim.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
