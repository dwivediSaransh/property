# MHP-0304 — bounded existing microtasks

**Story:** Prepare secure release and pentest evidence matrix  
**Parent epic:** EP-53  
**Dependencies:** MHP-0303  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0607 — Implement prepare secure release and pentest evidence matrix
- **Scope:** Record OWASP ASVS-inspired checks, threat scenarios, tested commit and remediation
- **Specific acceptance:** Task implement: Critical security findings resolved or have documented no-go decision; Any cross-account access or unscanned public file stops release
- **Hard prerequisites:** MHP-0303
- **Target paths (planned):** security/LAUNCH_SECURITY_GATE.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0608 — Test and document prepare secure release and pentest evidence matrix
- **Scope:** Execute MHP-0304-POS, MHP-0304-NEG, MHP-0304-AUTH and MHP-0304-REPLAY/MHP-0304-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0304-POS; MHP-0304-NEG; MHP-0304-AUTH; MHP-0304-REPLAY; MHP-0304-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0607
- **Target paths (planned):** security/LAUNCH_SECURITY_GATE.md
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
