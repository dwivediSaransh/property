# MHP-0242 — bounded existing microtasks

**Story:** Define typed property identity and key constraints  
**Parent epic:** EP-43  
**Dependencies:** MHP-0241  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0483 — Implement define typed property identity and key constraints
- **Scope:** Normalize whitespace and Unicode; validate rural vs urban identifier; enforce unique constrained index on canonical parcel key
- **Specific acceptance:** Task implement: Keep Property, Parcel, Listing, Seller and Evidence IDs separate with unambiguous unique keys; Empty village and conflicting CTS or Gat identity is invalid
- **Hard prerequisites:** MHP-0241
- **Target paths (planned):** services/api/Domain/Properties/PropertyIdentity.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0484 — Test and document define typed property identity and key constraints
- **Scope:** Execute MHP-0242-POS, MHP-0242-NEG, MHP-0242-AUTH and MHP-0242-REPLAY/MHP-0242-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0242-POS; MHP-0242-NEG; MHP-0242-AUTH; MHP-0242-REPLAY; MHP-0242-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0483
- **Target paths (planned):** services/api/Domain/Properties/PropertyIdentity.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
