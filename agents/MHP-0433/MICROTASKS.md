# MHP-0433 — bounded existing microtasks

**Story:** Build staff deed and Index-II matching review  
**Parent epic:** EP-74  
**Dependencies:** MHP-0430;MHP-0431;MHP-0107  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0865 — MHP-0433 / Implement bounded contract
- **Scope:** Record deed/index reference, SRO, registration date, instrument type, registration/consideration and property-match confidence. / Implement bounded contract
- **Specific acceptance:** Deed not matched to property is excluded from sales comps; no private details in public output; never assert complete sale history. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0430;MHP-0431;MHP-0107
- **Target paths (planned):** src/web/app/admin/research/deeds/page.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0866 — MHP-0433 / Test and document evidence
- **Scope:** Record deed/index reference, SRO, registration date, instrument type, registration/consideration and property-match confidence. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0865
- **Target paths (planned):** src/web/app/admin/research/deeds/page.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
