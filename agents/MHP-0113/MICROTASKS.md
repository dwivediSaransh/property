# MHP-0113 — bounded existing microtasks

**Story:** Implement ambiguity triage classifier  
**Parent epic:** EP-22  
**Dependencies:** MHP-0111  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0225 — Implement implement ambiguity triage classifier
- **Scope:** Classifier returns PotentialMatch, Unrelated or NeedsHumanReview with explanation
- **Specific acceptance:** Implementation meets MHP-0113 AC1 and produces a reviewable diff at services/api/Modules/Litigation/PartyMatchAssessment.cs
- **Hard prerequisites:** MHP-0111
- **Target paths (planned):** services/api/Modules/Litigation/PartyMatchAssessment.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0226 — Test and document implement ambiguity triage classifier
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0113-POS, T-MHP-0113-NEG and T-MHP-0113-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0225
- **Target paths (planned):** services/api/Modules/Litigation/PartyMatchAssessment.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
