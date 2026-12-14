# Agent instructions — MHP-0191: Catalog registration-market data sources

**Read first:** `../../AGENTS.md`, `../../stories/MHP-0191.md`, `CONTEXT.md`, `TESTS.md`.
**Timebox:** 50 minutes. **Epic:** EP-38. **Gate:** G04.
**Required Done predecessors:** MHP-0007, MHP-0109.

## Before coding
1. Inspect actual local/remote branch, latest SHA and existing path; repository is not connected here.
2. Validate every predecessor has Done evidence and the gate is human-approved. Otherwise return BLOCKED; do not write code.
3. Confirm lawful third-party data use and test only synthetic records.

## Implement exactly one scoped change in `docs/data/REGISTRATION_SOURCE_INVENTORY.md`
- **Input/contract:** `DataSourceCapability`.
- **Success:** Document IGR Index-II, ASR, direct deed and aggregate publication sources, districts, rights and official URLs.
- **Failure:** Any unconfirmed source marked Unlicensed/Unavailable, never Connected.
- Backend: ensure tenancy auth/validated inputs/source lineage; UI: generated API types, labels, accessibility and fail-safe states.
- Keep change diff focused, review with existing style, never copy copyrighted competitor UI/assets.

## Return evidence
- Changed files (actual, not planned), branch/commit SHA and test commands/results.
- AC1–AC5 marked pass/fail with links, performance/privacy notes, unresolved blockers and rollback steps.
- **Never mark Done because this task document exists.**

## V3 launch-readiness contract addendum
- **Target:** `docs/data/REGISTRATION_SOURCE_INVENTORY.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Catalog registration-market data sources (inspect repo and approved contract).`.
- **Output:** `Document IGR Index-II, ASR, direct deed and aggregate publication sources, districts, rights and official URLs`.
- **Risk:** No live code or verified rights; requires branch/path reconciliation, gate approval and tested implementation
- **Strong acceptance:** AC1: Document IGR Index-II, ASR, direct deed and aggregate publication sources, districts, rights and official URLs. AC2: Any unconfirmed source marked Unlicensed/Unavailable, never Connected. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
