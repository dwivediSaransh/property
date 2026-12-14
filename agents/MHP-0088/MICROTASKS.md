# MHP-0088 — bounded existing microtasks

**Story:** Quarantine staff-acquired official records before review  
**Parent epic:** EP-17  
**Dependencies:** MHP-0086;MHP-0428  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0175 — Implement add malware scan quarantine flow
- **Scope:** Uploaded documents remain quarantined pending scan and review
- **Specific acceptance:** Implementation meets MHP-0088 AC1 and produces a reviewable diff at services/api/Modules/Evidence/EvidenceQuarantine.cs
- **Hard prerequisites:** MHP-0086
- **Target paths (planned):** services/api/Modules/Evidence/EvidenceQuarantine.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0176 — Test and document add malware scan quarantine flow
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0088-POS, T-MHP-0088-NEG and T-MHP-0088-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0175
- **Target paths (planned):** services/api/Modules/Evidence/EvidenceQuarantine.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
