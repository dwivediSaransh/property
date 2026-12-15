# MHP-0395 — Implement dual-consent introduction workflow

**Epic:** EP-68 | **Sprint:** S28 | **Priority:** P0 | **Status:** Not Started
**One story <=60 minutes, split into MHT-0789 implementation (~30m), MHT-0790 tests/review (~30m).**
**Start here:** read `CONTEXT.md` then `CONTRACTS.md`, `IMPLEMENTATION.md`, `TESTS.md`, the two upstream stories in the CSV and your exact project's conventions.

## Outcome / narrow scope
buyer inquiry + seller acceptance reveals chat/contact via secure channel.

## Work is blocked until prerequisites have verified Done status
- [ ] MHP-0394: completed CI evidence and consumer contract reviewed
- [ ] MHP-0394: completed CI evidence and consumer contract reviewed
- [ ] MHP-0289: completed CI evidence and consumer contract reviewed
- [ ] External source/data rights checked; synthetic-only development allowed when rights not granted.
- [ ] Verify real repository paths before editing; proposed path **src/api/Features/SellerIntent/ImplementDualConsentIntroductionWorkflow.cs** may not yet exist.

## Stop conditions
Stop and report an explicit blocker if missing repository, credentials, API entitlements, source rights, society identity, cadastral boundary or stakeholder approval. **Never assume you may scrape any IGR or Google portal.**

## Acceptance
AC1 Given approved synthetic fixtures and completed predecessors, when implement dual-consent introduction workflow, then Contact is shared only after both consent and access policy checks.
- AC2 Given rejected or incomplete evidence, then Cancel or expire prevents future contact visibility.
- AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data.
- AC4 V5-T0395-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer records evidence.

## What to deliver
A narrow PR, test evidence V5-T0395, changed-path list from git, review of missing/null/access-control behavior, and an honest implementation status. Don't mark Done on plan alone.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
