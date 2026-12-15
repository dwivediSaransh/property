# MHP-0302 — bounded existing microtasks

**Story:** Implement SLO dashboard and incident alert correlation  
**Parent epic:** EP-53  
**Dependencies:** MHP-0301  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0603 — Implement implement slo dashboard and incident alert correlation
- **Scope:** Export aggregate service signals; synthetic probes; annotate runbook links and owner
- **Specific acceptance:** Task implement: Alert rules cover buyer search, GraphQL, uploads, search index, message and review jobs; No alert should expose owner/party data in label names
- **Hard prerequisites:** MHP-0301
- **Target paths (planned):** infra/monitoring/platform-slos.yaml
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0604 — Test and document implement slo dashboard and incident alert correlation
- **Scope:** Execute MHP-0302-POS, MHP-0302-NEG, MHP-0302-AUTH and MHP-0302-REPLAY/MHP-0302-E2E; attach observed evidence and rollback note.
- **Specific acceptance:** Task verification: confirm MHP-0302-POS; MHP-0302-NEG; MHP-0302-AUTH; MHP-0302-REPLAY; MHP-0302-E2E with actual logs, not synthetic pass claims.
- **Hard prerequisites:** MHT-0603
- **Target paths (planned):** infra/monitoring/platform-slos.yaml
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
