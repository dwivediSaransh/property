# MHP-0432 — bounded existing microtasks

**Story:** Build staff land-record research form (RoR 7/12/8A/CTS)  
**Parent epic:** EP-74  
**Dependencies:** MHP-0430;MHP-0431;MHP-0094  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0863 — MHP-0432 / Implement bounded contract
- **Scope:** Reviewer records district/taluka/village/survey/Gat/CTS, record type, source date, owner-name mismatch and access notes. / Implement bounded contract
- **Specific acceptance:** Mismatch => Discrepancy; unknown match => Inconclusive; no seller document requested; lookup rights respected. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0430;MHP-0431;MHP-0094
- **Target paths (planned):** src/web/app/admin/research/land-records/page.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0864 — MHP-0432 / Test and document evidence
- **Scope:** Reviewer records district/taluka/village/survey/Gat/CTS, record type, source date, owner-name mismatch and access notes. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0863
- **Target paths (planned):** src/web/app/admin/research/land-records/page.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
