# MHP-0529 — Create mobile GraphQL query cache and unified load/error/empty shell

**Status:** NOT IMPLEMENTED. **Sprint:** S46 | **Epic:** EP-85 | **Priority:** P0
**Timebox:** 45 minutes; split/stop rather than expand scope.
**Hard prerequisites:** `MHP-0523;MHP-0525;MHP-0520`. All prerequisites must be accepted with evidence before implementation.

Read in order: `CONTEXT.md` → `CONTRACTS.md` → `IMPLEMENTATION.md` → `TESTS.md`.

## Goal
Request key includes filters and role, cancellation, stale on change, refresh.

## What not to do
- Do not fabricate implementation status or API availability. Repository paths are PROPOSED, not confirmed.
- Never infer verified owner/title/no litigation from an empty search; show scope and as-of date.
- Never ask for mandatory seller title-document uploads; photos remain optional.
- No government scraping or paid analytics publishing without approved source rights.
- No premium-data authorization in UI alone; backend must check.

## Exit evidence
- Changed paths + commit hash; tests with commands/results; device screenshots and server authorization test; known gaps and rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
