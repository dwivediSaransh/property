# MHP-0278 — bounded existing microtasks

**Story:** Build deterministic deed CSV mapper and quarantine  
**Parent epic:** EP-49  
**Dependencies:** MHP-0277  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0555 — Implement build deterministic deed csv mapper and quarantine
- **Scope:** Validate schema hash, idempotency, serial, multiple subtypes; preserve raw digest in restricted vault
- **Specific acceptance:** Task implement: Map instrument, executed/registered dates, consideration, area, unit and locality provenance; Malformed price, non-sale deed and duplicate key are quarantined
- **Hard prerequisites:** MHP-0277
- **Target paths (planned):** services/market/ingest/RegisteredSaleCsvMapper.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0556 — Test and document build deterministic deed csv mapper and quarantine
- **Scope:** Execute MHP-0278-POS, MHP-0278-NEG, MHP-0278-AUTH and MHP-0278-REPLAY/MHP-0278-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0278-POS; MHP-0278-NEG; MHP-0278-AUTH; MHP-0278-REPLAY; MHP-0278-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0555
- **Target paths (planned):** services/market/ingest/RegisteredSaleCsvMapper.cs
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
