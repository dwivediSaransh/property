# MHP-0056 — bounded existing microtasks

**Story:** Document map licensing and quota  
**Parent epic:** EP-11  
**Dependencies:** MHP-0020;MHP-0025  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0111 — Implement document map licensing and quota
- **Scope:** Policy records API product, storage limits, quotas and terms checks
- **Specific acceptance:** Implementation meets MHP-0056 AC1 and produces a reviewable diff at docs/integrations/GOOGLE_MAPS_POLICY.md
- **Hard prerequisites:** MHP-0020;MHP-0025
- **Target paths (planned):** docs/integrations/GOOGLE_MAPS_POLICY.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0112 — Test and document document map licensing and quota
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0056-POS, T-MHP-0056-NEG and T-MHP-0056-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0111
- **Target paths (planned):** docs/integrations/GOOGLE_MAPS_POLICY.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
