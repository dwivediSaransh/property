# MHP-0287 — bounded existing microtasks

**Story:** Implement notification consent, secure tokens and safe logout  
**Parent epic:** EP-50  
**Dependencies:** MHP-0286  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0573 — Implement implement notification consent, secure tokens and safe logout
- **Scope:** APNs/FCM via secure server registration; rotate token, revoke at logout; tests with fake provider
- **Specific acceptance:** Task implement: Opt-in visits/inquiries deliver notifications with minimal data; Revoked consent/expired session stops push and clears account cache
- **Hard prerequisites:** MHP-0286
- **Target paths (planned):** apps/mobile/src/services/notifications/NotificationRegistration.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0574 — Test and document implement notification consent, secure tokens and safe logout
- **Scope:** Execute MHP-0287-POS, MHP-0287-NEG, MHP-0287-AUTH and MHP-0287-REPLAY/MHP-0287-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0287-POS; MHP-0287-NEG; MHP-0287-AUTH; MHP-0287-REPLAY; MHP-0287-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0573
- **Target paths (planned):** apps/mobile/src/services/notifications/NotificationRegistration.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
