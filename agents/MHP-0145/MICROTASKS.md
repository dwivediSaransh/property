# MHP-0145 — bounded existing microtasks

**Story:** Build subscription status screen  
**Parent epic:** EP-28  
**Dependencies:** MHP-0144  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0289 — Implement build subscription status screen
- **Scope:** Screen displays entitlement, expiry and payment status from API
- **Specific acceptance:** Implementation meets MHP-0145 AC1 and produces a reviewable diff at apps/web/src/features/account/SubscriptionStatus.tsx
- **Hard prerequisites:** MHP-0144
- **Target paths (planned):** apps/web/src/features/account/SubscriptionStatus.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0290 — Test and document build subscription status screen
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0145-POS, T-MHP-0145-NEG and T-MHP-0145-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0289
- **Target paths (planned):** apps/web/src/features/account/SubscriptionStatus.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
