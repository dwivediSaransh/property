# Agent instructions — MHP-0222: Add search performance and state budgets

**Read first:** `../../AGENTS.md`, `../../stories/MHP-0222.md`, `CONTEXT.md`, `TESTS.md`.
**Timebox:** 50 minutes. **Epic:** EP-40. **Gate:** G08.
**Required Done predecessors:** MHP-0221.

## Before coding
1. Inspect actual local/remote branch, latest SHA and existing path; repository is not connected here.
2. Validate every predecessor has Done evidence and the gate is human-approved. Otherwise return BLOCKED; do not write code.
3. Confirm lawful third-party data use and test only synthetic records.

## Implement exactly one scoped change in `tests/performance/DiscoveryBudget.ts`
- **Input/contract:** `DiscoveryBudget`.
- **Success:** Record p95 typed search and map viewport budgets with pagination and cancellation.
- **Failure:** Search does not issue uncontrolled requests while typing or loading pins.
- Backend: ensure tenancy auth/validated inputs/source lineage; UI: generated API types, labels, accessibility and fail-safe states.
- Keep change diff focused, review with existing style, never copy copyrighted competitor UI/assets.

## Return evidence
- Changed files (actual, not planned), branch/commit SHA and test commands/results.
- AC1–AC5 marked pass/fail with links, performance/privacy notes, unresolved blockers and rollback steps.
- **Never mark Done because this task document exists.**

## V3 launch-readiness contract addendum
- **Target:** `tests/performance/DiscoveryBudget.ts` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Add search performance and state budgets (inspect repo and approved contract).`.
- **Output:** `Record p95 typed search and map viewport budgets with pagination and cancellation`.
- **Risk:** No live code or verified rights; requires branch/path reconciliation, gate approval and tested implementation
- **Strong acceptance:** AC1: Record p95 typed search and map viewport budgets with pagination and cancellation. AC2: Search does not issue uncontrolled requests while typing or loading pins. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
