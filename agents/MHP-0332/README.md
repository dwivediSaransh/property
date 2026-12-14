# MHP-0332 — Add parcel/property matching confidence and individual history states

- **Epic:** EP-58 — Property-level buyer and seller pricing guidance
- **Sprint:** S18 | **Release:** R1-Premium | **Priority:** P1
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0331, MHP-0317, MHP-0255
- **Target path (proposed, not inspected in live repository):** `src/api/Features/Market/Reports/PropertyHistoryService.cs`
- **Data rights / external blocker:** Deed matching reviewer signoff
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Mission
Show only matched, source-backed historic transactions; distinguish parcel from exact unit.

## Exact execution order
1. Read this README, `CONTEXT.md`, `IMPLEMENTATION.md`, `TESTS.md`; load at most one story into the agent context.
2. Confirm every hard predecessor has **Done + actual evidence**, check human source-rights approvals for real data. Stop if missing.
3. Locate actual repository/module and verify file names. This path is a **proposed** location; do not overwrite unrelated files.
4. Implement only this story's input/output contract; do not change neighbouring stories without a change request.
5. Run focused positive, negative and authorization regression tests; capture command and console output.
6. Review permissions, PII, sparse-data suppression, calculation basis, privacy and rollback.
7. Write `EVIDENCE.md`, update `Files Changed`, `What Was Verified`, `Status`, and `Known Gaps` in tracking CSV **only after review**.

## Expected outcome
- Known property match displays date and eligible consideration category.
- Safe negative condition: ambiguous CTS or missing unit never claims this exact property sold.
- Privacy condition: direct party names and private identifying source rows are withheld.

## Stop conditions
Missing license for actual ingestion; missing prerequisite; unknown area basis or location precision; unapproved legal wording; incompatible live repository layout.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
