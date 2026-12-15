# Agent instructions — MHP-0226: Define litigation scope language templates

**Read first:** `../../AGENTS.md`, `../../stories/MHP-0226.md`, `CONTEXT.md`, `TESTS.md`.
**Timebox:** 50 minutes. **Epic:** EP-41. **Gate:** G07.
**Required Done predecessors:** MHP-0225.

## Before coding
1. Inspect actual local/remote branch, latest SHA and existing path; repository is not connected here.
2. Validate every predecessor has Done evidence and the gate is human-approved. Otherwise return BLOCKED; do not write code.
3. Confirm lawful third-party data use and test only synthetic records.

## Implement exactly one scoped change in `docs/legal/LITIGATION_SCOPE_DISCLOSURES.md`
- **Input/contract:** `LitigationScopeText`.
- **Success:** Use case search performed as-of date, jurisdictions, identifiers and unresolved matches.
- **Failure:** Never say no litigation solely due to zero matching results.
- Backend: ensure tenancy auth/validated inputs/source lineage; UI: generated API types, labels, accessibility and fail-safe states.
- Keep change diff focused, review with existing style, never copy copyrighted competitor UI/assets.

## Return evidence
- Changed files (actual, not planned), branch/commit SHA and test commands/results.
- AC1–AC5 marked pass/fail with links, performance/privacy notes, unresolved blockers and rollback steps.
- **Never mark Done because this task document exists.**

## V3 launch-readiness contract addendum
- **Target:** `docs/legal/LITIGATION_SCOPE_DISCLOSURES.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Define litigation scope language templates (inspect repo and approved contract).`.
- **Output:** `Use case search performed as-of date, jurisdictions, identifiers and unresolved matches`.
- **Risk:** No live code or verified rights; requires branch/path reconciliation, gate approval and tested implementation
- **Strong acceptance:** AC1: Use case search performed as-of date, jurisdictions, identifiers and unresolved matches. AC2: Never say no litigation solely due to zero matching results. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
