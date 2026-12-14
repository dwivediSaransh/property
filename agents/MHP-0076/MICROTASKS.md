# MHP-0076 — bounded existing microtasks

**Story:** Define conversation access policy  
**Parent epic:** EP-15  
**Dependencies:** MHP-0075;MHP-0155  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0151 — Implement define conversation access policy
- **Scope:** Only participants with eligible accepted interest can open a thread
- **Specific acceptance:** Implementation meets MHP-0076 AC1 and produces a reviewable diff at services/api/Modules/Messaging/ConversationPolicy.cs
- **Hard prerequisites:** MHP-0075;MHP-0155
- **Target paths (planned):** services/api/Modules/Messaging/ConversationPolicy.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0152 — Test and document define conversation access policy
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0076-POS, T-MHP-0076-NEG and T-MHP-0076-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0151
- **Target paths (planned):** services/api/Modules/Messaging/ConversationPolicy.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
