# MHP-0438 — bounded existing microtasks

**Story:** Expose consumer-facing checked/not-checked findings  
**Parent epic:** EP-74  
**Dependencies:** MHP-0437;MHP-0127  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0875 — MHP-0438 / Implement bounded contract
- **Scope:** Expose public summary status, source category, checked date, coverage, discrepancy and limits with redaction. / Implement bounded contract
- **Specific acceptance:** No claims of guaranteed title/no litigation; guest never receives parties/identifiers; stale review prominently labeled. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.
- **Hard prerequisites:** MHP-0437;MHP-0127
- **Target paths (planned):** src/web/components/property/IndependentResearchCard.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0876 — MHP-0438 / Test and document evidence
- **Scope:** Expose public summary status, source category, checked date, coverage, discrepancy and limits with redaction. / Test and document evidence
- **Specific acceptance:** Given complete implementation, then automated positive/negative/auth tests pass, documented acceptance evidence exists and rollback is reviewed.
- **Hard prerequisites:** MHT-0875
- **Target paths (planned):** src/web/components/property/IndependentResearchCard.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
