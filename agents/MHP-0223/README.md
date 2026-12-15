# Agent instructions — MHP-0223: Define five buyer question answer schema

**Read first:** `../../AGENTS.md`, `../../stories/MHP-0223.md`, `CONTEXT.md`, `TESTS.md`.
**Timebox:** 50 minutes. **Epic:** EP-41. **Gate:** G07.
**Required Done predecessors:** MHP-0127, MHP-0129, MHP-0210.

## Before coding
1. Inspect actual local/remote branch, latest SHA and existing path; repository is not connected here.
2. Validate every predecessor has Done evidence and the gate is human-approved. Otherwise return BLOCKED; do not write code.
3. Confirm lawful third-party data use and test only synthetic records.

## Implement exactly one scoped change in `services/verification/BuyerQuestionAnswer.cs`
- **Input/contract:** `BuyerQuestionAnswer`.
- **Success:** Separate verified, title review, litigation, sold rates and registration volume with status and evidence.
- **Failure:** Unknown source cannot be transformed into positive or green badge.
- Backend: ensure tenancy auth/validated inputs/source lineage; UI: generated API types, labels, accessibility and fail-safe states.
- Keep change diff focused, review with existing style, never copy copyrighted competitor UI/assets.

## Return evidence
- Changed files (actual, not planned), branch/commit SHA and test commands/results.
- AC1–AC5 marked pass/fail with links, performance/privacy notes, unresolved blockers and rollback steps.
- **Never mark Done because this task document exists.**

## V3 launch-readiness contract addendum
- **Target:** `services/verification/BuyerQuestionAnswer.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Define five buyer question answer schema (inspect repo and approved contract).`.
- **Output:** `Separate verified, title review, litigation, sold rates and registration volume with status and evidence`.
- **Risk:** No live code or verified rights; requires branch/path reconciliation, gate approval and tested implementation
- **Strong acceptance:** AC1: Separate verified, title review, litigation, sold rates and registration volume with status and evidence. AC2: Unknown source cannot be transformed into positive or green badge. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
