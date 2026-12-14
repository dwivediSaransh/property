# MHP-0439 — bounded existing microtasks

**Story:** Implement zero-document seller onboarding policy parity  
**Parent epic:** EP-74  
**Dependencies:** MHP-0430;MHP-0035;MHP-0050  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0877 — MHP-0439 / Implement bounded contract
- **Scope:** Web/native seller wizard contains only listing facts, role declaration, opt-in, optional photos and preview, no legal papers. / Implement bounded contract
- **Specific acceptance:** Seller without documents can save/publish via moderation. Research status remains NotAssessed until staff review. Consent revoke disables contact. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0430;MHP-0035;MHP-0050
- **Target paths (planned):** src/shared/contracts/listing-intake.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0878 — MHP-0439 / Test and document evidence
- **Scope:** Web/native seller wizard contains only listing facts, role declaration, opt-in, optional photos and preview, no legal papers. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0877
- **Target paths (planned):** src/shared/contracts/listing-intake.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
