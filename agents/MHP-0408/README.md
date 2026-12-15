# MHP-0408 — Build watchlist and property report history

**Epic:** EP-70 | **Sprint:** S30 | **Priority:** P1 | **Status:** Not Started
**One story <=60 minutes, split into MHT-0815 implementation (~30m), MHT-0816 tests/review (~30m).**
**Start here:** read `CONTEXT.md` then `CONTRACTS.md`, `IMPLEMENTATION.md`, `TESTS.md`, the two upstream stories in the CSV and your exact project's conventions.

## Outcome / narrow scope
saved societies/localities comparisons and data asOf.

## Work is blocked until prerequisites have verified Done status
- [ ] MHP-0407: completed CI evidence and consumer contract reviewed
- [ ] MHP-0407: completed CI evidence and consumer contract reviewed
- [ ] MHP-0348: completed CI evidence and consumer contract reviewed
- [ ] External source/data rights checked; synthetic-only development allowed when rights not granted.
- [ ] Verify real repository paths before editing; proposed path **apps/web/src/features/market/BuildWatchlistAndPropertyReportHistory.tsx** may not yet exist.

## Stop conditions
Stop and report an explicit blocker if missing repository, credentials, API entitlements, source rights, society identity, cadastral boundary or stakeholder approval. **Never assume you may scrape any IGR or Google portal.**

## Acceptance
AC1 Given approved synthetic fixtures and completed predecessors, when build watchlist and property report history, then Signed-in user tracks saved society and report version.
- AC2 Given rejected or incomplete evidence, then Shared old report cannot bypass entitlement or active rights.
- AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data.
- AC4 V5-T0408-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer records evidence.

## What to deliver
A narrow PR, test evidence V5-T0408, changed-path list from git, review of missing/null/access-control behavior, and an honest implementation status. Don't mark Done on plan alone.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
