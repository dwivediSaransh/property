# Agent instructions — MHP-0239: Create controlled agreement document checklist

**Read first:** `../../AGENTS.md`, `../../stories/MHP-0239.md`, `CONTEXT.md`, `TESTS.md`.
**Timebox:** 50 minutes. **Epic:** EP-42. **Gate:** G08.
**Required Done predecessors:** MHP-0238.

## Before coding
1. Inspect actual local/remote branch, latest SHA and existing path; repository is not connected here.
2. Validate every predecessor has Done evidence and the gate is human-approved. Otherwise return BLOCKED; do not write code.
3. Confirm lawful third-party data use and test only synthetic records.

## Implement exactly one scoped change in `docs/legal/AGREEMENT_HANDOFF_CHECKLIST.md`
- **Input/contract:** `AgreementHandoff`.
- **Success:** Prepare sale negotiation checklist and lawyer/notary/registrar handoff, permissions.
- **Failure:** Never generate supposedly valid registered conveyance or misleading e-sign promise.
- Backend: ensure tenancy auth/validated inputs/source lineage; UI: generated API types, labels, accessibility and fail-safe states.
- Keep change diff focused, review with existing style, never copy copyrighted competitor UI/assets.

## Return evidence
- Changed files (actual, not planned), branch/commit SHA and test commands/results.
- AC1–AC5 marked pass/fail with links, performance/privacy notes, unresolved blockers and rollback steps.
- **Never mark Done because this task document exists.**

## V3 launch-readiness contract addendum
- **Target:** `docs/legal/AGREEMENT_HANDOFF_CHECKLIST.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Create controlled agreement document checklist (inspect repo and approved contract).`.
- **Output:** `Prepare sale negotiation checklist and lawyer/notary/registrar handoff, permissions`.
- **Risk:** No live code or verified rights; requires branch/path reconciliation, gate approval and tested implementation
- **Strong acceptance:** AC1: Prepare sale negotiation checklist and lawyer/notary/registrar handoff, permissions. AC2: Never generate supposedly valid registered conveyance or misleading e-sign promise. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
