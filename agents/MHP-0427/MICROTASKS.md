# MHP-0427 — bounded existing microtasks

**Story:** Define independent verification policy and public claim taxonomy  
**Parent epic:** EP-74  
**Dependencies:** MHP-0010  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0853 — MHP-0427 / Implement bounded contract
- **Scope:** Publish neutral status labels and separate listing/research/publication states. Remove user document requirements from all forms. / Implement bounded contract
- **Specific acceptance:** No listing, seller, or buyer step requires ownership/title documents; NotAssessed is the default; legal clean/no litigation never inferred. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0010
- **Target paths (planned):** src/shared/contracts/research-status.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0854 — MHP-0427 / Test and document evidence
- **Scope:** Publish neutral status labels and separate listing/research/publication states. Remove user document requirements from all forms. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0853
- **Target paths (planned):** src/shared/contracts/research-status.ts
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
