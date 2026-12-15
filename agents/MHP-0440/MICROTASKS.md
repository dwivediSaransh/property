# MHP-0440 — bounded existing microtasks

**Story:** Run no-document verification E2E and release gate regression  
**Parent epic:** EP-74  
**Dependencies:** MHP-0438;MHP-0439;MHP-0228;MHP-0247  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0879 — MHP-0440 / Implement bounded contract
- **Scope:** Exercise seller draft -> moderate -> searchable -> staff source lookup -> optional field visit -> QA -> updated buyer status. / Implement bounded contract
- **Specific acceptance:** No doc-upload prompt or hidden blocker; no false verified claim; permission and retention negative tests; approval pending real test evidence. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0438;MHP-0439;MHP-0228;MHP-0247
- **Target paths (planned):** tests/e2e/independent-verification.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0880 — MHP-0440 / Test and document evidence
- **Scope:** Exercise seller draft -> moderate -> searchable -> staff source lookup -> optional field visit -> QA -> updated buyer status. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0879
- **Target paths (planned):** tests/e2e/independent-verification.spec.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
