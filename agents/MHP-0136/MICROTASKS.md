# MHP-0136 — bounded existing microtasks

**Story:** Define duplicate listing fingerprint  
**Parent epic:** EP-27  
**Dependencies:** MHP-0030;MHP-0135  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0271 — Implement define duplicate listing fingerprint
- **Scope:** Fingerprint includes normalized parcel, media hash and seller signals
- **Specific acceptance:** Implementation meets MHP-0136 AC1 and produces a reviewable diff at services/api/Modules/Risk/ListingFingerprint.cs
- **Hard prerequisites:** MHP-0030;MHP-0135
- **Target paths (planned):** services/api/Modules/Risk/ListingFingerprint.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0272 — Test and document define duplicate listing fingerprint
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0136-POS, T-MHP-0136-NEG and T-MHP-0136-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0271
- **Target paths (planned):** services/api/Modules/Risk/ListingFingerprint.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
