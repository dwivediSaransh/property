# Agent instructions — MHP-0206: Build month-by-month registered-sale count

**Read first:** `../../AGENTS.md`, `../../stories/MHP-0206.md`, `CONTEXT.md`, `TESTS.md`.
**Timebox:** 50 minutes. **Epic:** EP-39. **Gate:** G04.
**Required Done predecessors:** MHP-0205.

## Before coding
1. Inspect actual local/remote branch, latest SHA and existing path; repository is not connected here.
2. Validate every predecessor has Done evidence and the gate is human-approved. Otherwise return BLOCKED; do not write code.
3. Confirm lawful third-party data use and test only synthetic records.

## Implement exactly one scoped change in `services/market/MonthlyDeedCount.cs`
- **Input/contract:** `MonthlyDeedCount`.
- **Success:** Count unique eligible sale deeds grouped by registered month and scoped geographies.
- **Failure:** Do not confuse all registered documents, booked deals or listings with actual sales.
- Backend: ensure tenancy auth/validated inputs/source lineage; UI: generated API types, labels, accessibility and fail-safe states.
- Keep change diff focused, review with existing style, never copy copyrighted competitor UI/assets.

## Return evidence
- Changed files (actual, not planned), branch/commit SHA and test commands/results.
- AC1–AC5 marked pass/fail with links, performance/privacy notes, unresolved blockers and rollback steps.
- **Never mark Done because this task document exists.**

## V3 launch-readiness contract addendum
- **Target:** `services/market/MonthlyDeedCount.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Build month-by-month registered-sale count (inspect repo and approved contract).`.
- **Output:** `Count unique eligible sale deeds grouped by registered month and scoped geographies`.
- **Risk:** No live code or verified rights; requires branch/path reconciliation, gate approval and tested implementation; V3 executable cross-layer and retry regression not yet run
- **Strong acceptance:** AC1: Count unique eligible sale deeds grouped by registered month and scoped geographies. AC2: Do not confuse all registered documents, booked deals or listings with actual sales. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed. AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
