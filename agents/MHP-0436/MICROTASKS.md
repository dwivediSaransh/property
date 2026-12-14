# MHP-0436 — bounded existing microtasks

**Story:** Capture offline field-observation checklist and photos  
**Parent epic:** EP-74  
**Dependencies:** MHP-0435;MHP-0431  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0871 — MHP-0436 / Implement bounded contract
- **Scope:** Inspector captures visible access, land use, structures, location accuracy, media consent, time and sync retries. / Implement bounded contract
- **Specific acceptance:** Offline drafts encrypted, consent respected, no private property trespass, location pin not certified boundary, data synced idempotently. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0435;MHP-0431
- **Target paths (planned):** src/mobile/features/inspections/InspectionForm.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0872 — MHP-0436 / Test and document evidence
- **Scope:** Inspector captures visible access, land use, structures, location accuracy, media consent, time and sync retries. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0871
- **Target paths (planned):** src/mobile/features/inspections/InspectionForm.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
