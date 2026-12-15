# Agent instructions — MHP-0211: Define shared web-native navigation architecture

**Read first:** `../../AGENTS.md`, `../../stories/MHP-0211.md`, `CONTEXT.md`, `TESTS.md`.
**Timebox:** 50 minutes. **Epic:** EP-40. **Gate:** G08.
**Required Done predecessors:** MHP-0065, MHP-0166, MHP-0149.

## Before coding
1. Inspect actual local/remote branch, latest SHA and existing path; repository is not connected here.
2. Validate every predecessor has Done evidence and the gate is human-approved. Otherwise return BLOCKED; do not write code.
3. Confirm lawful third-party data use and test only synthetic records.

## Implement exactly one scoped change in `docs/ux/BUY_SELL_NAVIGATION_MAP.md`
- **Input/contract:** `NavigationContract`.
- **Success:** Define buyer search > detail > contact and seller draft > review > publish on web/native.
- **Failure:** Guests may search but restricted contact/review routes are gated.
- Backend: ensure tenancy auth/validated inputs/source lineage; UI: generated API types, labels, accessibility and fail-safe states.
- Keep change diff focused, review with existing style, never copy copyrighted competitor UI/assets.

## Return evidence
- Changed files (actual, not planned), branch/commit SHA and test commands/results.
- AC1–AC5 marked pass/fail with links, performance/privacy notes, unresolved blockers and rollback steps.
- **Never mark Done because this task document exists.**

## V3 launch-readiness contract addendum
- **Target:** `docs/ux/BUY_SELL_NAVIGATION_MAP.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Define shared web-native navigation architecture (inspect repo and approved contract).`.
- **Output:** `Define buyer search > detail > contact and seller draft > review > publish on web/native`.
- **Risk:** No live code or verified rights; requires branch/path reconciliation, gate approval and tested implementation
- **Strong acceptance:** AC1: Define buyer search > detail > contact and seller draft > review > publish on web/native. AC2: Guests may search but restricted contact/review routes are gated. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
