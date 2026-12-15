# MHP-0142 — bounded existing microtasks

**Story:** Create provider-neutral payment intent  
**Parent epic:** EP-28  
**Dependencies:** MHP-0141  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0283 — Implement create provider-neutral payment intent
- **Scope:** Payment intent records amount, currency, status and provider reference
- **Specific acceptance:** Implementation meets MHP-0142 AC1 and produces a reviewable diff at services/api/Modules/Billing/PaymentIntent.cs
- **Hard prerequisites:** MHP-0141
- **Target paths (planned):** services/api/Modules/Billing/PaymentIntent.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0284 — Test and document create provider-neutral payment intent
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0142-POS, T-MHP-0142-NEG and T-MHP-0142-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0283
- **Target paths (planned):** services/api/Modules/Billing/PaymentIntent.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
