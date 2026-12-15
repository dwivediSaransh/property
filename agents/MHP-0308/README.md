# MHP-0308 — Implement machine-readable source-rights ledger

- **Epic:** EP-54 — Premium market intelligence and legal scope
- **Sprint:** S14 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0307, MHP-0192
- **Target path (proposed, not inspected in live repository):** `src/api/Domain/MarketData/SourceRight.cs`
- **Data rights / external blocker:** Signed rights agreement before real ingest
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Mission
Store authorized source, permitted purposes, permitted derivative use, expiry and restrictions.

## Exact execution order
1. Read this README, `CONTEXT.md`, `IMPLEMENTATION.md`, `TESTS.md`; load at most one story into the agent context.
2. Confirm every hard predecessor has **Done + actual evidence**, check human source-rights approvals for real data. Stop if missing.
3. Locate actual repository/module and verify file names. This path is a **proposed** location; do not overwrite unrelated files.
4. Implement only this story's input/output contract; do not change neighbouring stories without a change request.
5. Run focused positive, negative and authorization regression tests; capture command and console output.
6. Review permissions, PII, sparse-data suppression, calculation basis, privacy and rollback.
7. Write `EVIDENCE.md`, update `Files Changed`, `What Was Verified`, `Status`, and `Known Gaps` in tracking CSV **only after review**.

## Expected outcome
- Approved synthetic source can be selected for test ingestion.
- Safe negative condition: expired/absent right prevents production ingestion and publish.
- Privacy condition: source-rights edits require legal admin and audit event.

## Stop conditions
Missing license for actual ingestion; missing prerequisite; unknown area basis or location precision; unapproved legal wording; incompatible live repository layout.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
