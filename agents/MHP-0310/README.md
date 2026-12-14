# MHP-0310 — Freeze price metric contracts

- **Epic:** EP-54 — Premium market intelligence and legal scope
- **Sprint:** S14 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0309, MHP-0201
- **Target path (proposed, not inspected in live repository):** `contracts/market/metric_catalog.yaml`
- **Data rights / external blocker:** Domain statistician review
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Mission
Document normalized rates, mean, median, P25/P75, transaction count and provenance semantics.

## Exact execution order
1. Read this README, `CONTEXT.md`, `IMPLEMENTATION.md`, `TESTS.md`; load at most one story into the agent context.
2. Confirm every hard predecessor has **Done + actual evidence**, check human source-rights approvals for real data. Stop if missing.
3. Locate actual repository/module and verify file names. This path is a **proposed** location; do not overwrite unrelated files.
4. Implement only this story's input/output contract; do not change neighbouring stories without a change request.
5. Run focused positive, negative and authorization regression tests; capture command and console output.
6. Review permissions, PII, sparse-data suppression, calculation basis, privacy and rollback.
7. Write `EVIDENCE.md`, update `Files Changed`, `What Was Verified`, `Status`, and `Known Gaps` in tracking CSV **only after review**.

## Expected outcome
- Median of eligible per-unit registered considerations uses matching area basis.
- Safe negative condition: missing carpet area never uses super-built-up denominator silently.
- Privacy condition: only reviewer-approved catalog versions can be published.

## Stop conditions
Missing license for actual ingestion; missing prerequisite; unknown area basis or location precision; unapproved legal wording; incompatible live repository layout.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
